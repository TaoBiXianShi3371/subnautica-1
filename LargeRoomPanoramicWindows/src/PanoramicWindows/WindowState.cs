using System.Collections.Generic;
using UnityEngine;
using Face = Base.Face;

namespace PanoramicWindows;

public sealed class WindowState : MonoBehaviour
{
	private sealed class MeshChange
	{
		public MeshFilter Filter;

		public Mesh Original;

		public Mesh Replacement;
	}

	private sealed class LeakShift
	{
		public Transform Target;

		public Vector3 OriginalLocalPos;
	}

	private readonly List<MeshChange> appliedMeshes = new List<MeshChange>();

	private readonly List<BoxCollider> disabledColliders = new List<BoxCollider>();

	private readonly List<GameObject> spawnedBridges = new List<GameObject>();

	private readonly List<LeakShift> shiftedLeaks = new List<LeakShift>();

	private static readonly Int3[] HorizontalSteps = new Int3[4]
	{
		new Int3(-1, 0, 0),
		new Int3(1, 0, 0),
		new Int3(0, 0, -1),
		new Int3(0, 0, 1)
	};

	internal void Refresh(Base habitat)
	{
		Restore();
		Dictionary<Face, Window> windows = new Dictionary<Face, Window>();
		Dictionary<Int3, RoomShell> shells = new Dictionary<Int3, RoomShell>();
		BaseDeconstructable[] parts = habitat.GetComponentsInChildren<BaseDeconstructable>();
		foreach (BaseDeconstructable part in parts)
		{
			Window window = Window.Read(habitat, part);
			if (window != null)
			{
				windows[window.Face] = window;
				continue;
			}
			RoomShell roomShell = RoomShell.Read(habitat, part);
			if (roomShell != null)
			{
				shells[roomShell.Room] = roomShell;
			}
		}
		foreach (Window window in windows.Values)
		{
			foreach (Int3 step in HorizontalSteps)
			{
				Face neighborFace = new Face(window.Face.cell + step, window.Face.direction);
				if (windows.TryGetValue(neighborFace, out Window neighbor))
				{
					window.Connect(neighbor);
				}
			}
			int mask = (window.Low != null ? 1 : 0) | (window.High != null ? 2 : 0);
			if (mask == 0)
			{
				continue;
			}
			foreach (MeshFilter filter in window.Filters)
			{
				Mesh sharedMesh = filter.sharedMesh;
				Transform transform = filter.transform;
				float low = window.Low == null ? 0f : transform.InverseTransformPoint((window.Center + window.Low.Center) * 0.5f).y;
				float high = window.High == null ? 0f : transform.InverseTransformPoint((window.Center + window.High.Center) * 0.5f).y;
				ReplaceMesh(filter, Sections.BuildWindow(sharedMesh, mask, low, high));
			}
			if (window.High != null && shells.TryGetValue(window.Room, out RoomShell shell))
			{
				shell.MarkSeam((window.Center + window.High.Center) * 0.5f);
			}
		}
		foreach (RoomShell shell in shells.Values)
		{
			if (shell.OpenMask != 0)
			{
				ApplyShell(shell);
			}
		}
	}

	private void ApplyShell(RoomShell shell)
	{
		if (shell.InteriorWall != null)
		{
			ReplaceMesh(shell.InteriorWall, Sections.BuildShell(shell.InteriorWall.sharedMesh, shell.OpenMask));
		}
		if (shell.ExteriorWall != null)
		{
			ReplaceMesh(shell.ExteriorWall, Sections.BuildShell(shell.ExteriorWall.sharedMesh, shell.OpenMask));
		}
		Transform collision = shell.Root.Find("collision");
		Transform parent = collision != null ? collision : shell.Root;
		int builtMask = 0;
		foreach (BoxCollider collider in shell.Root.GetComponentsInChildren<BoxCollider>(false))
		{
			if (!collider.enabled || collider.isTrigger || collider.size.y <= 3f || Mathf.Max(collider.size.x, collider.size.z) >= 2f)
			{
				continue;
			}
			Vector3 localPos = shell.Root.InverseTransformPoint(collider.transform.TransformPoint(collider.center));
			if (Mathf.Abs(localPos.y - 0.1f) >= 0.25f || Mathf.Abs(Mathf.Abs(localPos.z) - 5.945f) >= 0.25f)
			{
				continue;
			}
			int seam = RoomShell.TryGetSeamIndex(localPos);
			if (seam < 0 || (shell.OpenMask & (1 << seam)) == 0)
			{
				continue;
			}
			collider.enabled = false;
			disabledColliders.Add(collider);
			int seamBit = 1 << seam;
			if ((builtMask & seamBit) != 0)
			{
				continue;
			}
			builtMask |= seamBit;
			int column = seam % 3;
			float side = seam < 3 ? 1f : -1f;
			GameObject bridge = new GameObject("PanoramicWindowBridge_" + seam);
			bridge.layer = collider.gameObject.layer;
			Transform bridgeTransform = bridge.transform;
			bridgeTransform.SetParent(parent, false);
			bridgeTransform.localPosition = new Vector3((column - 1) * 5f, -0.05f, side * 6.0355f);
			bridgeTransform.localRotation = Quaternion.identity;
			bridgeTransform.localScale = Vector3.one;
			BoxCollider bridgeCollider = bridge.AddComponent<BoxCollider>();
			bridgeCollider.size = new Vector3(0.9f, 2.8f, 0.765f);
			bridgeCollider.sharedMaterial = collider.sharedMaterial;
			spawnedBridges.Add(bridge);
		}
		Transform leakPoints = shell.Root.Find("Flood_BaseLargeRoom/LeakPoints");
		if (leakPoints == null)
		{
			return;
		}
		for (int j = 0; j < leakPoints.childCount; j++)
		{
			Transform child = leakPoints.GetChild(j);
			if (child.name != "WallLeakPoint")
			{
				continue;
			}
			Vector3 localPos = shell.Root.InverseTransformPoint(child.position);
			int seam = RoomShell.TryGetSeamIndex(localPos);
			if (seam < 0 || (shell.OpenMask & (1 << seam)) == 0 || Mathf.Abs(localPos.z) <= 5f)
			{
				continue;
			}
			float side = localPos.z >= 0f ? 1f : -1f;
			shiftedLeaks.Add(new LeakShift
			{
				Target = child,
				OriginalLocalPos = child.localPosition
			});
			child.position = shell.Root.TransformPoint(new Vector3(localPos.x, localPos.y, side * 6.22f));
		}
	}

	private void ReplaceMesh(MeshFilter filter, Mesh replacement)
	{
		Mesh original = filter.sharedMesh;
		appliedMeshes.Add(new MeshChange
		{
			Filter = filter,
			Original = original,
			Replacement = replacement
		});
		filter.sharedMesh = replacement;
	}

	internal void Restore()
	{
		for (int i = 0; i < appliedMeshes.Count; i++)
		{
			MeshChange change = appliedMeshes[i];
			if (change.Filter != null && change.Filter.sharedMesh == change.Replacement)
			{
				change.Filter.sharedMesh = change.Original;
			}
			if (change.Replacement != null)
			{
				UnityEngine.Object.Destroy(change.Replacement);
			}
		}
		appliedMeshes.Clear();
		for (int j = 0; j < disabledColliders.Count; j++)
		{
			BoxCollider collider = disabledColliders[j];
			if (collider != null)
			{
				collider.enabled = true;
			}
		}
		disabledColliders.Clear();
		for (int k = 0; k < spawnedBridges.Count; k++)
		{
			GameObject bridge = spawnedBridges[k];
			if (bridge != null)
			{
				UnityEngine.Object.Destroy(bridge);
			}
		}
		spawnedBridges.Clear();
		for (int l = 0; l < shiftedLeaks.Count; l++)
		{
			LeakShift shift = shiftedLeaks[l];
			if (shift.Target != null)
			{
				shift.Target.localPosition = shift.OriginalLocalPos;
			}
		}
		shiftedLeaks.Clear();
	}

	private void OnDestroy()
	{
		Restore();
	}
}

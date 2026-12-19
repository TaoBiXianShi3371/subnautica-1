using UnityEngine;
using CellType = Base.CellType;

namespace PanoramicWindows;

internal sealed class RoomShell
{
	public Int3 Room;

	public Transform Root;

	public MeshFilter InteriorWall;

	public MeshFilter ExteriorWall;

	public int OpenMask;

	public static RoomShell Read(Base habitat, BaseDeconstructable part)
	{
		if (part.face.HasValue)
		{
			return null;
		}
		Int3 mins = part.bounds.mins;
		CellType cell = habitat.GetCell(mins);
		if (cell != CellType.LargeRoom && cell != CellType.LargeRoomRotated)
		{
			return null;
		}
		Transform transform = part.transform;
		MeshFilter interior = FindShellFilter(transform, "model/LargeRoomInteriorWall");
		MeshFilter exterior = FindShellFilter(transform, "model/LargeRoomExteriorWall");
		if (interior == null && exterior == null)
		{
			return null;
		}
		return new RoomShell
		{
			Room = mins,
			Root = transform,
			InteriorWall = interior,
			ExteriorWall = exterior
		};
	}

	private static MeshFilter FindShellFilter(Transform root, string path)
	{
		Transform child = root.Find(path);
		if (child == null)
		{
			return null;
		}
		MeshFilter filter = child.GetComponent<MeshFilter>();
		if (filter == null || filter.GetComponent<MeshRenderer>() == null || filter.sharedMesh == null)
		{
			return null;
		}
		if (!Sections.KnownShell(filter.sharedMesh))
		{
			return null;
		}
		return filter;
	}

	public void MarkSeam(Vector3 worldMidpoint)
	{
		int seam = TryGetSeamIndex(Root.InverseTransformPoint(worldMidpoint));
		if (seam >= 0)
		{
			OpenMask |= 1 << seam;
		}
	}

	public static int TryGetSeamIndex(Vector3 localPos)
	{
		int column = Mathf.RoundToInt(localPos.x / 5f) + 1;
		if (column < 0 || column > 2)
		{
			return -1;
		}
		float seamX = (column - 1) * 5f;
		if (Mathf.Abs(localPos.x - seamX) >= 0.25f)
		{
			return -1;
		}
		if (Mathf.Abs(localPos.z) <= 4.5f)
		{
			return -1;
		}
		int side = localPos.z >= 0f ? 0 : 1;
		return side * 3 + column;
	}
}

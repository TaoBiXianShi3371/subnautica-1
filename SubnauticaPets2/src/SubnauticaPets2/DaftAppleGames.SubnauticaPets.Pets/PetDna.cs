using System;
using System.Collections;
using ProtoBuf;
using UWE;
using UnityEngine;
using Random = System.Random;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.Pets;

[ProtoContract]
internal class PetDna : MonoBehaviour, IProtoEventListener
{
	private const int CurrentPlacementVersion = 1;

	private const float GroundProbeOffset = 0.25f;

	private const float GroundProbeRadius = 1.25f;

	private const float GroundSearchDistance = 25f;

	private const float GroundClearance = 0.03f;

	private const float MinimumFloorNormalY = 0.5f;

	private const float MaximumFloorHeightAboveSlot = 0.5f;

	private const int GroundPlacementAttemptCount = 120;

	private static readonly Vector3[] GroundProbeDirections = (Vector3[])(object)new Vector3[9]
	{
		Vector3.zero,
		Vector3.forward,
		Vector3.back,
		Vector3.left,
		Vector3.right,
		new Vector3(0.7071068f, 0f, 0.7071068f),
		new Vector3(-0.7071068f, 0f, 0.7071068f),
		new Vector3(0.7071068f, 0f, -0.7071068f),
		new Vector3(-0.7071068f, 0f, -0.7071068f)
	};

	[ProtoMember(1)]
	private int placementVersion;

	private bool wasDeserialized;

	private IEnumerator Start()
	{
		if (wasDeserialized && placementVersion >= 1)
		{
			yield break;
		}
		Bounds streamingBounds = new Bounds(((Component)this).transform.position, Vector3.one);
		while ((Object)(object)LargeWorldStreamer.main == (Object)null || !LargeWorldStreamer.main.IsRangeActiveAndBuilt(streamingBounds))
		{
			yield return null;
		}
		for (int attempt = 0; attempt < 120; attempt++)
		{
			if (TrySettleOnGround())
			{
				placementVersion = 1;
				yield break;
			}
			yield return null;
		}
		Debug.LogWarningFormat((Object)(object)this, "Pet DNA at {0} could not find a suitable floor after terrain loading and will not be spawned.", new object[1] { ((Component)this).transform.position });
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}

	public void OnProtoSerialize(ProtobufSerializer serializer)
	{
	}

	public void OnProtoDeserialize(ProtobufSerializer serializer)
	{
		wasDeserialized = true;
	}

	private bool TrySettleOnGround()
	{
		Vector3 position = ((Component)this).transform.position;
		if (!TryFindFloor(position, out var floorHit))
		{
			return false;
		}
		ApplyRestingPose(floorHit.normal, position);
		Bounds encapsulatedAABB = global::UWE.Utils.GetEncapsulatedAABB(((Component)this).gameObject, -1);
		float num = encapsulatedAABB.min.y - ((Component)this).transform.position.y;
		float num2 = floorHit.point.y + 0.03f - num;
		((Component)this).transform.position = new Vector3(floorHit.point.x, num2, floorHit.point.z);
		return true;
	}

	private static bool TryFindFloor(Vector3 slotPosition, out RaycastHit floorHit)
	{
		floorHit = default(RaycastHit);
		float bestDistanceSquared = float.MaxValue;
		bool flag = false;
		Vector3[] groundProbeDirections = GroundProbeDirections;
		for (int i = 0; i < groundProbeDirections.Length; i++)
		{
			Vector3 val = groundProbeDirections[i] * 1.25f;
			Vector3 origin = slotPosition + val + Vector3.up * 0.25f;
			flag |= TryUseCloserFloor(origin, slotPosition, ref floorHit, ref bestDistanceSquared);
			Vector3 origin2 = slotPosition + val - Vector3.up * 0.25f;
			flag |= TryUseCloserFloor(origin2, slotPosition, ref floorHit, ref bestDistanceSquared);
		}
		return flag;
	}

	private static bool TryUseCloserFloor(Vector3 origin, Vector3 slotPosition, ref RaycastHit floorHit, ref float bestDistanceSquared)
	{
		RaycastHit val = default(RaycastHit);
		if (!Physics.Raycast(origin, Vector3.down, out val, 25f, Voxeland.GetTerrainLayerMask(), QueryTriggerInteraction.Ignore))
		{
			return false;
		}
		if (val.normal.y < 0.5f || val.point.y > slotPosition.y + 0.5f)
		{
			return false;
		}
		Vector3 val2 = val.point - slotPosition;
		float sqrMagnitude = val2.sqrMagnitude;
		if (sqrMagnitude >= bestDistanceSquared)
		{
			return false;
		}
		floorHit = val;
		bestDistanceSquared = sqrMagnitude;
		return true;
	}

	private void ApplyRestingPose(Vector3 floorNormal, Vector3 slotPosition)
	{
		Random random = CreatePoseRandom(slotPosition);
		float num = (float)random.NextDouble();
		float num2 = ((num < 0.15f) ? 0f : ((num < 0.35f) ? Mathf.Lerp(20f, 60f, (float)random.NextDouble()) : Mathf.Lerp(80f, 100f, (float)random.NextDouble())));
		float num3 = (float)random.NextDouble() * 360f;
		Quaternion val = Quaternion.FromToRotation(Vector3.up, floorNormal);
		Quaternion val2 = Quaternion.AngleAxis(num3, floorNormal);
		Vector3 val3 = val2 * (val * Vector3.forward);
		((Component)this).transform.rotation = Quaternion.AngleAxis(num2, val3) * val2 * val;
	}

	private static Random CreatePoseRandom(Vector3 slotPosition)
	{
		return new Random(((17 * 31 + Mathf.RoundToInt(slotPosition.x * 100f)) * 31 + Mathf.RoundToInt(slotPosition.y * 100f)) * 31 + Mathf.RoundToInt(slotPosition.z * 100f));
	}
}

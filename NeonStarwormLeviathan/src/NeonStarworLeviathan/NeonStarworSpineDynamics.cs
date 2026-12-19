using System.Collections.Generic;
using UnityEngine;

namespace NeonStarworLeviathan;

public class NeonStarworSpineDynamics : MonoBehaviour
{
	public Transform headBone;

	public Transform mouthBone;

	public Transform[] jawBones;

	[SerializeField]
	private Quaternion[] _initialJawLocalRots;

	private bool _isGrabbingVehicle;

	private float _grabElapsed;

	private float _grabDuration;

	private float _playerBiteStartTime = -100f;

	private float _playerBiteEndTime = -100f;

	private float _roarStartTime = -100f;

	private float _roarEndTime = -100f;

	private bool _isLungingAtTarget;

	public void InitializeBones(Transform root)
	{
		headBone = NeonStarworAsset.FindDeepChild(root, "Head");
		mouthBone = NeonStarworAsset.FindDeepChild(root, "Mouth");
		string[] jawNames = { "JawTR", "JawTL", "JawBL", "JawBR" };
		List<Transform> jaws = new List<Transform>();
		foreach (string jawName in jawNames)
		{
			Transform jaw = NeonStarworAsset.FindDeepChild(root, jawName);
			if (jaw != null)
			{
				jaws.Add(jaw);
			}
		}
		jawBones = jaws.ToArray();
		CacheInitialRotations();
	}

	private void CacheInitialRotations()
	{
		if (jawBones != null && jawBones.Length != 0)
		{
			_initialJawLocalRots = new Quaternion[jawBones.Length];
			for (int i = 0; i < jawBones.Length; i++)
			{
				_initialJawLocalRots[i] = jawBones[i] != null ? jawBones[i].localRotation : Quaternion.identity;
			}
		}
	}

	public void SetVehicleGrabState(bool grabbing, float elapsed, float duration)
	{
		_isGrabbingVehicle = grabbing;
		_grabElapsed = elapsed;
		_grabDuration = duration;
	}

	public void SetLungingState(bool lunging)
	{
		_isLungingAtTarget = lunging;
	}

	public void TriggerPlayerBiteAnim(float duration = 1.4f)
	{
		_playerBiteStartTime = Time.time;
		_playerBiteEndTime = Time.time + duration;
	}

	public void TriggerRoarAnim(float duration = 2f)
	{
		_roarStartTime = Time.time;
		_roarEndTime = Time.time + duration;
	}

	private void Start()
	{
		if (jawBones == null || jawBones.Length == 0 || _initialJawLocalRots == null)
		{
			InitializeBones(transform);
		}
	}

	private void LateUpdate()
	{
		if (jawBones == null || jawBones.Length == 0)
		{
			return;
		}
		if (_initialJawLocalRots == null || _initialJawLocalRots.Length != jawBones.Length)
		{
			CacheInitialRotations();
		}
		for (int i = 0; i < jawBones.Length && i < _initialJawLocalRots.Length; i++)
		{
			if (jawBones[i] != null)
			{
				jawBones[i].localRotation = _initialJawLocalRots[i];
			}
		}
		if (!(Time.deltaTime <= 0.0001f) && !(Time.timeScale <= 0.0001f))
		{
			AnimateJaws(Time.time);
		}
	}

	private void AnimateJaws(float time)
	{
		if (headBone == null)
		{
			return;
		}

		bool biting = time < _playerBiteEndTime;
		bool roaring = time < _roarEndTime;
		if (!_isGrabbingVehicle && !biting && !roaring && !_isLungingAtTarget)
		{
			return;
		}

		Vector3 axis;
		if (mouthBone == null || !(Vector3.SqrMagnitude(mouthBone.position - headBone.position) > 0.01f))
		{
			axis = transform.forward;
		}
		else
		{
			axis = (mouthBone.position - headBone.position).normalized;
		}

		float openAmount = 0f;
		if (_isGrabbingVehicle && _grabDuration > 0.1f)
		{
			float progress = Mathf.Clamp01(_grabElapsed / _grabDuration);
			if (progress < 0.12f)
			{
				openAmount = Mathf.Lerp(0f, -0.28f, progress / 0.12f);
			}
			else if (progress < 0.88f)
			{
				openAmount = 0.28f + Mathf.Sin(_grabElapsed * 12f) * 0.06f;
			}
			else
			{
				openAmount = Mathf.Lerp(0.28f, 0f, (progress - 0.88f) / 0.12f);
			}
		}
		else if (biting)
		{
			float elapsed = time - _playerBiteStartTime;
			float duration = Mathf.Max(0.1f, _playerBiteEndTime - _playerBiteStartTime);
			float progress = Mathf.Clamp01(elapsed / duration);
			if (progress < 0.18f)
			{
				openAmount = Mathf.Lerp(-0.15f, -0.3f, progress / 0.18f);
			}
			else if (progress < 0.78f)
			{
				openAmount = 0.3f + Mathf.Sin(elapsed * 14f) * 0.06f;
			}
			else
			{
				openAmount = Mathf.Lerp(0.3f, 0f, (progress - 0.78f) / 0.22f);
			}
		}
		else if (_isLungingAtTarget)
		{
			openAmount = -0.26f + Mathf.Sin(time * 8f) * 0.04f;
		}
		else if (roaring)
		{
			float elapsed = time - _roarStartTime;
			float duration = Mathf.Max(0.1f, _roarEndTime - _roarStartTime);
			float progress = Mathf.Clamp01(elapsed / duration);
			if (progress < 0.25f)
			{
				openAmount = Mathf.Lerp(0f, -0.28f, progress / 0.25f);
			}
			else if (progress < 0.75f)
			{
				openAmount = -0.28f + Mathf.Sin(elapsed * 10f) * 0.04f;
			}
			else
			{
				openAmount = Mathf.Lerp(-0.28f, 0f, (progress - 0.75f) / 0.25f);
			}
		}

		if (jawBones == null || !(Mathf.Abs(openAmount) > 0.001f))
		{
			return;
		}

		for (int i = 0; i < jawBones.Length; i++)
		{
			Transform jaw = jawBones[i];
			if (jaw == null)
			{
				continue;
			}
			Vector3 planar = Vector3.ProjectOnPlane(jaw.position - headBone.position, axis);
			Vector3 planarDir = planar.normalized;
			if (planarDir.sqrMagnitude < 0.01f)
			{
				continue;
			}
			Vector3 targetDir = (axis - planarDir * openAmount).normalized;
			Quaternion delta = Quaternion.FromToRotation(axis, targetDir);
			jaw.rotation = delta * jaw.rotation;
		}
	}
}

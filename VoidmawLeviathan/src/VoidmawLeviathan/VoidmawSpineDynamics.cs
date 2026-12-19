using System;
using System.Collections.Generic;
using UnityEngine;

namespace VoidmawLeviathan;

public class VoidmawSpineDynamics : MonoBehaviour
{
	private class WhiskerChain
	{
		public Transform[] bones;

		public Quaternion[] restLocal;

		public Vector3 tipLocal;

		public Vector3[] pos;

		public Vector3[] prev;

		public Vector3[] rigid;

		public float side;

		public float phase;

		public bool simInit;
	}

	public Transform neckBone;

	public Transform headBone;

	public Transform mouthBone;

	public Transform jawLeft;

	public Transform jawRight;

	public Transform jaw1Left;

	public Transform jaw1Right;

	private List<Transform> _was1L = new List<Transform>();

	private List<Transform> _was1R = new List<Transform>();

	private List<Transform> _was2L = new List<Transform>();

	private List<Transform> _was2R = new List<Transform>();

	private Quaternion _initNeckRot;

	private Quaternion _initHeadRot;

	private Quaternion _initJawLeftRot;

	private Quaternion _initJawRightRot;

	private Quaternion _initJaw1LeftRot;

	private Quaternion _initJaw1RightRot;

	private Quaternion[] _initWas1L;

	private Quaternion[] _initWas1R;

	private Quaternion[] _initWas2L;

	private Quaternion[] _initWas2R;

	private readonly List<WhiskerChain> _whiskerChains = new List<WhiskerChain>();

	private bool _isGrabbingVehicle;

	private float _grabElapsed;

	private float _grabDuration;

	private float _playerBiteStartTime = -100f;

	private float _playerBiteEndTime = -100f;

	private float _roarStartTime = -100f;

	private float _roarEndTime = -100f;

	private bool _isLunging;

	private float _smoothedOpenAmount;

	private bool _initialized;

	public void InitializeBones(Transform root)
	{
		neckBone = VoidmawAsset.FindDeepChild(root, "Neck");
		headBone = VoidmawAsset.FindDeepChild(root, "Head");
		mouthBone = VoidmawAsset.FindDeepChild(root, "Snout") ?? VoidmawAsset.FindDeepChild(root, "Mouth");
		jawLeft = VoidmawAsset.FindDeepChild(root, "Jaw_Base.L");
		jawRight = VoidmawAsset.FindDeepChild(root, "Jaw_Base.R");
		jaw1Left = VoidmawAsset.FindDeepChild(root, "Jaw_1.L");
		jaw1Right = VoidmawAsset.FindDeepChild(root, "Jaw_1.R");
		if (neckBone != null)
		{
			_initNeckRot = neckBone.localRotation;
		}
		if (headBone != null)
		{
			_initHeadRot = headBone.localRotation;
		}
		if (jawLeft != null)
		{
			_initJawLeftRot = jawLeft.localRotation;
		}
		if (jawRight != null)
		{
			_initJawRightRot = jawRight.localRotation;
		}
		if (jaw1Left != null)
		{
			_initJaw1LeftRot = jaw1Left.localRotation;
		}
		if (jaw1Right != null)
		{
			_initJaw1RightRot = jaw1Right.localRotation;
		}
		_was1L.Clear();
		_was1R.Clear();
		for (int i = 1; i <= 12; i++)
		{
			Transform left = VoidmawAsset.FindDeepChild(root, $"Was_1.{i}.L");
			if (left != null)
			{
				_was1L.Add(left);
			}
			Transform right = VoidmawAsset.FindDeepChild(root, $"Was_1.{i}.R");
			if (right != null)
			{
				_was1R.Add(right);
			}
		}
		_initWas1L = new Quaternion[_was1L.Count];
		for (int j = 0; j < _was1L.Count; j++)
		{
			_initWas1L[j] = _was1L[j].localRotation;
		}
		_initWas1R = new Quaternion[_was1R.Count];
		for (int k = 0; k < _was1R.Count; k++)
		{
			_initWas1R[k] = _was1R[k].localRotation;
		}
		_was2L.Clear();
		_was2R.Clear();
		for (int l = 1; l <= 8; l++)
		{
			Transform left2 = VoidmawAsset.FindDeepChild(root, $"Was_2.{l}.L");
			if (left2 != null)
			{
				_was2L.Add(left2);
			}
			Transform right2 = VoidmawAsset.FindDeepChild(root, $"Was_2.{l}.R");
			if (right2 != null)
			{
				_was2R.Add(right2);
			}
		}
		_initWas2L = new Quaternion[_was2L.Count];
		for (int m = 0; m < _was2L.Count; m++)
		{
			_initWas2L[m] = _was2L[m].localRotation;
		}
		_initWas2R = new Quaternion[_was2R.Count];
		for (int n = 0; n < _was2R.Count; n++)
		{
			_initWas2R[n] = _was2R[n].localRotation;
		}
		_whiskerChains.Clear();
		AddNamedChain(root, "Fin_Front_", 4, ".L", 1f, 0f);
		AddNamedChain(root, "Fin_Front_", 4, ".R", -1f, 0.4f);
		AddWhiskerChain(_was1L, _initWas1L, 1f, 0f);
		AddWhiskerChain(_was1R, _initWas1R, -1f, 0.4f);
		AddWhiskerChain(_was2L, _initWas2L, 1f, 0f);
		AddWhiskerChain(_was2R, _initWas2R, -1f, 0.4f);
		AddNamedChain(root, "Fin_Mid_", 6, ".L", 1f, 1.2f);
		AddNamedChain(root, "Fin_Mid_", 6, ".R", -1f, 1.6f);
		AddNamedChain(root, "Tail_Top_", 2, "", 1f, 2f);
		AddNamedChain(root, "Tail_Mid_", 2, "", 1f, 2.3f);
		AddNamedChain(root, "Fin_Lower_Tail", 2, "", 1f, 2.6f);
		AddNamedChain(root, "Fin_Bot_Small", 2, "", 1f, 2.9f);
		_initialized = true;
	}

	private void AddNamedChain(Transform root, string prefix, int count, string suffix, float side, float phase)
	{
		List<Transform> bones = new List<Transform>();
		for (int i = 1; i <= count; i++)
		{
			Transform bone = VoidmawAsset.FindDeepChild(root, $"{prefix}{i}{suffix}");
			if (bone != null)
			{
				bones.Add(bone);
			}
		}
		if (bones.Count >= 2)
		{
			Quaternion[] rest = new Quaternion[bones.Count];
			for (int j = 0; j < bones.Count; j++)
			{
				rest[j] = bones[j].localRotation;
			}
			AddWhiskerChain(bones, rest, side, phase);
		}
	}

	private void AddWhiskerChain(List<Transform> bones, Quaternion[] rest, float side, float phase)
	{
		if (bones == null || bones.Count < 2)
		{
			return;
		}
		int count = bones.Count;
		WhiskerChain chain = new WhiskerChain
		{
			bones = bones.ToArray(),
			restLocal = (Quaternion[])rest.Clone(),
			pos = new Vector3[count + 1],
			prev = new Vector3[count + 1],
			rigid = new Vector3[count + 1],
			side = side,
			phase = phase
		};
		Transform last = chain.bones[count - 1];
		Transform secondLast = chain.bones[count - 2];
		Vector3 tip = last.position + (last.position - secondLast.position);
		chain.tipLocal = last.InverseTransformPoint(tip);
		_whiskerChains.Add(chain);
	}

	private void SimulateWhiskerChain(WhiskerChain chain, float dt, float time)
	{
		int count = chain.bones.Length;
		if (count < 2)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			if (chain.bones[i] == null)
			{
				return;
			}
			chain.bones[i].localRotation = chain.restLocal[i];
		}
		Vector3 right = transform.right;
		Vector3 up = transform.up;
		for (int j = 0; j < count; j++)
		{
			float t = count > 1 ? (float)j / (float)(count - 1) : 1f;
			float weight = Mathf.Lerp(0.35f, 1f, t);
			float pitch = Mathf.Sin(time * 2.5f - (float)j * 0.5f + chain.phase) * 8.5f * weight;
			float yaw = Mathf.Cos(time * 2f - (float)j * 0.45f + chain.phase) * 10.5f * weight * chain.side;
			Quaternion sway = Quaternion.AngleAxis(pitch, right) * Quaternion.AngleAxis(yaw, up);
			chain.bones[j].rotation = sway * chain.bones[j].rotation;
		}
		Vector3 rootPosition = chain.bones[0].position;
		if (chain.simInit && !(dt <= 0f))
		{
			Vector3 rootDelta = rootPosition - chain.pos[0];
			if (!(rootDelta.sqrMagnitude > 900f))
			{
				for (int k = 0; k < count; k++)
				{
					Transform bone = chain.bones[k];
					Vector3 position = bone.position;
					chain.pos[k] = position;
					Vector3 currentDir = (k < count - 1 ? chain.bones[k + 1].position : bone.TransformPoint(chain.tipLocal)) - position;
					float magnitude = currentDir.magnitude;
					if (!(magnitude < 0.0001f))
					{
						Vector3 dir = currentDir / magnitude;
						Vector3 previous = chain.pos[k + 1] - position;
						Vector3 previousDir = previous.sqrMagnitude > 1E-06f ? previous.normalized : dir;
						float u = count > 1 ? (float)k / (float)(count - 1) : 1f;
						float maxAngle = Mathf.Lerp(16f, 34f, u);
						float angle = Vector3.Angle(dir, previousDir);
						if (angle > maxAngle && angle > 0.01f)
						{
							previousDir = Vector3.Slerp(dir, previousDir, maxAngle / angle).normalized;
						}
						float stiffness = Mathf.Lerp(5.5f, 1.8f, u);
						float blend = 1f - Mathf.Exp((0f - stiffness) * dt);
						Vector3 blended = Vector3.Slerp(previousDir, dir, blend).normalized;
						Vector3 target = position + blended * magnitude;
						chain.pos[k + 1] = target;
						bone.rotation = Quaternion.FromToRotation(currentDir, target - position) * bone.rotation;
					}
				}
				return;
			}
		}
		for (int l = 0; l < count; l++)
		{
			chain.pos[l] = chain.bones[l].position;
		}
		chain.pos[count] = chain.bones[count - 1].TransformPoint(chain.tipLocal);
		chain.simInit = true;
	}

	public void SetVehicleGrabState(bool grabbing, float elapsed, float duration)
	{
		_isGrabbingVehicle = grabbing;
		_grabElapsed = elapsed;
		_grabDuration = duration;
	}

	public void SetLungingState(bool lunging)
	{
		_isLunging = lunging;
	}

	public void TriggerPlayerBiteAnim(float duration = 1.4f)
	{
		_playerBiteStartTime = Time.time;
		_playerBiteEndTime = Time.time + duration;
	}

	public void TriggerRoarAnim(float duration = 2.2f)
	{
		_roarStartTime = Time.time;
		_roarEndTime = Time.time + duration;
	}

	private void Awake()
	{
		InitializeBones(transform);
	}

	private void Start()
	{
		if (!_initialized || _initWas1L == null)
		{
			InitializeBones(transform);
		}
	}

	private void LateUpdate()
	{
		if (!_initialized)
		{
			InitializeBones(transform);
		}
		float deltaTime = Time.deltaTime;
		float time = Time.time;
		if (deltaTime <= 0.0001f || Time.timeScale <= 0.0001f)
		{
			return;
		}
		if (_isGrabbingVehicle)
		{
			_grabElapsed += deltaTime;
			if (_grabElapsed > _grabDuration + 0.15f)
			{
				_isGrabbingVehicle = false;
			}
		}
		float dt = Mathf.Min(deltaTime, 0.05f);
		for (int i = 0; i < _whiskerChains.Count; i++)
		{
			SimulateWhiskerChain(_whiskerChains[i], dt, time);
		}
		AnimateMandibles(time);
	}

	private void AnimateMandibles(float time)
	{
		if (jawLeft == null && jawRight == null)
		{
			return;
		}
		if (neckBone != null)
		{
			neckBone.localRotation = _initNeckRot;
		}
		if (headBone != null)
		{
			headBone.localRotation = _initHeadRot;
		}
		if (jawLeft != null)
		{
			jawLeft.localRotation = _initJawLeftRot;
		}
		if (jawRight != null)
		{
			jawRight.localRotation = _initJawRightRot;
		}
		if (jaw1Left != null)
		{
			jaw1Left.localRotation = _initJaw1LeftRot;
		}
		if (jaw1Right != null)
		{
			jaw1Right.localRotation = _initJaw1RightRot;
		}
		bool playerBite = time < _playerBiteEndTime;
		bool roaring = time < _roarEndTime;
		float open = 0f;
		if (_isGrabbingVehicle && _grabDuration > 0.1f)
		{
			float progress = Mathf.Clamp01(_grabElapsed / _grabDuration);
			float envelope = Mathf.Sin(progress * (float)Math.PI);
			float shakePitch = Mathf.Sin(_grabElapsed * 9.5f) * 13f * envelope;
			float shakeYaw = Mathf.Cos(_grabElapsed * 13f) * 7.5f * envelope;
			float shakeRoll = Mathf.Sin(_grabElapsed * 7f) * 10f * envelope;
			Quaternion shake = Quaternion.AngleAxis(shakeYaw, transform.right) * Quaternion.AngleAxis(shakePitch, transform.up) * Quaternion.AngleAxis(shakeRoll, transform.forward);
			if (neckBone != null)
			{
				neckBone.rotation = Quaternion.Slerp(Quaternion.identity, shake, 0.45f) * neckBone.rotation;
			}
			if (headBone != null)
			{
				headBone.rotation = Quaternion.Slerp(Quaternion.identity, shake, 0.65f) * headBone.rotation;
			}
			if (progress < 0.16f)
			{
				open = Mathf.Lerp(0f, 1f, progress / 0.16f);
			}
			else if (progress < 0.86f)
			{
				float chomp = Mathf.Sin((_grabElapsed - 0.5f) * 8.5f);
				open = Mathf.Lerp(-0.18f, 0.38f, (chomp + 1f) * 0.5f);
			}
			else
			{
				open = Mathf.Sin((progress - 0.86f) / 0.14f * (float)Math.PI) * 0.65f;
			}
		}
		else if (playerBite)
		{
			float elapsed = time - _playerBiteStartTime;
			float duration = Mathf.Max(0.1f, _playerBiteEndTime - _playerBiteStartTime);
			float progress2 = Mathf.Clamp01(elapsed / duration);
			if (progress2 < 0.25f)
			{
				open = Mathf.Lerp(0f, 0.9f, progress2 / 0.25f);
			}
			else if (progress2 < 0.65f)
			{
				open = -0.2f + Mathf.Sin(elapsed * 16f) * 0.06f;
			}
			else
			{
				open = Mathf.Lerp(-0.2f, 0f, (progress2 - 0.65f) / 0.35f);
			}
		}
		else if (_isLunging)
		{
			open = 0.95f + Mathf.Sin(time * 8f) * 0.08f;
		}
		else if (roaring)
		{
			float elapsed2 = time - _roarStartTime;
			float duration2 = Mathf.Max(0.1f, _roarEndTime - _roarStartTime);
			float progress3 = Mathf.Clamp01(elapsed2 / duration2);
			if (progress3 < 0.25f)
			{
				open = Mathf.Lerp(0f, 1f, progress3 / 0.25f);
			}
			else if (progress3 < 0.75f)
			{
				open = 1f + Mathf.Sin(elapsed2 * 14f) * 0.08f;
			}
			else
			{
				open = Mathf.Lerp(1f, 0f, (progress3 - 0.75f) / 0.25f);
			}
		}
		open = Mathf.Max(-0.22f, open);
		float smoothSpeed = _isGrabbingVehicle || playerBite ? 14f : 5.5f;
		_smoothedOpenAmount = Mathf.MoveTowards(_smoothedOpenAmount, open, Time.deltaTime * smoothSpeed);
		Vector3 right = transform.right;
		Vector3 up = transform.up;
		Vector3 forward = transform.forward;
		float anglePitch = _smoothedOpenAmount * 32f;
		float angleYaw = _smoothedOpenAmount * 24f;
		float angleRoll = _smoothedOpenAmount * 14f;
		Quaternion leftBase = Quaternion.AngleAxis(anglePitch * 0.55f, right) * Quaternion.AngleAxis((0f - angleYaw) * 0.55f, forward) * Quaternion.AngleAxis((0f - angleRoll) * 0.55f, up);
		Quaternion rightBase = Quaternion.AngleAxis(anglePitch * 0.55f, right) * Quaternion.AngleAxis(angleYaw * 0.55f, forward) * Quaternion.AngleAxis(angleRoll * 0.55f, up);
		Quaternion leftTip = Quaternion.AngleAxis(anglePitch * 0.45f, right) * Quaternion.AngleAxis((0f - angleYaw) * 0.45f, forward) * Quaternion.AngleAxis((0f - angleRoll) * 0.45f, up);
		Quaternion rightTip = Quaternion.AngleAxis(anglePitch * 0.45f, right) * Quaternion.AngleAxis(angleYaw * 0.45f, forward) * Quaternion.AngleAxis(angleRoll * 0.45f, up);
		if (jawLeft != null)
		{
			jawLeft.rotation = leftBase * jawLeft.rotation;
		}
		if (jawRight != null)
		{
			jawRight.rotation = rightBase * jawRight.rotation;
		}
		if (jaw1Left != null)
		{
			jaw1Left.rotation = leftTip * jaw1Left.rotation;
		}
		if (jaw1Right != null)
		{
			jaw1Right.rotation = rightTip * jaw1Right.rotation;
		}
	}
}

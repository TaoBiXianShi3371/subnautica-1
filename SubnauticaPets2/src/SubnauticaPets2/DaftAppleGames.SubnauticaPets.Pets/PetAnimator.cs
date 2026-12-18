using System.Collections;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.Pets;

internal class PetAnimator : MonoBehaviour
{
	private Animator _animator;

	private Pet _pet;

	private static readonly int IsMovingAnimParameter = Animator.StringToHash("IsMoving");

	private static readonly int IsSleepingAnimParameter = Animator.StringToHash("IsSleeping");

	private static readonly string[] BodyAnims = new string[4] { "Sit", "Spin", "Roll", "Flinch" };

	private static readonly string[] FaceAnims = new string[20]
	{
		"Eyes_Annoyed", "Eyes_Blink", "Eyes_Cry", "Eyes_Excited", "Eyes_Happy", "Eyes_LookDown", "Eyes_LookIn", "Eyes_LookOut", "Eyes_LookUp", "Eyes_Rabid",
		"Eyes_Sad", "Eyes_Shrink", "Eyes_Sleep", "Eyes_Spin", "Eyes_Squint", "Eyes_Trauma", "Sweat_L", "Sweat_R", "Teardrop_L", "Teardrop_R"
	};

	private int[] _bodyAnimHashKeys;

	private int[] _faceAnimHashKeys;

	private int _numBodyAnims;

	private int _numFaceAnims;

	private static readonly int DeadAnim = Animator.StringToHash("Dead");

	private static readonly int EyesDead = Animator.StringToHash("Eyes_Dead");

	private static readonly int EyesSleep = Animator.StringToHash("Eyes_Sleep");

	private static readonly int EyesEcstatic = Animator.StringToHash("Eyes_Excited");

	private static readonly int EyesHappy = Animator.StringToHash("Eyes_Happy");

	private static readonly int EyesSad = Animator.StringToHash("Eyes_Sad");

	private static readonly int EyesDevastated = Animator.StringToHash("Eyes_Trauma");

	private static readonly int EyesNeutral = Animator.StringToHash("Eyes_LookOut");

	private void Awake()
	{
		_animator = ((Component)this).GetComponent<Animator>();
		_pet = ((Component)this).GetComponent<Pet>();
		_numBodyAnims = BodyAnims.Length;
		_numFaceAnims = FaceAnims.Length;
		_bodyAnimHashKeys = new int[_numBodyAnims];
		_faceAnimHashKeys = new int[_numFaceAnims];
		for (int i = 0; i < _numBodyAnims; i++)
		{
			_bodyAnimHashKeys[i] = Animator.StringToHash(BodyAnims[i]);
		}
		for (int j = 0; j < _numFaceAnims; j++)
		{
			_faceAnimHashKeys[j] = Animator.StringToHash(FaceAnims[j]);
		}
	}

	private void Update()
	{
		if ((_pet) != null && _pet.IsDead && !_animator.GetBool(DeadAnim))
		{
			_animator.SetBool(DeadAnim, true);
		}
	}

	internal void PlayRandomBodyAnim(bool playSound)
	{
		if ((_animator) != null && _bodyAnimHashKeys != null && _bodyAnimHashKeys.Length != 0)
		{
			int num = Random.Range(0, _numBodyAnims);
			if ((_pet) != null && playSound)
			{
				_pet.PlaySound();
			}
			SubnauticaPetsPlugin.ModDebugLog.LogDebug($"{((Object)((Component)this).gameObject).name} is playing random body anim at index: {num} ({BodyAnims[num]})");
			_animator.SetTrigger(_bodyAnimHashKeys[num]);
		}
	}

	internal void PlayRandomFaceAnimForDuration(float duration)
	{
		((MonoBehaviour)this).StartCoroutine(PlayRandomFaceAnimAsync(duration));
	}

	internal void PlayRandomFaceAnim()
	{
		if ((_animator) != null && _faceAnimHashKeys != null && _faceAnimHashKeys.Length != 0 && !_animator.GetBool(IsSleepingAnimParameter))
		{
			int num = Random.Range(0, _numFaceAnims);
			_animator.Play(_faceAnimHashKeys[num]);
		}
	}

	private IEnumerator PlayRandomFaceAnimAsync(float duration)
	{
		PlayRandomFaceAnim();
		yield return (object)new WaitForSeconds(duration);
	}

	internal void SetSleeping(bool isSleeping)
	{
		_animator.SetBool(IsSleepingAnimParameter, isSleeping);
		if (isSleeping)
		{
			_animator.Play(EyesSleep);
		}
		else
		{
			_animator.Play(EyesHappy);
		}
	}

	internal void SetMoving(bool isMoving)
	{
		_animator.SetBool(IsMovingAnimParameter, isMoving);
	}
}

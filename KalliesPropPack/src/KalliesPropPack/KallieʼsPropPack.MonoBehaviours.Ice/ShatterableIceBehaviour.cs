using System.Collections.Generic;
using UnityEngine;

namespace KallieʼsPropPack.MonoBehaviours.Ice;

public class ShatterableIceBehaviour : MonoBehaviour
{
	private static readonly List<ShatterableIceBehaviour> Instances = new List<ShatterableIceBehaviour>();

	public GameObject normalVersion;

	public GameObject shatteredVersion;

	public FMODAsset shatterSound;

	private bool _isShattered;

	private void Awake()
	{
		if ((Object)(object)normalVersion != (Object)null)
		{
			normalVersion.SetActive(true);
		}
		if ((Object)(object)shatteredVersion != (Object)null)
		{
			shatteredVersion.SetActive(false);
		}
		_isShattered = false;
	}

	private void OnEnable()
	{
		if (!Instances.Contains(this))
		{
			Instances.Add(this);
		}
	}

	private void OnDisable()
	{
		Instances.Remove(this);
	}

	public void Shatter()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (!_isShattered)
		{
			_isShattered = true;
			if ((Object)(object)normalVersion != (Object)null)
			{
				normalVersion.SetActive(false);
			}
			if ((Object)(object)shatteredVersion != (Object)null)
			{
				shatteredVersion.SetActive(true);
			}
			if ((Object)(object)shatterSound != (Object)null)
			{
				FMODUWE.PlayOneShot(shatterSound, ((Component)this).transform.position, 1f);
			}
		}
	}

	public static void ShatterInRadius(Vector3 point, float radius)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		float num = radius * radius;
		for (int i = 0; i < Instances.Count; i++)
		{
			ShatterableIceBehaviour shatterableIceBehaviour = Instances[i];
			if (!((Object)(object)shatterableIceBehaviour == (Object)null) && !shatterableIceBehaviour._isShattered)
			{
				Vector3 val = ((Component)shatterableIceBehaviour).transform.position - point;
				if ((val).sqrMagnitude <= num)
				{
					shatterableIceBehaviour.Shatter();
				}
			}
		}
	}
}

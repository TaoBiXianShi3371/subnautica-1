using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly.Buildables;

public class VEBuildable : MonoBehaviour
{
	public Constructable constructable;

	private bool _isInside;

	public SkyApplier skyApplier;

	public Transform t_parent;

	private Coroutine _coroutine;

	private void Awake()
	{
		constructable = this.GetComponent<Constructable>();
		skyApplier = this.GetComponent<SkyApplier>();
	}

	private void OnEnable()
	{
		StartSkyApplierCoroutine();
	}

	private void Start()
	{
		t_parent = this.transform.parent;
		_isInside = constructable.IsInside();
		StartSkyApplierCoroutine();
	}

	private void StartSkyApplierCoroutine()
	{
		if (_isInside)
		{
			if (_coroutine != null)
			{
				this.StopCoroutine(_coroutine);
				_coroutine = null;
			}
			_coroutine = this.StartCoroutine(VEMethods.IFixSkyApplier(this));
		}
	}
}

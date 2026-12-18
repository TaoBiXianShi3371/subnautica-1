using System.Collections.Generic;
using Nautilus.Utility;
using UnityEngine;
using Object = UnityEngine.Object;
using Status = PowerSystem.Status;

namespace VanillaExpandedLoreFriendly.Buildables;

public class DrillingStation : MonoBehaviour
{
	public Constructable constructable;

	public PowerRelay powerRelay;

	public StorageContainer storageContainer;

	public Transform t_storageRoot;

	public Animator animator;

	public ParticleSystem fx1;

	private Status _powerStatus = (Status)0;

	private int inventorySize;

	public bool _loaded;

	private VEResourceDeposit _resourceDeposit;

	public int itemDropIndex;

	public float itemDropTime;

	public FMOD_CustomEmitter soundEmitter;

	public Coroutine coroutine_soundEmitter;

	public bool _lastIsPowered;

	public Transform[] sps_displayOre;

	public List<DisplayOreDrillingStation> displayOres = new List<DisplayOreDrillingStation>();

	public Status powerStatus
	{
		get
		{
			return _powerStatus;
		}
		set
		{
			_powerStatus = value;
		}
	}

	public VEResourceDeposit resourceDeposit
	{
		get
		{
			return _resourceDeposit;
		}
		set
		{
			_resourceDeposit = value;
			if (value != null)
			{
				this.UpdateDisplayOres();
			}
			else
			{
				this.UpdateDisplayOres(destroyOnly: true);
			}
		}
	}

	public void OnDestroy()
	{
		foreach (DisplayOreDrillingStation displayOre in displayOres)
		{
			if ((displayOre) != null)
			{
				Object.Destroy(displayOre.gameObject);
			}
		}
	}

	public void Awake()
	{
		constructable = this.GetComponent<Constructable>();
		storageContainer = this.GetComponent<StorageContainer>();
		animator = this.GetComponentInChildren<Animator>();
		soundEmitter = this.gameObject.AddComponent<FMOD_CustomEmitter>();
		soundEmitter.SetAsset(AudioUtils.GetFmodAsset(Registries.sound_drilling, (string)null));
		soundEmitter.restartOnPlay = true;
		List<Transform> list = new List<Transform>();
		foreach (Transform item in (this.transform.Find("Model/0")).transform)
		{
			Transform val = item;
			if ((val.gameObject).name == "sp_ore")
			{
				list.Add(val);
			}
		}
		sps_displayOre = list.ToArray();
		Transform val2 = this.transform.Find("Model/0/armature.drillstation");
		fx1 = (val2.Find("root/DustSmoke")).GetComponent<ParticleSystem>();
		t_storageRoot = storageContainer.storageRoot.transform;
		inventorySize = storageContainer.width * storageContainer.height;
		DrillingStationDefs.drillingStations.RemoveAll((DrillingStation x) => (x) == null);
		DrillingStationDefs.drillingStations.Add(this);
	}

	private void Start()
	{
		this.LoadStation();
	}
}

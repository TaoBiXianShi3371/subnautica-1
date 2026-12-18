using System.Collections.Generic;
using CustomBatteries.API;
using EasyMarkup;

namespace CustomBatteries.PackReading;

internal class EmTextPluginPack : EmPropertyCollection, IParsedPluginPack, ITextPluginPack, IPluginPack
{
	internal const string MainKey = "CustomBatteriesPlugin";

	private readonly EmProperty<string> pluginPackName;

	private readonly EmProperty<int> batteryCapacity;

	private readonly EmProperty<TechType> unlocksWith;

	private readonly EmProperty<string> batteryID;

	private readonly EmProperty<string> batteryName;

	private readonly EmProperty<string> batterFlavorText;

	private readonly EmPropertyList<TechType> batteryParts;

	private readonly EmProperty<string> batteryIconFile;

	private readonly EmProperty<string> powerCellID;

	private readonly EmProperty<string> powerCellName;

	private readonly EmProperty<string> powerCellFlavorText;

	private readonly EmPropertyList<TechType> powerCellAdditionalParts;

	private readonly EmProperty<string> powerCellIconFile;

	private readonly EmProperty<bool> useIonCellSkins;

	private static ICollection<EmProperty> PluginDefinitions => new List<EmProperty>
	{
		new EmProperty<string>("PluginPackName"),
		new EmProperty<int>("BatteryCapacity", 0),
		new EmProperty<TechType>("UnlocksWith", (TechType)0)
		{
			Optional = true
		},
		new EmProperty<string>("BatteryID"),
		new EmProperty<string>("BatteryName"),
		new EmProperty<string>("BatteryFlavorText"),
		new EmPropertyList<TechType>("BatteryParts"),
		new EmProperty<string>("BatteryIconFile"),
		new EmProperty<string>("PowerCellID"),
		new EmProperty<string>("PowerCellName"),
		new EmProperty<string>("PowerCellFlavorText"),
		new EmPropertyList<TechType>("PowerCellAdditionalParts")
		{
			Optional = true
		},
		new EmProperty<string>("PowerCellIconFile"),
		new EmProperty<bool>("UseIonCellSkins", defaultValue: false)
		{
			Optional = true,
			DefaultValue = false
		}
	};

	public string PluginPackName
	{
		get
		{
			return pluginPackName.Value;
		}
		private set
		{
			pluginPackName.Value = value;
		}
	}

	public int BatteryCapacity
	{
		get
		{
			return batteryCapacity.Value;
		}
		private set
		{
			batteryCapacity.Value = value;
		}
	}

	public TechType UnlocksWith
	{
		get
		{
			return unlocksWith.Value;
		}
		private set
		{
			unlocksWith.Value = value;
		}
	}

	public string BatteryID
	{
		get
		{
			return batteryID.Value;
		}
		private set
		{
			batteryID.Value = value;
		}
	}

	public string BatteryName
	{
		get
		{
			return batteryName.Value;
		}
		private set
		{
			batteryName.Value = value;
		}
	}

	public string BatteryFlavorText
	{
		get
		{
			return batterFlavorText.Value;
		}
		private set
		{
			batterFlavorText.Value = value;
		}
	}

	public IList<TechType> BatteryParts
	{
		get
		{
			return batteryParts.Values;
		}
		private set
		{
			batteryParts.Values.Clear();
			foreach (TechType item in value)
			{
				batteryParts.Values.Add(item);
			}
		}
	}

	public string BatteryIconFile
	{
		get
		{
			return batteryIconFile.Value;
		}
		private set
		{
			batteryIconFile.Value = value;
		}
	}

	public string PowerCellID
	{
		get
		{
			return powerCellID.Value;
		}
		private set
		{
			powerCellID.Value = value;
		}
	}

	public string PowerCellName
	{
		get
		{
			return powerCellName.Value;
		}
		private set
		{
			powerCellName.Value = value;
		}
	}

	public string PowerCellFlavorText
	{
		get
		{
			return powerCellFlavorText.Value;
		}
		private set
		{
			powerCellFlavorText.Value = value;
		}
	}

	public IList<TechType> PowerCellAdditionalParts
	{
		get
		{
			return powerCellAdditionalParts.Values;
		}
		private set
		{
			powerCellAdditionalParts.Values.Clear();
			foreach (TechType item in value)
			{
				powerCellAdditionalParts.Values.Add(item);
			}
		}
	}

	public string PowerCellIconFile
	{
		get
		{
			return powerCellIconFile.Value;
		}
		private set
		{
			powerCellIconFile.Value = value;
		}
	}

	public bool UseIonCellSkins
	{
		get
		{
			return useIonCellSkins.Value;
		}
		private set
		{
			useIonCellSkins.Value = value;
		}
	}

	public string PluginPackFolder { get; set; }

	public EmTextPluginPack()
		: base("CustomBatteriesPlugin", PluginDefinitions)
	{
		pluginPackName = (EmProperty<string>)Properties["PluginPackName"];
		batteryCapacity = (EmProperty<int>)Properties["BatteryCapacity"];
		unlocksWith = (EmProperty<TechType>)Properties["UnlocksWith"];
		batteryID = (EmProperty<string>)Properties["BatteryID"];
		batteryName = (EmProperty<string>)Properties["BatteryName"];
		batterFlavorText = (EmProperty<string>)Properties["BatteryFlavorText"];
		batteryParts = (EmPropertyList<TechType>)Properties["BatteryParts"];
		batteryIconFile = (EmProperty<string>)Properties["BatteryIconFile"];
		powerCellID = (EmProperty<string>)Properties["PowerCellID"];
		powerCellName = (EmProperty<string>)Properties["PowerCellName"];
		powerCellFlavorText = (EmProperty<string>)Properties["PowerCellFlavorText"];
		powerCellAdditionalParts = (EmPropertyList<TechType>)Properties["PowerCellAdditionalParts"];
		powerCellIconFile = (EmProperty<string>)Properties["PowerCellIconFile"];
		useIonCellSkins = (EmProperty<bool>)Properties["UseIonCellSkins"];
	}

	private EmTextPluginPack(ITextPluginPack pluginPack)
		: this()
	{
		PluginPackName = pluginPack.PluginPackName;
		BatteryCapacity = pluginPack.BatteryCapacity;
		UnlocksWith = pluginPack.UnlocksWith;
		BatteryID = pluginPack.BatteryID;
		BatteryName = pluginPack.BatteryName;
		BatteryFlavorText = pluginPack.BatteryFlavorText;
		BatteryParts = pluginPack.BatteryParts;
		BatteryIconFile = pluginPack.BatteryIconFile;
		PowerCellID = pluginPack.PowerCellID;
		PowerCellName = pluginPack.PowerCellName;
		PowerCellFlavorText = pluginPack.PowerCellFlavorText;
		PowerCellAdditionalParts = pluginPack.PowerCellAdditionalParts;
		PowerCellIconFile = pluginPack.PowerCellIconFile;
		UseIonCellSkins = pluginPack.UseIonCellSkins;
	}

	public override EmProperty Copy()
	{
		return new EmTextPluginPack(this);
	}
}

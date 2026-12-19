using System.Collections.Generic;
using Nautilus.Json;
using Nautilus.Options.Attributes;
using UnityEngine;

namespace ArmorSuit;

[Menu("ArmorSuit")]
public class Config : ConfigFile
{
	public const string ArmorSuitKeyLabel = "Armor Suit Key";
	public const string ArmorSuitKeyTooltip = "Press this key while you have the the armor suit equipped to switch the current damage type";
	public const string AutomaticLabel = "Automatic";
	public const string AutomaticTooltip = "Toggles whether the armor suit will automatically adapt to the last damage type taken, or if it will simply stay as the type specified";

	[Keybind(ArmorSuitKeyLabel, Tooltip = ArmorSuitKeyTooltip, LabelLanguageId = ArmorSuitKeyLabel, TooltipLanguageId = ArmorSuitKeyTooltip)]
	public KeyCode ArmorSuitKey = KeyCode.X;

	[Toggle(AutomaticLabel, Tooltip = AutomaticTooltip, LabelLanguageId = AutomaticLabel, TooltipLanguageId = AutomaticTooltip)]
	public bool Automatic = true;

	public List<ArmorSuitMono.DefenseInfo> DefenseInfos = new List<ArmorSuitMono.DefenseInfo>
	{
		new ArmorSuitMono.DefenseInfo(ArmorSuitMono.DefenseType.Physical, new Color(0.6f, 0.6f, 0.6f), new List<DamageType>
		{
			DamageType.Normal,
			DamageType.Collide,
			DamageType.Puncture,
			DamageType.Drill
		}),
		new ArmorSuitMono.DefenseInfo(ArmorSuitMono.DefenseType.Electrical, new Color(0f, 0.235f, 1f), new List<DamageType> { DamageType.Electrical }),
		new ArmorSuitMono.DefenseInfo(ArmorSuitMono.DefenseType.Thermal, new Color(1f, 0.314f, 0f), new List<DamageType>
		{
			DamageType.Heat,
			DamageType.Fire
		}),
		new ArmorSuitMono.DefenseInfo(ArmorSuitMono.DefenseType.Acidic, new Color(0f, 0.75f, 0f), new List<DamageType> { DamageType.Acid }),
		new ArmorSuitMono.DefenseInfo(ArmorSuitMono.DefenseType.Poisonous, new Color(0f, 1f, 0f), new List<DamageType> { DamageType.Poison }),
		new ArmorSuitMono.DefenseInfo(ArmorSuitMono.DefenseType.Cold, new Color(0f, 0.725f, 1f), new List<DamageType> { DamageType.Cold }),
		new ArmorSuitMono.DefenseInfo(ArmorSuitMono.DefenseType.Radioactive, new Color(1f, 1f, 0f), new List<DamageType> { DamageType.Radiation }),
		new ArmorSuitMono.DefenseInfo(ArmorSuitMono.DefenseType.Explosive, new Color(1f, 0f, 0f), new List<DamageType> { DamageType.Explosive })
	};
}

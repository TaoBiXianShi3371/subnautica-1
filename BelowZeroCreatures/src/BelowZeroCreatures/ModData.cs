using System;
using System.Collections.Generic;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Handlers;
using CellLevel = LargeWorldEntity.CellLevel;

namespace BelowZeroCreatures;

internal static class ModData
{
	public struct EdibleData
	{
		public float Food { get; }

		public float Water { get; }

		public EdibleData(float food, float water)
		{
			Food = food;
			Water = water;
		}
	}

	public class CreatureDataEntry
	{
		public BehaviourType BehaviourType { get; }

		public CellLevel CellLevel { get; }

		public float MaxHealth { get; }

		public CreatureDataEntry(BehaviourType behaviourType, CellLevel cellLevel, float maxHealth)
		{
			BehaviourType = behaviourType;
			CellLevel = cellLevel;
			MaxHealth = maxHealth;
		}
	}

	public static readonly Dictionary<string, string> NameConversions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "Chelicerata", "Chelicerate" },
		{ "Vent_garden_standing", "LargeVentGarden" },
		{ "VentGardenSmall", "SmallVentGarden" },
		{ "TitanHoleFish", "TitanHolefish" }
	};

	public static readonly HashSet<string> HoldableCreatures = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"ArcticPeeper", "ArrowRay", "DiscusFish", "FeatherFish", "FeatherFishRed", "NootFish", "SpinnerFish", "Triops", "PenguinBaby", "SeaMonkeyBaby",
		"Symbiote"
	};

	public static readonly HashSet<string> CookableCreatures = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "ArcticPeeper", "ArrowRay", "DiscusFish", "FeatherFish", "FeatherFishRed", "NootFish", "SpinnerFish", "Triops", "Symbiote" };

	public static readonly Dictionary<string, CreatureDataEntry> CreatureData = new Dictionary<string, CreatureDataEntry>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"ArrowRay",
			new CreatureDataEntry(BehaviourType.SmallFish, CellLevel.Near, 30f)
		},
		{
			"FeatherFish",
			new CreatureDataEntry(BehaviourType.SmallFish, CellLevel.Near, 30f)
		},
		{
			"FeatherFishRed",
			new CreatureDataEntry(BehaviourType.SmallFish, CellLevel.Near, 30f)
		},
		{
			"ArcticPeeper",
			new CreatureDataEntry(BehaviourType.SmallFish, CellLevel.Near, 30f)
		},
		{
			"SpinnerFish",
			new CreatureDataEntry(BehaviourType.SmallFish, CellLevel.Near, 30f)
		},
		{
			"Symbiote",
			new CreatureDataEntry(BehaviourType.SmallFish, CellLevel.Near, 30f)
		},
		{
			"Triops",
			new CreatureDataEntry(BehaviourType.SmallFish, CellLevel.Near, 30f)
		},
		{
			"SeaMonkeyBaby",
			new CreatureDataEntry(BehaviourType.SmallFish, CellLevel.Near, 100f)
		},
		{
			"DiscusFish",
			new CreatureDataEntry(BehaviourType.SmallFish, CellLevel.Near, 20f)
		},
		{
			"Penguin",
			new CreatureDataEntry(BehaviourType.MediumFish, CellLevel.Medium, 50f)
		},
		{
			"PenguinBaby",
			new CreatureDataEntry(BehaviourType.MediumFish, CellLevel.Medium, 50f)
		},
		{
			"Pinnacarid",
			new CreatureDataEntry(BehaviourType.MediumFish, CellLevel.Near, 100f)
		},
		{
			"ArcticRay",
			new CreatureDataEntry(BehaviourType.MediumFish, CellLevel.Medium, 100f)
		},
		{
			"TrivalveBlue",
			new CreatureDataEntry(BehaviourType.MediumFish, CellLevel.Medium, 500f)
		},
		{
			"TrivalveYellow",
			new CreatureDataEntry(BehaviourType.MediumFish, CellLevel.Medium, 500f)
		},
		{
			"SeaMonkey",
			new CreatureDataEntry(BehaviourType.MediumFish, CellLevel.Medium, 300f)
		},
		{
			"NootFish",
			new CreatureDataEntry(BehaviourType.MediumFish, CellLevel.Near, 100f)
		},
		{
			"Brinewing",
			new CreatureDataEntry(BehaviourType.MediumFish, CellLevel.Near, 100f)
		},
		{
			"LilyPaddler",
			new CreatureDataEntry(BehaviourType.MediumFish, CellLevel.Medium, 100f)
		},
		{
			"RockPuncher",
			new CreatureDataEntry(BehaviourType.Crab, CellLevel.Near, 200f)
		},
		{
			"BruteShark",
			new CreatureDataEntry(BehaviourType.Shark, CellLevel.Medium, 200f)
		},
		{
			"SquidShark",
			new CreatureDataEntry(BehaviourType.Shark, CellLevel.Medium, 1000f)
		},
		{
			"SquidShark_LilyPads",
			new CreatureDataEntry(BehaviourType.Shark, CellLevel.Medium, 1000f)
		},
		{
			"Cryptosuchus",
			new CreatureDataEntry(BehaviourType.Shark, CellLevel.Medium, 200f)
		},
		{
			"SnowStalker",
			new CreatureDataEntry(BehaviourType.Shark, CellLevel.Medium, 200f)
		},
		{
			"SnowStalkerBaby",
			new CreatureDataEntry(BehaviourType.Shark, CellLevel.Medium, 200f)
		},
		{
			"GlowWhale",
			new CreatureDataEntry(BehaviourType.Whale, CellLevel.Far, 10000f)
		},
		{
			"TitanHolefish",
			new CreatureDataEntry(BehaviourType.Whale, CellLevel.Medium, 2000f)
		},
		{
			"Jellyfish",
			new CreatureDataEntry(BehaviourType.Whale, CellLevel.Medium, 200f)
		},
		{
			"Chelicerate",
			new CreatureDataEntry(BehaviourType.Leviathan, CellLevel.VeryFar, 5000f)
		},
		{
			"ShadowLeviathan",
			new CreatureDataEntry(BehaviourType.Leviathan, CellLevel.VeryFar, 5000f)
		},
		{
			"ArrowRay_School",
			new CreatureDataEntry(BehaviourType.MediumFish, CellLevel.Medium, 100f)
		},
		{
			"FeatherFishRed_School",
			new CreatureDataEntry(BehaviourType.MediumFish, CellLevel.Medium, 100f)
		},
		{
			"FeatherFish_School",
			new CreatureDataEntry(BehaviourType.MediumFish, CellLevel.Medium, 100f)
		},
		{
			"SmallVentGarden",
			new CreatureDataEntry(BehaviourType.Leviathan, CellLevel.VeryFar, float.MaxValue)
		},
		{
			"LargeVentGarden",
			new CreatureDataEntry(BehaviourType.Leviathan, CellLevel.VeryFar, float.MaxValue)
		}
	};

	public static TechType JellyfishTechType { get; } = EnumHandler.AddEntry<TechType>("Jellyfish");


	public static TechType SquidSharkTechType { get; } = EnumHandler.AddEntry<TechType>("SquidShark");


	public static string GetDatabankName(string techTypeString)
	{
		string result = techTypeString switch
		{
			"TrivalveBlue" => "TrivalveB", 
			"TrivalveYellow" => "TrivalveA", 
			"LargeVentGarden" => "VentGarden", 
			_ => techTypeString, 
		};
		return result;
	}

	/// <summary>
	/// Looks up creature data by ClassID first, then by TechType name. Variants that share a
	/// TechType (e.g. JellyFish_small -> Jellyfish) reuse the shared data entry instead of
	/// falling back to the 100 HP default.
	/// </summary>
	public static bool TryGetCreatureData(PrefabInfo info, out CreatureDataEntry data)
	{
		return CreatureData.TryGetValue(info.ClassID, out data) || CreatureData.TryGetValue(info.TechType.ToString(), out data);
	}

	public static PrefabInfo GetPrefabInfo(string classId)
	{
		if (classId == "RockPuncher")
		{
			return new PrefabInfo("RockPuncher", "RockPuncherPrefab", (TechType)2533);
		}
		if (classId.Contains("SquidShark"))
		{
			return new PrefabInfo(classId, classId + "Prefab", SquidSharkTechType);
		}
		if (classId.Contains("JellyFish"))
		{
			return new PrefabInfo(classId, classId + "Prefab", JellyfishTechType);
		}
		return PrefabInfo.WithTechType(classId, false, (Assembly)null);
	}

	public static string FixCookedCreatureAssetPath(string classId)
	{
		if (classId == "SpinnerFish")
		{
			return "Spinnerfish";
		}
		if (classId == "NootFish")
		{
			return "Nootfish";
		}
		return classId;
	}

	public static string FixCookedCreatureTechTypeName(string classId)
	{
		if (classId == "SpinnerFish")
		{
			return "Spinnerfish";
		}
		return classId;
	}

	public static EdibleData GetEdibleDataForCookedFish(string classId, bool cured)
	{
		EdibleData edibleDataByClassId = GetEdibleDataByClassId(classId);
		if (cured)
		{
			return new EdibleData(edibleDataByClassId.Food, -2f);
		}
		return edibleDataByClassId;
	}

	private static EdibleData GetEdibleDataByClassId(string classId)
	{
		return classId switch
		{
			"Triops" => new EdibleData(13f, 5f), 
			"ArrowRay" => new EdibleData(13f, 5f), 
			"ArcticPeeper" => new EdibleData(32f, 5f), 
			"DiscusFish" => new EdibleData(18f, 10f), 
			_ => new EdibleData(23f, 3f), 
		};
	}
}

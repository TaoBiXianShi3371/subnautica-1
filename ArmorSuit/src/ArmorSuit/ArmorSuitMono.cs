using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using ArmorSuit.Hud;
using ArmorSuit.Mono;
using Nautilus.Utility;
using Newtonsoft.Json;
using UnityEngine;

namespace ArmorSuit;

public class ArmorSuitMono : MonoBehaviour, IOnTakeDamage
{
	public enum DefenseType
	{
		Physical,
		Electrical,
		Thermal,
		Cold,
		Radioactive,
		Poisonous,
		Acidic,
		Explosive
	}

	public struct DefenseInfo
	{
		public float red;

		public float green;

		public float blue;

		public DefenseType Type;

		public List<DamageType> DamageTypes;

		[JsonIgnore]
		public Color SuitColor => new Color(red, green, blue);

		public DefenseInfo(DefenseType type, Color color, List<DamageType> types)
		{
			Type = type;
			red = color.r;
			green = color.g;
			blue = color.b;
			DamageTypes = types;
		}

		public override bool Equals(object obj)
		{
			if (obj is DefenseInfo)
			{
				return ((DefenseInfo)obj).Type == Type;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return Type.GetHashCode();
		}

		public static bool operator ==(DefenseInfo info, DefenseInfo info2)
		{
			return info.Type == info2.Type;
		}

		public static bool operator !=(DefenseInfo info, DefenseInfo info2)
		{
			return info.Type != info2.Type;
		}
	}

	public static string AssetsFolder = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets");

	private static Sprite _armorSuitSprite = ImageUtils.LoadSpriteFromFile(Path.Combine(AssetsFolder, "armorsuitIcon.png"), TextureFormat.BC7);

	private static Sprite _armorSuitSpriteGloveless = ImageUtils.LoadSpriteFromFile(Path.Combine(AssetsFolder, "armorsuitIcon-gloveless.png"), TextureFormat.BC7);

	private ArmorHudIcon _hudIcon;

	private DefenseInfo _currentType;

	private SuitColors SuitColors;

	private static List<DefenseInfo> defenseInfos => QMod.config.DefenseInfos;

	private ArmorSuitDefense SuitDefense { get; } = new ArmorSuitDefense();

	public DefenseInfo CurrentType
	{
		get
		{
			if (_currentType.DamageTypes == null)
			{
				List<DefenseInfo> infos = defenseInfos;
				if (infos != null && infos.Count > 0)
				{
					_currentType = infos[0];
				}
			}
			return _currentType;
		}
		set
		{
			if (!(CurrentType == value))
			{
				_currentType = value;
				ErrorMessage.AddMessage(Localization.Translate("Defense type now " + CurrentType.Type));
				UpdateDamageModifier();
				SetColors(CurrentType.SuitColor);
			}
		}
	}

	public void Awake()
	{
		SuitDefense.SetUpDamageModifiers();
		SetUpSuitColors();
		if (_hudIcon == null)
		{
			_hudIcon = new ArmorHudIcon("ArmorSuitIcon", _armorSuitSprite, ArmorSuitItem.thisTechType);
			_hudIcon.activateKey = QMod.config.ArmorSuitKey;
			_hudIcon.equipmentType = EquipmentType.Body;
			_hudIcon.itemTechTypes.Add(ArmorGlovesItem.techType, EquipmentType.Gloves);
			_hudIcon.DetailedActivate += Activate;
			_hudIcon.OnEquipChange += EquipChange;
			_hudIcon.OnUnEquip += SetSuitColors;
		}
	}

	public void OnDestroy()
	{
		if (_hudIcon == null)
		{
			return;
		}

		_hudIcon.DetailedActivate -= Activate;
		_hudIcon.OnEquipChange -= EquipChange;
		_hudIcon.OnUnEquip -= SetSuitColors;
		_hudIcon.Destroy();
		_hudIcon = null;
	}

	public void Update()
	{
		if (_hudIcon != null)
		{
			_hudIcon.Tick();
		}
	}

	public void RefreshEquipped()
	{
		if (_hudIcon != null)
		{
			_hudIcon.RefreshEquipped();
		}
	}

	private void SetUpSuitColors()
	{
		SuitColors = Radical.EnsureComponent<SuitColors>(gameObject);
		Transform reinforcedSuit = transform.Find("body/player_view/male_geo/reinforcedSuit");
		SuitColors.renderers = reinforcedSuit != null
			? reinforcedSuit.GetComponentsInChildren<Renderer>(true)
			: new Renderer[0];
	}

	public void Activate(List<TechType> equippedTypes)
	{
		List<DefenseInfo> infos = defenseInfos;
		if (infos == null || infos.Count == 0)
		{
			return;
		}

		bool flag = false;
		foreach (DefenseInfo defenseInfo in infos)
		{
			if (flag)
			{
				CurrentType = defenseInfo;
				flag = false;
				break;
			}
			if (defenseInfo == CurrentType)
			{
				flag = true;
			}
		}
		if (flag)
		{
			CurrentType = infos[0];
		}
	}

	public void EquipChange()
	{
		UpdateDamageModifier();
		UpdateIcon();
		SetSuitColors();
	}

	public void UpdateIcon()
	{
		if (_hudIcon == null)
		{
			return;
		}

		_hudIcon.SetSprites(_hudIcon.equippedTechTypes.Count > 1 ? _armorSuitSprite : _armorSuitSpriteGloveless);
	}

	public void UpdateDamageModifier()
	{
		int equippedCount = _hudIcon != null ? _hudIcon.equippedTechTypes.Count : 0;
		float multiplier = 1f - 0.45f * (float)equippedCount;
		SuitDefense.EditDamageModifiers(CurrentType, multiplier);
	}

	private void SetColors(Color color)
	{
		SetIconColor(color);
		SetSuitColors();
	}

	private void SetSuitColors()
	{
		int equippedCount = _hudIcon != null ? _hudIcon.equippedTechTypes.Count : 0;
		Color val = equippedCount == 0 ? Color.white : CurrentType.SuitColor;
		if (SuitColors == null || SuitColors.renderers == null)
		{
			return;
		}

		Renderer[] renderers = SuitColors.renderers;
		for (int i = 0; i < renderers.Length; i++)
		{
			if (renderers[i] == null)
			{
				continue;
			}

			Material[] materials = renderers[i].materials;
			foreach (Material material in materials)
			{
				if (material == null)
				{
					continue;
				}

				material.color = val;
				material.SetColor("_SpecColor", val);
			}
		}
	}

	private void SetIconColor(Color color)
	{
		if (_hudIcon != null)
		{
			_hudIcon.SetColors(color);
		}
	}

	public void OnTakeDamage(DamageInfo damageInfo)
	{
		if (!QMod.config.Automatic || _hudIcon == null || _hudIcon.equippedTechTypes.Count == 0)
		{
			return;
		}

		List<DefenseInfo> infos = defenseInfos;
		if (infos == null)
		{
			return;
		}

		foreach (DefenseInfo info in infos)
		{
			if (info.DamageTypes != null && info.DamageTypes.Contains(damageInfo.type))
			{
				CurrentType = info;
				return;
			}
		}
	}
}

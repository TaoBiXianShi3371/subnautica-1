"""Fix pass 3 for LaserCannon: wire the new Settings/Localization in, harden the cannon control."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
D = ROOT / "work" / "decompiled"


def edit(path, pairs):
    p = Path(path)
    t = p.read_text(encoding="utf-8")
    for old, new in pairs:
        if old not in t:
            print("  MISS", p.name, repr(old[:60]))
        t = t.replace(old, new, 1)
    p.write_text(t, encoding="utf-8")
    print("  ok", p.name)


# 1. Prefab: English name/tooltip only; Nautilus registers those as the English lines.
edit(D / "LaserCannon" / "LaserCannonPrefab.cs", [
    ('base("LaserCannon", LaserCannonConfig.language_settings["Item_Name"].ToString(), '
     'LaserCannonConfig.language_settings["Item_Description"].ToString(), ',
     'base(Localization.TechTypeNameKey, Localization.ItemName, Localization.ItemDescription, '),
])

# 2. Control: config reads, slot rescan, null guards.
edit(D / "LaserCannon" / "LaserCannonControl.cs", [
    ("public int moduleSlotID { get; set; }",
     "public int moduleSlotID { get; set; } = -1;"),

    ("""	private void OnConfigChanged(bool parms)
	{
		((Renderer)rightBeam).material.color = ColorHelper.Colors[LaserCannonConfig.beamColor];
		((Renderer)leftBeam).material.color = ColorHelper.Colors[LaserCannonConfig.beamColor];
		isOnlyHostile = bool.Parse(LaserCannonConfig.program_settings["OnlyHostile"].ToString());
		laserDamage = float.Parse(LaserCannonConfig.program_settings["Damage"].ToString()) * 0.1f;
		powerConsumption = 1f + laserDamage * 1f;
		lowPower_title = LaserCannonConfig.language_settings[LaserCannonConfig.SECTION_LANGUAGE[17]];
		lowPower_message = LaserCannonConfig.language_settings[LaserCannonConfig.SECTION_LANGUAGE[18]];
	}""".replace("\t", "\t"),
     """	private void OnConfigChanged(bool parms)
	{
		// InitializeCannonAsync may not have finished when the options change; the beams are created there.
		if (rightBeam != null)
		{
			((Renderer)rightBeam).material.color = ColorHelper.Colors[LaserCannonConfig.BeamColorIndex];
		}

		if (leftBeam != null)
		{
			((Renderer)leftBeam).material.color = ColorHelper.Colors[LaserCannonConfig.BeamColorIndex];
		}

		isOnlyHostile = LaserCannonConfig.OnlyHostile;
		laserDamage = LaserCannonConfig.Damage * 0.1f;
		powerConsumption = 1f + laserDamage * 1f;
		lowPower_title = LaserCannonConfig.LowPowerTitle;
		lowPower_message = LaserCannonConfig.LowPowerMessage;
	}"""),

    ("""	public void OnEnable()
	{
		isActive = isPlayerInThisVehicle && playerMain.isPiloting && isToggle && moduleSlotID > -1;
	}""",
     """	public void OnEnable()
	{
		// The component is created from the SeaMoth.OnUpgradeModuleChange postfix or from a save load; in
		// both cases the module is already in the slots, so derive the slot ourselves instead of assuming
		// the patch fired with the right value.
		RescanModuleSlot();
		isActive = isPlayerInThisVehicle && playerMain != null && playerMain.isPiloting && isToggle && moduleSlotID > -1;
	}

	private void RescanModuleSlot()
	{
		moduleSlotID = -1;
		if (thisSeamoth == null)
		{
			return;
		}

		int count = ((Vehicle)thisSeamoth).GetSlotCount();
		for (int i = 0; i < count; i++)
		{
			if (((Vehicle)thisSeamoth).GetSlotBinding(i) == LaserCannonPrefab.TechTypeID)
			{
				moduleSlotID = i;
				return;
			}
		}
	}"""),

    ("""		if (Targeting.GetTarget(((Component)thisSeamoth).gameObject, 70f, out targetGameobject, out targetDist))
		{
			lock (targetGameobject)""",
     """		if (Targeting.GetTarget(((Component)thisSeamoth).gameObject, 70f, out targetGameobject, out targetDist))
		{
			if (targetGameobject == null)
			{
				CalculateBeamVectors(70f);
				return;
			}

			lock (targetGameobject)"""),

    ("""	public void LateUpdate()
	{
		if (isActive)
		{""",
     """	public void LateUpdate()
	{
		if (isActive)
		{
			// Beam objects come from an async load that can fail; never touch them before they exist.
			if (rightBeam == null || leftBeam == null)
			{
				return;
			}
"""),

    ("""		((Vehicle)thisSeamoth).onToggle -= new QuickSlots.OnToggle(OnToggle);
		((Vehicle)thisSeamoth).modules.onAddItem -= new OnAddItem(OnAddItem);
		((Vehicle)thisSeamoth).modules.onRemoveItem -= new OnRemoveItem(OnRemoveItem);
		playerMain.playerModeChanged.RemoveHandler((Object)(object)this, (Event<Player.Mode>.HandleFunction)OnPlayerModeChanged);
		Main.OnConfigChanged.RemoveHandler((Object)(object)this, (Event<bool>.HandleFunction)OnConfigChanged);""",
     """		if (thisSeamoth != null)
		{
			((Vehicle)thisSeamoth).onToggle -= new QuickSlots.OnToggle(OnToggle);
			((Vehicle)thisSeamoth).modules.onAddItem -= new OnAddItem(OnAddItem);
			((Vehicle)thisSeamoth).modules.onRemoveItem -= new OnRemoveItem(OnRemoveItem);
		}

		if (playerMain != null)
		{
			playerMain.playerModeChanged.RemoveHandler((Object)(object)this, (Event<Player.Mode>.HandleFunction)OnPlayerModeChanged);
		}

		Main.OnConfigChanged.RemoveHandler((Object)(object)this, (Event<bool>.HandleFunction)OnConfigChanged);"""),
])

# 3. csproj: the old config.txt code and the parser are gone.
p = ROOT / "src" / "LaserCannon" / "LaserCannon.csproj"
t = p.read_text(encoding="utf-8")
t = t.replace(
    '    <Compile Remove="..\\..\\work\\decompiled\\Common\\ConsoleCommand.cs" />',
    '    <Compile Remove="..\\..\\work\\decompiled\\Common\\ConsoleCommand.cs" />\n'
    '    <!-- config.txt machinery, replaced by Settings.cs (BepInEx config) and language/*.json. -->\n'
    '    <Compile Remove="..\\..\\work\\decompiled\\Common.ConfigurationParser\\**\\*.cs" />\n'
    '    <Compile Remove="..\\..\\work\\decompiled\\LaserCannon\\LaserCannonConfig.cs" />')
p.write_text(t, encoding="utf-8")
print("  ok csproj")

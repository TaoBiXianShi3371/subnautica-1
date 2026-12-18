namespace VanillaExpandedLoreFriendly;

/// <summary>
/// Default English strings. Gameplay code reads the localized copy from Vars.lang; prefab
/// registration uses Localization.EnglishLang so TechType names/tooltips stay keyed by ClassID.
/// </summary>
public class Lang
{
	public string buildable_crate_displayName = "Crate";

	public string buildable_crate_desc = "Low-cost medium storage solution";

	public string buildable_locker_displayName = "Locker";

	public string buildable_locker_desc = "Low-cost small storage solution";

	public string buildable_cabinet_displayName = "Cabinet";

	public string buildable_cabinet_desc = "Medium-cost large storage solution";

	public string buildable_portablegen_displayName = "Portable Power Station";

	public string buildable_portablegen_desc = "Inserted power cells are used to provide power";

	public string buildable_telepad_displayName = "Telepad";

	public string buildable_telepad_desc = "Teleporter blueprint acquired by scanning precursor teleportation technology";

	public string buildable_largeSolarPanel_displayName = "(Advanced) Solar Panel";

	public string buildable_largeSolarPanel_desc = "Generates power more efficiently than a regular solar panel";

	public string buildable_drillingStation_displayName = "Drilling Station";

	public string buildable_drillingStation_desc = "Automated miner to drill resources";

	public string largeSolarPanel_displayInfo = "(Advanced) Solar Panel (sun: {0}% charge: {1}/{2})";

	public string buildable_alarmSiren_displayName = "Alarm Siren";

	public string buildable_alarmSiren_desc = "AI powered alarm that triggers when your base is under attack, P.S: is used with the base attack mod";

	public string buildable_rifleturretmk1_displayName = "Blaster MK1";

	public string buildable_rifleturretmk1_desc = "Medium-cost basic defense turret, from the remnants left behind by the Degasi crew";

	public string buildable_torpedoturret_displayName = "Torpedo Turret";

	public string buildable_torpedoturret_desc = "High-cost advanced defense turret that deals explosive damage (is useful against large creatures), from the remnants left behind by the Degasi crew";

	public string buildable_plasmaturret_displayName = "Plasma Turret";

	public string buildable_plasmaturret_desc = "High-cost high fire-rate advanced defense turret, from the remnants left behind by the Degasi crew";

	public string buildable_ammunitionSupplier_displayName = "Ammunition Supplier";

	public string buildable_ammunitionSupplier_desc = "Distributes stored ammunition to nearby turrets, from the remnants left behind by the Degasi crew";

	public string txt_ammoSupplier_cannot_add_item = "ammunition supplier can only hold ammunitions";

	public string item_blasterturretmk1_ammo = "Ammunition Case (Blaster MK1)";

	public string item_plasmaturret_ammo = "Ammunition Case (Plasma Turret)";

	public string item_torpedoturret_ammo = "Torpedo (Torpedo Turret)";

	public string item_reaperMeat_displayName = "Reaper Meat";

	public string item_reaperMeat_desc = "yes!, finally I get to eat HIM like he tried to eat me";

	public string item_reaperMeatCooked_displayName = "Cooked Reaper Meat";

	public string item_reaperMeatCooked_desc = "yes!, finally I get to eat HIM like he tried to eat me";

	public string ui_turretConfig_title = "Turret Configuration";

	public string ui_turretConfig_label_targetingRange = "Targeting Range:";

	public string ui_turretConfig_label_targets = "Targets:";

	public string ui_turretConfig_label_tipMaxRange = "Max range: 1000";

	public string ui_turretConfig_label_tipTargets = "(Note: type down a part of the creature's name you want to target, these names are separated by commas, eg: 'reaper, ghost, peep', targets any creature that has the name containing one of those words)";

	public string ui_turretConfig_btn_applyForThisTurret = "Apply (For This Turret)";

	public string ui_turretConfig_btn_applyForNearbyTurrets = "Apply (For Nearby Turrets)";

	public string ui_turretConfig_txtbox_targets_entertext = "Enter text...";

	public string txt_turretConfig_applyChanges_targetingRangeIsNotNumber = "failed to convert targeting range to a number";

	public string txt_turretConfig_applyChanges_turretsApplied = "{0} turrets within 100 radius has been modified";

	public string txt_turretConfig_applyChanges_turretApplied = "turret has been modified";

	public string ui_teleporter_title = "Teleporting HUD";

	public string ui_teleporter_label_name = "Teleporter Name:";

	public string ui_teleporter_label_activeTeleporters = "Active Teleporters:";

	public string ui_teleporter_label_tipPowerConsume = "Note: teleporting costs 15 units of power";

	public string ui_teleporter_btn_exit = "Exit";

	public string ui_teleporter_use = "Access Teleporter";

	public string ui_teleporter_btn_teleport_to_telepad = "Teleport to ({0})";

	public string txt_teleporter_not_enough_power = "not enough power, teleporting costs {0} units of power";

	public string txt_teleporter_not_close = "cannot access teleporter at this range";

	public string ui_onlinehud_title = "Mod Info";

	public string ui_onlinehud_label_modName = "Vanilla Expanded (Lore Friendly)";

	public string ui_onlinehud_txt_modVersion = "Mod Version: {CURRENT_VERSION}";

	public string ui_onlinehud_txt_tip = "Offline info panel: online notes and update checks were removed in this build. Use the buttons below to open the mod page, report a bug, or support the author.";

	public string ui_onlinehud_label_notes = "Info";

	public string ui_onlinehud_txt_notes_local = "This build does not connect to the internet.";

	public string ui_onlinehud_patreontxt = "If you wish to support my work";
}

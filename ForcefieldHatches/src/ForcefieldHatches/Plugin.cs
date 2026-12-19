using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using UnityEngine;

namespace ForcefieldHatches;

[BepInPlugin("com.leviathankraken.forcefieldhatches", "Forcefield Hatches", "1.2")]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
public class Plugin : BaseUnityPlugin
{
	public const string Guid = "com.leviathankraken.forcefieldhatches";

	public const string Name = "Forcefield Hatches";

	public const string Version = "1.2";

	internal static ManualLogSource Log;

	internal static Plugin Instance;

	internal static ConfigEntry<bool> Enabled;

	internal static ConfigEntry<bool> ApplyToAllHatches;

	internal static ConfigEntry<bool> HideDoorMeshes;

	internal static ConfigEntry<bool> InnerForcefield;

	internal static ConfigEntry<float> TriggerRadius;

	internal static ConfigEntry<float> EnterReach;

	internal static ConfigEntry<float> ExitReach;

	internal static ConfigEntry<float> Cooldown;

	internal static ConfigEntry<bool> PhysicalPassage;

	internal static ConfigEntry<bool> DisableHatchClick;

	internal static ConfigEntry<float> HoleRadius;

	internal static ConfigEntry<float> TunnelHalfSize;

	internal static ConfigEntry<float> EnterDepth;

	internal static ConfigEntry<float> ExitStartDepth;

	internal static ConfigEntry<float> ExitStandRadius;

	internal static ConfigEntry<bool> WalkOut;

	internal static ConfigEntry<float> WalkOutTrigger;

	internal static ConfigEntry<bool> InstantStand;

	internal static ConfigEntry<bool> HullMatchesTube;

	internal static ConfigEntry<string> ForcefieldColor;

	internal static ConfigEntry<bool> CustomModelEnabled;

	internal static ConfigEntry<string> CustomModelFile;

	internal static ConfigEntry<bool> CustomModelCollider;

	internal static ConfigEntry<bool> CustomReplaceDome;

	internal static ConfigEntry<string> CustomHideParts;

	internal static ConfigEntry<float> CustomInnerOffset;

	internal static ConfigEntry<float> CustomFieldInset;

	internal static ConfigEntry<float> CustomFieldOverlap;

	internal static ConfigEntry<float> CustomGlowStrength;

	internal static ConfigEntry<float> ForcefieldRadius;

	internal static ConfigEntry<float> ForcefieldOffset;

	internal static ConfigEntry<float> RadiusScale;

	internal static ConfigEntry<float> FieldInset;

	internal static ConfigEntry<float> InnerFieldInset;

	internal static ConfigEntry<float> InnerFieldRadius;

	internal static ConfigEntry<float> RingCutDepth;

	internal static ConfigEntry<float> RingCutMargin;

	internal static ConfigEntry<float> RingFrontSlice;

	internal static ConfigEntry<float> RingSectorTolerance;

	internal static ConfigEntry<float> IslandFraction;

	internal static ConfigEntry<bool> RemoveRing;

	private void Awake()
	{
		Log = base.Logger;
		Instance = this;
		Enabled = base.Config.Bind("General", "Enabled", defaultValue: true, "Swim/walk through base hatches instead of clicking them.");
		HideDoorMeshes = base.Config.Bind("General", "HideDoorMeshes", defaultValue: true, "Hide the hatch door/glass meshes so the forcefield shows in their place.");
		InnerForcefield = base.Config.Bind("General", "InnerForcefield", defaultValue: true, "Also replace the inside door of the hatch with a forcefield.");
		TriggerRadius = base.Config.Bind("Trigger", "TriggerRadius", 1f, "How far from the centre line of the hatch the player can be and still pass through.");
		EnterReach = base.Config.Bind("Trigger", "EnterReach", 0.9f, "How close (outside) to the outer forcefield the player must get to be pulled inside.");
		ExitReach = base.Config.Bind("Trigger", "ExitReach", 0.9f, "How close (inside) to the inner forcefield the player must get to be pushed outside.");
		Cooldown = base.Config.Bind("Trigger", "Cooldown", 0.75f, "Cooldown in seconds for legacy passages. Horizontal full-size hatches use separate entry and exit depths.");
		PhysicalPassage = base.Config.Bind("Physical passage", "Enabled", defaultValue: true, "Open a swim-through tunnel underwater and a walkable entrance on land. Off uses the older underwater transfer and the native land door.");
		DisableHatchClick = base.Config.Bind("Physical passage", "DisableHatchClick", defaultValue: true, "Remove the hatch's Enter/Exit Base click and its open/close animation.");
		HoleRadius = base.Config.Bind("Physical passage", "HoleRadius", 0.5f, "Half the width (metres) of the opening through the hatch. The swimming player is 0.3 m in radius.");
		TunnelHalfSize = base.Config.Bind("Physical passage", "TunnelHalfSize", 1.2f, "Half the width (metres) of the collision frame that replaces the hatch's solid block.");
		EnterDepth = base.Config.Bind("Physical passage", "EnterDepth", 0.25f, "Minimum depth into the room in metres. Horizontal full-size hatches also allow clearance for your body and the walk-out trigger.");
		ExitStartDepth = base.Config.Bind("Physical passage", "ExitStartDepth", 0.35f, "When walking out, how far (metres) into the tunnel you are lifted to start swimming.");
		ExitStandRadius = base.Config.Bind("Physical passage", "ExitStandRadius", 1.4f, "How far (metres) from the porthole's centre you can stand (e.g. on the floor below it) and still walk out.");
		CustomModelEnabled = base.Config.Bind("Custom model", "Enabled", defaultValue: true, "Show your own model (an OBJ) in place of the hatch's round part on Forcefield Hatches.");
		CustomModelFile = base.Config.Bind("Custom model", "File", "CustomHatch\\FullHatch.obj", "The OBJ to use, relative to the plugin folder (or a full path). Its .mtl (same name) gives the colours.");
		CustomModelCollider = base.Config.Bind("Custom model", "Solid", defaultValue: true, "Give the model a collider of its exact shape, so you can only swim through its opening.");
		CustomReplaceDome = base.Config.Bind("Custom model", "ReplaceDome", defaultValue: true, "true = your model replaces the whole hatch: the blue dome is hidden too, leaving the dark ring your model connects to.");
		CustomHideParts = base.Config.Bind("Custom model", "HideParts", "BaseCorridorExteriorCapHatch_ext,BaseCorridorExteriorCapHatch_int,cap_zn_narrower", "With ReplaceDome on: game hatch parts to hide (name starts with; comma-separated). Default: the blue dome, the inner wall with the porthole, and the dark CLOSE/OPEN plate.");
		CustomInnerOffset = base.Config.Bind("Custom model", "InnerFieldOffset", 0.03f, "With ReplaceDome on: how far (metres) in front of your model's back face the inside forcefield sits. It is sized to the opening at the back face. This is also where you switch between inside and outside.");
		CustomFieldInset = base.Config.Bind("Custom model", "FieldInset", 0.2f, "How far (metres) behind the front of your model the outer forcefield sits.");
		CustomFieldOverlap = base.Config.Bind("Custom model", "FieldOverlap", 0.04f, "How much (metres) bigger than your model's opening the forcefield is, so its edge tucks into the wall.");
		CustomGlowStrength = base.Config.Bind("Custom model", "GlowStrength", 1.5f, "Brightness of materials with an emission colour (your 'Glow' material).");
		ForcefieldColor = base.Config.Bind("Visual", "ForcefieldColor", "#2E9BFF", "Colour of the forcefield as a hex code (default: Subnautica 2-style blue). Leave empty for the original precursor green.");
		WalkOut = base.Config.Bind("Physical passage", "WalkOut", defaultValue: true, "Walk into the opening to swim out. Horizontal full-size hatches guide off-center approaches clear of the rim. Disable for the old duck-and-lift.");
		WalkOutTrigger = base.Config.Bind("Physical passage", "WalkOutTrigger", 0.4f, "With WalkOut: how close (metres) to the inside forcefield you must walk (facing out) before you start swimming.");
		InstantStand = base.Config.Bind("Physical passage", "InstantStand", defaultValue: true, "With a full-size custom model: when you come in, stand up at once instead of the game's gradual swim-to-walk resize (which looks like a dip).");
		HullMatchesTube = base.Config.Bind("Custom model", "HullMatchesTube", defaultValue: true, "true = the model's 'Hull' (outer shell) uses the base tube's own material and texture, so it matches the tube. false = plain white.");
		ForcefieldRadius = base.Config.Bind("Visual", "ForcefieldRadius", 0.72f, "Radius (metres) of the inner forcefield, and of the outer one if the door shape can't be measured.");
		ForcefieldOffset = base.Config.Bind("Visual", "ForcefieldOffset", 0.03f, "How far the forcefield sits in front of where the door was.");
		RadiusScale = base.Config.Bind("Ring cut", "FieldRadiusScale", 1f, "Outer forcefield size relative to the hole left by the removed ring (1 = fills the hole).");
		FieldInset = base.Config.Bind("Ring cut", "FieldInset", 0.3f, "How far (metres) behind the old ring's front face the outer forcefield sits. Bigger = deeper inside the hatch.");
		InnerFieldInset = base.Config.Bind("Inner field", "Inset", 0.12f, "How far (metres) the inside forcefield sits behind the inner door surface, into the porthole. Bigger = deeper, so more of its edge hides behind the wall.");
		InnerFieldRadius = base.Config.Bind("Inner field", "Radius", 0.55f, "Radius (metres) of the inside forcefield. Anything past the porthole is hidden by the wall.");
		RingCutDepth = base.Config.Bind("Ring cut", "CutDepth", 0.45f, "How deep (metres, from the front of the hatch) geometry inside the ring radius is removed. Covers the ring and glass.");
		RingCutMargin = base.Config.Bind("Ring cut", "CutMargin", 0.03f, "Extra radius (metres) added around the ring when cutting.");
		RemoveRing = base.Config.Bind("Ring cut", "RemoveRing", defaultValue: false, "false = keep the white ring and only remove the glass/door. true = also try to cut the ring away (experimental: leaves jagged edges).");
		IslandFraction = base.Config.Bind("Ring cut", "PieceFraction", 0.3f, "Only used when RemoveRing = true. A connected piece of the hatch model is removed entirely when at least this share of it lies in the opening.");
		RingSectorTolerance = base.Config.Bind("Ring cut", "EdgeTolerance", 0.08f, "When finding the ring's outer edge, directions whose furthest point differs from the typical radius by more than this (metres) are ignored as latches/hinges.");
		RingFrontSlice = base.Config.Bind("Ring cut", "FrontSlice", 0.12f, "Thickness (metres) of the front-most slice of the hatch used to find the ring's centre and radius.");
		ApplyToAllHatches = base.Config.Bind("General", "ApplyToAllHatches", defaultValue: false, "true = every base hatch becomes a forcefield (old behaviour). false = only hatches built with the 'Forcefield Hatch' piece.");

		try
		{
			string modFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
			Localization.Register(modFolder);
		}
		catch (Exception ex)
		{
			Log.LogWarning("Could not register localization: " + ex.Message);
		}

		ForcefieldHatchPiece.Register();
		ForcefieldRegistry.Init();
		try
		{
			OptionsPanelHandler.RegisterModOptions(new ForcefieldHatchesOptions());
		}
		catch (Exception ex)
		{
			Log.LogWarning("Could not register mod options: " + ex.Message);
		}
		WaitScreenHandler.RegisterLoadTask("Forcefield Hatches", delegate
		{
			PrepareHatch();
		});
		try
		{
			new Harmony(Guid).PatchAll(typeof(Plugin).Assembly);
		}
		catch (Exception ex)
		{
			Log.LogError("Harmony patch failed: " + ex);
		}
		Log.LogInfo("Forcefield Hatches 1.2 loaded.");
	}

	private static void PrepareHatch()
	{
		if (!Enabled.Value)
		{
			return;
		}
		try
		{
			ForcefieldMaterial.Prewarm();
			if (CustomModelEnabled.Value && CustomHatchModel.Available && CustomModelCollider.Value)
			{
				Physics.BakeMesh(CustomHatchModel.Mesh.GetInstanceID(), convex: false);
			}
		}
		catch (Exception ex)
		{
			Log.LogWarning("Could not pre-load hatch resources: " + ex.Message);
		}
	}
}

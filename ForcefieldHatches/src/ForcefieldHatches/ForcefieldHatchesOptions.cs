using System.Collections.Generic;
using BepInEx.Configuration;
using Nautilus.Handlers;
using Nautilus.Options;

namespace ForcefieldHatches;

internal sealed class ForcefieldHatchesOptions : ModOptions
{
	private const string MenuTitle = "Forcefield Hatches Options";

	private static readonly string[] OptionIds =
	{
		Id("Enabled"),
		Id("ApplyToAllHatches"),
		Id("HideDoorMeshes"),
		Id("InnerForcefield"),
		Id("PhysicalPassage"),
		Id("DisableHatchClick"),
		Id("WalkOut"),
		Id("InstantStand"),
		Id("CustomModelEnabled"),
		Id("CustomReplaceDome"),
		Id("CustomModelCollider"),
		Id("HullMatchesTube"),
		Id("ForcefieldRadius"),
		Id("TriggerRadius"),
		Id("HoleRadius"),
		Id("TunnelHalfSize"),
		Id("EnterDepth"),
		Id("ExitStandRadius"),
		Id("Cooldown")
	};

	public ForcefieldHatchesOptions()
		: base(MenuTitle)
	{
	}

	private static string Id(string key)
	{
		return "ForcefieldHatches_" + key;
	}

	public override void BuildModOptions(uGUI_TabbedControlsPanel panel, int modsTabIndex, IReadOnlyCollection<OptionItem> options)
	{
		Name = Localization.Translate(MenuTitle);
		for (int i = 0; i < OptionIds.Length; i++)
		{
			RemoveItem(OptionIds[i]);
		}

		AddToggle(Id("Enabled"), "Enabled", "Swim/walk through base hatches instead of clicking them.", Plugin.Enabled);
		AddToggle(Id("ApplyToAllHatches"), "Apply to all hatches", "true = every base hatch becomes a forcefield (old behaviour). false = only hatches built with the 'Forcefield Hatch' piece.", Plugin.ApplyToAllHatches);
		AddToggle(Id("HideDoorMeshes"), "Hide door meshes", "Hide the hatch door/glass meshes so the forcefield shows in their place.", Plugin.HideDoorMeshes);
		AddToggle(Id("InnerForcefield"), "Inner forcefield", "Also replace the inside door of the hatch with a forcefield.", Plugin.InnerForcefield);
		AddToggle(Id("PhysicalPassage"), "Physical passage", "Open a swim-through tunnel underwater and a walkable entrance on land. Off uses the older underwater transfer and the native land door.", Plugin.PhysicalPassage);
		AddToggle(Id("DisableHatchClick"), "Disable hatch click", "Remove the hatch's Enter/Exit Base click and its open/close animation.", Plugin.DisableHatchClick);
		AddToggle(Id("WalkOut"), "Walk out", "Walk into the opening to swim out. Horizontal full-size hatches guide off-center approaches clear of the rim. Disable for the old duck-and-lift.", Plugin.WalkOut);
		AddToggle(Id("InstantStand"), "Instant stand", "With a full-size custom model: when you come in, stand up at once instead of the game's gradual swim-to-walk resize (which looks like a dip).", Plugin.InstantStand);
		AddToggle(Id("CustomModelEnabled"), "Custom model", "Show your own model (an OBJ) in place of the hatch's round part on Forcefield Hatches.", Plugin.CustomModelEnabled);
		AddToggle(Id("CustomReplaceDome"), "Replace dome", "true = your model replaces the whole hatch: the blue dome is hidden too, leaving the dark ring your model connects to.", Plugin.CustomReplaceDome);
		AddToggle(Id("CustomModelCollider"), "Solid model collider", "Give the model a collider of its exact shape, so you can only swim through its opening.", Plugin.CustomModelCollider);
		AddToggle(Id("HullMatchesTube"), "Hull matches tube", "true = the model's 'Hull' (outer shell) uses the base tube's own material and texture, so it matches the tube. false = plain white.", Plugin.HullMatchesTube);

		AddSlider(Id("ForcefieldRadius"), "Forcefield radius", "Radius (metres) of the inner forcefield, and of the outer one if the door shape can't be measured.", Plugin.ForcefieldRadius, 0.4f, 1.2f, 0.01f, "{0:F2}");
		AddSlider(Id("TriggerRadius"), "Trigger radius", "How far from the centre line of the hatch the player can be and still pass through.", Plugin.TriggerRadius, 0.5f, 2f, 0.05f, "{0:F2}");
		AddSlider(Id("HoleRadius"), "Hole radius", "Half the width (metres) of the opening through the hatch. The swimming player is 0.3 m in radius.", Plugin.HoleRadius, 0.3f, 0.8f, 0.01f, "{0:F2}");
		AddSlider(Id("TunnelHalfSize"), "Tunnel half size", "Half the width (metres) of the collision frame that replaces the hatch's solid block.", Plugin.TunnelHalfSize, 0.7f, 2.5f, 0.05f, "{0:F2}");
		AddSlider(Id("EnterDepth"), "Enter depth", "Minimum depth into the room in metres. Horizontal full-size hatches also allow clearance for your body and the walk-out trigger.", Plugin.EnterDepth, 0.05f, 1f, 0.05f, "{0:F2}");
		AddSlider(Id("ExitStandRadius"), "Exit stand radius", "How far (metres) from the porthole's centre you can stand (e.g. on the floor below it) and still walk out.", Plugin.ExitStandRadius, 0.5f, 3f, 0.05f, "{0:F2}");
		AddSlider(Id("Cooldown"), "Cooldown", "Cooldown in seconds for legacy passages. Horizontal full-size hatches use separate entry and exit depths.", Plugin.Cooldown, 0f, 3f, 0.05f, "{0:F2}");

		base.BuildModOptions(panel, modsTabIndex, options);
	}

	private void AddToggle(string id, string labelKey, string tooltipKey, ConfigEntry<bool> entry)
	{
		ModToggleOption option = ModToggleOption.Create(id, Localization.Translate(labelKey), entry.Value, Localization.Translate(tooltipKey));
		option.OnChanged += delegate(object sender, ToggleChangedEventArgs e)
		{
			entry.Value = e.Value;
		};
		AddItem(option);
	}

	private void AddSlider(string id, string labelKey, string tooltipKey, ConfigEntry<float> entry, float min, float max, float step, string format)
	{
		float defaultValue = entry.DefaultValue is float value ? value : entry.Value;
		ModSliderOption option = ModSliderOption.Create(id, Localization.Translate(labelKey), min, max, entry.Value, defaultValue, format, step, Localization.Translate(tooltipKey));
		option.OnChanged += delegate(object sender, SliderChangedEventArgs e)
		{
			entry.Value = e.Value;
		};
		AddItem(option);
	}
}

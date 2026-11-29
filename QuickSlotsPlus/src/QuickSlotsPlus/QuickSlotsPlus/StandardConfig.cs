using Nautilus.Json;
using Nautilus.Options.Attributes;

namespace QuickSlotsPlus;

[Menu("QuickSlots+")]
public class StandardConfig : ConfigFile
{
	[Slider(0f, 20f, DefaultValue = 10f, Label = "SlotCount", TooltipLanguageId = "SlotCount_Tooltip")]
	[OnChange("RedrawQuickSlots")]
	public int slotCount = 10;

	[Toggle(Label = "DisableBindToEmpty", TooltipLanguageId = "DisableBindToEmpty_Tooltip")]
	public bool disableBindToEmpty = true;

	[Toggle(Label = "ShowHotkeyLabels")]
	[OnChange("RedrawQuickSlots")]
	public bool showLabels = true;

	[Toggle(Label = "ShowLabelsWhilePiloting", TooltipLanguageId = "ShowLabelsWhilePiloting_Tooltip")]
	public bool showLabelsWhilePiloting;

	[Slider(10f, 80f, Label = "LabelSize", DefaultValue = 20f)]
	[OnChange("RedrawQuickSlots")]
	public float labelSize = 20f;

	[Slider(-30f, 30f, Label = "LabelHorizontal", DefaultValue = 0f)]
	[OnChange("RedrawQuickSlots")]
	public float labelXpos;

	[Slider(-20f, 100f, Label = "LabelVertical", DefaultValue = 0f)]
	[OnChange("RedrawQuickSlots")]
	public float labelYpos;

	public static void RedrawQuickSlots()
	{
		QuickSlotsPlus.logger.LogDebug((object)"Redraw quick slots due to options change");
		QuickSlotsPlus.RedrawQuickSlots();
	}
}

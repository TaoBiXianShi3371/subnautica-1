using Nautilus.Json;
using Nautilus.Options.Attributes;

namespace MoonpoolVehicleRepair;

public class Config : ConfigFile
{
    [Slider("RepairAmount", 0.1f, 100f, DefaultValue = 25f, Format = "{0:F0}", LabelLanguageId = "optRepairAmount")]
    public float RepairAmount = 25f;

    [Slider("ChargeSpeedMultiplier", 0.1f, 100f, DefaultValue = 1f, Format = "{0:F0}", LabelLanguageId = "optChargeSpeedMultiplier")]
    public float ChargeSpeedMultiplier = 1f;
}

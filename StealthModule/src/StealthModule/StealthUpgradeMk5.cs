using System.Collections.Generic;
using UnityEngine;
using VehicleFramework.UpgradeTypes;

namespace StealthModule;

public class StealthUpgradeMk5 : ModVehicleUpgrade
{
    public override string ClassId => "StealthModule5";

    public override string DisplayName => "Stealth Module Mk 5";

    public override List<Ingredient> Recipe => new List<Ingredient>
    {
        new Ingredient(TechType.PrecursorIonCrystal, 1),
        new Ingredient(TechType.RedGreenTentacleSeed, 1),
        new Ingredient(TechType.Polyaniline, 1)
    };

    public override string Description => "Creatures beyond 3 meters will not be aggressive or attack.";

    public override Sprite Icon => MainPatcher.stealthIcon;

    public override string TabName => "StealthModules";

    public override string TabDisplayName => "Stealth Modules";

    public override Sprite TabIcon => MainPatcher.stealthIcon;

    public override void OnAdded(AddActionParams param)
    {
        Radical.EnsureComponent<StealthModule>(param.vehicle.gameObject).UpdateQuality();
    }

    public override void OnRemoved(AddActionParams param)
    {
        Radical.EnsureComponent<StealthModule>(param.vehicle.gameObject).UpdateQuality();
    }

    public override void OnCyclops(AddActionParams param)
    {
        Radical.EnsureComponent<StealthModule>(param.cyclops.gameObject).UpdateQuality();
    }
}

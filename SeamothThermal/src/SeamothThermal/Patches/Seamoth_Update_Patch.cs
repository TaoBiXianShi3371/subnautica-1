using HarmonyLib;
using System.Collections;
using UnityEngine;

namespace SeamothThermal.Patches;

[HarmonyPatch(typeof(SeaMoth), nameof(SeaMoth.Update))]
public class Seamoth_Update_Patch
{
    private static CoroutineTask<GameObject> _exosuitPrefabTask;

    private static AnimationCurve ExosuitThermalReactorCharge { get; set; }

    private static void Prefix(SeaMoth __instance)
    {
        if (ExosuitThermalReactorCharge != null)
        {
            // If we have the SeamothThermalModule equipped.
            var count = __instance.modules.GetCount(Main.thermalModule);
            if (count > 0)
            {
                // Evaluate the energy to add based on temperature
                var temperature = __instance.GetTemperature();
                var energyToAdd = ExosuitThermalReactorCharge.Evaluate(temperature);

                // Vehicle.AddEnergy is protected in the current game; add via the public
                // EnergyInterface.AddEnergy(float) on the vehicle's energy component.
                __instance.GetComponent<EnergyInterface>().AddEnergy(energyToAdd * Time.deltaTime);
            }
        }
        else if (_exosuitPrefabTask == null)
        {
            _exosuitPrefabTask = CraftData.GetPrefabForTechTypeAsync(TechType.Exosuit, false);
            __instance.StartCoroutine(GetPrefab());
        }
    }

    private static IEnumerator GetPrefab()
    {
        yield return _exosuitPrefabTask;

        var go = _exosuitPrefabTask.GetResult();

        if (go != null && go.TryGetComponent(out Exosuit exosuit))
        {
            ExosuitThermalReactorCharge = exosuit.thermalReactorCharge;
        }
    }
}

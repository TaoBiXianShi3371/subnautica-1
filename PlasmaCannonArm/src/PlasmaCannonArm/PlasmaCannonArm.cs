using BepInEx;
using ModdedArmsHelper.API;
using UnityEngine;

namespace PlasmaCannonArm;

[BepInPlugin("com.senna.plasmacannonarm", "PlasmaCannonArm", "1.8")]
[BepInProcess("Subnautica.exe")]
[BepInDependency("com.senna.seamotharms")]
[BepInDependency("com.snmodding.nautilus")]
internal class PlasmaCannonArm : BaseUnityPlugin
{
    private void Awake()
    {
        Logger.LogInfo("Awake");
        Localization.Register();
        new PlasmaCannonArmPrefab().Patch();
        Main.assetBundle = AssetBundle.LoadFromFile(Main.modFolder + "/Assets/plasma_arm.asset");
    }
}

using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace PlasmaCannonArm;

[BepInPlugin("com.senna.plasmacannonarm", "PlasmaCannonArm", "1.8")]
[BepInProcess("Subnautica.exe")]
[BepInDependency("com.senna.seamotharms")]
[BepInDependency("com.snmodding.nautilus")]
internal class PlasmaCannonArm : BaseUnityPlugin
{
    internal static ManualLogSource Log { get; private set; }

    private void Awake()
    {
        Log = Logger;
        Log.LogInfo("Awake");
        Localization.Register();
        new PlasmaCannonArmPrefab().Patch();
        Main.assetBundle = AssetBundle.LoadFromFile(Main.modFolder + "/Assets/plasma_arm.asset");
        try
        {
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), "com.senna.plasmacannonarm");
        }
        catch (Exception ex)
        {
            Log.LogError("Harmony patch failed: " + ex.Message);
        }
    }
}

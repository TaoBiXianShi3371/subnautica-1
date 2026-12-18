using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using DeepEngineMod.BO;
using DeepEngineMod.BO.Patch;
using HarmonyLib;
using Nautilus.Handlers;

namespace DeepEngineMod;

[BepInPlugin(Guid, "Deep Engine Mod", "1.0.0")]
[BepInDependency("com.snmodding.nautilus")]
[BepInProcess("Subnautica.exe")]
public class QPatch : BaseUnityPlugin
{
    public const string Guid = "com.andreadev3d.deepenginemod";

    internal static ManualLogSource Log { get; private set; }

    private void Awake()
    {
        Log = Logger;

        try
        {
            Helper.Config = OptionsPanelHandler.RegisterModOptions<DeepEngineConfig>();
        }
        catch (Exception ex)
        {
            Helper.Config = new DeepEngineConfig();
            Logger.LogError("Failed to register Deep Engine configuration: " + ex);
        }

        Localization.Register(Helper.MainDirectory);

        try
        {
            LanguageHandler.SetLanguageLine("Ency_DeepEngine", Constant.FriendlyName);
            LanguageHandler.SetLanguageLine("EncyDesc_DeepEngine", Constant.PDADescription(Helper.Config.MaxPowerAllowed));
        }
        catch (Exception ex)
        {
            Logger.LogWarning("Failed to register encyclopedia language lines: " + ex.Message);
        }

        try
        {
            new DeepEnginePatch().Patch();
        }
        catch (Exception ex)
        {
            Logger.LogError("Failed to register Deep Engine prefab: " + ex);
        }

        try
        {
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), Guid);
        }
        catch (Exception ex)
        {
            Logger.LogError("Harmony patch failed: " + ex);
        }

        Logger.LogInfo("Deep Engine Mod loaded.");
    }
}

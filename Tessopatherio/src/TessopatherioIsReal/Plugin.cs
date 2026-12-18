using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using FMOD;
using HarmonyLib;
using Nautilus.Assets;
using Nautilus.FMod;
using Nautilus.FMod.Interfaces;
using Nautilus.Handlers;
using Nautilus.Utility;
using Story;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TessopatherioIsReal;

[BepInPlugin("com.yulitoonly.tessopatherioisreal", "Tessopatherio is Real", "1.0.1")]
[BepInDependency("com.snmodding.nautilus")]
[BepInDependency("com.lee23.ecclibrary")]
public class Plugin : BaseUnityPlugin
{
    public static StoryGoal tessoDeath = new StoryGoal("tessoDeath", Story.GoalType.Story, 5f);

    public static ManualLogSource logger { get; private set; }

    public static AssetBundle AssetBundle { get; private set; }

    public static Assembly Assembly { get; } = Assembly.GetExecutingAssembly();

    public static Tessopatherio TessoPrefab { get; private set; }

    public void Awake()
    {
        logger = base.Logger;
        AssetBundle = AssetBundleLoadingUtils.LoadFromAssetsFolder(Assembly, "tessopatherio_assets");
        Localization.Register();
        try
        {
            Harmony.CreateAndPatchAll(Assembly, "com.yulitoonly.tessopatherioisreal");
        }
        catch (Exception ex)
        {
            logger.LogError("Failed to apply Harmony patches: " + ex);
        }
        ConsoleCommandsHandler.AddBiomeTeleportPosition("void", new Vector3(1750f, -150f, 1750f));
        RegisterTesso();
        RegisterTessoSounds();
        logger.LogInfo("Tessopatherio is Real!");
        __________();
    }

    public static void RegisterTesso()
    {
        TessoPrefab = new Tessopatherio(PrefabInfo.WithTechType("Tessopatherio", false, (Assembly)null));
        TessoPrefab.Register();
    }

    public static void RegisterTessoSounds()
    {
        RegisterSound("tessopatherio_playerdeath", "TessopatherioPlayerDeath", "bus:/master/SFX_for_pause/PDA_pause/all/SFX/reverbsend", 30f);
        RegisterMultiSounds("tessopatherio_roar", new string[4] { "TessopatherioRoar1", "TessopatherioRoar2", "TessopatherioRoar3", "TessopatherioRoar4" }, 25f, 125f);
        RegisterMultiSounds("tessopatherio_roarfar", new string[4] { "TessopatherioRoar1_Far", "TessopatherioRoar2_Far", "TessopatherioRoar3_Far", "TessopatherioRoar4_Far" }, 25f, 300f);
        RegisterMultiSounds("tessopatherio_bite", new string[4] { "TessopatherioBite1", "TessopatherioBite2", "TessopatherioBite3", "TessopatherioBite4" }, 10f, 100f);
    }

    public static void RegisterSound(string id, string clipName, string bus, float minDistance = 10f, float maxDistance = 200f)
    {
        Sound sound = AudioUtils.CreateSound(AssetBundle.LoadAsset<AudioClip>(clipName), AudioUtils.StandardSoundModes_3D);
        sound.set3DMinMaxDistance(minDistance, maxDistance);
        CustomSoundHandler.RegisterCustomSound(id, sound, bus);
    }

    public static void RegisterMultiSounds(string id, string[] clipNames, float minDistance = 10f, float maxDistance = 200f, string bus = "bus:/master/SFX_for_pause/PDA_pause/all/SFX/reverbsend")
    {
        List<AudioClip> clipList = new List<AudioClip>();
        foreach (string clipName in clipNames)
        {
            clipList.Add(AssetBundle.LoadAsset<AudioClip>(clipName));
        }
        List<Sound> sounds = AudioUtils.CreateSounds(clipList, AudioUtils.StandardSoundModes_3D).ToList();
        foreach (Sound sound in sounds)
        {
            sound.set3DMinMaxDistance(minDistance, maxDistance);
        }
        FModMultiSounds multiSounds = new FModMultiSounds(sounds.ToArray(), bus, true);
        CustomSoundHandler.RegisterCustomSound(id, (IFModSound)multiSounds);
    }

    public static void __________()
    {
        Sound sound = AudioUtils.CreateSound(AssetBundle.LoadAsset<AudioClip>("\u25a0\u25a0\u25a0\u2599\u259c\u259b\u259f\u25a0\u25a0\u25a0\u2599\u259c\u259b\u259f\u25a0\u25a0"), AudioUtils.StandardSoundModes_2D);
        CustomSoundHandler.RegisterCustomSound("myMessage", sound, "bus:/master/SFX_for_pause/PDA_pause/all/all voice/VOs");
        PDAHandler.AddLogEntry("myMessage", "Error: Subtitles not available.", AudioUtils.GetFmodAsset("myMessage", (string)null), AssetBundle.LoadAsset<Sprite>("\u259c\u259b\u25a0\u2599\u259c\u25a0\u25a0\u259b\u259f\u2599\u25a0\u25a0\u259c\u259b\u25a0\u259f"));
        StoryGoalHandler.RegisterCompoundGoal("myMessage", Story.GoalType.Radio, 0f, new string[1] { tessoDeath.key });
    }
}

using System.Reflection;
using DaftAppleGames.ModTools;
using DaftAppleGames.ModTools.Extensions;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.BaseParts;

internal static class PetConsolePrefab
{
	internal static PrefabInfo Info;

	private const string ClassId = "PetConsole";

	private const TechType CloneTechType = TechType.PictureFrame;

	private const string IconAssetName = "PetConsoleIconTexture.png";

	private const string EncPath = "Tech/Habitats";

	private const string DatabankPopupImageAssetName = "PetConsoleDataBankPopupImageTexture.png";

	private const string DatabankMainImageAssetName = "PetConsoleDataBankMainImageTexture.png";

	private const string ConsolePrefabAssetName = "PetConsoleUI.prefab";

	private const string ConsoleAlertAudioAssetName = "ConsoleAlert.wav";

	private const string ConsoleRenameAudioAssetName = "ConsoleRename.wav";

	internal static void Register()
	{
		PrefabInfo val = PrefabInfo.WithTechType("PetConsole", (string)null, (string)null, "English", false, (Assembly)null);
		Object objectFromAssetBundle = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Sprite>("PetConsoleIconTexture.png", activeState: true);
		Info = val.WithIcon((Sprite)(object)((objectFromAssetBundle is Sprite) ? objectFromAssetBundle : null));
		CustomPrefab val2 = new CustomPrefab(Info);
		PrefabTemplate gameObject = (PrefabTemplate)new CloneTemplate(val2.Info, TechType.PictureFrame)
		{
			ModifyPrefab = delegate(GameObject prefabGameObject)
			{
				ConfigurePrefab(prefabGameObject);
			}
		};
		RecipeData val3 = ((SubnauticaPetsPlugin.ConfigFile.ModMode != 0) ? new RecipeData((Ingredient[])(object)new Ingredient[1]
		{
			new Ingredient(TechType.Titanium, 1)
		}) : new RecipeData((Ingredient[])(object)new Ingredient[4]
		{
			new Ingredient(TechType.Titanium, 3),
			new Ingredient(TechType.ComputerChip, 1),
			new Ingredient(TechType.CopperWire, 2),
			new Ingredient(TechType.Glass, 1)
		}));
		GadgetExtensions.SetRecipe((ICustomPrefab)(object)val2, val3);
		ScanningGadget val4 = GadgetExtensions.SetUnlock((ICustomPrefab)(object)val2, Info.TechType, 1);
		Object objectFromAssetBundle2 = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Sprite>("PetConsoleDataBankPopupImageTexture.png", activeState: true);
		ScanningGadget val5 = val4.WithAnalysisTech((Sprite)((objectFromAssetBundle2 is Sprite) ? objectFromAssetBundle2 : null), (FMODAsset)null, (string)null).WithPdaGroupCategory(TechGroup.InteriorModules, TechCategory.InteriorModule);
		Sprite popupSprite = (Sprite)((objectFromAssetBundle2 is Sprite) ? objectFromAssetBundle2 : null);
		Object objectFromAssetBundle3 = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Texture2D>("PetConsoleDataBankMainImageTexture.png", activeState: true);
		val5.WithEncyclopediaEntry("Tech/Habitats", popupSprite, (Texture2D)(object)((objectFromAssetBundle3 is Texture2D) ? objectFromAssetBundle3 : null), (FMODAsset)null, (FMODAsset)null);
		val2.SetGameObject(gameObject);
		val2.Register();
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("Pet Console Registered Successfully!");
	}

	private static void ConfigurePrefab(GameObject prefabGameObject)
	{
		prefabGameObject.SetActive(false);
		prefabGameObject.DestroyComponentsInChildren<PictureFrame>();
		Object.Destroy((Object)(object)((Component)prefabGameObject.transform.Find("Screen")).gameObject);
		GameObject prefabInstanceFromAssetBundle = SubnauticaPetsPlugin.ModAssetUtils.GetPrefabInstanceFromAssetBundle("PetConsoleUI.prefab", activeState: true);
		prefabInstanceFromAssetBundle.transform.SetParent(prefabGameObject.transform);
		prefabInstanceFromAssetBundle.transform.localPosition = new Vector3(0f, 0f, 0.018f);
		prefabInstanceFromAssetBundle.transform.localRotation = new Quaternion(0f, 180f, 0f, 1f);
		prefabInstanceFromAssetBundle.transform.localScale = new Vector3(0.002f, 0.002f, 1f);
		Radical.EnsureComponent<ConsoleConstructedNotifier>(prefabGameObject);
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("ConsoleConstructedNotifier added...");
		GameObject val = new GameObject("AlertEmitter");
		val.transform.parent = prefabInstanceFromAssetBundle.transform;
		val.transform.localPosition = Vector3.zero;
		GameObject val2 = new GameObject("RenameEmitter");
		val2.transform.parent = prefabInstanceFromAssetBundle.transform;
		val2.transform.localPosition = Vector3.zero;
		GameObject val3 = val2;
		FMOD_CustomEmitter emitter = val.AddComponent<FMOD_CustomEmitter>();
		ModAudioUtils.RegisterSound("ConsoleAlert.wav", "bus:/master/SFX_for_pause/PDA_pause/all/SFX/backgrounds/surface", SubnauticaPetsPlugin.ModAssetUtils, SubnauticaPetsPlugin.ModDebugLog, 0.1f, 8f, 0f, loop: true);
		FMODAsset fmodAsset = AudioUtils.GetFmodAsset("ConsoleAlert.wav", (string)null);
		ModAudioUtils.ConfigureEmitter(emitter, fmodAsset, SubnauticaPetsPlugin.ModDebugLog);
		FMOD_CustomEmitter emitter2 = val3.AddComponent<FMOD_CustomEmitter>();
		ModAudioUtils.RegisterSound("ConsoleRename.wav", "bus:/master/SFX_for_pause/PDA_pause/all/SFX/backgrounds/surface", SubnauticaPetsPlugin.ModAssetUtils, SubnauticaPetsPlugin.ModDebugLog, 0.1f, 8f, 0f, loop: true);
		FMODAsset fmodAsset2 = AudioUtils.GetFmodAsset("ConsoleRename.wav", (string)null);
		ModAudioUtils.ConfigureEmitter(emitter2, fmodAsset2, SubnauticaPetsPlugin.ModDebugLog);
	}
}

using DaftAppleGames.SubnauticaPets.UserInterface;
using Nautilus.Json;
using Nautilus.Options;
using Nautilus.Options.Attributes;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets;

[Menu("Subnautica Pets")]
internal class ModConfigFile : ConfigFile
{
	private const string AboutGameObjectName = "AboutCanvas.prefab";

	private static GameObject _aboutGameObject;

	private ModButtonOption _optionButton;

	[Toggle("Enable Bonus Pets (Restart Required)", LabelLanguageId = "SubnauticaPets_OptEnableBonusPets", Tooltip = "Check this to have the cat, seal, dog, walrus, fox, and rabbit pets available to spawn via the Pet Workbench.", TooltipLanguageId = "SubnauticaPets_TipEnableBonusPets")]
	public bool EnableBonusPets = true;

	[Toggle("Detailed logging", LabelLanguageId = "SubnauticaPets_OptDetailedLogging", Tooltip = "Use this to produce a detailed log when reporting bugs. Logs are written to %LOCALAPPDATA%low\\Unknown Worlds\\Subnautica\\Player.log", TooltipLanguageId = "SubnauticaPets_TipDetailedLogging")]
	[OnChange("OnLoggingChanged")]
	public bool DetailedLogging;

	[Choice("Mod Mode (Restart Required)", new string[] { }, LabelLanguageId = "SubnauticaPets_OptModMode", Tooltip = "Adventure mod requires you to hunt down, scan and unlock blueprints and resources for Pets. Creative mod unlocks all Base Parts and Pets straight away.", TooltipLanguageId = "SubnauticaPets_TipModMode")]
	public ModMode ModMode;

	[Toggle("Disable Moonpool Collider (Restart Required)", LabelLanguageId = "SubnauticaPets_OptDisableMoonpoolCollider", Tooltip = "Check this to disable the collider that prevents Pets from falling into the Moonpool. For example, if you have issues with custom vehicles being blocked.", TooltipLanguageId = "SubnauticaPets_TipDisableMoonpoolCollider")]
	public bool DisableMoonpoolCollider;

	[Button("Credits", LabelLanguageId = "SubnauticaPets_BtnCredits")]
	public void ShowCredits(ButtonClickedEventArgs e)
	{
		InitAboutUi();
		_aboutGameObject.GetComponentInChildren<AboutCanvas>().Show();
	}

	private void InitAboutUi()
	{
		if ((Object)(object)_aboutGameObject == (Object)null)
		{
			_aboutGameObject = SubnauticaPetsPlugin.ModAssetUtils.GetPrefabInstanceFromAssetBundle("AboutCanvas.prefab", activeState: true);
		}
	}

	private void OnLoggingChanged(ToggleChangedEventArgs eventArgs)
	{
		SubnauticaPetsPlugin.ModDebugLog.SetDetailedLoggingState(((ConfigOptionEventArgs<bool>)(object)eventArgs).Value);
	}
}

using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.Utils;

internal static class UiUtils
{
	private const string ScrollViewObject = "ScrollView.prefab";

	internal const string CustomButtonTexture = "CustomButtonTexture.png";

	public static Button CreateButton(GameObject sourceUi, string sourceButtonName, string newButtonName, string newButtonTextKey, GameObject targetUi, Vector3 localPosition, bool isInteractable)
	{
		GameObject val = null;
		Transform[] componentsInChildren = sourceUi.GetComponentsInChildren<Transform>(true);
		foreach (Transform val2 in componentsInChildren)
		{
			if (((Object)val2).name == sourceButtonName && (((Component)val2).GetComponent<Button>()) != null)
			{
				val = ((Component)val2).gameObject;
				break;
			}
		}
		if ((val) == null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogError($"UiUtils: CreateButton can't find a Button in {sourceUi}");
			return null;
		}
		GameObject val3 = Object.Instantiate<GameObject>(val);
		((Object)val3).name = newButtonName;
		val3.transform.SetParent(targetUi.transform);
		val3.transform.localPosition = localPosition;
		val3.transform.localRotation = new Quaternion(0f, 0f, 0f, 0f);
		val3.transform.localScale = new Vector3(1f, 1f, 1f);
		val3.SetActive(false);
		TextMeshProUGUI componentInChildren = val3.GetComponentInChildren<TextMeshProUGUI>(true);
		if ((componentInChildren) != null)
		{
			TranslationLiveUpdate obj = ((Component)componentInChildren).gameObject.AddComponent<TranslationLiveUpdate>();
			obj.textComponent = componentInChildren;
			obj.translationKey = newButtonTextKey;
		}
		else
		{
			SubnauticaPetsPlugin.ModDebugLog.LogError("UiUtils: Couldn't find TextMeshProUGUI on " + ((Object)val3).name + "!");
		}
		((Selectable)val3.GetComponent<Button>()).interactable = isInteractable;
		val3.SetActive(true);
		return val3.GetComponent<Button>();
	}

	public static TMP_InputField CreateTextEntry(GameObject sourceUi, string sourceTextName, string newTextName, string tipTextKey, GameObject targetUi, Vector3 localPosition)
	{
		GameObject val = null;
		Transform[] componentsInChildren = sourceUi.GetComponentsInChildren<Transform>(true);
		foreach (Transform val2 in componentsInChildren)
		{
			if (((Object)val2).name == sourceTextName && (((Component)val2).GetComponent<uGUI_InputField>()) != null)
			{
				val = ((Component)val2).gameObject;
				break;
			}
		}
		if ((val) == null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug($"UiUtils: CreateButton can't find a TextEntry in {sourceUi}");
			return null;
		}
		GameObject obj = Object.Instantiate<GameObject>(val);
		((Object)obj).name = newTextName;
		obj.transform.SetParent(targetUi.transform);
		obj.transform.localPosition = localPosition;
		obj.transform.localRotation = new Quaternion(0f, 0f, 0f, 0f);
		obj.transform.localScale = new Vector3(1f, 1f, 1f);
		obj.SetActive(true);
		return obj.GetComponent<TMP_InputField>();
	}

	public static GameObject CreateLabel(GameObject sourceUi, string sourceLabelName, string newLabelName, string newLabelKey, GameObject targetUi, Vector3 localPosition)
	{
		GameObject val = null;
		Transform[] componentsInChildren = sourceUi.GetComponentsInChildren<Transform>(true);
		foreach (Transform val2 in componentsInChildren)
		{
			if (((Object)val2).name == sourceLabelName && (((Component)val2).GetComponent<TextMeshProUGUI>()) != null)
			{
				val = ((Component)val2).gameObject;
				break;
			}
		}
		if ((val) == null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug($"UiUtils: CreateButton can't find a TextEntry in {sourceUi}");
			return null;
		}
		GameObject val3 = Object.Instantiate<GameObject>(val);
		((Object)val3).name = newLabelName;
		val3.transform.SetParent(targetUi.transform);
		val3.transform.localPosition = localPosition;
		val3.transform.localRotation = new Quaternion(0f, 0f, 0f, 0f);
		val3.transform.localScale = new Vector3(1f, 1f, 1f);
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("UiUtils: Adding translation component on " + ((Object)val3).name + " using key " + newLabelKey);
		val3.SetActive(false);
		TextMeshProUGUI componentInChildren = val3.GetComponentInChildren<TextMeshProUGUI>(true);
		TranslationLiveUpdate obj = ((Component)componentInChildren).gameObject.AddComponent<TranslationLiveUpdate>();
		obj.textComponent = componentInChildren;
		obj.translationKey = newLabelKey;
		val3.SetActive(true);
		return val3;
	}

	public static void CreateScrollView(GameObject sourceUi, GameObject targetUi, string scrollViewName, Vector3 localPosition, Vector2 size, out GameObject scrollViewContent)
	{
		GameObject prefabInstanceFromAssetBundle = SubnauticaPetsPlugin.ModAssetUtils.GetPrefabInstanceFromAssetBundle("ScrollView.prefab", activeState: true);
		((Object)prefabInstanceFromAssetBundle).name = scrollViewName;
		prefabInstanceFromAssetBundle.transform.SetParent(targetUi.transform);
		prefabInstanceFromAssetBundle.transform.localPosition = localPosition;
		prefabInstanceFromAssetBundle.transform.localRotation = new Quaternion(0f, 0f, 0f, 0f);
		prefabInstanceFromAssetBundle.transform.localScale = new Vector3(1f, 1f, 1f);
		scrollViewContent = ((Component)prefabInstanceFromAssetBundle.GetComponent<ScrollRect>().content).gameObject;
	}
}

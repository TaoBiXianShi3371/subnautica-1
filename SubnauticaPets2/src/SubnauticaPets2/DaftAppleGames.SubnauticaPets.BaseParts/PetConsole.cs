using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DaftAppleGames.ModTools.Extensions;
using DaftAppleGames.SubnauticaPets.Pets;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.BaseParts;

internal class PetConsole : MonoBehaviour
{
	[Header("Settings")]
	[SerializeField]
	private GameObject activeScreen;

	[SerializeField]
	private GameObject inactiveScreen;

	[Header("UI Settings")]
	[SerializeField]
	private GameObject petsScrollViewContent;

	[SerializeField]
	private Button killAllButton;

	[SerializeField]
	private Button killAllConfirmButton;

	[SerializeField]
	private Button killButton;

	[SerializeField]
	private Button killConfirmButton;

	[SerializeField]
	private Button renameButton;

	[SerializeField]
	private Button syncButton;

	[SerializeField]
	private TMP_InputField petNameTextInput;

	[SerializeField]
	private TMP_Text versionText;

	[Header("Scroll View Settings")]
	[SerializeField]
	private GameObject alienRobotTemplate;

	[SerializeField]
	private GameObject caveCrawlerTemplate;

	[SerializeField]
	private GameObject bloodCrawlerTemplate;

	[SerializeField]
	private GameObject crabSquidTemplate;

	[SerializeField]
	private GameObject catTemplate;

	[SerializeField]
	private GameObject dogTemplate;

	[SerializeField]
	private GameObject rabbitTemplate;

	[SerializeField]
	private GameObject foxTemplate;

	[SerializeField]
	private GameObject sealTemplate;

	[SerializeField]
	private GameObject walrusTemplate;

	private readonly string _confirmButtonText = "";

	private FMOD_CustomEmitter _alertEmitter;

	private List<ConsoleScrollViewEntry> _allScrollViewEntries;

	private bool _hasPower = true;

	private bool _inKillCountdown;

	private bool _isConstructed;

	private int _numPetsManaged;

	private string _petNameText = "";

	private PowerConsumer _powerConsumer;

	private bool _powerStateReady;

	private FMOD_CustomEmitter _renameEmitter;

	private Pet _selectedPet;

	internal Base Base { get; set; }

	internal string BaseId
	{
		get
		{
			if ((Object)(object)Base != (Object)null)
			{
				return ((UniqueIdentifier)((Component)Base).GetComponent<PrefabIdentifier>()).Id;
			}
			return "NO BASE!";
		}
	}

	private void Awake()
	{
		_powerConsumer = ((Component)this).GetComponent<PowerConsumer>();
	}

	private void Start()
	{
		if (!((Object)(object)((Component)this).transform.parent == (Object)null))
		{
			UpdateVersionText();
			SetPetButtonsInteractable();
			SetEmitters();
			SetParentBaseObject();
			((MonoBehaviour)this).StartCoroutine(InitializePowerStateAsync());
		}
	}

	private void Update()
	{
		if (_powerStateReady)
		{
			bool flag = _powerConsumer.IsPowered();
			if (_hasPower != flag)
			{
				_hasPower = flag;
				ConstructedOrPowerStateChanged();
			}
		}
	}

	private IEnumerator InitializePowerStateAsync()
	{
		if ((_powerConsumer) == null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogError("PetConsole has no PowerConsumer component!");
			yield break;
		}
		while (((Behaviour)this).isActiveAndEnabled && (_powerConsumer.GetBaseComp()) == null)
		{
			yield return null;
		}
		if (((Behaviour)this).isActiveAndEnabled)
		{
			_hasPower = _powerConsumer.IsPowered();
			_powerStateReady = true;
			ConstructedOrPowerStateChanged();
		}
	}

	private void OnEnable()
	{
		((UnityEvent)renameButton.onClick).AddListener(new UnityAction(RenameButtonHandler));
		((UnityEvent)killButton.onClick).AddListener(new UnityAction(KillButtonHandler));
		((UnityEvent)killAllButton.onClick).AddListener(new UnityAction(KillAllButtonHandler));
		((UnityEvent)killConfirmButton.onClick).AddListener(new UnityAction(KillConfirmButtonHandler));
		((UnityEvent)killAllConfirmButton.onClick).AddListener(new UnityAction(KillAllConfirmButtonHandler));
		((UnityEvent)syncButton.onClick).AddListener(new UnityAction(UpdatePetList));
		((UnityEvent<string>)(object)petNameTextInput.onValueChanged).AddListener((UnityAction<string>)RenameTextChangedHandler);
		((MonoBehaviour)this).StartCoroutine(UpdatePetListAsync());
		SubnauticaPetsPlugin.PetSaver.PetListUpdatedEvent.AddListener(new UnityAction(UpdatePetList));
	}

	private void OnDisable()
	{
		((UnityEvent)renameButton.onClick).RemoveListener(new UnityAction(RenameButtonHandler));
		((UnityEvent)killButton.onClick).RemoveListener(new UnityAction(KillButtonHandler));
		((UnityEvent)killAllButton.onClick).RemoveListener(new UnityAction(KillAllButtonHandler));
		((UnityEvent)killConfirmButton.onClick).RemoveListener(new UnityAction(KillConfirmButtonHandler));
		((UnityEvent)killAllConfirmButton.onClick).RemoveListener(new UnityAction(KillAllConfirmButtonHandler));
		((UnityEvent)syncButton.onClick).RemoveListener(new UnityAction(UpdatePetList));
		((UnityEvent<string>)(object)petNameTextInput.onValueChanged).RemoveListener((UnityAction<string>)RenameTextChangedHandler);
		SubnauticaPetsPlugin.PetSaver.PetListUpdatedEvent.RemoveListener(new UnityAction(UpdatePetList));
	}

	private void SetEmitters()
	{
		GameObject gameObject = ((Component)((Component)this).gameObject.transform.Find("AlertEmitter")).gameObject;
		_alertEmitter = gameObject.GetComponent<FMOD_CustomEmitter>();
		GameObject gameObject2 = ((Component)((Component)this).gameObject.transform.Find("RenameEmitter")).gameObject;
		_renameEmitter = gameObject2.GetComponent<FMOD_CustomEmitter>();
	}

	private void UpdateVersionText()
	{
		versionText.text = "v2.13.0";
	}

	private void ConstructedOrPowerStateChanged()
	{
		activeScreen.SetActive(_isConstructed && _hasPower);
		inactiveScreen.SetActive(_isConstructed && !_hasPower);
	}

	internal void SetConstructedState(bool newState)
	{
		_isConstructed = newState;
		ConstructedOrPowerStateChanged();
	}

	private void SetParentBaseObject()
	{
		Base = ((Component)this).GetComponentInParent<Base>();
		if ((Base) != null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetConsole Start in Base: " + ((Object)((Component)Base).gameObject).name);
		}
		else
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetConsole Start: Base not found in parent!");
		}
	}

	private void SetPetButtonsInteractable()
	{
		((Selectable)renameButton).interactable = (Object)(object)_selectedPet != (Object)null && _petNameText.Length > 0 && !_inKillCountdown;
		((Selectable)killButton).interactable = (Object)(object)_selectedPet != (Object)null && !_inKillCountdown;
		((Selectable)killAllButton).interactable = !_inKillCountdown && _numPetsManaged > 0;
	}

	private void PlayAlert()
	{
		if ((_alertEmitter) == null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetConsole alert emitter is null!");
		}
		else
		{
			_alertEmitter.Play();
		}
	}

	private void PlayRename()
	{
		if ((_renameEmitter) == null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetConsole rename emitter is null!");
		}
		else
		{
			_renameEmitter.Play();
		}
	}

	internal void OnPetsChangedHandler()
	{
		UpdatePetList();
	}

	private void KillAllButtonHandler()
	{
		PlayAlert();
		((MonoBehaviour)this).StartCoroutine(CountDownButton(((Component)killAllConfirmButton).gameObject, ((Component)killAllButton).gameObject, 5));
	}

	private void KillAllConfirmButtonHandler()
	{
		_inKillCountdown = false;
		((Component)killAllConfirmButton).gameObject.SetActive(false);
		((Component)killAllButton).gameObject.SetActive(true);
		((TMP_Text)((Component)killAllConfirmButton).GetComponentInChildren<TextMeshProUGUI>()).text = _confirmButtonText;
		Pet[] array = SubnauticaPetsPlugin.PetSaver.PetList.ToArray();
		foreach (Pet pet in array)
		{
			if (IsPetInConsoleBase(pet))
			{
				pet.Kill();
			}
		}
		_selectedPet = null;
		SetPetButtonsInteractable();
	}

	private void KillConfirmButtonHandler()
	{
		_inKillCountdown = false;
		((Component)killConfirmButton).gameObject.SetActive(false);
		((Component)killButton).gameObject.SetActive(true);
		((TMP_Text)((Component)killConfirmButton).GetComponentInChildren<TextMeshProUGUI>()).text = _confirmButtonText;
		if ((Object)(object)_selectedPet != (Object)null)
		{
			_selectedPet.Kill();
			_selectedPet = null;
		}
		SetPetButtonsInteractable();
	}

	private void KillButtonHandler()
	{
		PlayAlert();
		((MonoBehaviour)this).StartCoroutine(CountDownButton(((Component)killConfirmButton).gameObject, ((Component)killButton).gameObject, 5));
	}

	private IEnumerator CleanupAsync(float delay)
	{
		yield return (object)new WaitForSeconds(delay);
		((Component)((Component)this).gameObject.transform.parent).gameObject.DestroyComponentsInChildren<PictureFrame>();
	}

	private void RenameButtonHandler()
	{
		if ((Object)(object)_selectedPet != (Object)null)
		{
			PlayRename();
			_selectedPet.PetName = _petNameText;
			SubnauticaPetsPlugin.PetSaver.ForceRefresh();
			_selectedPet = null;
			SetPetButtonsInteractable();
		}
	}

	private void RenameTextChangedHandler(string nameText)
	{
		_petNameText = nameText;
		SetPetButtonsInteractable();
	}

	private void PetSelectedProxy(Pet pet)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("Selected Pet Changed: " + pet.PetName);
		_selectedPet = pet;
		SetPetButtonsInteractable();
	}

	private IEnumerator UpdatePetListAsync()
	{
		while (((Behaviour)this).isActiveAndEnabled && ((Object)(object)SubnauticaPetsPlugin.PetSaver == (Object)null || SubnauticaPetsPlugin.PetSaver.PetList == null || (Base) == null))
		{
			yield return null;
		}
		if (((Behaviour)this).isActiveAndEnabled)
		{
			UpdatePetList();
		}
	}

	internal void UpdatePetList()
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("CreatePetList: Clearing existing buttons...");
		if (_allScrollViewEntries != null)
		{
			foreach (ConsoleScrollViewEntry allScrollViewEntry in _allScrollViewEntries)
			{
				Object.Destroy((Object)(object)((Component)allScrollViewEntry).gameObject);
			}
		}
		_allScrollViewEntries = new List<ConsoleScrollViewEntry>();
		int num = 0;
		if (SubnauticaPetsPlugin.PetSaver.PetList == null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetConsoleUi: The PetList is null, and cannot be sorted.");
			return;
		}
		List<Pet> list = SubnauticaPetsPlugin.PetSaver.PetList.OrderBy((Pet pet) => pet.PetName).ToList();
		SubnauticaPetsPlugin.ModDebugLog.LogDebug($"PetConsoleUi: Sorted list into {list.Count} pets.");
		foreach (Pet currPet in list)
		{
			if (!IsPetInConsoleBase(currPet))
			{
				continue;
			}
			GameObject scrollListInstance = GetScrollListInstance(currPet.TechType, currPet.PetNameString, num);
			if ((scrollListInstance) != null)
			{
				ConsoleScrollViewEntry scrollViewEntry = scrollListInstance.GetComponent<ConsoleScrollViewEntry>();
				((UnityEvent)scrollViewEntry.Button.onClick).AddListener((UnityAction)delegate
				{
					PetSelectedProxy(currPet);
				});
				((UnityEvent)scrollViewEntry.Button.onClick).AddListener((UnityAction)delegate
				{
					UpdateSelected(scrollViewEntry);
				});
				scrollListInstance.SetActive(true);
				_allScrollViewEntries.Add(scrollViewEntry);
				num++;
			}
		}
		_numPetsManaged = num;
		SetPetButtonsInteractable();
	}

	private bool IsPetInConsoleBase(Pet pet)
	{
		if ((pet) == null || (pet.Base) == null || (Base) == null)
		{
			return false;
		}
		if ((Object)(object)pet.Base == (Object)(object)Base)
		{
			return true;
		}
		string baseId = BaseId;
		if (baseId != "NO BASE!")
		{
			return baseId == pet.BaseId;
		}
		return false;
	}

	private GameObject GetScrollListInstance(TechType petTechType, string petName, int indexNum)
	{
		return GetScrollListInstance(petTechType.ToString(), petName, indexNum);
	}

	private GameObject GetScrollListInstance(string petType, string petName, int indexNum)
	{
		GameObject val = Object.Instantiate<GameObject>(GetScrollListTemplate(petType), petsScrollViewContent.transform);
		((TMP_Text)val.GetComponentInChildren<TextMeshProUGUI>(true)).SetText(petName, true);
		((Object)val).name = "ListButton" + indexNum + "-" + petName + "-" + petType;
		return val;
	}

	private GameObject GetScrollListTemplate(string petType)
	{
		switch (petType)
		{
		case "AlienRobotPet":
			return alienRobotTemplate;
		case "CaveCrawlerPet":
			return caveCrawlerTemplate;
		case "BloodCrawlerPet":
			return bloodCrawlerTemplate;
		case "CrabSquidPet":
			return crabSquidTemplate;
		case "CatPet":
			return catTemplate;
		case "DogPet":
			return dogTemplate;
		case "RabbitPet":
			return rabbitTemplate;
		case "FoxPet":
			return foxTemplate;
		case "SealPet":
			return sealTemplate;
		case "WalrusPet":
			return walrusTemplate;
		default:
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("GetScrollListTemplate: Unknown pet type: " + petType);
			return null;
		}
	}

	private void UpdateSelected(ConsoleScrollViewEntry selected)
	{
		foreach (ConsoleScrollViewEntry allScrollViewEntry in _allScrollViewEntries)
		{
			allScrollViewEntry.SetTextColor(Color.white);
		}
		selected.SetTextColor(Color.red);
	}

	private IEnumerator CountDownButton(GameObject objectToHide, GameObject objectToShow, int delayInSeconds)
	{
		_inKillCountdown = true;
		SetPetButtonsInteractable();
		objectToHide.SetActive(true);
		objectToShow.SetActive(false);
		TextMeshProUGUI countDownLabel = objectToHide.GetComponentInChildren<TextMeshProUGUI>();
		string labelText = ((TMP_Text)countDownLabel).text;
		for (int counter = delayInSeconds; counter > 0; counter--)
		{
			((TMP_Text)countDownLabel).text = $"{labelText} {counter}";
			yield return (object)new WaitForSeconds(1f);
		}
		((TMP_Text)countDownLabel).text = labelText;
		objectToHide.SetActive(false);
		objectToShow.SetActive(true);
		_inKillCountdown = false;
		SetPetButtonsInteractable();
	}
}

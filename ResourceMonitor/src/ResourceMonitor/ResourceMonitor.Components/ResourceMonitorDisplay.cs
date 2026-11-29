using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace ResourceMonitor.Components;

public class ResourceMonitorDisplay : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	private static readonly float WELCOME_ANIMATION_TIME = 8.5f;

	private static readonly float MAIN_SCREEN_ANIMATION_TIME = 1.2f;

	private static readonly int ITEMS_PER_PAGE = 12;

	private Dictionary<TechType, GameObject> trackedResourcesDisplayElements;

	private int currentPage = 1;

	private int maxPage = 1;

	private float idlePeriodLength = EntryPoint.SETTINGS.IdleTime;

	private float timeSinceLastInteraction = 0f;

	private bool isIdle = false;

	private float nextColorTransitionCurrentTime;

	private float transitionIdleTime;

	private Color currentColor = EntryPoint.SETTINGS.PossibleIdleColors[0];

	private Color nextColor = EntryPoint.SETTINGS.PossibleIdleColors[1];

	private bool isHovered = false;

	private bool isHoveredOutOfRange = false;

	private Animator animator;

	private GameObject blackCover;

	private GameObject welcomeScreen;

	private GameObject mainScreen;

	private GameObject mainScreensCover;

	private GameObject mainScreenItemGrid;

	private GameObject previousPageGameObject;

	private GameObject nextPageGameObject;

	private GameObject pageCounterGameObject;

	private Text pageCounterText;

	private GameObject idleScreen;

	private Image idleScreenTitleBackgroundImage;

	public ResourceMonitorLogic ResourceMonitorLogic { get; private set; }

	public GameObject CanvasGameObject { get; private set; }

	public void Setup(ResourceMonitorLogic rml)
	{
		if (!rml.IsBeingDeleted)
		{
			ResourceMonitorLogic = rml;
			trackedResourcesDisplayElements = new Dictionary<TechType, GameObject>();
			if (!FindAllComponents())
			{
				TurnDisplayOff();
				return;
			}
			CalculateNewColourTransitionTime();
			CalculateNewIdleTime();
			currentPage = 1;
			UpdatePaginator();
			((MonoBehaviour)this).StartCoroutine(FinalSetup());
		}
	}

	private IEnumerator FinalSetup()
	{
		((Behaviour)animator).enabled = true;
		welcomeScreen.SetActive(false);
		blackCover.SetActive(false);
		mainScreen.SetActive(false);
		animator.Play("Reset");
		yield return (object)new WaitForEndOfFrame();
		if (ResourceMonitorLogic.IsBeingDeleted)
		{
			yield break;
		}
		animator.Play("Welcome");
		if (ResourceMonitorLogic.IsBeingDeleted)
		{
			yield break;
		}
		yield return (object)new WaitForSeconds(WELCOME_ANIMATION_TIME);
		if (ResourceMonitorLogic.IsBeingDeleted)
		{
			yield break;
		}
		animator.Play("ShowMainScreen");
		DrawPage(1);
		if (!ResourceMonitorLogic.IsBeingDeleted)
		{
			yield return (object)new WaitForSeconds(MAIN_SCREEN_ANIMATION_TIME);
			if (!ResourceMonitorLogic.IsBeingDeleted)
			{
				welcomeScreen.SetActive(false);
				blackCover.SetActive(false);
				mainScreen.SetActive(true);
				((Behaviour)animator).enabled = false;
			}
		}
	}

	public void TurnDisplayOff()
	{
		((MonoBehaviour)this).StopCoroutine(FinalSetup());
		blackCover.SetActive(true);
		trackedResourcesDisplayElements.Clear();
		trackedResourcesDisplayElements = null;
	}

	public void ItemModified(TechType type, int newAmount)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (newAmount > 0 && trackedResourcesDisplayElements.ContainsKey(type))
		{
			trackedResourcesDisplayElements[type].GetComponentInChildren<Text>().text = "x" + newAmount;
		}
		else
		{
			DrawPage(currentPage);
		}
	}

	private void CalculateNewMaxPages()
	{
		maxPage = Mathf.CeilToInt((float)((ResourceMonitorLogic.TrackedResources.Count - 1) / ITEMS_PER_PAGE)) + 1;
		if (currentPage > maxPage)
		{
			currentPage = maxPage;
		}
	}

	public void ChangePageBy(int amount)
	{
		DrawPage(currentPage + amount);
	}

	private void DrawPage(int page)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		currentPage = page;
		if (currentPage <= 0)
		{
			currentPage = 1;
		}
		else if (currentPage > maxPage)
		{
			currentPage = maxPage;
		}
		int num = (currentPage - 1) * ITEMS_PER_PAGE;
		int num2 = num + ITEMS_PER_PAGE;
		if (num2 > ResourceMonitorLogic.TrackedResources.Count)
		{
			num2 = ResourceMonitorLogic.TrackedResources.Count;
		}
		ClearPage();
		for (int i = num; i < num2; i++)
		{
			KeyValuePair<TechType, TrackedResource> keyValuePair = ResourceMonitorLogic.TrackedResources.ElementAt(i);
			CreateAndAddItemDisplay(keyValuePair.Key, keyValuePair.Value.Amount);
		}
		UpdatePaginator();
	}

	private void UpdatePaginator()
	{
		CalculateNewMaxPages();
		pageCounterText.text = $"Page {currentPage} Of {maxPage}";
		previousPageGameObject.SetActive(currentPage != 1);
		nextPageGameObject.SetActive(currentPage != maxPage);
	}

	private void ClearPage()
	{
		for (int i = 0; i < mainScreenItemGrid.transform.childCount; i++)
		{
			Object.Destroy((Object)(object)((Component)mainScreenItemGrid.transform.GetChild(i)).gameObject);
		}
		if (trackedResourcesDisplayElements != null)
		{
			trackedResourcesDisplayElements.Clear();
		}
	}

	private void CreateAndAddItemDisplay(TechType type, int amount)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = Object.Instantiate<GameObject>(EntryPoint.RESOURCE_MONITOR_DISPLAY_ITEM_UI_PREFAB);
		val.transform.SetParent(mainScreenItemGrid.transform, false);
		val.GetComponentInChildren<Text>().text = "x" + amount;
		ItemButton itemButton = val.AddComponent<ItemButton>();
		itemButton.Type = type;
		itemButton.Amount = amount;
		itemButton.ResourceMonitorDisplay = this;
		uGUI_Icon val2 = ((Component)val.transform.Find("ItemHolder")).gameObject.AddComponent<uGUI_Icon>();
		val2.sprite = SpriteManager.Get(type);
		trackedResourcesDisplayElements.Add(type, val);
	}

	public void Update()
	{
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		if (!isIdle && timeSinceLastInteraction < idlePeriodLength)
		{
			timeSinceLastInteraction += Time.deltaTime;
		}
		if (EntryPoint.SETTINGS.EnableIdle && !isIdle && timeSinceLastInteraction >= idlePeriodLength)
		{
			EnterIdleScreen();
		}
		if (!isHovered && isHoveredOutOfRange && InIdleInteractionRange())
		{
			isHovered = true;
			ExitIdleScreen();
		}
		if (isHovered)
		{
			ResetIdleTimer();
		}
		if (!isIdle)
		{
			return;
		}
		if (nextColorTransitionCurrentTime >= transitionIdleTime)
		{
			nextColorTransitionCurrentTime = 0f;
			for (int i = 0; i < EntryPoint.SETTINGS.PossibleIdleColors.Count; i++)
			{
				if (EntryPoint.SETTINGS.PossibleIdleColors[i] == nextColor)
				{
					i++;
					currentColor = nextColor;
					if (i >= EntryPoint.SETTINGS.PossibleIdleColors.Count)
					{
						i = 0;
					}
					nextColor = EntryPoint.SETTINGS.PossibleIdleColors[i];
					CalculateNewColourTransitionTime();
				}
			}
		}
		nextColorTransitionCurrentTime += Time.deltaTime;
		((Graphic)idleScreenTitleBackgroundImage).color = Color.Lerp(currentColor, nextColor, nextColorTransitionCurrentTime / transitionIdleTime);
	}

	private bool InIdleInteractionRange()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return Mathf.Abs(Vector3.Distance(((Component)this).gameObject.transform.position, ((Component)Player.main).transform.position)) <= EntryPoint.SETTINGS.MaxInteractionIdlePageDistance;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (isIdle && InIdleInteractionRange())
		{
			ExitIdleScreen();
		}
		if (!isIdle)
		{
			ResetIdleTimer();
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		isHoveredOutOfRange = true;
		if (InIdleInteractionRange())
		{
			isHovered = true;
		}
		if (isIdle && InIdleInteractionRange())
		{
			ExitIdleScreen();
		}
		if (!isIdle)
		{
			ResetIdleTimer();
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		isHoveredOutOfRange = false;
		isHovered = false;
		if (isIdle && InIdleInteractionRange())
		{
			ExitIdleScreen();
		}
		if (!isIdle)
		{
			ResetIdleTimer();
		}
	}

	private void EnterIdleScreen()
	{
		isIdle = true;
		mainScreen.SetActive(false);
		idleScreen.SetActive(true);
	}

	private void ExitIdleScreen()
	{
		isIdle = false;
		ResetIdleTimer();
		CalculateNewIdleTime();
		mainScreen.SetActive(true);
		idleScreen.SetActive(false);
	}

	private void CalculateNewIdleTime()
	{
		idlePeriodLength = EntryPoint.SETTINGS.IdleTime + Random.Range(EntryPoint.SETTINGS.IdleTimeRandomnessLowBound, EntryPoint.SETTINGS.IdleTimeRandomnessHighBound);
	}

	public void ResetIdleTimer()
	{
		timeSinceLastInteraction = 0f;
	}

	private void CalculateNewColourTransitionTime()
	{
		transitionIdleTime = EntryPoint.SETTINGS.IdleScreenColorTransitionTime + Random.Range(EntryPoint.SETTINGS.IdleScreenColorTransitionRandomnessLowBound, EntryPoint.SETTINGS.IdleScreenColorTransitionRandomnessHighBound);
	}

	public void OnApplicationQuit()
	{
		((MonoBehaviour)this).StopAllCoroutines();
	}

	private bool FindAllComponents()
	{
		Canvas componentInChildren = ((Component)this).gameObject.GetComponentInChildren<Canvas>();
		CanvasGameObject = (((Object)(object)componentInChildren != (Object)null) ? ((Component)componentInChildren).gameObject : null);
		if ((Object)(object)CanvasGameObject == (Object)null)
		{
			Console.WriteLine("[ResourceMonitor] Canvas not found.");
			return false;
		}
		animator = CanvasGameObject.GetComponent<Animator>();
		if ((Object)(object)animator == (Object)null)
		{
			Console.WriteLine("[ResourceMonitor] Animator not found.");
			return false;
		}
		GameObject val = Radical.FindChild(CanvasGameObject, "BlackCover");
		blackCover = (((Object)(object)val != (Object)null) ? val.gameObject : null);
		if ((Object)(object)blackCover == (Object)null)
		{
			Console.WriteLine("[ResourceMonitor] BlackCover not found.");
			return false;
		}
		Transform val2 = CanvasGameObject.transform.Find("Screens");
		GameObject val3 = (((Object)(object)val2 != (Object)null) ? ((Component)val2).gameObject : null);
		if ((Object)(object)val3 == (Object)null)
		{
			Console.WriteLine("[ResourceMonitor] Screen Holder Gameobject not found.");
			return false;
		}
		GameObject val4 = Radical.FindChild(val3, "WelcomeScreen");
		welcomeScreen = (((Object)(object)val4 != (Object)null) ? val4.gameObject : null);
		if ((Object)(object)welcomeScreen == (Object)null)
		{
			Console.WriteLine("[ResourceMonitor] Screen: WelcomeScreen not found.");
			return false;
		}
		GameObject val5 = Radical.FindChild(val3, "MainScreen");
		mainScreen = (((Object)(object)val5 != (Object)null) ? val5.gameObject : null);
		if ((Object)(object)mainScreen == (Object)null)
		{
			Console.WriteLine("[ResourceMonitor] Screen: MainScreen not found.");
			return false;
		}
		GameObject val6 = Radical.FindChild(mainScreen, "BlackCover");
		mainScreensCover = (((Object)(object)val6 != (Object)null) ? val6.gameObject : null);
		if ((Object)(object)mainScreensCover == (Object)null)
		{
			Console.WriteLine("[ResourceMonitor] Screen: MainScreen Cover not found.");
			return false;
		}
		GameObject val7 = Radical.FindChild(mainScreen, "ActualScreen");
		GameObject val8 = (((Object)(object)val7 != (Object)null) ? val7.gameObject : null);
		if ((Object)(object)val8 == (Object)null)
		{
			Console.WriteLine("[ResourceMonitor] Screen: Actual Main Screen not found.");
			return false;
		}
		GameObject val9 = Radical.FindChild(val8, "MainGrid");
		mainScreenItemGrid = (((Object)(object)val9 != (Object)null) ? val9.gameObject : null);
		if ((Object)(object)mainScreenItemGrid == (Object)null)
		{
			Console.WriteLine("[ResourceMonitor] Screen: Main Screen Item Grid not found.");
			return false;
		}
		GameObject val10 = Radical.FindChild(val8, "Paginator");
		GameObject val11 = (((Object)(object)val10 != (Object)null) ? val10.gameObject : null);
		if ((Object)(object)val11 == (Object)null)
		{
			Console.WriteLine("[ResourceMonitor] Screen: Paginator not found.");
			return false;
		}
		GameObject val12 = Radical.FindChild(val11, "PreviousPage");
		previousPageGameObject = (((Object)(object)val12 != (Object)null) ? val12.gameObject : null);
		if ((Object)(object)previousPageGameObject == (Object)null)
		{
			Console.WriteLine("[ResourceMonitor] Screen: Previous Page GameObject not found.");
			return false;
		}
		PaginatorButton paginatorButton = previousPageGameObject.AddComponent<PaginatorButton>();
		paginatorButton.ResourceMonitorDisplay = this;
		paginatorButton.AmountToChangePageBy = -1;
		GameObject val13 = Radical.FindChild(val11, "NextPage");
		nextPageGameObject = (((Object)(object)val13 != (Object)null) ? val13.gameObject : null);
		if ((Object)(object)nextPageGameObject == (Object)null)
		{
			Console.WriteLine("[ResourceMonitor] Screen: Next Page GameObject not found.");
			return false;
		}
		PaginatorButton paginatorButton2 = nextPageGameObject.AddComponent<PaginatorButton>();
		paginatorButton2.ResourceMonitorDisplay = this;
		paginatorButton2.AmountToChangePageBy = 1;
		GameObject val14 = Radical.FindChild(val11, "PageCounter");
		pageCounterGameObject = (((Object)(object)val14 != (Object)null) ? val14.gameObject : null);
		if ((Object)(object)pageCounterGameObject == (Object)null)
		{
			Console.WriteLine("[ResourceMonitor] Screen: Page Counter GameObject not found.");
			return false;
		}
		pageCounterText = pageCounterGameObject.GetComponent<Text>();
		if ((Object)(object)pageCounterText == (Object)null)
		{
			Console.WriteLine("[ResourceMonitor] Screen: Page Counter Text not found.");
			return false;
		}
		GameObject val15 = Radical.FindChild(val3, "IdleScreen");
		idleScreen = (((Object)(object)val15 != (Object)null) ? val15.gameObject : null);
		if ((Object)(object)idleScreen == (Object)null)
		{
			Console.WriteLine("[ResourceMonitor] Screen: IdleScreen not found.");
			return false;
		}
		GameObject val16 = Radical.FindChild(idleScreen, "AlterraTitleBackground");
		GameObject val17 = (((Object)(object)val16 != (Object)null) ? val16.gameObject : null);
		if ((Object)(object)val17 == (Object)null)
		{
			Console.WriteLine("[ResourceMonitor] Screen: IdleScreen Background not found.");
			return false;
		}
		idleScreenTitleBackgroundImage = val17.GetComponent<Image>();
		if ((Object)(object)val17 == (Object)null)
		{
			Console.WriteLine("[ResourceMonitor] Screen: IdleScreen Background Image not found.");
			return false;
		}
		return true;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using TMPro;
using UWE;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SubnauticaMap;

public class Controller : MonoBehaviour
{
	[Flags]
	private enum SavingState
	{
		MapIcons = 1,
		Notes = 2
	}

	private static Settings settings = new Settings();

	private bool isStarted;

	private Dictionary<string, PingMapIcon> pingMapIconList = new Dictionary<string, PingMapIcon>();

	private Dictionary<MapRoomFunctionality, MapRoomMapIcon> mapRoomMapIconList = new Dictionary<MapRoomFunctionality, MapRoomMapIcon>();

	private Dictionary<GameObject, List<TechType>> availableTechTypes = new Dictionary<GameObject, List<TechType>>();

	private Dictionary<TechType, Dictionary<string, TechMapIcon>> techMapIconList = new Dictionary<TechType, Dictionary<string, TechMapIcon>>();

	public TechType[] techMapIconsType;

	public List<Note> notesList;

	private GameObject prefabMapSwitcher;

	private GameObject prefabMapSwitchPanel;

	private GameObject prefabMapSwitchItem;

	private GameObject prefabMapContainer;

	private GameObject prefabScanPanel;

	private GameObject prefabScanPanelItem;

	private GameObject prefabToogleMap;

	private GameObject prefabCoord;

	private GameObject prefabNoteForm;

	private RectTransform scanPanel;

	private RectTransform scanList;

	private GameObject mapContainer;

	private ScrollRect scrollView;

	private GameObject iconsContainer;

	private GameObject backgroundContainer;

	private GameObject notesContainer;

	private GameObject playerIconGO;

	private Image playerImage;

	private RawImage mapImage;

	private Button toggleMap;

	private Text coord;

	private Button mapSwitcher;

	private RectTransform mapSwitchPanel;

	private GameObject noteForm;

	private int worldSize;

	private int mapSize;

	private int mapMinSize;

	private int mapMaxSize;

	private float mapScale;

	private AssetBundle assets;

	private Texture2D brush;

	private Material materialFogdecal;

	private Material materialMapColored;

	public Sprite[] allSprites;

	private Vector3 lastPositionForCheck;

	private bool pingsHided;

	private Map currentMap;

	public Map lastDefaultMap;

	private static List<Object> destroyOnUnload = new List<Object>();

	private string debugMessage1;

	private string debugMessage2;

	private SavingState inSaving;

	private static FieldInfo fieldLastRaycast = typeof(CursorManager).GetField("lastRaycast", BindingFlags.Static | BindingFlags.NonPublic);

	private static FieldInfo fieldInput = typeof(GameInput).GetField("input", BindingFlags.Static | BindingFlags.NonPublic);

	private float nitroxSaveTimer;

	public static Settings Settings => settings;

	public static Controller Instance { get; private set; }

	public AssetBundle Assets => assets;

	public Map CurrentMap => currentMap;

	public static void Load()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Unload();
		settings.Load();
		settings.revealingDistance = Mathf.Clamp(settings.revealingDistance, 0, 200);
		destroyOnUnload.Add((Object)(object)((Component)new GameObject("SubnauticaMap.Controller").AddComponent<Controller>()).gameObject);
		Logger.Write("Loaded");
		GameInput.SetBinding((GameInput.Device)0, (GameInput.Button)34, (GameInput.BindingSet)0, "UpArrow");
		GameInput.SetBinding((GameInput.Device)0, (GameInput.Button)35, (GameInput.BindingSet)0, "DownArrow");
		Lang.LoadLanguageFile("English");
		if ("English" != Language.main.GetCurrentLanguage())
		{
			Lang.LoadLanguageFile(Language.main.GetCurrentLanguage());
		}
	}

	public static void Unload()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		while (destroyOnUnload.Count > 0)
		{
			Object.DestroyImmediate(destroyOnUnload[0]);
			destroyOnUnload.RemoveAt(0);
		}
		if ((((Object)(object)uGUI_PDA.main) != null))
		{
			uGUI_PingTab val = (uGUI_PingTab)uGUI_PDA.main.GetTab((PDATab)3);
			if ((((Object)(object)val) != null))
			{
				val.content = ((Component)((Component)val).transform.Find("Content")).gameObject.GetComponent<CanvasGroup>();
			}
		}
	}

	private void Awake()
	{
		Instance = this;
	}

	private IEnumerator Start()
	{
		yield return (object)new WaitForSeconds(1f);
		while (!uGUI.isInitialized || WaitScreen.IsWaiting)
		{
			yield return null;
		}
		try
		{
			Run();
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
			Logger.Show(Language.main.Get("SM.TheModCannotBeStarted"));
			Unload();
		}
	}

	private void OnDestroy()
	{
		Map.All().Clear();
		Fogmap.Release();
		Fogmap.All().Clear();
		Logger.Write("Destroyed");
	}

	private void OnApplicationQuit()
	{
		if (Mod.Nitrox)
		{
			OnSave();
		}
	}

	public void OnSave()
	{
		if (isStarted)
		{
			if (inSaving != 0 || Fogmap.All().Any((Fogmap x) => x.inSaving))
			{
				Logger.Print("Unable to make a new save while saving is in progress");
				return;
			}
			inSaving = SavingState.MapIcons | SavingState.Notes;
			Fogmap.SaveAll();
			SaveMapIcons();
			SaveNotes();
			Logger.Write("Save");
		}
	}

	private void LoadAssetBundle()
	{
		assets = (from x in Resources.FindObjectsOfTypeAll<AssetBundle>()
			where ((Object)x).name == "subnauticamap"
			select x).FirstOrDefault();
		if ((Object)(object)assets == (Object)null)
		{
			assets = AssetBundle.LoadFromFile(Path.Combine(Mod.Dir, "subnauticamap"));
		}
		if ((Object)(object)assets == (Object)null)
		{
			Logger.Write("Failed to load assets");
		}
	}

	private void LoadAssets()
	{
		materialMapColored = assets.LoadAsset<Material>("MapColored");
		materialFogdecal = assets.LoadAsset<Material>("Fogdecal");
		prefabMapSwitcher = assets.LoadAsset<GameObject>("MapSwitcher");
		prefabMapSwitchPanel = assets.LoadAsset<GameObject>("MapSwitchPanel");
		prefabMapSwitchItem = assets.LoadAsset<GameObject>("MapSwitchItem");
		prefabCoord = assets.LoadAsset<GameObject>("Coord");
		prefabToogleMap = assets.LoadAsset<GameObject>("ToggleMap");
		prefabMapContainer = assets.LoadAsset<GameObject>("MapContainer");
		prefabScanPanel = assets.LoadAsset<GameObject>("ScanPanel");
		prefabScanPanelItem = assets.LoadAsset<GameObject>("ScanPanelItem");
		prefabNoteForm = assets.LoadAsset<GameObject>("NoteFormTMP");
		allSprites = assets.LoadAllAssets<Sprite>();
		brush = assets.LoadAsset<Texture2D>("brush");
	}

	public void OnOpenPDA()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		PDA pDA = Player.main.GetPDA();
		if ((((Object)(object)pDA) != null) && (int)pDA.ui.currentTabType == 3 && mapContainer.activeSelf)
		{
			Container.IsDirty = true;
		}
	}

	public bool MapIsOpened()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		PDA pDA = Player.main.GetPDA();
		if ((((Object)(object)pDA) != null) && (int)pDA.state == 0 && (int)pDA.ui.currentTabType == 3 && mapContainer.activeSelf)
		{
			return true;
		}
		return false;
	}

	public bool PingIsOpened()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		PDA pDA = Player.main.GetPDA();
		if ((((Object)(object)pDA) != null) && (int)pDA.state == 0 && (int)pDA.ui.currentTabType == 3 && !mapContainer.activeSelf)
		{
			return true;
		}
		return false;
	}

	public void UpdateOnVisible()
	{
		Map.CheckBiome(autoSwitchMap: true);
		UpdateIcons();
		RefreshFog();
		CheckFogmapTexture();
	}

	private void Update()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Invalid comparison between Unknown and I4
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Invalid comparison between Unknown and I4
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Invalid comparison between Unknown and I4
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Invalid comparison between Unknown and I4
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Invalid comparison between Unknown and I4
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Invalid comparison between Unknown and I4
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_080b: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_075a: Invalid comparison between Unknown and I4
		//IL_0824: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0849: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Unknown result type (might be due to invalid IL or missing references)
		//IL_0879: Unknown result type (might be due to invalid IL or missing references)
		//IL_087e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0883: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07aa: Invalid comparison between Unknown and I4
		if (!isStarted || uGUI.isIntro || LaunchRocket.isLaunching || Player.main == null)
		{
			return;
		}
		if (Mod.Nitrox)
		{
			nitroxSaveTimer += Time.deltaTime;
			if (nitroxSaveTimer > 300f)
			{
				nitroxSaveTimer = 0f;
				OnSave();
			}
		}
		GameInputSystem val = (GameInputSystem)fieldInput.GetValue(false);
		RaycastResult val2 = (RaycastResult)fieldLastRaycast.GetValue(null);
		MapRoomCamera camera = (uGUI_CameraDrone.main != null) ? uGUI_CameraDrone.main.GetCamera() : null;
		Vector3 val3;
		if ((Object)(object)camera != (Object)null)
		{
			val3 = ((Component)camera).transform.position - lastPositionForCheck;
			if (val3.sqrMagnitude > 100f)
			{
				Map.CheckBiome(autoSwitchMap: true);
				UpdateFogCameraDrone(((Component)camera).transform.position);
			}
			return;
		}
		if (currentMap != null)
		{
			val3 = ((Component)Player.main).transform.position - lastPositionForCheck;
			if (val3.sqrMagnitude > 100f)
			{
				lastPositionForCheck = ((Component)Player.main).transform.position;
				Map.CheckBiome(autoSwitchMap: true);
				UpdateFog();
				SystemExtensions.ForEach<TechType>((IEnumerable<TechType>)techMapIconsType, (Action<TechType>)delegate(TechType x)
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					ScanResources(x);
				});
			}
		}
		if (Settings.showCoordinates && mapContainer.activeSelf && val2.isValid && val2.gameObject.transform.IsChildOf(mapContainer.transform))
		{
			Vector2 val4 = default(Vector2);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(scrollView.content, (Vector2)(Input.mousePosition), val2.module.eventCamera, out val4);
			if (CurrentMap != null && CurrentMap.mapId == "default_biome")
			{
				Vector2 val5 = val4 * mapScale;
				// LargeWorld.GetBiome returns null for positions outside the streamed
				// world (and before the world is mounted). Dereferencing it threw a
				// NullReferenceException every frame while the cursor rested on the map.
				string biome = LargeWorld.main.GetBiome(new Vector3(val5.x, 0f, val5.y));
				coord.text = (biome != null ? Language.main.Get(biome.ToUpper()) : null) ?? "";
			}
			else
			{
				Vector2 val6 = SystemExtensions.XZ(((Component)Player.main).transform.position);
				Vector2 val7 = val4 * mapScale;
				coord.text = string.Format("{0} ({1}, {2})  {3} ({4}, {5})", Language.main.Get("SM.You"), Mathf.RoundToInt(val6.x), Mathf.RoundToInt(val6.y), Language.main.Get("SM.Map"), Mathf.RoundToInt(val7.x), Mathf.RoundToInt(val7.y));
			}
		}
		Vector2 val8 = (Settings.disableArrows ? Vector2.zero : val.GetVector2((GameInput.Button)45));
		if (((Component)mapSwitchPanel).gameObject.activeSelf && ((Input.anyKeyDown && !Input.GetKeyDown((KeyCode)330) && !Input.GetKeyDown((KeyCode)333) && val2.isValid && !val2.gameObject.transform.IsChildOf(((Component)mapSwitchPanel).transform) && !val2.gameObject.transform.IsChildOf(((Component)mapSwitcher).transform)) || val.GetVector2((GameInput.Button)34) != Vector2.zero || val8 != Vector2.zero))
		{
			((Component)mapSwitchPanel).gameObject.SetActive(false);
		}
		PDA pDA = Player.main.GetPDA();
		uGUI_PingTab val9 = (pDA != null) ? (pDA.ui.GetTab((PDATab)3) as uGUI_PingTab) : null;
		if (!(((Object)(object)pDA) != null) || !(((Object)(object)mapContainer) != null) || !(((Object)(object)val9) != null) || (int)pDA.state == 3 || (int)pDA.state == 2 || (int)pDA.ui.currentTabType == 7 || (!pDA.isOpen && !UWE.Utils.lockCursor) || ((Component)IngameMenu.main).gameObject.activeInHierarchy)
		{
			return;
		}
		if (val.ControllerEnabled && pDA.isOpen && mapContainer.activeSelf && currentMap != null && (Object)(object)mapSwitchPanel != (Object)null)
		{
			if (Input.GetKeyDown((KeyCode)333))
			{
				((Component)mapSwitchPanel).gameObject.SetActive(true);
				Button[] componentsInChildren = ((Component)mapSwitchPanel).GetComponentsInChildren<Button>();
				List<Map> list = Map.All();
				int num = list.FindIndex((Map x) => x == currentMap);
				num = (int)Mathf.Repeat((float)(num - 1), (float)list.Count);
				((UnityEvent)componentsInChildren[num].onClick).Invoke();
				((Selectable)componentsInChildren[num]).Select();
			}
			else if (Input.GetKeyDown((KeyCode)330))
			{
				((Component)mapSwitchPanel).gameObject.SetActive(true);
				Button[] componentsInChildren2 = ((Component)mapSwitchPanel).GetComponentsInChildren<Button>();
				List<Map> list2 = Map.All();
				int num2 = list2.FindIndex((Map x) => x == currentMap);
				num2 = (int)Mathf.Repeat((float)(num2 + 1), (float)list2.Count);
				((UnityEvent)componentsInChildren2[num2].onClick).Invoke();
				((Selectable)componentsInChildren2[num2]).Select();
			}
		}
		bool flag = Input.GetKeyDown(Settings.hidePingsKeybinding);
		bool flag2 = Input.GetKeyDown(Settings.mapKeybinding);
		bool flag3 = Input.GetKeyDown(Settings.pingKeybinding);
		if (pDA.isOpen && (int)pDA.ui.currentTabType == 3 && mapContainer.activeSelf && noteForm.activeSelf)
		{
			flag2 = false;
			flag3 = false;
			flag = false;
		}
		if (!flag2 && !flag3 && val.ControllerEnabled && pDA.isOpen && (int)pDA.ui.currentTabType == 3)
		{
			flag2 = Input.GetKeyDown((KeyCode)332) && !mapContainer.activeSelf;
			flag3 = Input.GetKeyDown((KeyCode)332) && mapContainer.activeSelf;
		}
		if (flag)
		{
			pingsHided = !pingsHided;
			Container.IsDirty = true;
		}
		float num3 = ((Input.mouseScrollDelta.y != 0f) ? Input.mouseScrollDelta.y : (val.ControllerEnabled ? val.GetVector2((GameInput.Button)47).y : 0f));
		if (num3 != 0f && ((val2.isValid && (val2.gameObject.transform.IsChildOf((Transform)(object)scanPanel) || val2.gameObject.transform.IsChildOf(iconsContainer.transform))) || !mapContainer.gameObject.activeSelf))
		{
			num3 = 0f;
		}
		if (!flag2 && !flag3 && num3 != 1f && num3 != -1f && val8 == Vector2.zero)
		{
			return;
		}
		if (flag2 || flag3)
		{
			GameObject gameObject = ((Component)((Component)val9).transform.Find("Content")).gameObject;
			CanvasGroup val10 = (flag2 ? mapContainer.GetComponent<CanvasGroup>() : gameObject.GetComponent<CanvasGroup>());
			if ((int)pDA.state == 1)
			{
				pDA.Open((PDATab)3, (Transform)null, (PDA.OnClose)null);
			}
			else if ((int)pDA.ui.currentTabType != 3)
			{
				pDA.ui.OpenTab((PDATab)3);
			}
			else if (!((Component)val10).gameObject.activeSelf)
			{
				((UnityEvent)toggleMap.onClick).Invoke();
			}
			else
			{
				pDA.Close();
			}
			if ((Object)(object)val9.content != (Object)(object)val10 && (int)pDA.state != 3)
			{
				((UnityEvent)toggleMap.onClick).Invoke();
			}
		}
		if (pDA.isOpen && mapContainer.activeSelf)
		{
			if (num3 != 0f)
			{
				Zoom(num3, val.ControllerEnabled && val.GetVector2((GameInput.Button)47).y != 0f);
			}
			if (val8 != Vector2.zero)
			{
				scrollView.normalizedPosition = SystemExtensions.Clamp(scrollView.normalizedPosition + val8 * 0.05f * Mathf.Lerp(1f, 0.25f, (scrollView.content.sizeDelta.x - (float)mapMinSize) / (float)(mapMaxSize - mapMinSize)), Vector2.zero, Vector2.one);
			}
		}
	}

	private void Zoom(float scroll, bool controller)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = Vector2.one * ((!controller) ? 500f : 50f);
		scrollView.content.sizeDelta = SystemExtensions.Clamp(scrollView.content.sizeDelta + ((scroll > 0f) ? val : (-val)), Vector2.one * (float)mapMinSize, Vector2.one * (float)mapMaxSize);
		scrollView.normalizedPosition = SystemExtensions.Clamp(scrollView.normalizedPosition, Vector2.zero, Vector2.one);
		mapScale = (float)worldSize / scrollView.content.sizeDelta.x;
		UpdateIcons();
	}

	public void RefreshFog()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (!isStarted)
		{
			return;
		}
		UpdateFog();
		Fogmap fogmap = (from x in Fogmap.All()
			where x.id == "world"
			select x).FirstOrDefault();
		foreach (MapRoomMapIcon value in mapRoomMapIconList.Values)
		{
			PaintFog(fogmap, brush, ((Component)value.room).transform.position, value.room.GetScanRange());
		}
	}

	private void UpdateFog()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		float num = settings.revealingDistance;
		num = ((!Map.BiomeIsCave(Player.main.GetBiomeString())) ? (num * Mathf.Lerp(0.5f, 1f, DayNightCycle.main.GetLightScalar())) : (num * 0.75f));
		foreach (Fogmap item in Fogmap.All())
		{
			if (item.isActive)
			{
				PaintFog(item, brush, ((Component)Player.main).transform.position, num);
			}
		}
		if (MapIsOpened())
		{
			playerIconGO.transform.localPosition = (Vector2)(SystemExtensions.XZ(((Component)Player.main).transform.position) / mapScale);
		}
	}

	private void UpdateFogCameraDrone(Vector3 pos)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		float brushSize = (float)settings.revealingDistance * Mathf.Lerp(0.5f, 1f, DayNightCycle.main.GetLightScalar());
		foreach (Fogmap item in Fogmap.All())
		{
			if (item.isActive)
			{
				PaintFog(item, brush, pos, brushSize);
			}
		}
	}

	private void PaintFog(Fogmap fogmap, Texture2D brush, Vector3 pos, float brushSize)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		if (fogmap == null || (Object)(object)fogmap.rt == (Object)null)
		{
			return;
		}
		Vector2 val = SystemExtensions.XZ(pos);
		RenderTexture rt = fogmap.rt;
		int width = ((Texture)rt).width;
		float num = (float)mapSize / brushSize;
		int num2 = Mathf.RoundToInt((float)width * num);
		float num3 = (float)worldSize / (float)width;
		materialFogdecal.SetTexture("_RT", (Texture)(object)rt);
		materialFogdecal.SetFloat("_Scale", (float)mapSize / brushSize);
		materialFogdecal.SetVector("_DepthUV", (Vector4)((new Vector2(val.x, val.y) - Vector2.one * brushSize + Vector2.one * ((float)worldSize / 2f)) / (float)worldSize));
		if ((Object)(object)fogmap.depth == (Object)null)
		{
			Map map = (from x in Map.All()
				where x.fogmap == fogmap
				select x).First();
			materialFogdecal.SetInt("_Flat", 1);
			materialFogdecal.SetTexture("_TextureDepth", (Texture)(object)map.main);
		}
		else
		{
			materialFogdecal.SetInt("_Flat", 0);
			materialFogdecal.SetTexture("_TextureDepth", (Texture)(object)fogmap.depth);
			materialFogdecal.SetFloat("_YPosNormalized", 1f - Mathf.Clamp01(Mathf.Abs(pos.y - 150f) / 750f));
			materialFogdecal.SetFloat("_YOffset", 0.1f * Mathf.Lerp(0.5f, 1f, DayNightCycle.main.GetLightScalar()));
		}
		val.x = Mathf.Round((val.x / num3 + (float)(width / 2)) * num - (float)(width / 2));
		val.y = Mathf.Round(((float)width - (val.y / num3 + (float)(width / 2))) * num - (float)(width / 2));
		RenderTexture.active = rt;
		GL.PushMatrix();
		GL.LoadPixelMatrix(0f, (float)num2, (float)num2, 0f);
		Graphics.DrawTexture(new Rect(val.x, val.y, (float)width, (float)width), (Texture)(object)brush, materialFogdecal);
		GL.PopMatrix();
		RenderTexture.active = null;
	}

	public void AlignToPlayer()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = SystemExtensions.XZ(((Component)Player.main).transform.position);
		scrollView.normalizedPosition = new Vector2((val.x + (float)worldSize * 0.5f) / (float)worldSize, (val.y + (float)worldSize * 0.5f) / (float)worldSize);
	}

	private void Run()
	{
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Expected O, but got Unknown
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Expected O, but got Unknown
		//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_076e: Expected O, but got Unknown
		//IL_0771: Unknown result type (might be due to invalid IL or missing references)
		PDA pDA = Player.main.GetPDA();
		if (!(((Object)(object)pDA) != null))
		{
			return;
		}
		uGUI_OptionsPanel val = (from x in ((Component)IngameMenu.main).GetComponentsInChildren<uGUI_OptionsPanel>(true)
			where ((Object)x).name == "Options"
			select x).FirstOrDefault();
		if ((((Object)(object)val) != null))
		{
			Options item = ((Component)val).gameObject.GetComponent<Options>() ?? ((Component)val).gameObject.AddComponent<Options>();
			destroyOnUnload.Add((Object)(object)item);
		}
		pDA.Open((PDATab)(-1), (Transform)null, (PDA.OnClose)null);
		uGUI_PingTab pingTab = default(uGUI_PingTab);
		ref uGUI_PingTab reference = ref pingTab;
		uGUI_PDATab tab = pDA.ui.GetTab((PDATab)3);
		reference = (uGUI_PingTab)(object)((tab is uGUI_PingTab) ? tab : null);
		pDA.Close();
		UWE.Utils.lockCursor = true;
		if (!(((Object)(object)pingTab) != null))
		{
			return;
		}
		LoadAssetBundle();
		LoadAssets();
		GameObject pingContainer = ((Component)((Component)pingTab).transform.Find("Content")).gameObject;
		pingContainer.SetActive(false);
		mapContainer = Object.Instantiate<GameObject>(prefabMapContainer);
		mapContainer.AddComponent<CanvasGroup>();
		destroyOnUnload.Add((Object)(object)mapContainer);
		mapContainer.transform.SetParent(((Component)pingTab).transform, false);
		RectTransformExtensions.SetVisible(mapContainer.GetComponent<CanvasGroup>(), false);
		mapContainer.SetActive(true);
		mapContainer.AddComponent<Container>().controller = this;
		pingTab.content = mapContainer.GetComponent<CanvasGroup>();
		TextMeshProUGUI component = Object.Instantiate<GameObject>(((Component)pingTab.pingManagerLabel).gameObject).GetComponent<TextMeshProUGUI>();
		((TMP_Text)component).text = Language.main.Get("SM.MAP");
		((TMP_Text)component).transform.SetParent(mapContainer.transform, false);
		toggleMap = Object.Instantiate<GameObject>(prefabToogleMap).GetComponent<Button>();
		destroyOnUnload.Add((Object)(object)((Component)toggleMap).gameObject);
		((Component)toggleMap).transform.SetParent(((Component)pingTab.content).transform, false);
		((Component)toggleMap).transform.localPosition = (Vector2)(new Vector2(490f, 325f));
		((Selectable)toggleMap).image.sprite = allSprites.Where((Sprite x) => ((Object)x).name == "togglemap_on").FirstOrDefault();
		((UnityEvent)toggleMap.onClick).AddListener((UnityAction)delegate
		{
			if (((Object)((Selectable)toggleMap).image.sprite).name == "togglemap_on")
			{
				((Component)pingTab.content).gameObject.SetActive(false);
				pingTab.content = pingContainer.GetComponent<CanvasGroup>();
				((Component)pingTab.content).gameObject.SetActive(true);
				RectTransformExtensions.SetVisible(((Component)pingTab.content).GetComponent<CanvasGroup>(), true);
				((Component)toggleMap).transform.SetParent(((Component)pingTab.content).transform, false);
				((Selectable)toggleMap).image.sprite = allSprites.Where((Sprite x) => ((Object)x).name == "togglemap_off").FirstOrDefault();
			}
			else
			{
				((Component)pingTab.content).gameObject.SetActive(false);
				pingTab.content = mapContainer.GetComponent<CanvasGroup>();
				((Component)pingTab.content).gameObject.SetActive(true);
				RectTransformExtensions.SetVisible(((Component)pingTab.content).GetComponent<CanvasGroup>(), true);
				((Component)toggleMap).transform.SetParent(((Component)pingTab.content).transform, false);
				((Selectable)toggleMap).image.sprite = allSprites.Where((Sprite x) => ((Object)x).name == "togglemap_on").FirstOrDefault();
			}
		});
		GameObject val2 = Object.Instantiate<GameObject>(prefabMapSwitcher);
		val2.transform.SetParent(mapContainer.transform, false);
		val2.transform.localPosition = (Vector2)(new Vector2(-525f, 310f));
		mapSwitcher = val2.GetComponent<Button>();
		((Component)mapSwitcher).gameObject.SetActive(false);
		GameObject val3 = Object.Instantiate<GameObject>(prefabMapSwitchPanel);
		val3.transform.SetParent(mapContainer.transform, false);
		val3.transform.localPosition = (Vector2)(new Vector2(-525f, 290f));
		mapSwitchPanel = val3.GetComponent<RectTransform>();
		((Component)mapSwitchPanel).gameObject.SetActive(false);
		GameObject val4 = Object.Instantiate<GameObject>(prefabCoord);
		val4.transform.SetParent(mapContainer.transform, false);
		val4.transform.localPosition = (Vector2)(new Vector2(-185f, 310f));
		coord = val4.GetComponentInChildren<Text>();
		coord.fontSize = 14;
		scrollView = mapContainer.GetComponentInChildren<ScrollRect>();
		RectTransform component2 = ((Component)scrollView).gameObject.GetComponent<RectTransform>();
		component2.sizeDelta = new Vector2(1050f, 700f);
		((Transform)component2).localPosition = (Vector2)(new Vector2(0f, -70f));
		ResetAndResizeTransform(scrollView.content, new Vector2((float)mapSize, (float)mapSize));
		scrollView.normalizedPosition = new Vector2(0.5f, 0.5f);
		mapImage = ((Component)scrollView.content).GetComponent<RawImage>();
		iconsContainer = ((Component)((Transform)scrollView.content).Find("Icons")).gameObject;
		backgroundContainer = ((Component)((Transform)scrollView.content).Find("Background")).gameObject;
		((Component)mapImage).gameObject.AddComponent<CreateNoteEvent>();
		noteForm = Object.Instantiate<GameObject>(prefabNoteForm, mapContainer.transform, Vector3.zero, Quaternion.identity, Vector3.one, true);
		noteForm.SetActive(false);
		noteForm.transform.localPosition = (Vector2)(new Vector2(100f, -100f));
		TMP_InputField component3 = ((Component)noteForm.transform.Find("Body")).GetComponent<TMP_InputField>();
		RectTransform textViewport = component3.textViewport;
		TMP_Text textComponent = component3.textComponent;
		Graphic placeholder = component3.placeholder;
		TMP_InputField.LineType lineType = component3.lineType;
		Object.DestroyImmediate((Object)(object)component3);
		SM_InputField sM_InputField = ((Component)noteForm.transform.Find("Body")).gameObject.AddComponent<SM_InputField>();
		((TMP_InputField)sM_InputField).textViewport = textViewport;
		((TMP_InputField)sM_InputField).textComponent = textComponent;
		((TMP_InputField)sM_InputField).placeholder = placeholder;
		((TMP_InputField)sM_InputField).lineType = lineType;
		((TMP_InputField)sM_InputField).onFocusSelectAll = false;
		((TMP_InputField)sM_InputField).resetOnDeActivation = false;
		((TMP_InputField)sM_InputField).restoreOriginalTextOnEscape = false;
		((Component)placeholder).GetComponent<TMP_Text>().text = Language.main.Get("SM.EnterText");
		((Component)noteForm.transform.Find("Buttons/Save")).GetComponentInChildren<TMP_Text>().text = Language.main.Get("SM.Save");
		((Component)noteForm.transform.Find("Buttons/Remove")).GetComponentInChildren<TMP_Text>().text = Language.main.Get("SM.Remove");
		notesContainer = ((Component)((Component)mapImage).transform.Find("Notes")).gameObject;
		playerIconGO = new GameObject("IconPlayer");
		playerIconGO.transform.SetParent(iconsContainer.transform, false);
		playerImage = playerIconGO.AddComponent<Image>();
		playerImage.sprite = allSprites.Where((Sprite x) => ((Object)x).name == "icon_player").FirstOrDefault();
		RectTransform rectTransform = ((Graphic)playerImage).rectTransform;
		ResetAndResizeTransform(rectTransform, new Vector2(24f, 24f));
		((Transform)rectTransform).localPosition = (Vector2)(SystemExtensions.XZ(((Component)Player.main).transform.position) / mapScale);
		SimpleTooltip obj = playerIconGO.AddComponent<SimpleTooltip>();
		obj.translate = true;
		obj.text = "Player";
		GameObject val5 = Object.Instantiate<GameObject>(prefabScanPanel);
		val5.gameObject.SetActive(false);
		val5.transform.SetParent((Transform)(object)scrollView.content, false);
		scanPanel = val5.GetComponent<RectTransform>();
		scanList = ((Component)scanPanel).GetComponentInChildren<ScrollRect>().content;
		EventTrigger.Entry val6 = new EventTrigger.Entry();
		val6.eventID = (EventTriggerType)1;
		((UnityEvent<BaseEventData>)(object)val6.callback).AddListener((UnityAction<BaseEventData>)delegate
		{
			((Component)scanPanel).gameObject.SetActive(false);
		});
		((Component)scanPanel).gameObject.AddComponent<EventTrigger>().triggers.Add(val6);
		pingMapIconList.Clear();
		Dictionary<string, PingInstance>.Enumerator enumerator = PingManager.GetEnumerator();
		while (enumerator.MoveNext())
		{
			string key = enumerator.Current.Key;
			PingInstance value = enumerator.Current.Value;
			if ((((Object)(object)value.origin) != null))
			{
				pingMapIconList.Add(key, CreatePingMapIcon(value));
			}
		}
		if (inSaving != 0)
		{
			Logger.Print("Unable to load while saving");
			return;
		}
		LoadMapIcons();
		LoadNotes();
		ReloadMaps();
		ApplySettings();
		isStarted = true;
		Logger.Write("Started");
	}

	public void CreateNote(Note note = null)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected O, but got Unknown
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		if (note == null)
		{
			note = new Note();
		}
		notesList.Add(note);
		GameObject go = new GameObject("Note");
		go.transform.SetParent(notesContainer.transform, false);
		Image val = go.AddComponent<Image>();
		val.sprite = allSprites.Where((Sprite x) => ((Object)x).name == "note").FirstOrDefault();
		((Graphic)val).color = Color.white;
		RectTransform rectTransform = ((Graphic)val).rectTransform;
		if ((((Object)(object)val.sprite) != null))
		{
			rectTransform.sizeDelta = Vector2.one * 16f;
		}
		note.image = val;
		if (note.position == Vector2.zero)
		{
			RaycastResult val2 = (RaycastResult)fieldLastRaycast.GetValue(null);
			if (val2.isValid && val2.gameObject.transform.IsChildOf(mapContainer.transform))
			{
				Vector2 val3 = default(Vector2);
				RectTransformUtility.ScreenPointToLocalPointInRectangle(scrollView.content, (Vector2)(Input.mousePosition), val2.module.eventCamera, out val3);
				((Transform)rectTransform).localPosition = (Vector2)(val3);
				note.position = val3 * mapScale;
				note.map = CurrentMap.fogmapId;
			}
		}
		EventTrigger.Entry val4 = new EventTrigger.Entry();
		val4.eventID = (EventTriggerType)4;
		UnityAction val5 = default(UnityAction);
		UnityAction val6 = default(UnityAction);
		((UnityEvent<BaseEventData>)(object)val4.callback).AddListener((UnityAction<BaseEventData>)delegate
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Expected O, but got Unknown
			//IL_00ba: Expected O, but got Unknown
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Expected O, but got Unknown
			//IL_010d: Expected O, but got Unknown
			SM_InputField component = ((Component)noteForm.transform.Find("Body")).GetComponent<SM_InputField>();
			if (noteForm.activeSelf && ((TMP_InputField)component).text == note.text)
			{
				noteForm.SetActive(false);
			}
			else
			{
				((TMP_InputField)component).text = note.text;
				Button component2 = ((Component)noteForm.transform.Find("Buttons/Save")).GetComponent<Button>();
				((UnityEventBase)component2.onClick).RemoveAllListeners();
				Button.ButtonClickedEvent onClick = component2.onClick;
				UnityAction obj2 = val5;
				if (obj2 == null)
				{
					UnityAction val7 = delegate
					{
						SM_InputField component4 = ((Component)noteForm.transform.Find("Body")).GetComponent<SM_InputField>();
						note.text = ((TMP_InputField)component4).text;
						noteForm.SetActive(false);
						go.GetComponent<SimpleTooltip>().text = note.text;
					};
					UnityAction val8 = val7;
					val5 = val7;
					obj2 = val8;
				}
				((UnityEvent)onClick).AddListener(obj2);
				Button component3 = ((Component)noteForm.transform.Find("Buttons/Remove")).GetComponent<Button>();
				((UnityEventBase)component3.onClick).RemoveAllListeners();
				Button.ButtonClickedEvent onClick2 = component3.onClick;
				UnityAction obj3 = val6;
				if (obj3 == null)
				{
					UnityAction val9 = delegate
					{
						notesList.Remove(note);
						noteForm.SetActive(false);
						note.Destroy();
					};
					UnityAction val8 = val9;
					val6 = val9;
					obj3 = val8;
				}
				((UnityEvent)onClick2).AddListener(obj3);
				noteForm.SetActive(true);
			}
		});
		go.gameObject.AddComponent<EventTrigger>().triggers.Add(val4);
		SimpleTooltip obj = go.AddComponent<SimpleTooltip>();
		obj.translate = false;
		obj.text = note.text;
	}

	public void RescaleIcons()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (!isStarted || !(((Object)(object)iconsContainer) != null))
		{
			return;
		}
		playerIconGO.transform.localScale = Vector3.one * Settings.iconsScale;
		SystemExtensions.ForEach<KeyValuePair<MapRoomFunctionality, MapRoomMapIcon>>((IEnumerable<KeyValuePair<MapRoomFunctionality, MapRoomMapIcon>>)mapRoomMapIconList, (Action<KeyValuePair<MapRoomFunctionality, MapRoomMapIcon>>)delegate(KeyValuePair<MapRoomFunctionality, MapRoomMapIcon> x)
		{
			x.Value.Rescale();
		});
		SystemExtensions.ForEach<KeyValuePair<string, PingMapIcon>>((IEnumerable<KeyValuePair<string, PingMapIcon>>)pingMapIconList, (Action<KeyValuePair<string, PingMapIcon>>)delegate(KeyValuePair<string, PingMapIcon> x)
		{
			x.Value.Rescale();
		});
		foreach (TechType key in techMapIconList.Keys)
		{
			SystemExtensions.ForEach<TechMapIcon>((IEnumerable<TechMapIcon>)techMapIconList[key].Values, (Action<TechMapIcon>)delegate(TechMapIcon x)
			{
				x.Rescale();
			});
		}
		notesList.ForEach(delegate(Note x)
		{
			x.Rescale();
		});
	}

	public void UpdateIcons()
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Invalid comparison between Unknown and I4
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Invalid comparison between Unknown and I4
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_0848: Unknown result type (might be due to invalid IL or missing references)
		//IL_0853: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		if (!isStarted || !(((Object)(object)iconsContainer) != null))
		{
			return;
		}
		if (Inventory.main.equipment.GetCount((TechType)512) > 0)
		{
			Transform transform = ((Component)playerImage).transform;
			Quaternion rotation = ((Component)Player.main.camRoot).transform.rotation;
			transform.localEulerAngles = new Vector3(0f, 0f, 0f - rotation.eulerAngles.y);
			if (((Object)playerImage.sprite).name != "icon_player_compass")
			{
				playerImage.sprite = allSprites.Where((Sprite x) => ((Object)x).name == "icon_player_compass").FirstOrDefault();
			}
		}
		else
		{
			((Component)playerImage).transform.localEulerAngles = Vector3.zero;
			if (((Object)playerImage.sprite).name != "icon_player")
			{
				playerImage.sprite = allSprites.Where((Sprite x) => ((Object)x).name == "icon_player").FirstOrDefault();
			}
		}
		playerIconGO.transform.localPosition = (Vector2)(SystemExtensions.XZ(((Component)Player.main).transform.position) / mapScale);
		playerIconGO.transform.SetAsLastSibling();
		availableTechTypes.Clear();
		MapRoomFunctionality[] array = Object.FindObjectsOfType<MapRoomFunctionality>();
		Dictionary<MapRoomFunctionality, MapRoomMapIcon> dictionary = new Dictionary<MapRoomFunctionality, MapRoomMapIcon>(array.Length);
		MapRoomFunctionality[] array2 = array;
		Vector3 val2;
		foreach (MapRoomFunctionality val in array2)
		{
			if (!mapRoomMapIconList.ContainsKey(val))
			{
				dictionary.Add(val, CreateMapRoomMapIcon(val));
			}
			else
			{
				dictionary.Add(val, mapRoomMapIconList[val]);
			}
			MapRoomMapIcon mapRoomMapIcon = dictionary[val];
			if (!mapRoomMapIcon.isEnabled || (pingsHided && !Settings.dontHideScannerRoom))
			{
				mapRoomMapIcon.active = false;
				continue;
			}
			mapRoomMapIcon.active = true;
			float scanRange = val.GetScanRange();
			val2 = ((Component)Player.main).transform.position - ((Component)val).transform.position;
			bool flag = scanRange > val2.magnitude;
			ResetAndResizeTransform(((Graphic)mapRoomMapIcon.scanCircle).rectTransform, Vector2.one * (scanRange / mapScale * 2f));
			if ((int)val.typeToScan > 0 && flag)
			{
				((Behaviour)mapRoomMapIcon.scanCircle).enabled = true;
				mapRoomMapIcon.scanCircle.sprite = allSprites.Where((Sprite x) => ((Object)x).name == "scan_circle_active").FirstOrDefault();
			}
			else
			{
				((Behaviour)mapRoomMapIcon.scanCircle).enabled = false;
			}
			((Component)mapRoomMapIcon.scanCircle).transform.localPosition = (Vector2)(SystemExtensions.XZ(((Component)val).transform.position) / mapScale);
			((Component)mapRoomMapIcon.image).transform.localPosition = (Vector2)(SystemExtensions.XZ(((Component)val).transform.position) / mapScale);
		}
		foreach (MapRoomFunctionality key2 in mapRoomMapIconList.Keys)
		{
			if (!dictionary.ContainsKey(key2))
			{
				Object.Destroy((Object)(object)((Component)mapRoomMapIconList[key2].image).gameObject);
				Object.Destroy((Object)(object)((Component)mapRoomMapIconList[key2].scanCircle).gameObject);
			}
		}
		mapRoomMapIconList = dictionary;
		Dictionary<string, PingMapIcon> dictionary2 = new Dictionary<string, PingMapIcon>(pingMapIconList.Count);
		Dictionary<string, PingInstance>.Enumerator enumerator2 = PingManager.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			string key = enumerator2.Current.Key;
			PingInstance value = enumerator2.Current.Value;
			if (!(((Object)(object)value.origin) != null))
			{
				continue;
			}
			PingMapIcon pingMapIcon;
			if (!pingMapIconList.ContainsKey(key))
			{
				dictionary2.Add(key, CreatePingMapIcon(value));
				pingMapIcon = dictionary2[key];
			}
			else
			{
				dictionary2.Add(key, pingMapIconList[key]);
				pingMapIcon = dictionary2[key];
				((Component)pingMapIcon.image).transform.localPosition = (Vector2)(SystemExtensions.XZ(value.origin.position) / mapScale);
				((Graphic)pingMapIcon.image).color = ((!value.visible) ? Color.white : PingManager.colorOptions[value.colorIndex]);
				pingMapIcon.tooltip.text = value.GetLabel();
				pingMapIcon.Refresh(force: false);
			}
			if (!pingsHided)
			{
				val2 = ((Component)value.origin).transform.position - ((Component)Player.main).transform.position;
				if (!(val2.sqrMagnitude < 400f) && pingMapIcon.isEnabled)
				{
					if ((int)value.pingType == 8)
					{
						if (!value.visible)
						{
							pingMapIcon.active = false;
							continue;
						}
						bool flag2 = false;
						array2 = array;
						foreach (MapRoomFunctionality val3 in array2)
						{
							val2 = ((Component)value.origin).transform.position - ((Component)val3).transform.position;
							if (val2.sqrMagnitude < 400f)
							{
								flag2 = true;
								pingMapIcon.active = false;
								break;
							}
						}
						if (!flag2)
						{
							pingMapIcon.active = true;
						}
					}
					else
					{
						pingMapIcon.active = true;
					}
					continue;
				}
			}
			pingMapIcon.active = false;
		}
		foreach (string key3 in pingMapIconList.Keys)
		{
			if (!dictionary2.ContainsKey(key3))
			{
				Object.Destroy((Object)(object)((Component)pingMapIconList[key3].image).gameObject);
			}
		}
		pingMapIconList = dictionary2;
		foreach (Dictionary<string, TechMapIcon> value2 in techMapIconList.Values)
		{
			foreach (TechMapIcon mapIcon in value2.Values)
			{
				if (pingsHided || !mapIcon.isEnabled || !Map.BiomeIsCurrentInMaps(mapIcon.biome))
				{
					mapIcon.active = false;
					continue;
				}
				IEnumerable<TechMapIcon> source = value2.Values.Where(delegate(TechMapIcon x)
				{
					//IL_000a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0015: Unknown result type (might be due to invalid IL or missing references)
					//IL_001a: Unknown result type (might be due to invalid IL or missing references)
					//IL_001f: Unknown result type (might be due to invalid IL or missing references)
					if (x != mapIcon)
					{
						Vector3 val4 = x.position - mapIcon.position;
						return val4.sqrMagnitude < 625f;
					}
					return false;
				});
				if (source.Count() > 0)
				{
					if (source.Where((TechMapIcon x) => ((Component)x.image).gameObject.activeSelf).Count() > 0)
					{
						mapIcon.active = false;
						continue;
					}
					mapIcon.active = true;
					((Component)mapIcon.image).transform.localPosition = (Vector2)(SystemExtensions.XZ(mapIcon.position) / mapScale);
				}
				else
				{
					mapIcon.active = true;
					((Component)mapIcon.image).transform.localPosition = (Vector2)(SystemExtensions.XZ(mapIcon.position) / mapScale);
				}
			}
		}
		foreach (Note notes in notesList)
		{
			if (string.IsNullOrEmpty(notes.map) || notes.map == CurrentMap.fogmapId)
			{
				notes.active = true;
				((Component)notes.image).transform.localPosition = (Vector2)(notes.position / mapScale);
			}
			else
			{
				notes.active = false;
			}
		}
	}

	private void ScanResources(TechType type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		if (!techMapIconList.TryGetValue(type, out var value))
		{
			return;
		}
		float num = 75f;
		float num2 = num * num;
		Vector3 val2;
		if ((int)type == 4220)
		{
			PrecursorSurfaceVent[] array = Object.FindObjectsOfType<PrecursorSurfaceVent>();
			if (array == null)
			{
				return;
			}
			PrecursorSurfaceVent[] array2 = array;
			foreach (PrecursorSurfaceVent val in array2)
			{
				val2 = ((Component)Player.main).transform.position - ((Component)val).transform.position;
				if (val2.sqrMagnitude <= num2)
				{
					Dictionary<string, TechMapIcon> dictionary = value;
					val2 = ((Component)val).transform.position;
					if (!dictionary.ContainsKey(((object)val2).ToString()))
					{
						TechMapIcon obj = new TechMapIcon
						{
							colorIndex = 0,
							type = type
						};
						val2 = ((Component)val).transform.position;
						obj.uniqueId = ((object)val2).ToString();
						obj.position = ((Component)val).transform.position;
						obj.visible = false;
						obj.biome = LargeWorld.main.GetBiome(((Component)val).transform.position);
						TechMapIcon techMapIcon = obj;
						value.Add(techMapIcon.uniqueId, CreateTechMapIcon(techMapIcon));
					}
				}
			}
			{
				foreach (string item in value.Keys.ToList())
				{
					TechMapIcon mapIcon2 = value[item];
					val2 = ((Component)Player.main).transform.position - mapIcon2.position;
					if (val2.sqrMagnitude <= num2 * 0.5f && (array.Where((PrecursorSurfaceVent x) => ((Component)x).transform.position == mapIcon2.position).Count() == 0 || mapIcon2.biome == ""))
					{
						mapIcon2.Destroy();
						value.Remove(item);
					}
				}
				return;
			}
		}
		List<ResourceTrackerDatabase.ResourceInfo> list = new List<ResourceTrackerDatabase.ResourceInfo>();
		ResourceTrackerDatabase.GetNodes(((Component)Player.main).transform.position, num, type, (ICollection<ResourceTrackerDatabase.ResourceInfo>)list);
		if (list == null)
		{
			return;
		}
		foreach (ResourceTrackerDatabase.ResourceInfo item2 in list)
		{
			if (!value.ContainsKey(item2.uniqueId))
			{
				TechMapIcon techMapIcon2 = new TechMapIcon
				{
					colorIndex = 0,
					type = item2.techType,
					uniqueId = item2.uniqueId,
					position = item2.position,
					visible = true,
					biome = LargeWorld.main.GetBiome(item2.position)
				};
				value.Add(item2.uniqueId, CreateTechMapIcon(techMapIcon2));
			}
			else if (item2.position != value[item2.uniqueId].position)
			{
				value[item2.uniqueId].position = item2.position;
			}
		}
		foreach (string item3 in value.Keys.ToList())
		{
			TechMapIcon mapIcon = value[item3];
			val2 = ((Component)Player.main).transform.position - mapIcon.position;
			if (val2.sqrMagnitude <= num2 * 0.5f && (list.Where((ResourceTrackerDatabase.ResourceInfo x) => x.uniqueId == mapIcon.uniqueId).Count() == 0 || mapIcon.biome == ""))
			{
				mapIcon.Destroy();
				value.Remove(item3);
			}
		}
	}

	private void SaveMapIcons()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected I4, but got Unknown
		try
		{
			using BinaryWriter binaryWriter = new BinaryWriter(new MemoryStream());
			Dictionary<string, TechMapIcon> dictionary = new Dictionary<string, TechMapIcon>();
			TechType[] array = techMapIconsType;
			foreach (TechType key in array)
			{
				if (!techMapIconList.TryGetValue(key, out var value))
				{
					continue;
				}
				foreach (KeyValuePair<string, TechMapIcon> item in value)
				{
					dictionary.Add(item.Key, item.Value);
				}
			}
			if (dictionary.Count > 0)
			{
				binaryWriter.Write(2);
				binaryWriter.Write(dictionary.Count);
				foreach (TechMapIcon value2 in dictionary.Values)
				{
					binaryWriter.Write(value2.uniqueId);
					SystemExtensions.Write(binaryWriter, value2.position);
					binaryWriter.Write((int)value2.type);
					binaryWriter.Write(value2.colorIndex);
					binaryWriter.Write(value2.visible);
					binaryWriter.Write(value2.biome);
				}
			}
			Storage.SaveAsync(((MemoryStream)binaryWriter.BaseStream).ToArray(), "mapicons.bin", delegate
			{
				inSaving &= ~SavingState.MapIcons;
			}, delegate(string err)
			{
				inSaving &= ~SavingState.MapIcons;
				Logger.Write(err);
			});
		}
		catch (Exception ex)
		{
			Logger.Show("Error saving map icons");
			Debug.LogException(ex);
		}
	}

	private void LoadMapIcons()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		foreach (TechType key2 in techMapIconList.Keys)
		{
			SystemExtensions.ForEach<TechMapIcon>((IEnumerable<TechMapIcon>)techMapIconList[key2].Values, (Action<TechMapIcon>)delegate(TechMapIcon x)
			{
				x.Destroy();
			});
		}
		techMapIconList.Clear();
		TechType[] array = techMapIconsType;
		foreach (TechType key in array)
		{
			techMapIconList.Add(key, new Dictionary<string, TechMapIcon>());
		}
		Dictionary<string, TechMapIcon> dictionary = new Dictionary<string, TechMapIcon>();
		if (!Storage.Load("mapicons.bin", out var data) || data.Length <= 8)
		{
			return;
		}
		try
		{
			using BinaryReader binaryReader = new BinaryReader(new MemoryStream(data));
			int num = binaryReader.ReadInt32();
			int num2 = binaryReader.ReadInt32();
			for (int j = 0; j < num2; j++)
			{
				TechMapIcon techMapIcon = null;
				switch (num)
				{
				case 1:
					techMapIcon = new TechMapIcon
					{
						uniqueId = binaryReader.ReadString(),
						position = SystemExtensions.ReadVector3(binaryReader),
						type = (TechType)binaryReader.ReadInt32(),
						colorIndex = binaryReader.ReadInt32(),
						visible = binaryReader.ReadBoolean()
					};
					break;
				case 2:
					techMapIcon = new TechMapIcon
					{
						uniqueId = binaryReader.ReadString(),
						position = SystemExtensions.ReadVector3(binaryReader),
						type = (TechType)binaryReader.ReadInt32(),
						colorIndex = binaryReader.ReadInt32(),
						visible = binaryReader.ReadBoolean(),
						biome = binaryReader.ReadString()
					};
					break;
				}
				if (techMapIcon != null)
				{
					dictionary.Add(techMapIcon.uniqueId, techMapIcon);
				}
			}
			array = techMapIconsType;
			foreach (TechType val in array)
			{
				foreach (TechMapIcon value in dictionary.Values)
				{
					if (value.type == val)
					{
						CreateTechMapIcon(value);
						techMapIconList[val].Add(value.uniqueId, value);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Logger.Show("Error loading map icons");
			Debug.LogException(ex);
		}
	}

	private void SaveNotes()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			using BinaryWriter binaryWriter = new BinaryWriter(new MemoryStream());
			if (notesList.Count > 0)
			{
				binaryWriter.Write(1);
				binaryWriter.Write(notesList.Count);
				foreach (Note notes in notesList)
				{
					SystemExtensions.Write(binaryWriter, (Vector2)(notes.position));
					binaryWriter.Write(notes.text);
					binaryWriter.Write(notes.map);
				}
			}
			Storage.SaveAsync(((MemoryStream)binaryWriter.BaseStream).ToArray(), "notes.bin", delegate
			{
				inSaving &= ~SavingState.Notes;
			}, delegate(string err)
			{
				inSaving &= ~SavingState.Notes;
				Logger.Write(err);
			});
		}
		catch (Exception ex)
		{
			Logger.Show("Error saving notes");
			Debug.LogException(ex);
		}
	}

	private void LoadNotes()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		List<Note> list = new List<Note>();
		if (!Storage.Load("notes.bin", out var data) || data.Length <= 8)
		{
			return;
		}
		try
		{
			using BinaryReader binaryReader = new BinaryReader(new MemoryStream(data));
			int num = binaryReader.ReadInt32();
			int num2 = binaryReader.ReadInt32();
			for (int i = 0; i < num2; i++)
			{
				Note note = null;
				if (num == 1)
				{
					note = new Note
					{
						position = (Vector2)(SystemExtensions.ReadVector3(binaryReader)),
						text = binaryReader.ReadString(),
						map = binaryReader.ReadString()
					};
				}
				if (note != null)
				{
					list.Add(note);
				}
			}
			foreach (Note item in list)
			{
				CreateNote(item);
			}
		}
		catch (Exception ex)
		{
			Logger.Show("Error loading notes");
			Debug.LogException(ex);
		}
	}

	private TechMapIcon CreateTechMapIcon(TechMapIcon techMapIcon)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Invalid comparison between Unknown and I4
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		if (!(((Object)(object)techMapIcon.image) != null))
		{
			GameObject val = new GameObject("TechMapIcon");
			val.transform.SetParent(backgroundContainer.transform, false);
			Image val2 = val.AddComponent<Image>();
			val2.sprite = allSprites.Where((Sprite x) => ((Object)x).name == TechTypeExtensions.AsString(techMapIcon.type, false)).FirstOrDefault();
			RectTransform rectTransform = ((Graphic)val2).rectTransform;
			if ((((Object)(object)val2.sprite) != null))
			{
				Rect rect = val2.sprite.rect;
				float width = rect.width;
				rect = val2.sprite.rect;
				Vector2 val3 = new Vector2(width, rect.height);
				rect = val2.sprite.rect;
				float width2 = rect.width;
				rect = val2.sprite.rect;
				ResetAndResizeTransform(rectTransform, val3 / (Mathf.Max(width2, rect.height) / 30f));
			}
			((Transform)rectTransform).localPosition = (Vector2)(SystemExtensions.XZ(techMapIcon.position) / mapScale);
			techMapIcon.image = val2;
			techMapIcon.Rescale();
			EventTrigger obj = val.AddComponent<EventTrigger>();
			EventTrigger.Entry val4 = new EventTrigger.Entry();
			val4.eventID = (EventTriggerType)4;
			((UnityEvent<BaseEventData>)(object)val4.callback).AddListener((UnityAction<BaseEventData>)delegate(BaseEventData data)
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Invalid comparison between Unknown and I4
				PointerEventData val6 = (PointerEventData)(object)((data is PointerEventData) ? data : null);
				if ((int)val6.button == 0)
				{
					techMapIcon.ToggleVisible();
				}
				else if ((int)val6.button == 1)
				{
					techMapIcon.ToggleColor();
				}
			});
			obj.triggers.Add(val4);
			SimpleTooltip val5 = val.AddComponent<SimpleTooltip>();
			val5.translate = false;
			if ((int)techMapIcon.type == 4220)
			{
				val5.text = Language.main.Get("PrecursorSurfacePipe");
			}
			else
			{
				val5.text = TechTypeExtensions.Get((ILanguage)(object)Language.main, techMapIcon.type);
			}
			val5.text += ((techMapIcon.position.y < 0f) ? $" ({Mathf.Abs(Mathf.RoundToInt(techMapIcon.position.y))} m)" : "");
		}
		techMapIcon.SetColor(techMapIcon.colorIndex);
		techMapIcon.SetVisible(techMapIcon.visible);
		return techMapIcon;
	}

	private PingMapIcon CreatePingMapIcon(PingInstance ping)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected O, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected O, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		ping.SetColor(ping.colorIndex);
		GameObject pingGo = new GameObject($"PingMapIcon{((Object)ping).GetInstanceID()}");
		pingGo.transform.SetParent(iconsContainer.transform, false);
		Image val = pingGo.AddComponent<Image>();
		val.sprite = allSprites.Where((Sprite x) => ((Object)x).name == "icon_background").FirstOrDefault();
		((Graphic)val).color = PingManager.colorOptions[ping.colorIndex];
		((Graphic)val).raycastTarget = false;
		RectTransform rectTransform = ((Graphic)val).rectTransform;
		ResetAndResizeTransform(rectTransform, new Vector2(42f, 42f));
		((Transform)rectTransform).localPosition = (Vector2)(SystemExtensions.XZ(ping.origin.position) / mapScale);
		SimpleTooltip val2 = pingGo.AddComponent<SimpleTooltip>();
		val2.translate = false;
		val2.text = ping.GetLabel();
		GameObject val3 = new GameObject("Icon");
		val3.transform.SetParent(pingGo.transform, false);
		uGUI_Icon icon = val3.AddComponent<uGUI_Icon>();
		PingMapIcon pingMapIcon = new PingMapIcon
		{
			ping = ping,
			image = val,
			tooltip = val2,
			icon = icon
		};
		pingMapIcon.Rescale();
		pingMapIcon.Refresh();
		EventTrigger obj = pingGo.AddComponent<EventTrigger>();
		EventTrigger.Entry val4 = new EventTrigger.Entry();
		val4.eventID = (EventTriggerType)0;
		((UnityEvent<BaseEventData>)(object)val4.callback).AddListener((UnityAction<BaseEventData>)delegate
		{
			pingGo.transform.SetAsLastSibling();
		});
		obj.triggers.Add(val4);
		val4 = new EventTrigger.Entry();
		val4.eventID = (EventTriggerType)4;
		((UnityEvent<BaseEventData>)(object)val4.callback).AddListener((UnityAction<BaseEventData>)delegate(BaseEventData data)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Invalid comparison between Unknown and I4
			PointerEventData val5 = (PointerEventData)(object)((data is PointerEventData) ? data : null);
			if ((int)val5.button == 0)
			{
				pingMapIcon.ToggleVisible();
			}
			else if ((int)val5.button == 1)
			{
				pingMapIcon.ToggleColor();
			}
		});
		obj.triggers.Add(val4);
		return pingMapIcon;
	}

	private MapRoomMapIcon CreateMapRoomMapIcon(MapRoomFunctionality room)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Invalid comparison between Unknown and I4
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Expected O, but got Unknown
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Expected O, but got Unknown
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Expected O, but got Unknown
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		Sprite itemBg = allSprites.Where((Sprite x) => ((Object)x).name == "scannerroomUI_listbg").FirstOrDefault();
		Sprite itemBgHover = allSprites.Where((Sprite x) => ((Object)x).name == "scannerroomUI_listbgMouseOver").FirstOrDefault();
		GameObject scanCircleGO = new GameObject("ScanCircle");
		scanCircleGO.transform.SetParent(backgroundContainer.transform, false);
		Image scanCircleImage = scanCircleGO.AddComponent<Image>();
		((Graphic)scanCircleImage).color = new Color(0.7f, 1f, 1f, 0.3f);
		((Graphic)scanCircleImage).raycastTarget = false;
		((Behaviour)scanCircleImage).enabled = false;
		((MonoBehaviour)this).StartCoroutine(MapRoomMapIcon.Rotate(scanCircleImage));
		GameObject scannerIconGO = new GameObject("MapRoomMapIcon");
		scannerIconGO.transform.SetParent(iconsContainer.transform, false);
		Image val = scannerIconGO.AddComponent<Image>();
		val.sprite = allSprites.Where((Sprite x) => ((Object)x).name == "icon_background").FirstOrDefault();
		((Graphic)val).raycastTarget = false;
		ResetAndResizeTransform(((Graphic)val).rectTransform, new Vector2(42f, 42f));
		MapRoomMapIcon mapRoomMapIcon = new MapRoomMapIcon
		{
			image = val,
			scanCircle = scanCircleImage,
			room = room
		};
		mapRoomMapIcon.Rescale();
		PingInstance val2 = null;
		float num = float.MaxValue;
		float scanRange = room.GetScanRange();
		Dictionary<string, PingInstance>.Enumerator enumerator = PingManager.GetEnumerator();
		while (enumerator.MoveNext())
		{
			_ = enumerator.Current.Key;
			PingInstance value = enumerator.Current.Value;
			if ((int)value.pingType == 8)
			{
				Vector3 val3 = ((Component)value.origin).transform.position - ((Component)room).transform.position;
				float magnitude = val3.magnitude;
				if (magnitude < scanRange && magnitude < num)
				{
					num = magnitude;
					val2 = value;
				}
			}
		}
		if ((((Object)(object)val2) != null))
		{
			mapRoomMapIcon.SetVisible(val2.visible);
			mapRoomMapIcon.SetColor(val2.colorIndex);
		}
		EventTrigger obj = scannerIconGO.AddComponent<EventTrigger>();
		EventTrigger.Entry val4 = new EventTrigger.Entry();
		val4.eventID = (EventTriggerType)0;
		((UnityEvent<BaseEventData>)(object)val4.callback).AddListener((UnityAction<BaseEventData>)delegate
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			if ((((Object)(object)room) != null))
			{
				float scanRange4 = room.GetScanRange();
				Vector3 val13 = ((Component)Player.main).transform.position - ((Component)room).transform.position;
				bool flag3 = scanRange4 > val13.magnitude;
				scannerIconGO.transform.SetAsLastSibling();
				scanCircleGO.transform.SetAsLastSibling();
				if ((int)room.typeToScan == 0 || !flag3)
				{
					((Behaviour)scanCircleImage).enabled = true;
					scanCircleImage.sprite = allSprites.Where((Sprite x) => ((Object)x).name == "scan_circle").FirstOrDefault();
				}
			}
		});
		obj.triggers.Add(val4);
		val4 = new EventTrigger.Entry();
		val4.eventID = (EventTriggerType)1;
		((UnityEvent<BaseEventData>)(object)val4.callback).AddListener((UnityAction<BaseEventData>)delegate
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			if ((((Object)(object)room) != null))
			{
				float scanRange3 = room.GetScanRange();
				Vector3 val12 = ((Component)Player.main).transform.position - ((Component)room).transform.position;
				bool flag2 = scanRange3 > val12.magnitude;
				if ((int)room.typeToScan == 0 || !flag2)
				{
					((Behaviour)scanCircleImage).enabled = false;
				}
			}
		});
		obj.triggers.Add(val4);
		Action action = delegate
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_034e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0359: Unknown result type (might be due to invalid IL or missing references)
			//IL_0377: Unknown result type (might be due to invalid IL or missing references)
			//IL_0381: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c1: Expected O, but got Unknown
			//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
			RaycastResult val10 = (RaycastResult)fieldLastRaycast.GetValue(null);
			if (MapIsOpened() && val10.isValid && val10.gameObject.transform.IsChildOf(scannerIconGO.transform))
			{
				foreach (Transform item in ((Component)scanList).transform)
				{
					Object.Destroy((Object)(object)((Component)item).gameObject);
				}
				if ((((Object)(object)room) != null))
				{
					float scanRange2 = room.GetScanRange();
					Vector3 val11 = ((Component)Player.main).transform.position - ((Component)room).transform.position;
					bool _inRange = scanRange2 > val11.magnitude;
					if (_inRange && Inventory.Get().equipment.GetCount((TechType)525) != 0)
					{
						((Component)scanPanel).gameObject.SetActive(true);
						((Component)scanPanel).transform.localPosition = (Vector2)(SystemExtensions.XZ(((Component)room).transform.position) / mapScale);
						if (!availableTechTypes.ContainsKey(((Component)room).gameObject))
						{
							HashSet<TechType> hashSet = new HashSet<TechType>();
							ResourceTrackerDatabase.GetTechTypesInRange(((Component)room).transform.position, room.GetScanRange(), (ICollection<TechType>)hashSet);
							if ((int)room.typeToScan != 0)
							{
								hashSet.Add(room.typeToScan);
							}
							List<TechType> list = hashSet.ToList();
							list.Sort(CompareByName);
							availableTechTypes.Add(((Component)room).gameObject, list);
						}
						VerticalLayoutGroup component = ((Component)scanList).GetComponent<VerticalLayoutGroup>();
						int num4 = Mathf.Max(5, availableTechTypes[((Component)room).gameObject].Count);
						scanList.sizeDelta = new Vector2(scanList.sizeDelta.x, (float)num4 * prefabScanPanelItem.GetComponent<LayoutElement>().minHeight + (float)(num4 - 1) * ((HorizontalOrVerticalLayoutGroup)component).spacing + (float)((LayoutGroup)component).padding.top + (float)((LayoutGroup)component).padding.bottom);
						Dictionary<TechType, Button> scanButtonList = new Dictionary<TechType, Button>();
						foreach (TechType techType in availableTechTypes[((Component)room).gameObject])
						{
							GameObject obj3 = Object.Instantiate<GameObject>(prefabScanPanelItem);
							obj3.transform.SetParent((Transform)(object)scanList, false);
							obj3.GetComponentInChildren<Text>().text = Language.main.Get(TechTypeExtensions.AsString(techType, false));
							Button component2 = obj3.GetComponent<Button>();
							((Selectable)component2).image.sprite = ((techType == room.typeToScan) ? itemBgHover : itemBg);
							SpriteState spriteState = default(SpriteState);
							spriteState.highlightedSprite = ((techType == room.typeToScan) ? null : itemBgHover);
							((Selectable)component2).spriteState = spriteState;
							((UnityEvent)component2.onClick).AddListener((UnityAction)delegate
							{
								//IL_0020: Unknown result type (might be due to invalid IL or missing references)
								//IL_0048: Unknown result type (might be due to invalid IL or missing references)
								//IL_0037: Unknown result type (might be due to invalid IL or missing references)
								//IL_003d: Unknown result type (might be due to invalid IL or missing references)
								//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
								//IL_00c9: Invalid comparison between Unknown and I4
								//IL_017a: Unknown result type (might be due to invalid IL or missing references)
								//IL_018f: Unknown result type (might be due to invalid IL or missing references)
								//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
								//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
								room.StartScanning((TechType)(((int)room.typeToScan == 0 || room.typeToScan != techType) ? ((int)techType) : 0));
								UpdateGUIState((from x in Object.FindObjectsOfType<uGUI_MapRoomScanner>()
									where (Object)(object)x.mapRoom == (Object)(object)room
									select x).FirstOrDefault());
								if ((int)room.typeToScan > 0 && _inRange)
								{
									((Behaviour)scanCircleImage).enabled = true;
									scanCircleImage.sprite = allSprites.Where((Sprite x) => ((Object)x).name == "scan_circle_active").FirstOrDefault();
								}
								else
								{
									((Behaviour)scanCircleImage).enabled = false;
								}
								foreach (KeyValuePair<TechType, Button> item2 in scanButtonList)
								{
									bool flag = item2.Key == room.typeToScan;
									((Selectable)item2.Value).image.sprite = (flag ? itemBgHover : itemBg);
									Button value6 = item2.Value;
									SpriteState spriteState2 = default(SpriteState);
									spriteState2.highlightedSprite = (flag ? null : itemBgHover);
									((Selectable)value6).spriteState = spriteState2;
								}
							});
							scanButtonList.Add(techType, component2);
						}
					}
				}
			}
		};
		Keybinding keybinding = scannerIconGO.AddComponent<Keybinding>();
		keybinding.key = () => settings.scanningKeybinding;
		keybinding.action = action;
		val4 = new EventTrigger.Entry();
		val4.eventID = (EventTriggerType)4;
		((UnityEvent<BaseEventData>)(object)val4.callback).AddListener((UnityAction<BaseEventData>)delegate(BaseEventData data)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Invalid comparison between Unknown and I4
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Invalid comparison between Unknown and I4
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Invalid comparison between Unknown and I4
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Invalid comparison between Unknown and I4
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			PointerEventData val8 = (PointerEventData)(object)((data is PointerEventData) ? data : null);
			if ((int)val8.button != 2)
			{
				Vector3 val9;
				if ((int)val8.button == 0)
				{
					mapRoomMapIcon.ToggleVisible();
					Dictionary<string, PingInstance>.Enumerator enumerator2 = PingManager.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						string key = enumerator2.Current.Key;
						PingInstance value2 = enumerator2.Current.Value;
						if ((int)value2.pingType == 8)
						{
							MapRoomMapIcon mapRoomMapIcon2 = null;
							float num2 = float.MaxValue;
							foreach (MapRoomMapIcon value7 in mapRoomMapIconList.Values)
							{
								val9 = ((Component)value2.origin).transform.position - ((Component)value7.room).transform.position;
								float magnitude2 = val9.magnitude;
								if (magnitude2 < num2 && magnitude2 < value7.room.GetScanRange())
								{
									mapRoomMapIcon2 = value7;
									num2 = magnitude2;
								}
							}
							if (mapRoomMapIcon2 == mapRoomMapIcon && pingMapIconList.TryGetValue(key, out var value3))
							{
								value3?.SetVisible(mapRoomMapIcon.visible);
								UpdateIcons();
							}
						}
					}
				}
				else if ((int)val8.button == 1)
				{
					mapRoomMapIcon.ToggleColor();
					Dictionary<string, PingInstance>.Enumerator enumerator4 = PingManager.GetEnumerator();
					while (enumerator4.MoveNext())
					{
						string key2 = enumerator4.Current.Key;
						PingInstance value4 = enumerator4.Current.Value;
						if ((int)value4.pingType == 8)
						{
							MapRoomMapIcon mapRoomMapIcon3 = null;
							float num3 = float.MaxValue;
							foreach (MapRoomMapIcon value8 in mapRoomMapIconList.Values)
							{
								val9 = ((Component)value4.origin).transform.position - ((Component)value8.room).transform.position;
								float magnitude3 = val9.magnitude;
								if (magnitude3 < num3 && magnitude3 < value8.room.GetScanRange())
								{
									mapRoomMapIcon3 = value8;
									num3 = magnitude3;
								}
							}
							if (mapRoomMapIcon3 == mapRoomMapIcon && pingMapIconList.TryGetValue(key2, out var value5))
							{
								value5?.SetColor(mapRoomMapIcon.colorIndex);
							}
						}
					}
				}
			}
		});
		obj.triggers.Add(val4);
		GameObject val5 = new GameObject("Icon");
		val5.transform.SetParent(scannerIconGO.transform, false);
		Image val6 = val5.AddComponent<Image>();
		val6.sprite = allSprites.Where((Sprite x) => ((Object)x).name == "MapRoom").FirstOrDefault();
		((Graphic)val6).color = Color.black;
		RectTransform rectTransform = ((Graphic)val6).rectTransform;
		if ((((Object)(object)val6.sprite) != null))
		{
			Rect rect = val6.sprite.rect;
			float width = rect.width;
			rect = val6.sprite.rect;
			Vector2 val7 = new Vector2(width, rect.height);
			rect = val6.sprite.rect;
			float width2 = rect.width;
			rect = val6.sprite.rect;
			rectTransform.sizeDelta = val7 / (Mathf.Max(width2, rect.height) / 24f);
		}
		((Transform)rectTransform).localPosition = Vector3.zero;
		SimpleTooltip obj2 = val5.AddComponent<SimpleTooltip>();
		obj2.translate = true;
		obj2.text = "BaseMapRoom";
		return mapRoomMapIcon;
	}

	private static int CompareByName(TechType a, TechType b)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Language main = Language.main;
		string strA = main.Get(TechTypeExtensions.AsString(a, false));
		string strB = main.Get(TechTypeExtensions.AsString(b, false));
		return string.Compare(strA, strB, StringComparison.OrdinalIgnoreCase);
	}

	private void ResetAndResizeTransform(RectTransform rect, Vector2 size)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		rect.pivot = new Vector2(0.5f, 0.5f);
		rect.anchorMin = new Vector2(0.5f, 0.5f);
		rect.anchorMax = new Vector2(0.5f, 0.5f);
		rect.sizeDelta = size;
		((Transform)rect).localPosition = (Vector2)(Vector2.zero);
	}

	private void OnGUI()
	{
	}

	private void UpdateGUIState(uGUI_MapRoomScanner scanner)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (!(((Object)(object)scanner) != null))
		{
			return;
		}
		TechType activeTechType = scanner.mapRoom.GetActiveTechType();
		scanner.resourceListRoot.SetActive((int)activeTechType == 0);
		scanner.scanningRoot.SetActive((int)activeTechType > 0);
		if ((int)activeTechType != 0)
		{
			Sprite val = SpriteManager.Get(activeTechType);
			if ((Object)(object)val != (Object)null)
			{
				scanner.scanningIcon.sprite = val;
				((Behaviour)scanner.scanningIcon).enabled = true;
			}
			else
			{
				((Behaviour)scanner.scanningIcon).enabled = false;
			}
			((TMP_Text)scanner.activeTechTypeLabel).text = Language.main.Get(TechTypeExtensions.AsString(activeTechType, false));
			Utils.PlayFMODAsset(scanner.startScanningSound, ((Component)Player.main).transform, 20f);
		}
		else
		{
			Utils.PlayFMODAsset(scanner.cancelScanningSound, ((Component)Player.main).transform, 20f);
		}
	}

	public void CheckFogmapTexture()
	{
		Material val = materialMapColored;
		if (currentMap.fogmap != null)
		{
			val.SetTexture("_MainTex", (Texture)(currentMap.fogmap.isActive ? ((object)currentMap.fogmap.rt) : ((object)currentMap.fogmap.temp)));
		}
		else
		{
			val.SetTexture("_MainTex", (Texture)null);
		}
	}

	public void ApplySettings()
	{
		Map.CheckBiome();
		CheckFogmapTexture();
		Material val = materialMapColored;
		val.SetTexture("_TextureMap", (Texture)(object)currentMap.main);
		val.SetTexture("_TextureOverlay", (Texture)(object)currentMap.overlay);
		val.SetTexture("_TextureDepth", (Texture)(object)currentMap.depth);
		val.SetTexture("_TexturePalette", (Texture)(object)currentMap.palette);
		val.SetFloat("_Transparency", settings.mapTransparency);
		val.SetFloat("_TransparencyFog", settings.fogTransparency);
		if (Settings.fogStyle == FogStyle.Off || currentMap.fogmap == null)
		{
			val.SetInt("_DisableFog", 1);
		}
		else
		{
			val.SetInt("_DisableFog", 0);
		}
		((Behaviour)mapImage).enabled = false;
		((Graphic)mapImage).material = val;
		((Behaviour)mapImage).enabled = true;
		RescaleIcons();
		if (((Component)((Component)coord).transform.parent).gameObject.activeSelf != Settings.showCoordinates)
		{
			((Component)((Component)coord).transform.parent).gameObject.SetActive(Settings.showCoordinates);
		}
	}

	public void ReloadMaps()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		Map.LoadMaps();
		Map map = (currentMap = Map.All().First());
		Map.CheckBiome(autoSwitchMap: true);
		if (currentMap == map)
		{
			SwitchMap(map);
		}
		if (Map.All().Count > 1)
		{
			((UnityEventBase)mapSwitcher.onClick).RemoveAllListeners();
			((UnityEvent)mapSwitcher.onClick).AddListener((UnityAction)delegate
			{
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				VerticalLayoutGroup component2 = ((Component)mapSwitchPanel).GetComponent<VerticalLayoutGroup>();
				int count = Map.All().Count;
				mapSwitchPanel.sizeDelta = new Vector2(mapSwitchPanel.sizeDelta.x, (float)count * prefabMapSwitchItem.GetComponent<LayoutElement>().minHeight + (float)(count - 1) * ((HorizontalOrVerticalLayoutGroup)component2).spacing + (float)((LayoutGroup)component2).padding.top + (float)((LayoutGroup)component2).padding.bottom);
				((Component)mapSwitchPanel).gameObject.SetActive(!((Component)mapSwitchPanel).gameObject.activeSelf);
				Button[] componentsInChildren = ((Component)mapSwitchPanel).GetComponentsInChildren<Button>();
				if (componentsInChildren.Length != 0 && currentMap != null)
				{
					((Selectable)componentsInChildren[Map.All().FindIndex((Map x) => x == currentMap)]).Select();
				}
			});
			foreach (Transform item in ((Component)mapSwitchPanel).transform)
			{
				Object.Destroy((Object)(object)((Component)item).gameObject);
			}
			foreach (Map o in Map.All())
			{
				GameObject obj = Object.Instantiate<GameObject>(prefabMapSwitchItem);
				obj.transform.SetParent((Transform)(object)mapSwitchPanel, false);
				Button component = obj.GetComponent<Button>();
				((UnityEvent)component.onClick).AddListener((UnityAction)delegate
				{
					SwitchMap(o);
				});
				((Component)component).GetComponentInChildren<TMP_Text>().text = Language.main.Get(o.name);
			}
			((Component)mapSwitcher).gameObject.SetActive(true);
		}
		else
		{
			((Component)mapSwitcher).gameObject.SetActive(false);
			((Component)mapSwitchPanel).gameObject.SetActive(false);
		}
	}

	public void SwitchMap(Map map)
	{
		currentMap = map;
		((Component)mapSwitcher).GetComponentInChildren<TMP_Text>().text = Language.main.Get(map.name);
		ApplySettings();
		if (MapIsOpened())
		{
			UpdateIcons();
		}
		Logger.Write("Map switched to " + map.name);
		if (map.fogmapId == "world")
		{
			lastDefaultMap = map;
		}
	}

	public Controller()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		techMapIconsType = new TechType[3]
		{
			TechType.Wreck,
			TechType.HeatArea,
			TechType.PrecursorPrisonArtifact1
		};
		notesList = new List<Note>();
		worldSize = 4000;
		mapSize = 2000;
		mapMinSize = 1000;
		mapMaxSize = 3000;
		mapScale = 2f;
		allSprites = (Sprite[])(object)new Sprite[0];
		lastPositionForCheck = (Vector2)(Vector2.zero);
		debugMessage1 = "";
		debugMessage2 = "";
	}
}

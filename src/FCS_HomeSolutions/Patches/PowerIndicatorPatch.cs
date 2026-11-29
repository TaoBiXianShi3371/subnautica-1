using System;
using System.Linq;
using FCS_AlterraHub.Helpers;
using FCS_AlterraHub.Model;
using FCS_HomeSolutions.Buildables;
using FCS_HomeSolutions.Mods.Elevator.Mono;
using FCS_HomeSolutions.Mods.PaintTool.Mono;
using FCSCommon.Utilities;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using Action = System.Action;

namespace FCS_HomeSolutions.Patches
{
    [HarmonyPatch(typeof(uGUI_PowerIndicator))]
    [HarmonyPatch("Initialize")]
    class uGUI_PowerIndicator_Initialize_Patch
    {
        private static FCSHUD tracker;

        private static void Postfix(uGUI_PowerIndicator __instance)
        {

            if (IndicatorInstance == null)
            {
                if (Inventory.main == null)
                {
                    return;
                }

                var hudTransform = GameObject.Find("ScreenCanvas").transform.Find("HUD").Find("Content");

                var elevatorHudPrefab = GameObject.Instantiate(ModelPrefab.ElevatorUIPrefab);
                elevatorHudPrefab.transform.SetParent(hudTransform, false);
                elevatorHudPrefab.transform.localScale = new Vector3(2f, 2f, 2f);
                elevatorHudPrefab.transform.SetSiblingIndex(0);
                var elevatorHud = elevatorHudPrefab.AddComponent<ElevatorHUD>();
                elevatorHud.Hide();

                //PaintTool uGUI
                var uGUI_PaintToolColorPicker = GameObject.Instantiate(ModelPrefab.GetPrefab("uGUI_PaintToolColorTemplate",  false));
                uGUI_PaintToolColorPicker.transform.SetParent(hudTransform, false);
                uGUI_PaintToolColorPicker.transform.SetSiblingIndex(0);
                var uGUI_PaintToolColorPickerHud = uGUI_PaintToolColorPicker.AddComponent<uGUI_PaintToolColorPicker>();
                uGUI_PaintToolColorPickerHud.Close();


                //PaintTool Editor uGUI
                var uGUI_PaintToolColorEditor = GameObject.Instantiate(ModelPrefab.GetPrefab("uGUI_PaintToolColorPicker",  false));
                uGUI_PaintToolColorEditor.transform.SetParent(hudTransform, false);
                uGUI_PaintToolColorEditor.transform.SetSiblingIndex(0);
                var uGUI_PaintToolColorEditorHud = uGUI_PaintToolColorEditor.AddComponent<uGUI_PaintToolColorPickerEditor>();
                uGUI_PaintToolColorEditorHud.Close();

                IndicatorInstance = __instance;
            }
        }

        public static uGUI_PowerIndicator IndicatorInstance { get; set; }
    }
    
    public class ElevatorHUD : uGUI_InputGroup, uGUI_IButtonReceiver
    {
        public static ElevatorHUD Main;
        public int MAX_FLOOR_LEVELS = 20;
        private GameObject _grid;
        private FCSElevatorController _currentController;
        private Slider _slider;
        private Toggle _toggle;
        private FCSMessageBox _messageBox;
        private Text _speedAmount;
        internal Action onFloorAdded;
        internal Action onFloorRemoved;
        internal Action onFloorLevelChanged;
        private ToggleGroup _toggleGroup;

        protected override void Update()
        {
            base.Update();
            if (focused && GameInput.GetButtonDown(GameInput.Button.PDA))
            {
                Hide();
            }
        }

        private void Start()
        {
            gameObject.SetActive(false);
        }


        protected override void Awake()
        {
            base.Awake();
            if (Main == null)
            {
                Main = this;
                DontDestroyOnLoad(this);
            }
            else if (Main != null)
            {
                Destroy(gameObject);
                return;
            }

            _grid = GameObjectHelpers.FindGameObject(gameObject, "Content");

            GameObjectHelpers.FindGameObject(gameObject, "CloseBTN").GetComponent<Button>().onClick.AddListener(Hide);
            GameObjectHelpers.FindGameObject(gameObject, "AddBTN").GetComponent<Button>().onClick.AddListener(AddNewItem);
            _speedAmount = GameObjectHelpers.FindGameObject(gameObject, "ElevatorSpeedAmount").GetComponent<Text>();

            if (_messageBox == null)
            {
                _messageBox = GameObjectHelpers.FindGameObject(gameObject, "MessageBox").AddComponent<FCSMessageBox>();
            }

            _toggle = GameObjectHelpers.FindGameObject(gameObject, "ShowRailingsToggle").GetComponent<Toggle>();
            _toggle.onValueChanged.AddListener((
            value =>
            {
                _currentController.ChangeRailingVisibility(value);
            }));
            _slider = GameObjectHelpers.FindGameObject(gameObject, "Slider").GetComponent<Slider>();
            // 8 usable speeds instead of the prefab's 4: snap to 0.5 steps.
            _slider.wholeNumbers = true;
            _slider.minValue = 1f;
            _slider.maxValue = 8f;
            _slider.onValueChanged.AddListener((
            value =>
            {
                value = Mathf.Round(value);
                _speedAmount.text = value.ToString("0");
                _currentController.ChangeSpeed(value);
            }));
        }

        public void Hide()
        {
            Deselect();
        }

        internal void Show(FCSElevatorController controller)
        {
            if (Time.timeSinceLevelLoad < 1f)
            {
                return;
            }
            if (!gameObject.activeInHierarchy)
            {
                gameObject.SetActive(true);
                Select();
            }

            _currentController = controller;
            OnLoadDisplay();
            _toggle.SetIsOnWithoutNotify(controller.IsRailingsVisible());
            _slider.SetValueWithoutNotify(controller.GetSpeedValue());
            _speedAmount.text = controller.GetSpeedValue().ToString("0.00");
            FcsLocalization.LocalizeChildText(gameObject);
            CreateStopButton();
        }

        private void OnLoadDisplay()
        {

            var data = _currentController.GetStoredFloorData().OrderByDescending(x => x.Value.Meters).ToList();

            var total = data.Count - 1;

            for (int i = 0; i < data.Count; i++)
            {
                data.ElementAt(i).Value.FloorIndex = total--;
            }

            foreach (Transform item in _grid.transform)
            {
                Destroy(item.gameObject);
            }

            for (int i = 0; i < data.Count; i++)
            {
                GameObject floorItemPrefab = GameObject.Instantiate(ModelPrefab.ElevatorFloorItemPrefab);
                floorItemPrefab.transform.SetParent(_grid.transform, false);

                var currentElement = data.ElementAt(i);
                var uGUI = floorItemPrefab.AddComponent<ElevatorFloorItem_uGUI>();
                FcsLocalization.LocalizeChildText(floorItemPrefab);
                uGUI.Initialize(_currentController, currentElement.Value.FloorIndex, currentElement.Value.Meters, currentElement.Value.FloorName, currentElement.Key);

            }

        }
        
        private void AddNewItem()
        {
            if (_currentController.GetFloorCount() > MAX_FLOOR_LEVELS)
            {
                ShowMessage($"Elevator floor limit is {MAX_FLOOR_LEVELS}");
                return;
            }

            _currentController.AddNewFloor(Guid.NewGuid().ToString(), "Custom Floor", _currentController.GetNewFloorLevel(), _currentController.GetStoredFloorData().Count);
            OnLoadDisplay();
            onFloorAdded?.Invoke();
        }

        private GameObject _stopButton;

        private void CreateStopButton()
        {
            if (_stopButton != null || _currentController == null) return;

            var template = GameObjectHelpers.FindGameObject(gameObject, "AddBTN");
            if (template == null) return;

            var titleGo = GameObjectHelpers.FindGameObject(gameObject, "AddNewFloorText");
            var titleText = titleGo != null ? titleGo.GetComponent<Text>() : null;
            var titleRect = titleGo != null ? titleGo.GetComponent<RectTransform>() : null;
            var panelRect = gameObject.GetComponent<RectTransform>();

            // Clone the "+" button: it already lives on the UI layer, has the right
            // canvas, sprite and button states. Creating a fresh GameObject put it on
            // layer 0, which the UI camera never rendered.
            _stopButton = Instantiate(template, template.transform.parent);
            _stopButton.name = "PauseElevatorBTN";
            _stopButton.SetActive(true);
            SetLayerRecursive(_stopButton, template.layer);

            // The "+" glyph is a CHILD image of the cloned button. Leaving it in
            // place made the pause button look like a second add button.
            foreach (Transform child in _stopButton.transform)
            {
                Destroy(child.gameObject);
            }

            var templateRect = template.GetComponent<RectTransform>();
            var rect = _stopButton.GetComponent<RectTransform>();
            if (rect != null && templateRect != null)
            {
                rect.anchorMin = templateRect.anchorMin;
                rect.anchorMax = templateRect.anchorMax;
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.localScale = templateRect.localScale;
                // Same rect as the "+" button so the round sprite renders at the
                // same visible size (the sprite itself is mostly transparent padding).
                rect.sizeDelta = templateRect.sizeDelta;
            }

            // Sit right after the "Add new floor (Maximum floors: 20)" title. The
            // title is translated at runtime, so its real text width is used
            // instead of a fixed offset (that is what pushed the button off panel).
            float titleRight = 60f;
            float rowY = 171.5f;
            if (titleRect != null)
            {
                rowY = titleRect.anchoredPosition.y;
                float pivotAdjust = (0.5f - titleRect.pivot.x) * titleRect.rect.width;
                float textWidth = titleText != null && titleText.preferredWidth > 0f
                    ? titleText.preferredWidth
                    : titleRect.rect.width;
                titleRight = titleRect.anchoredPosition.x + pivotAdjust + textWidth * 0.5f;
            }

            // The visible circle of the cloned sprite is only ~17% of its rect, so
            // layout uses that visual size instead of the (mostly transparent) rect.
            const float visualSize = 25f;
            const float iconSize = 34f;
            const float labelWidth = 68f;
            float panelHalf = panelRect != null && panelRect.rect.width > 1f ? panelRect.rect.width * 0.5f : 169f;
            float totalWidth = visualSize + 6f + labelWidth;
            float buttonX = Mathf.Min(titleRight + 14f, panelHalf - totalWidth - 6f);
            buttonX = Mathf.Max(buttonX, -panelHalf + totalWidth * 0.5f);

            if (rect != null) rect.anchoredPosition = new Vector2(buttonX, rowY);

            var image = _stopButton.GetComponent<Image>();
            if (image != null)
            {
                // Keep the native round sprite, tinted red so it cannot be
                // mistaken for the blue add button.
                image.color = new Color(0.86f, 0.31f, 0.28f, 1f);
            }

            var button = _stopButton.GetComponent<Button>();
            if (button != null)
            {
                button.targetGraphic = image;
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => _currentController.StopElevator());
            }

            // A small filled square instead of the "+" glyph: the button reads as
            // "stop" and cannot be confused with "add new floor".
            var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            iconGo.transform.SetParent(_stopButton.transform, false);
            iconGo.layer = _stopButton.layer;
            var icon = iconGo.GetComponent<Image>();
            icon.color = new Color(1f, 1f, 1f, 0.95f);
            icon.raycastTarget = false;
            var iconRect = iconGo.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.5f, 0.5f);
            iconRect.anchorMax = new Vector2(0.5f, 0.5f);
            iconRect.pivot = new Vector2(0.5f, 0.5f);
            iconRect.sizeDelta = new Vector2(iconSize, iconSize);
            iconRect.anchoredPosition = Vector2.zero;

            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            labelGo.transform.SetParent(_stopButton.transform.parent, false);
            labelGo.layer = _stopButton.layer;
            SetLayerRecursive(labelGo, _stopButton.layer);

            var label = labelGo.GetComponent<Text>();
            if (titleText != null)
            {
                label.font = titleText.font;
                label.fontSize = Mathf.Max(12, titleText.fontSize - 2);
                label.color = titleText.color;
            }
            else
            {
                label.fontSize = 14;
                label.color = Color.white;
            }
            label.text = FcsLocalization.Localize("Pause Elevator");
            label.alignment = TextAnchor.MiddleLeft;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.raycastTarget = false;

            var labelRect = labelGo.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0.5f, 0.5f);
            labelRect.anchorMax = new Vector2(0.5f, 0.5f);
            labelRect.pivot = new Vector2(0f, 0.5f);
            labelRect.sizeDelta = new Vector2(labelWidth, visualSize);
            labelRect.anchoredPosition = new Vector2(buttonX + visualSize * 0.5f + 4f, rowY);
        }

        private static void SetLayerRecursive(GameObject go, int layer)
        {
            if (go == null) return;
            go.layer = layer;
            foreach (Transform child in go.transform)
            {
                SetLayerRecursive(child.gameObject, layer);
            }
        }

        internal void ShowMessage(string message)
        {
            _messageBox.Show(message, FCSMessageButton.OK, null);
        }

        internal void Refresh()
        {
            OnLoadDisplay();
        }

        public bool OnButtonDown(GameInput.Button button)
        {
            if (button == GameInput.Button.UICancel || button == GameInput.Button.PDA)
            {
                Deselect();
                return true;
            }
            return false;
        }

        public override void OnDeselect()
        {
            base.OnDeselect();
            gameObject.SetActive(false);
        }

        public override void OnReselect(bool lockMovement)
        {
            base.OnReselect(true);
        }
    }

    internal class ElevatorFloorItem_uGUI : MonoBehaviour
    {
        private InputField _floorField;
        private InputField _nameField;
        private string _id;
        private FCSElevatorController _controller;
        private float MAX_FLOOR_LEVEL_IN_METERS = 200f;
        private float _prevMeters;

        public void Initialize(FCSElevatorController controller, int index, float meters, string name, string id)
        {
            GameObjectHelpers.FindGameObject(gameObject, "ItemIndex").GetComponent<Text>().text = index.ToString("D2");

            _controller = controller;

            _id = id;

            _prevMeters = meters;

            _floorField = GameObjectHelpers.FindGameObject(gameObject, "FloorField").GetComponent<InputField>();
            _floorField.SetTextWithoutNotify(!id.Equals("base") ? meters.ToString() : "0");
            _floorField.onEndEdit.AddListener(OnEndFloorEdit);
            _floorField.enabled = !id.Equals("base");

            _floorField.onValueChanged.AddListener(OnValueChanged);

            _nameField = GameObjectHelpers.FindGameObject(gameObject, "NameField").GetComponent<InputField>();
            _nameField.SetTextWithoutNotify(FcsLocalization.LocalizeFloorName(name));
            _nameField.onEndEdit.AddListener(OnEndNameEdit);


            var deleteBtn = GameObjectHelpers.FindGameObject(gameObject, "DeleteBTN").GetComponent<Button>();
            deleteBtn.onClick.AddListener((() =>
            {
                if (controller.DeleteLevel(_id))
                {
                    ElevatorHUD.Main.Refresh();
                    ElevatorHUD.Main.onFloorRemoved?.Invoke();
                }
            }));

            var goToFloorButton = GameObjectHelpers.FindGameObject(gameObject, "GoToFloorBTN").GetComponent<Button>();
            goToFloorButton.onClick.AddListener((() =>
            {
                QuickLogger.Debug($"Attempting to go to floor with Id: {_id}", true);

                if (meters > MAX_FLOOR_LEVEL_IN_METERS)
                {
                    ElevatorHUD.Main.ShowMessage($"Cannot go to floor {name} due to it being over the maximum floor height of {MAX_FLOOR_LEVEL_IN_METERS}m. Please adjust floor level.");
                    return;
                }


                controller.GoToFloor(_id);
            }));
        }

        private void OnValueChanged(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Equals("0"))
            {
                _floorField.SetTextWithoutNotify(_prevMeters.ToString());
                return;
            }

            if (float.Parse(value) > MAX_FLOOR_LEVEL_IN_METERS)
            {
                _floorField.SetTextWithoutNotify(_prevMeters.ToString());
                ElevatorHUD.Main.ShowMessage($"This elevator cannot go higher than {MAX_FLOOR_LEVEL_IN_METERS}m.");
            }
        }

        private void OnEndFloorEdit(string value)
        {
            _controller.UpdateFloor(_id, _nameField.text, float.Parse(value));
            ElevatorHUD.Main.Refresh();
            ElevatorHUD.Main.onFloorLevelChanged?.Invoke();
        }

        private void OnEndNameEdit(string value)
        {
            _controller.UpdateFloor(_id, value, float.Parse(_floorField.text));
        }
    }
}

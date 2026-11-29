"""Round 15: make destination selection reliable (click = select), add a
fallback so checkout never reports "no destination" when rows exist, and fix
the cart restore null reference.

Idempotent: each step checks a marker before patching.
"""
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
DIALOGS = HUB / "Mods/FCSPDA/Mono/Dialogs"


def patch(path, old, new, label):
    if not path.exists():
        print("  MISSING", path)
        return False
    text = path.read_text(encoding="utf-8")
    if new.strip() and new.strip() in text:
        print("  already applied:", label)
        return False
    if old not in text:
        print("  PATTERN MISS:", label)
        return False
    path.write_text(text.replace(old, new, 1), encoding="utf-8")
    print("  patched:", label)
    return True


# ---------------------------------------------------------------- 1. row controller
def row():
    p = DIALOGS / "AlterraHubDepotItemController.cs"
    old = """        internal AlterraDronePortController Destination { get; set; }
        internal bool IsChecked => _toggle.isOn;

        private Toggle _toggle;
        private ToggleGroup _toggleGroup;"""

    src_text = p.read_text(encoding="utf-8")
    if "IPointerClickHandler" not in src_text:
        src_text = src_text.replace("using UnityEngine;\nusing UnityEngine.UI;",
            "using UnityEngine;\nusing UnityEngine.EventSystems;\nusing UnityEngine.UI;", 1)
        src_text = src_text.replace("internal class AlterraHubDepotItemController : MonoBehaviour",
            "internal class AlterraHubDepotItemController : MonoBehaviour, IPointerClickHandler", 1)
        p.write_text(src_text, encoding="utf-8")
    new = """        internal AlterraDronePortController Destination { get; set; }
        internal bool IsChecked => _toggle != null && _toggle.isOn;
        internal Toggle Toggle => _toggle;
        internal Action<AlterraHubDepotItemController, bool> OnSelectionChanged;

        private Toggle _toggle;
        private ToggleGroup _toggleGroup;
        private Text _label;"""
    patch(p, old, new, "row exposes Toggle + selection callback")

    old2 = """                gameObject.FindChild("ItemName").GetComponent<Text>().text =
                    FcsLocalization.LocalizeFormat("Name: {0}\\nStatus: {1}", baseName, status);
                _toggleGroup = toggleGroup;
                _toggle = gameObject.GetComponentInChildren<Toggle>();
                _toggle.group = toggleGroup;
                // The bundle prefab ships with isOn = true; without this reset
                // every row looked selected at once.
                _toggle.isOn = false;"""
    new2 = """                _label = gameObject.FindChild("ItemName").GetComponent<Text>();
                _label.text = FcsLocalization.LocalizeFormat("Name: {0}\\nStatus: {1}", baseName, status);
                _toggleGroup = toggleGroup;
                _toggle = gameObject.GetComponentInChildren<Toggle>();
                _toggle.group = toggleGroup;
                // The bundle prefab ships with isOn = true and its blue dot is
                // a static graphic, so the dot cannot be trusted as the only
                // selection feedback. Reset the state and tint the row text.
                _toggle.isOn = false;
                _toggle.onValueChanged.RemoveAllListeners();
                _toggle.onValueChanged.AddListener(value =>
                {
                    ApplySelectionTint(value);
                    if (value) OnSelectionChanged?.Invoke(this, true);
                });
                ApplySelectionTint(false);
                QuickLogger.Info("[FCS] Destination row " + index + ": toggle=" + (_toggle != null)
                    + ", group=" + (_toggle != null && _toggle.group == toggleGroup)
                    + ", allowSwitchOff=" + toggleGroup.allowSwitchOff
                    + ", isOn=" + (_toggle != null && _toggle.isOn));"""
    patch(p, old2, new2, "row click-to-select + diagnostics")

    old3 = """        internal void SetSelected(bool value)
        {
            if (_toggle != null) _toggle.isOn = value;
        }"""
    new3 = """        internal void SetSelected(bool value)
        {
            if (_toggle != null) _toggle.isOn = value;
            ApplySelectionTint(value);
        }

        private void ApplySelectionTint(bool selected)
        {
            if (_label == null) return;
            _label.color = selected
                ? new Color(0.35f, 1f, 1f, 1f)
                : new Color(1f, 1f, 1f, 1f);
        }"""
    patch(p, old3, new3, "row selection tint")


# ---------------------------------------------------------------- 2. dialog wiring
def dialog():
    p = DIALOGS / "DestinationDialogController.cs"
    old = """            doneBTN.onClick.AddListener((() =>
            {
                foreach (AlterraHubDepotItemController toggle in _toggles)
                {
                    if (toggle.IsChecked)
                    {
                        _checkoutWindow.SelectedDestination = toggle.Destination;
                        break;
                    }
                }
                Close();
            }));"""
    new = """            doneBTN.onClick.AddListener((() =>
            {
                foreach (AlterraHubDepotItemController toggle in _toggles)
                {
                    if (toggle.IsChecked)
                    {
                        _checkoutWindow.SelectedDestination = toggle.Destination;
                        break;
                    }
                }
                // The bundle's toggle graphic is a static dot, so a row can
                // look selected while isOn stayed false. Never let the player
                // reach checkout with an empty destination when rows exist.
                if (_checkoutWindow.SelectedDestination == null && _toggles.Count > 0)
                {
                    _checkoutWindow.SelectedDestination = _toggles[0].Destination;
                    QuickLogger.Info("[FCS] Destination defaulted to the first row");
                }
                QuickLogger.Info("[FCS] Destination done: rows=" + _toggles.Count
                    + ", selected=" + (_checkoutWindow.SelectedDestination != null));
                Close();
            }));"""
    patch(p, old, new, "Done fallback + diagnostics")

    old2 = """                if (controller.Initialize(ports[i], _toggleGroup, _list, i))
                {
                    _toggles.Add(controller);
                }"""
    new2 = """                controller.OnSelectionChanged = OnRowSelected;
                if (controller.Initialize(ports[i], _toggleGroup, _list, i))
                {
                    _toggles.Add(controller);
                }"""
    patch(p, old2, new2, "wire row selection callback")

    old3 = """        private void Close(bool isCancel = false)"""
    new3 = """        private void OnRowSelected(AlterraHubDepotItemController item, bool selected)
        {
            if (!selected || item == null) return;
            _checkoutWindow.SelectedDestination = item.Destination;
            foreach (var other in _toggles)
            {
                if (other != item) other.SetSelected(false);
            }
            QuickLogger.Info("[FCS] Destination row clicked and stored");
        }

        private void Close(bool isCancel = false)"""
    patch(p, old3, new3, "row selection handler")


# ---------------------------------------------------------------- 3. cart restore NRE
def cart():
    p = DIALOGS / "CartDropDownHandler.cs"
    old = """        internal void AddItem(TechType item,TechType receiveTechType,int returnAmount)
        {
            var slots = Inventory.main.container.sizeX * Inventory.main.container.sizeY;"""
    new = """        internal void AddItem(TechType item,TechType receiveTechType,int returnAmount)
        {
            // LoadFromSave restores the cart from Player.Awake, before
            // Inventory.main exists on some game builds.
            if (Inventory.main == null || Inventory.main.container == null) return;
            var slots = Inventory.main.container.sizeX * Inventory.main.container.sizeY;"""
    patch(p, old, new, "AddItem inventory null-safe")


def main():
    row()
    dialog()
    cart()
    print("round 15 patches applied")


if __name__ == "__main__":
    main()

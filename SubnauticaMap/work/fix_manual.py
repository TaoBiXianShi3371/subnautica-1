import pathlib

root = pathlib.Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1/SubnauticaMap/src/SubnauticaMap/SubnauticaMap")


def edit(name, reps):
    p = root / name
    s = p.read_text(encoding="utf-8")
    for a, b in reps:
        if a not in s:
            print(f"MISS [{name}]: {a.splitlines()[0][:64]}")
        s = s.replace(a, b)
    p.write_text(s, encoding="utf-8")


# --- SM_InputField: base calls + hidden Validate -------------------------------
edit("SM_InputField.cs", [
    ("((TMP_InputField)this).Awake();", "base.Awake();"),
    ("((TMP_InputField)this).onValidateInput", "onValidateInput"),
    ("((UIBehaviour)this).Start();", "base.Start();"),
    ("((UnityEvent<string>)(object)((TMP_InputField)this).onEndEdit)", "onEndEdit"),
    ("((TMP_InputField)this).Validate(text, pos, ch)", "base.Validate(text, pos, ch)"),
    ("((TMP_InputField)this).SelectAll();", "base.SelectAll();"),
    ("((TMP_InputField)this).OnSelect(eventData);", "base.OnSelect(eventData);"),
    ("((TMP_InputField)this).OnDeselect(eventData);", "base.OnDeselect(eventData);"),
    ("protected char Validate(string text, int pos, char ch)",
     "private new char Validate(string text, int pos, char ch)"),
])

# --- SelectableWrapper.ProcessButton signatures -------------------------------
for name in ("uGUI_PingEntry_GetSelectables_Patch.cs", "uGUI_PingTab_Awake_Patch.cs"):
    edit(name, [
        ("internal delegate bool ProcessButton(Button button);\n\n", ""),
        ("(ProcessButton)delegate(Button button)", "delegate(GameInput.Button button)"),
        ("public static ProcessButton _003C_003E9__0_1;",
         "public static SelectableWrapper.ProcessButton _003C_003E9__0_1;"),
        ("internal bool _003CPrefix_003Eb__0_1(Button button)",
         "internal bool _003CPrefix_003Eb__0_1(GameInput.Button button)"),
        ("if ((int)button == 4)", "if (button == GameInput.Button.LeftHand)"),
        ("ProcessButton val2 = delegate(Button button)",
         "SelectableWrapper.ProcessButton val2 = delegate(GameInput.Button button)"),
        ("(ProcessButton)obj", "(SelectableWrapper.ProcessButton)obj"),
    ])

# --- ImageUtils: enum defaults + Object alias -------------------------------
edit("ImageUtils.cs", [
    ("SpriteMeshType spriteType = 1)", "SpriteMeshType spriteType = (SpriteMeshType)1)"),
    ("TextureFormat format = 12)", "TextureFormat format = (TextureFormat)12)"),
    ("using UnityEngine;\n", "using UnityEngine;\nusing Object = UnityEngine.Object;\n"),
])

# --- Controller ------------------------------------------------------------
edit("Controller.cs", [
    ("using UnityEngine.UI;\n", "using UnityEngine.UI;\nusing Object = UnityEngine.Object;\n"),
    ("val4 = new Entry();", "val4 = new EventTrigger.Entry();"),
    ("((RaycastResult)(ref val2))", "val2"),
    ("val2.module.eventCamera, ref val4)", "val2.module.eventCamera, out val4)"),
    ("val.GetVector2((Button)45)", "val.GetVector2((GameInput.Button)45)"),
    ("val.GetVector2((Button)34)", "val.GetVector2((GameInput.Button)34)"),
    ("val.GetVector2((Button)47)", "val.GetVector2((GameInput.Button)47)"),
    ("val.GetVector2((Button)46)", "val.GetVector2((GameInput.Button)46)"),
    ("ButtonClickedEvent", "Button.ButtonClickedEvent"),
    ("Vector4.op_Implicit(", "(Vector4)("),
    # techMapIconsType: values recovered from the FieldRVA blob (10002, 3033, 4220)
    ("""		TechType[] array = new TechType[3];
		RuntimeHelpers.InitializeArray(array, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
		techMapIconsType = (TechType[])(object)array;""",
     """		techMapIconsType = new TechType[3]
		{
			TechType.Wreck,
			TechType.HeatArea,
			TechType.PrecursorPrisonArtifact1
		};"""),
    ("		((MonoBehaviour)this)._002Ector();\n", ""),
    # GetBiome() returns null off the streamed world; dereferencing it threw NRE every frame
    ("""			Vector2 val5 = val4 * mapScale;
				coord.text = Language.main.Get(LargeWorld.main.GetBiome(new Vector3(val5.x, 0f, val5.y)).ToUpper()) ?? "";""",
     """			Vector2 val5 = val4 * mapScale;
				// LargeWorld.GetBiome returns null for positions outside the streamed
				// world (and before the world is mounted). Dereferencing it threw a
				// NullReferenceException every frame while the cursor rested on the map.
				string biome = LargeWorld.main.GetBiome(new Vector3(val5.x, 0f, val5.y));
				coord.text = (biome != null ? Language.main.Get(biome.ToUpper()) : null) ?? "";"""),
    # leaving the game world destroys Player.main and uGUI_CameraDrone.main
    ("if (!isStarted || uGUI.isIntro || LaunchRocket.isLaunching)",
     "if (!isStarted || uGUI.isIntro || LaunchRocket.isLaunching || Player.main == null)"),
    ("MapRoomCamera camera = uGUI_CameraDrone.main.GetCamera();",
     "MapRoomCamera camera = (uGUI_CameraDrone.main != null) ? uGUI_CameraDrone.main.GetCamera() : null;"),
])

# --- TechMapIcon: Color32 -> Color implicit conversion ---------------------
edit("TechMapIcon.cs", [
    ("public static Color[] colors = (Color[])(object)new Color[5]", "public static Color[] colors = new Color[5]"),
    ("Color32.op_Implicit(", "("),
])

# --- Storage: nested AsyncOperation type ----------------------------------
edit("Storage.cs", [
    ("LoadOperation loadOp = userStorage.LoadFilesAsync",
     "UserStorageUtils.LoadOperation loadOp = userStorage.LoadFilesAsync"),
    ("((AsyncOperation)loadOp)", "((UserStorageUtils.AsyncOperation)loadOp)"),
])

print("done")

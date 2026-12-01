"""Fix pass 2 for LaserCannon: drop unused helpers (dead code first) and qualify the types ILSpy lost."""
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
D = ROOT / "work" / "decompiled"
CSPROJ = ROOT / "src" / "LaserCannon" / "LaserCannon.csproj"


def edit(path, pairs):
    p = Path(path)
    t = p.read_text(encoding="utf-8")
    for old, new in pairs:
        if old not in t:
            print("  MISS", p.name, old[:60])
        t = t.replace(old, new)
    p.write_text(t, encoding="utf-8")
    print("  ok", p.name)


# 1. csproj: keep only the four helpers this mod actually references.
t = CSPROJ.read_text(encoding="utf-8")
t = t.replace(
    '    <Compile Remove="..\\..\\work\\decompiled\\Common\\ConsoleCommand.cs" />',
    '    <Compile Remove="..\\..\\work\\decompiled\\Common\\ConsoleCommand.cs" />\n'
    '    <!-- Unreferenced helpers (checked with grep): InputHelper, DebugHelper, ReflectionHelper,\n'
    '         ArrayUtils, ConfigManager, SelfDestruct, GraphicsHelper, UnityHelper. -->\n'
    '    <Compile Remove="..\\..\\work\\decompiled\\Common.Helpers\\**\\*.cs" />\n'
    '    <Compile Include="..\\..\\work\\decompiled\\Common.Helpers\\ColorHelper.cs" />\n'
    '    <Compile Include="..\\..\\work\\decompiled\\Common.Helpers\\ObjectHelper.cs" />\n'
    '    <Compile Include="..\\..\\work\\decompiled\\Common.Helpers\\GameHelper.cs" />\n'
    '    <Compile Include="..\\..\\work\\decompiled\\Common.Helpers\\Indestructible.cs" />')
CSPROJ.write_text(t, encoding="utf-8")
print("  ok csproj")

# 2. ColorHelper: Color32.op_Implicit is an operator call, not a method.
edit(D / "Common.Helpers" / "ColorHelper.cs", [
    ("Color32.op_Implicit(new Color32(", "(Color)new Color32("),
])

# 3. LaserCannonControl: nested types ILSpy dropped + ref/out.
edit(D / "LaserCannon" / "LaserCannonControl.cs", [
    ("(TextType)0", "(HandReticle.TextType)0"),
    ("(TextType)1", "(HandReticle.TextType)1"),
    ("(Button)44", "(GameInput.Button)44"),
    ("(Button)4", "(GameInput.Button)4"),
    ("new OnToggle(OnToggle)", "new QuickSlots.OnToggle(OnToggle)"),
    ("(HandleFunction<Mode>)OnPlayerModeChanged", "(Event<Player.Mode>.HandleFunction)OnPlayerModeChanged"),
    ("(HandleFunction<bool>)OnConfigChanged", "(Event<bool>.HandleFunction)OnConfigChanged"),
    ("ref targetGameobject, ref targetDist", "out targetGameobject, out targetDist"),
    ("ref item, ref val", "out item, out val"),
])

# 4. LaserCannonPrefab: nested types + required member.
edit(D / "LaserCannon" / "LaserCannonPrefab.cs", [
    ("(BackgroundType)0", "(CraftData.BackgroundType)0"),
    ("new CraftTreeType((Type)6,", "new CraftTreeType((CraftTree.Type)6,"),
    ("\tinternal LaserCannonPrefab()", "\t[SetsRequiredMembers]\n\tinternal LaserCannonPrefab()"),
])

# 5. Plugin: protected Logger through a base-typed qualifier.
edit(D / "LaserCannon" / "LaserCannon.cs", [
    ("((BaseUnityPlugin)this).Logger.LogInfo((object)\"Awake\");", "base.Logger.LogInfo((object)\"Awake\");"),
])

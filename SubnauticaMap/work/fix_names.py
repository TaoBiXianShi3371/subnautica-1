import pathlib

root = pathlib.Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1/SubnauticaMap/src/SubnauticaMap/SubnauticaMap")
p = root / "Controller.cs"
s = p.read_text(encoding="utf-8")

reps = [
    # static array init -> explicit values (from FieldRVA data: 10002, 3033, 4220)
    ("""		TechType[] array = new TechType[3];
		RuntimeHelpers.InitializeArray(array, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
		techMapIconsType = (TechType[])(object)array;""",
     """		techMapIconsType = new TechType[3]
		{
			TechType.Wreck,
			TechType.HeatArea,
			TechType.PrecursorPrisonArtifact1
		};"""),
    # implicit base ctor call
    ("		((MonoBehaviour)this)._002Ector();\n", ""),
    # missing namespace qualifiers
    ("Entry val4 = new Entry();", "EventTrigger.Entry val4 = new EventTrigger.Entry();"),
    ("Entry val6 = new Entry();", "EventTrigger.Entry val6 = new EventTrigger.Entry();"),
    ("Entry entry = new Entry();", "EventTrigger.Entry entry = new EventTrigger.Entry();"),
    ("(OnClose)null", "(PDA.OnClose)null"),
    ("LineType lineType", "TMP_InputField.LineType lineType"),
    ("(List<ResourceInfo>)list", "(List<ResourceTrackerDatabase.ResourceInfo>)list"),
    ("(ResourceInfo x) =>", "(ResourceTrackerDatabase.ResourceInfo x) =>"),
    # cursor lock lives in UWE
    ("Utils.lockCursor", "UWE.Utils.lockCursor"),
]

for a, b in reps:
    if a not in s:
        print("MISS:", a.splitlines()[0][:70])
    s = s.replace(a, b)

p.write_text(s, encoding="utf-8")
print("done")

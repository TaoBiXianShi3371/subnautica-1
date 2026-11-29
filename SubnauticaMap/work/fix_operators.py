import pathlib, re

root = pathlib.Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1/SubnauticaMap/src/SubnauticaMap/SubnauticaMap")


def replace_call(s, head, fmt):
    """Replace `head(arg)` occurrences, respecting nested parentheses."""
    out = []
    i = 0
    while True:
        j = s.find(head, i)
        if j < 0:
            out.append(s[i:])
            break
        out.append(s[i:j])
        k = j + len(head)
        if k >= len(s) or s[k] != "(":
            out.append(head)
            i = k
            continue
        depth = 0
        m = k
        while m < len(s):
            if s[m] == "(":
                depth += 1
            elif s[m] == ")":
                depth -= 1
                if depth == 0:
                    break
            m += 1
        inner = s[k + 1:m]
        out.append(fmt(inner))
        i = m + 1
    return "".join(out)


total = 0
for p in root.rglob("*.cs"):
    s = p.read_text(encoding="utf-8")
    orig = s

    # UnityEngine.Object implicit bool -> null check
    s = replace_call(s, "Object.op_Implicit", lambda a: f"(({a}) != null)")
    # Vector2 implicit from Vector3
    s = replace_call(s, "Vector2.op_Implicit", lambda a: f"(Vector2)({a})")

    # missing namespace qualifiers in Controller.cs
    s = s.replace("GameInput.SetBinding((Device)0, (Button)34, (BindingSet)0",
                  "GameInput.SetBinding((GameInput.Device)0, (GameInput.Button)34, (GameInput.BindingSet)0")
    s = s.replace("GameInput.SetBinding((Device)0, (Button)35, (BindingSet)0",
                  "GameInput.SetBinding((GameInput.Device)0, (GameInput.Button)35, (GameInput.BindingSet)0")

    if s != orig:
        n = sum(1 for _ in re.finditer(r"Object\.op_Implicit|Vector2\.op_Implicit", orig))
        total += n
        p.write_text(s, encoding="utf-8")
        print(f"{n:3d}  {p.relative_to(root)}")

print("total calls rewritten:", total)

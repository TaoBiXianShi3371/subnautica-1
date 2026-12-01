"""Normalise ILSpy output for CyclopsLaserCannonModule.

Keeps the raw decompile in work/decompiled_raw and rewrites work/decompiled in place.
Idempotent: run again after adding rules.
"""
import re
import shutil
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SRC = ROOT / "work" / "decompiled"
RAW = ROOT / "work" / "decompiled_raw"


def normalize(s: str) -> str:
    # 1. ((T)(ref v))._002Ector(args);  ->  v = new T(args);
    s = re.sub(
        r"\(\((\w+(?:\.\w+)*)\)\(ref ([A-Za-z_][\w.]*)\)\)\._002Ector\(([^;]*)\);",
        r"\2 = new \1(\3);", s)
    # 2. ((T)(ref v)).Member -> v.Member  (keep the surrounding parens)
    s = re.sub(r"\(\((\w+(?:\.\w+)*)\)\(ref ([A-Za-z_][\w.]*)\)\)", r"(\2)", s)
    # 3. !Object.op_Implicit((Object)(object)x) -> x == null   (must run before rule 4)
    s = re.sub(
        r"!Object\.op_Implicit\(\(Object\)\(object\)(.+?)\)",
        r"\1 == null", s)
    # 4. Object.op_Implicit((Object)(object)x) -> x != null
    s = re.sub(
        r"Object\.op_Implicit\(\(Object\)\(object\)(.+?)\)",
        r"\1 != null", s)
    # 5. ((T)(object)x) -> (x)
    s = re.sub(r"\(\((\w+(?:\.\w+)*)\)\(object\)([A-Za-z_][\w.]*)\)", r"(\2)", s)
    # 6. Vector2.op_Implicit(x) -> (Vector2)(x)   (explicit operator calls are CS0571)
    s = re.sub(r"Vector2\.op_Implicit\((.+?)\)", r"(Vector2)(\1)", s)
    s = re.sub(r"Vector3\.op_Implicit\((.+?)\)", r"(Vector3)(\1)", s)
    s = re.sub(r"Quaternion\.op_Implicit\((.+?)\)", r"(Quaternion)(\1)", s)
    # 7. Xxx.op_Implicit(y) -> (Xxx)(y) for the remaining types we hit
    s = re.sub(r"(\w+(?:\.\w+)*)\.op_Implicit\(([^()]+)\)", r"(\1)(\2)", s)
    return s


def main():
    if not RAW.exists():
        shutil.copytree(SRC, RAW)
    changed = 0
    for f in SRC.rglob("*.cs"):
        raw = f.read_text(encoding="utf-8", errors="ignore")
        new = normalize(raw)
        if new != raw:
            f.write_text(new, encoding="utf-8")
            changed += 1
    print("normalised files:", changed)


if __name__ == "__main__":
    main()

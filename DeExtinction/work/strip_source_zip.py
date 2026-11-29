"""Drop source-zip packaging from every series script: only the installable build is released."""
import re
import pathlib

ROOT = pathlib.Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")

changed = []
for script in sorted(ROOT.glob("*/work/package.py")):
    text = script.read_text(encoding="utf-8")
    original = text

    # remove the source_zip() definition (from its def line up to def main)
    text = re.sub(r"\ndef source_zip\(\):.*?(?=\ndef main\(\):)", "\n", text, flags=re.S)

    # remove every line that mentions src_zip
    text = "\n".join(line for line in text.split("\n") if "src_zip" not in line)

    # collapse the blank lines left behind
    text = re.sub(r"\n{3,}", "\n\n", text)

    if text != original:
        script.write_text(text, encoding="utf-8")
        changed.append(str(script.relative_to(ROOT)))

print("updated:", len(changed))
for c in changed:
    print("  ", c)

# sanity: every script must still compile and must not mention 源码
import py_compile
for script in sorted(ROOT.glob("*/work/package.py")):
    py_compile.compile(str(script), doraise=True)
    if "源码" in script.read_text(encoding="utf-8"):
        print("STILL MENTIONS SOURCE:", script)
print("all package.py compile clean")

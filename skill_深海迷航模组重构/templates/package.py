"""Stage and zip one plugin: DLL + Assets + language + LICENSE. Release ships the build only, never source.

模板：复制到 <系列>/work/package.py，改掉顶部 6 个常量。
按需增删 stage() 里的 copytree 行（没有 Assets / language 的删掉）。
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"<仓库根>")                 # 按实际改
SERIES = ROOT / "<系列目录>"
SRC = SERIES / "src" / "<PLUGIN>"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"
ORIGINAL = SERIES / "work" / "original" / "plugins" / "<PLUGIN>"   # 大 bundle 从原包直接复制

VERSION = "<X.Y.Z>"
PLUGIN = "<PLUGIN>"                    # 目录名 = DLL 名（不带 .dll）
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = "<中文名>[_Nautilus]_v{VERSION}.zip"   # 依赖 Nautilus 才加后缀


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "Assets").mkdir(parents=True)
    (plugin_dir / "language").mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")

    # 二选一：小资源从构建输出复制；大 bundle 从原包复制
    shutil.copytree(build / "Assets", plugin_dir / "Assets")
    # shutil.copy2(ORIGINAL / "Assets" / "<bundle>", plugin_dir / "Assets" / "<bundle>")

    for json in (build / "language").glob("*.json"):
        shutil.copy2(json, plugin_dir / "language" / json.name)
    shutil.copy2(LICENSE, plugin_dir / "LICENSE.txt")

    zip_path = OUT / f"{PLUGIN}_v{VERSION}.zip"
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
        for f in sorted(plugin_dir.rglob("*")):
            if f.is_file():
                z.write(f, Path(PLUGIN) / f.relative_to(plugin_dir))
    return zip_path


def main():
    zip_path = stage()
    RELEASE.mkdir(exist_ok=True)
    shutil.copy2(zip_path, RELEASE / RELEASE_NAME.format(VERSION=VERSION))

    with zipfile.ZipFile(zip_path) as z:
        names = z.namelist()
    print(f"{zip_path.name}: {len(names)} files, {zip_path.stat().st_size / 1048576:.1f} MB")
    for n in names:
        print("  ", n)


if __name__ == "__main__":
    main()

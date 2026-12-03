"""Reproducible build for VehicleFramework.

The framework reaches into hundreds of private game members, exactly like the upstream project, which
compiles against a publicized Assembly-CSharp. This script regenerates those compile-time references
(they are gitignored, since they are derived from the game) and then builds the plugin.

Usage:  D:/CODE/python/python.exe work/build.py
"""
import subprocess
import sys
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "VehicleFramework"
WORK = SERIES / "work"
PUBLICIZER = WORK / "publicizer"
PUBLICIZED = WORK / "publicized"
SRC = SERIES / "src" / "VehicleFramework"

GAME = Path(r"D:/game/steam/steamapps/common/Subnautica")
MANAGED = GAME / "Subnautica_Data" / "Managed"

DOTNET = Path(r"D:/TOOL/.NET/dotnet.exe")

# Assemblies the project needs to see as public. Assembly-CSharp covers the game types; CoreModule is
# needed for UnityEventBase.m_Calls, which the colour picker reaches into.
ASSEMBLIES = ["Assembly-CSharp.dll", "UnityEngine.CoreModule.dll"]


def run(args, cwd=None):
    print(">", " ".join(str(a) for a in args))
    result = subprocess.run([str(a) for a in args], cwd=str(cwd) if cwd else None)
    if result.returncode != 0:
        sys.exit(result.returncode)


def main():
    run([DOTNET, "build", "-c", "Release", "-v", "q"], cwd=PUBLICIZER)

    tool = PUBLICIZER / "bin" / "Release" / "net8.0" / "Publicizer.dll"
    if not tool.exists():
        sys.exit("publicizer build output missing")

    args = [DOTNET, tool]
    for name in ASSEMBLIES:
        args += [MANAGED / name, PUBLICIZED / name]
    run(args)

    run([DOTNET, "build", "-c", "Release", "-v", "q"], cwd=SRC)
    print("done:", SRC / "bin" / "Build" / "VehicleFramework.dll")


if __name__ == "__main__":
    main()

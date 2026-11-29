"""Fetch the FCS upstream source (master) into work/fcs_github for the SN pilot.

Only the projects needed for the pilot are fetched: the AlterraHub core,
Home Solutions, the shared FCSCommon project, build targets and metadata.
"""
import os
import urllib.request
from concurrent.futures import ThreadPoolExecutor, as_completed

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "fcs_github")
API = "https://api.github.com/repos/ccgould/FCStudios_SubnauticaMods/git/trees/master?recursive=1"
RAW = "https://raw.githubusercontent.com/ccgould/FCStudios_SubnauticaMods/master/"

PREFIXES = (
    "FCS_AlterraHub/",
    "FCS_HomeSolutions/",
    "FCSCommon/",
    "VersionChecker/FCS_AlterraHub/",
    "VersionChecker/FCS_HomeSolutions/",
    "Libs/SN_Stable/",
)
ROOT_FILES = {
    "LICENSE.txt", "ChangeLog.md", "Configurations.targets", "GamePaths.targets",
    "References.targets", "BuildEvents.targets", "FCStudios_SubnauticaMods.sln",
}


def get(url, timeout=45):
    req = urllib.request.Request(url, headers={"User-Agent": "workbuddy"})
    return urllib.request.urlopen(req, timeout=timeout).read()


def wanted(path):
    return path in ROOT_FILES or path.startswith(PREFIXES)


def main():
    import json
    tree = json.loads(get(API).decode("utf-8"))["tree"]
    paths = [t["path"] for t in tree if t["type"] == "blob" and wanted(t["path"])]
    print("files to fetch:", len(paths))
    os.makedirs(ROOT, exist_ok=True)

    def fetch(path):
        dest = os.path.join(ROOT, *path.split("/"))
        os.makedirs(os.path.dirname(dest), exist_ok=True)
        data = get(RAW + path)
        with open(dest, "wb") as fh:
            fh.write(data)
        return path, len(data)

    failed = []
    with ThreadPoolExecutor(max_workers=16) as pool:
        futures = [pool.submit(fetch, p) for p in paths]
        for i, fut in enumerate(as_completed(futures), 1):
            try:
                fut.result()
            except Exception as exc:
                failed.append((str(exc),))
            if i % 100 == 0:
                print("  fetched", i, "/", len(paths))
    print("done, failed:", failed[:10])
    cs = sum(1 for p in paths if p.endswith(".cs"))
    print("source .cs files:", cs)


if __name__ == "__main__":
    main()

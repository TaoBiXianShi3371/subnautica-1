import json, os, urllib.request

ROOT = r"D:/CODE/deepseek workspace/subnautica/subnautica-1/CyclopsNuclearReactor/work/github_cnr"
TREE = "https://api.github.com/repos/PrimeSonic/PrimeSonicSubnauticaMods/git/trees/master?recursive=1"
RAW = "https://raw.githubusercontent.com/PrimeSonic/PrimeSonicSubnauticaMods/master/"


def get(url):
    req = urllib.request.Request(url, headers={"User-Agent": "workbuddy"})
    return urllib.request.urlopen(req, timeout=30).read()


tree = json.loads(get(TREE).decode("utf-8"))["tree"]
paths = [t["path"] for t in tree if t["path"].startswith("CyclopsNuclearReactor/") and t["type"] == "blob"]
os.makedirs(ROOT, exist_ok=True)
for path in paths:
    ext = os.path.splitext(path)[1].lower()
    if ext not in (".cs", ".csproj", ".json", ".md", ".targets", ".props"):
        print("skip ", path)
        continue
    dest = os.path.join(ROOT, path.replace("CyclopsNuclearReactor/", "", 1))
    os.makedirs(os.path.dirname(dest), exist_ok=True)
    data = get(RAW + path)
    with open(dest, "wb") as f:
        f.write(data)
    print("saved", path, len(data))

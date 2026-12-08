"""Record official public source candidates without treating them as recovered code.

Only small repository descriptors/licenses are fetched; nothing is executed or
imported into src/. Assembly versions identify candidates, not package patches.
"""
from concurrent.futures import ThreadPoolExecutor
from datetime import datetime, timezone
import hashlib
import json
from pathlib import Path
import urllib.request

ROOT = Path(__file__).resolve().parent.parent
RAW = "https://raw.githubusercontent.com/"


def candidate(repository, revision, license_name, license_path, source_path, package=None, notes=None):
    base = f"https://github.com/{repository}"
    return {"availability": "public-source", "repository": base, "revision": revision,
        "tag": revision if revision not in {"master", "main", "develop"} else None,
        "license": {"name": license_name, "sourceUrl": base+f"/blob/{revision}/{license_path}"},
        "sourceUrl": base+f"/tree/{revision}/{source_path}", "package": package,
        "matchStatus": "upstream-family-candidate", "integrationStatus": "not-imported",
        "notes": notes or ["Exact shipped revision, platform defines, trimming, and local modifications remain unverified."],
        "probeUrls": [RAW+f"{repository}/{revision}/{license_path}"]}


CURATED = {
    "Newtonsoft.Json": candidate("JamesNK/Newtonsoft.Json", "13.0.3", "MIT", "LICENSE.md", "Src/Newtonsoft.Json", "Newtonsoft.Json",
        ["Assembly version 13.0.0.0 is shared by multiple 13.x packages; 13.0.3 is a concrete comparison baseline, not an identified shipped package."]),
    "ZLogger": candidate("Cysharp/ZLogger", "2.5.10", "MIT", "LICENSE", "src/ZLogger", "ZLogger",
        ["Official release tag matches original assembly version 2.5.10.0; full API/body/source correspondence remains unverified."]),
    "Utf8StringInterpolation": candidate("Cysharp/Utf8StringInterpolation", "1.3.1", "MIT", "LICENSE", "src/Utf8StringInterpolation", "Utf8StringInterpolation",
        ["Official release tag matches original assembly version 1.3.1.0; package target and shipped modifications remain unverified."]),
    "com.rlabrecque.steamworks.net": candidate("rlabrecque/Steamworks.NET", "master", "MIT", "LICENSE.txt", "com.rlabrecque.steamworks.net", "com.rlabrecque.steamworks.net"),
    "websocket-sharp": candidate("sta/websocket-sharp", "master", "MIT", "LICENSE.txt", "websocket-sharp", "websocket-sharp",
        ["Original assembly version 1.0.2.35012 is a build version; no exact commit has been matched."]),
    "DOTween": candidate("Demigiant/dotween", "develop", "DOTween custom license", "LICENSE", "_DOTween.Assembly",
        notes=["Public source is available. License permits verbatim redistribution; modified source redistribution is restricted. Exact shipped revision is unknown."]),
    "DOTween.Modules": candidate("Demigiant/dotween", "develop", "DOTween custom license", "LICENSE", "_DOTween.Assembly/DOTween/Modules",
        notes=["Modules are distributed with DOTween; exact source path/revision and license-compatible integration require review."]),
    "Sirenix.Serialization": candidate("TeamSirenix/odin-serializer", "master", "Apache-2.0", "LICENSE", "OdinSerializer",
        notes=["Public OdinSerializer is a family candidate; shipped Sirenix.Serialization assembly/namespace differs. Do not assume Odin Inspector commercial sources are included or that this is an exact match."]),
    "Sirenix.Serialization.Config": candidate("TeamSirenix/odin-serializer", "master", "Apache-2.0", "LICENSE", "OdinSerializer",
        notes=["Configuration assembly may derive from serializer family; no exact config-source mapping is verified."]),
    "Coffee.SoftMaskForUGUI": candidate("mob-sakai/SoftMaskForUGUI", "main", "MIT", "LICENSE.md", "Packages/src", "com.coffee.softmask-for-ugui"),
    "Coffee.SoftMaskForUGUI.R": candidate("mob-sakai/SoftMaskForUGUI", "main", "MIT", "LICENSE.md", "Packages/src", "com.coffee.softmask-for-ugui",
        notes=["Companion assembly identity requires mapping to package asmdefs; current branch is not a shipped-version match."]),
    "uLipSync.Runtime": candidate("hecomi/uLipSync", "main", "MIT", "LICENSE.md", "Assets/uLipSync", "com.hecomi.ulipsync"),
    "kcp": candidate("MirrorNetworking/kcp2k", "master", "MIT", "LICENSE", "kcp2k",
        notes=["Original declares kcp2k.Kcp and KcpClient/Server/Connection plus NonAlloc variants. Useful public ancestor; fork-specific NonAlloc changes and assembly name kcp require comparison."]),
}

COMMERCIAL = {
    "Vuplex.WebView": "https://developer.vuplex.com/webview/overview",
    "Vuplex.WebViewDemos": "https://developer.vuplex.com/webview/overview",
    "DissonanceVoip": "https://placeholder-software.co.uk/dissonance/docs/",
    "Sirenix.Utilities": "https://odininspector.com/",
    "Sirenix.OdinInspector.Attributes": "https://odininspector.com/",
    "PerfectCulling.Runtime": "https://occasoftware.com/assets/perfect-culling",
    "PerfectCulling.Core": "https://occasoftware.com/assets/perfect-culling",
    "PerfectCulling.Shared": "https://occasoftware.com/assets/perfect-culling",
    "JBooth.MicroSplat.Core": "https://www.jbooth.com/microsplat",
}

SEARCHES = [
    {"query": '"Comfort.Common" source GitHub Comfort Unity', "finding": "Consumers/imports found; no authoritative implementation located in this bounded search."},
    {"query": '"Comfort.Unity" "source" library', "finding": "No authoritative source located in this bounded search."},
    {"query": '"where-allocations" source', "finding": "No authoritative source located in this bounded search."},
    {"query": '"com.nvidia.reflex" "github"', "finding": "No exact managed plugin source located; NVIDIA SDK/native source does not establish this wrapper's identity."},
]


def identity(path):
    data = path.read_bytes()
    return {"path": path.relative_to(ROOT).as_posix(), "sha256": hashlib.sha256(data).hexdigest(), "sizeBytes": len(data)}


def fetch(url):
    try:
        request = urllib.request.Request(url, headers={"User-Agent": "GameAssembly-SourceAudit"})
        with urllib.request.urlopen(request, timeout=20) as response:
            data = response.read(1024*1024+1)
            if len(data)>1024*1024:
                raise ValueError("descriptor exceeds 1 MiB bound")
            result = {"url": url, "finalUrl": response.url, "status": response.status,
                "sha256": hashlib.sha256(data).hexdigest(), "sizeBytes": len(data)}
            if "/git/ref/tags/" in url:
                result["tagObject"] = json.loads(data)["object"]
            return result
    except Exception as error:
        return {"url": url, "error": str(error)}


def owned(name):
    return not (name.startswith(("System", "Mono.", "Unity")) or name in {
        "mscorlib", "Microsoft.CSharp", "Microsoft.Bcl.TimeProvider", "Cinemachine", "bsg.microsoft.extensions.objectpool"}) or name in {
        "UnityAsyncOperationsExtensions", "UnityProfilerWrapper"}


def build():
    graph_path = ROOT/"evidence/assembly-graph.json"
    graph = json.loads(graph_path.read_text())
    rows=[]
    for original in graph["assemblies"]:
        name=original["name"]
        if not owned(name):
            continue
        row={"assembly":name, "originalAssemblyVersion":original["version"], "originalCounts":original["counts"],
            "availability":"not-located", "repository":None, "sourceUrl":None, "revision":None, "tag":None,
            "license":None, "matchStatus":"unresolved", "integrationStatus":"not-imported",
            "notes":["No authoritative public source identified by this bounded candidate audit; this is not proof that none exists."],
            "evidence":[identity(ROOT/f"src/{name}/.source-status.json")]}
        if name in CURATED:
            row.update(CURATED[name])
        elif name.startswith("Microsoft.Extensions."):
            revision="v"+original["version"].split(".")[0]+".0.0"
            row.update(candidate("dotnet/runtime",revision,"MIT","LICENSE.TXT",f"src/libraries/{name}",name,
                ["Official runtime release-family baseline follows assembly major version; exact NuGet servicing patch and stripped Unity target are unverified."]))
            row["probeUrls"].append(RAW+f"dotnet/runtime/{revision}/src/libraries/{name}/src/{name}.csproj")
        elif name in COMMERCIAL:
            row.update({"availability":"vendor-product-public-source-not-established","sourceUrl":COMMERCIAL[name],
                "matchStatus":"vendor-family-only","notes":["Vendor product/source availability requires licensed artifact verification; no matching public source or redistribution permission is established here."]})
        elif name=="bsg.componentace.compression.libs.zlib":
            row.update({"availability":"public-source-download","sourceUrl":"https://componentace.com/download/",
                "license":{"name":"BSD-style (vendor description; archive license not yet inspected)","sourceUrl":"https://componentace.com/"},
                "matchStatus":"upstream-family-candidate","package":"ComponentAce ZLIB.NET Free v1.04",
                "notes":["Vendor explicitly offers full C# source. Original version 1.0.3.0 and bsg-prefixed assembly imply a comparison/fork task; SimpleZlibDecompressNonAlloc may be local. Exact archive/license/body match is pending."]})
        elif name in {"Comfort","Comfort.Unity","where-allocations","com.nvidia.reflex.Runtime"}:
            row["searches"]=[x for x in SEARCHES if (name.split('.')[0] in x['query'] or name=='Comfort' and 'Comfort.Common' in x['query'] or name=='com.nvidia.reflex.Runtime' and 'com.nvidia.reflex' in x['query'])]
        if name in {"ZLogger","Utf8StringInterpolation"}:
            row["matchStatus"]="version-matched-release-candidate"
            repo=row["repository"].removeprefix("https://github.com/")
            row["probeUrls"].append(f"https://api.github.com/repos/{repo}/git/ref/tags/{row['revision']}")
        rows.append(row)
    urls=sorted({url for row in rows for url in row.get("probeUrls",[])})
    fetched=dict(zip(urls,ThreadPoolExecutor(max_workers=8).map(fetch,urls)))
    for row in rows:
        row["officialArtifactProbes"]=[fetched[url] for url in row.pop("probeUrls",[])]
        for probe in row["officialArtifactProbes"]:
            if probe.get("tagObject",{}).get("type")=="commit":
                row["candidateCommit"]=probe["tagObject"]["sha"]
    return {"schemaVersion":1,"checkedAtUtc":datetime.now(timezone.utc).isoformat(),
        "scope":"Non-Unity/non-framework original images, including Microsoft.Extensions and game-specific Unity-prefixed helpers. Framework and Unity package candidates are cataloged separately by other agents.",
        "inputs":[identity(graph_path),identity(Path(__file__))], "assemblies":rows,
        "summary":{"assemblies":len(rows),"exactShippedSourceMatches":0,"sourceImports":0,
            "availability":{key:sum(row['availability']==key for row in rows) for key in sorted({row['availability'] for row in rows})}},
        "nonOriginalComponents":[
            {"name":"Utf8Json","originalAssemblyPresent":False,"sourceUrl":"https://github.com/neuecc/Utf8Json",
             "note":"No Utf8Json image/type namespace found. System.Text.Json.Utf8JsonReader/Writer names do not identify this different library."},
            {"name":"JetBrains.Annotations","originalAssemblyPresent":False,"sourceUrl":"https://github.com/JetBrains/JetBrains.Annotations",
             "note":"Annotation types appear in UnityEngine.CoreModule, covered by the Unity source audit; no extra original assembly/project is added."}],
        "limitations":["Source availability is distinct from exact provenance and implementation verification.",
            "IL2CPP stripping can remove upstream types/methods; original counts alone cannot prove a source revision mismatch.",
            "No original game/native code or downloaded plugin was executed. No upstream body is imported, compiled, or counted as recovered by this catalog.",
            "Unresolved game-specific entries were inventoried rather than exhaustively searched. Moving branch URLs require pinning and API/body comparison before source integration."]}


if __name__=="__main__":
    report=build()
    output=ROOT/"evidence/upstream-library-sources.json"
    output.write_text(json.dumps(report,indent=2)+"\n",encoding="utf-8")
    print(json.dumps(report['summary'],indent=2))
    print(json.dumps([{'assembly':row['assembly'],'probeErrors':[p for p in row['officialArtifactProbes'] if 'error' in p]}
        for row in report['assemblies'] if any('error' in p for p in row['officialArtifactProbes'])],indent=2))

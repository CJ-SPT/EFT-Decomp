"""Keep game source projects and external DLL dependencies in the solution."""
import json
from pathlib import Path
import re
import uuid
import xml.etree.ElementTree as ET

C_SHARP = "{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}"
FOLDER = "{2150E333-8FDC-42A3-9474-1A3956D46DE8}"
FOLDER_GUID = "{" + str(uuid.uuid5(uuid.NAMESPACE_URL, "GameAssembly/Assemblies")).upper() + "}"
DLL_FOLDER_GUID = "{" + str(uuid.uuid5(uuid.NAMESPACE_URL, "GameAssembly/DllReferences")).upper() + "}"
BLOCK = re.compile(r'^Project\("(?P<type>\{[^}]+\})"\) = "(?P<name>[^"]+)", "(?P<path>[^"]+)", "(?P<guid>\{[^}]+\})"\n.*?^EndProject\n', re.M | re.S)


def project_guid(path):
    return "{" + str(uuid.uuid5(uuid.NAMESPACE_URL, "GameAssembly/" + path.replace("\\", "/").lower())).upper() + "}"


def update(root):
    graph = json.loads((root/"evidence/assembly-graph.json").read_text(encoding="utf-8-sig"))
    originals = {a["name"]: a for a in graph["assemblies"]}
    scope = json.loads((root/"config/source-scope.json").read_text(encoding="utf-8-sig"))
    expected, dlls = set(scope["sourceAssemblies"]), set(scope["dllAssemblies"])
    if expected & dlls or expected | dlls != set(originals):
        raise ValueError("source/DLL scope must partition all original assemblies")
    statuses = {}
    for path in (root/"src").glob("*/.source-status.json"):
        status = json.loads(path.read_text(encoding="utf-8-sig"))
        name = status["assembly"]
        if name in statuses or name not in expected:
            raise ValueError(f"duplicate/nonoriginal source status: {name}")
        project_path = status["projectPath"].replace("\\", "/")
        project = (root/project_path).resolve()
        if not project.is_relative_to(root/"src") or not project.is_file():
            raise ValueError(f"missing source project: {project_path}")
        if ET.parse(project).findtext(".//AssemblyName") != name:
            raise ValueError(f"project assembly identity differs: {project_path}")
        if status["role"] not in ("reviewed", "declaration", "mixed"):
            raise ValueError(f"unknown recovery role: {name}")
        if status["defaultSolutionBuild"] and status["role"] != "reviewed":
            raise ValueError(f"unreviewed source enabled for default build: {name}")
        statuses[name] = status
    if set(statuses) != expected:
        raise ValueError(f"incomplete source tree: {len(statuses)}/{len(expected)} original projects")
    solution = root/"GameAssembly.sln"
    text = solution.read_text(encoding="utf-8-sig").replace("\r\n", "\n")
    original = text
    removed, kept = set(), []
    for match in BLOCK.finditer(text):
        path = match["path"].replace("\\", "/")
        source = path.startswith(("managed/", "reference/", "src/"))
        folder = match["type"] == FOLDER and match["name"] in ("Managed", "Declaration reference", "Assemblies", "Game assemblies", "DLL references")
        if source or folder:
            removed.add(match["guid"])
        else:
            kept.append(match.group(0))
    text = BLOCK.sub("", text)
    text = "".join(line for line in text.splitlines(keepends=True) if not any(guid in line for guid in removed))
    blocks = "".join(kept)
    blocks += f'Project("{FOLDER}") = "Game assemblies", "Game assemblies", "{FOLDER_GUID}"\nEndProject\n'
    blocks += f'Project("{FOLDER}") = "DLL references", "DLL references", "{DLL_FOLDER_GUID}"\n\tProjectSection(SolutionItems) = preProject\n'
    for name in sorted(dlls, key=str.lower):
        path = "..\\..\\IL2CPP Dump\\DummyDll\\" + originals[name]["image"]
        if not (root/path.replace("\\", "/")).is_file():
            raise ValueError(f"missing original DLL reference: {name}")
        blocks += f"\t\t{path} = {path}\n"
    blocks += "\tEndProjectSection\nEndProject\n"
    ordered = sorted(statuses.items(), key=lambda item: (item[0] != "Assembly-CSharp", item[0].lower()))
    for name, status in ordered:
        path = status["projectPath"].replace("/", "\\")
        guid = project_guid(status["projectPath"])
        blocks += f'Project("{C_SHARP}") = "{name}", "{path}", "{guid}"\nEndProject\n'
    index = text.find("Global\n")
    if index < 0:
        raise ValueError("missing solution Global section")
    text = text[:index] + blocks + text[index:]
    configs = re.search(r'GlobalSection\(SolutionConfigurationPlatforms\) = preSolution\n(.*?)\tEndGlobalSection', text, re.S)
    if not configs:
        raise ValueError("missing solution configurations")
    configurations = [line.strip().split(" = ", 1)[0] for line in configs[1].splitlines() if " = " in line]
    rows, nested = [], []
    for name, status in ordered:
        guid = project_guid(status["projectPath"])
        for config in configurations:
            target = config.split("|")[0] + "|Any CPU"
            rows.append(f"\t\t{guid}.{config}.ActiveCfg = {target}\n")
            if status["defaultSolutionBuild"]:
                rows.append(f"\t\t{guid}.{config}.Build.0 = {target}\n")
        nested.append(f"\t\t{guid} = {FOLDER_GUID}\n")
    marker = "GlobalSection(ProjectConfigurationPlatforms) = postSolution\n"
    if marker not in text:
        raise ValueError("missing project configurations")
    text = text.replace(marker, marker+"".join(rows), 1)
    marker = "GlobalSection(NestedProjects) = preSolution\n"
    if marker in text:
        text = text.replace(marker, marker+"".join(nested), 1)
    else:
        text = text.replace("EndGlobal\n", "\t"+marker+"".join(nested)+"\tEndGlobalSection\nEndGlobal\n")
    if text != original:
        solution.write_text(text, encoding="utf-8-sig", newline="\r\n")
    return {"gameSourceProjects": len(statuses), "externalDllReferences": len(dlls), "originalAssembliesAccountedFor": len(originals), "reviewed": sum(s["role"] == "reviewed" for s in statuses.values()),
            "declaration": sum(s["role"] == "declaration" for s in statuses.values()),
            "mixed": sum(s["role"] == "mixed" for s in statuses.values()), "oneSourceTree": "src/"}


if __name__ == "__main__":
    print(json.dumps(update(Path(__file__).resolve().parent.parent)))

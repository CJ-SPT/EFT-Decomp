"""Run pinned CSharpier with a byte-exact source journal and XML scope checks.

CSharpier's normal C# syntax-tree validation stays enabled. This journal is
separate from body recovery: formatting must never count as recovered behavior.
"""
import argparse
from datetime import datetime, timezone
import hashlib
import json
from pathlib import Path
import subprocess
import uuid
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
SUFFIXES = {'.cs', '.csx', '.csproj', '.props', '.targets', '.proj', '.slnx'}


def sha(data):
    return hashlib.sha256(data).hexdigest()


def xml_shape(data):
    def node(element):
        text = element.text or ''
        tail = element.tail or ''
        return (element.tag, sorted(element.attrib.items()), text if text.strip() else '',
                [node(child) for child in element], tail if tail.strip() else '')
    return node(ET.fromstring(data))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--check', action='store_true', help='Check the configured repository formatting without writing files.')
    args = parser.parse_args()
    command = ['dotnet', 'csharpier', 'check' if args.check else 'format', '.', '--include-generated']
    if args.check:
        raise SystemExit(subprocess.run(command, cwd=ROOT).returncode)
    command += ['--no-cache']
    names = subprocess.check_output(['git', 'ls-files', '--cached', '--others', '--exclude-standard', '-z'], cwd=ROOT).decode().split('\0')
    paths = sorted({name for name in names if name and (ROOT/name).is_file() and Path(name).suffix in SUFFIXES})
    before = {name:(ROOT/name).read_bytes() for name in paths}
    run_id = datetime.now(timezone.utc).strftime('%Y%m%d-%H%M%S')+'-'+uuid.uuid4().hex[:8]
    directory = ROOT/'out/formatting'/run_id
    if not directory.resolve().is_relative_to(ROOT.resolve()):
        raise ValueError('formatting output resolves outside the workspace')
    directory.mkdir(parents=True)
    for name, data in before.items():
        snapshot = directory/'before'/name
        snapshot.parent.mkdir(parents=True, exist_ok=True)
        snapshot.write_bytes(data)
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=600)
    log = directory/'formatter.log'
    log.write_text(result.stdout+result.stderr)
    rows = []
    for name, data in before.items():
        after = (ROOT/name).read_bytes()
        if after == data:
            continue
        if Path(name).suffix not in ('.cs', '.csx') and xml_shape(data) != xml_shape(after):
            raise ValueError('formatted MSBuild/XML content changed: '+name)
        rows.append({'path':name,'beforeSha256':sha(data),'afterSha256':sha(after),
                     'beforeBytes':len(data),'afterBytes':len(after),
                     'verification':'CSharpier C# syntax-tree validation enabled' if Path(name).suffix in ('.cs','.csx') else 'XML element/attribute/text scope matched'})
    report = {'schemaVersion':1,'status':'passed' if result.returncode==0 else 'formatter-failed',
        'scope':'Formatting only; original game identifiers and method behavior are not reimplemented by the formatter.',
        'command':command,'skipSyntaxTreeValidation':False,
        'formatterVersion':subprocess.check_output(['dotnet','csharpier','--version'],cwd=ROOT,text=True).strip(),
        'configuration':{'editorConfigSha256':sha((ROOT/'.editorconfig').read_bytes()),'toolManifestSha256':sha((ROOT/'dotnet-tools.json').read_bytes())},
        'sourceFilesConsidered':len(paths),'changedFiles':rows,'snapshotDirectory':str(directory/'before'),
        'log':{'path':str(log),'sha256':sha(log.read_bytes())},'exitCode':result.returncode}
    report_path = directory/'formatting.json'
    report_path.write_text(json.dumps(report,indent=2)+'\n')
    print('FORMATTING_JOURNAL='+str(report_path))
    print('FORMATTING_RESULT exit='+str(result.returncode)+' changedFiles='+str(len(rows)))
    if result.returncode:
        print((result.stdout+result.stderr)[-6000:])
    raise SystemExit(result.returncode)


if __name__ == '__main__':
    main()

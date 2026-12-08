"""Promote a frozen native leaf collection, then verify actual C# statements.

This makes no changes to the shared Main status/member map or Git. Global
coverage is merged separately after every concurrent recovery slice is frozen.
"""
from collections import defaultdict
import hashlib
import json
from pathlib import Path
import re
import subprocess

from inspect_renderstack_leaf_accessors import EXCLUDED, THROW, normalize
from inspect_registration import fingerprint

ROOT = Path(__file__).resolve().parents[1]
HEADER = re.compile(r'(?m)^(?P<bom>\ufeff?)// UNRECOVERED SOURCE DECLARATION[^\r\n]*\r?\n// Concrete managed bodies throw[^\r\n]*')


def sha(data):
    return hashlib.sha256(data).hexdigest()


def main():
    collection_path = ROOT/'out/renderstack-leaf-accessors/candidates.json'
    collection = json.loads(collection_path.read_text())
    destination = ROOT/'evidence/renderstack-leaf-accessors-recovery.json'
    if destination.exists():
        raise ValueError('Leaf promotion already exists; refusing a second source rewrite')
    for identity in collection['sourceInputs']+[collection['binary'],collection['metadata'],collection['registration']]:
        if sha(Path(identity['path']).read_bytes()) != identity['sha256']:
            raise ValueError('Native collector input changed: '+identity['path'])
    decoder = json.loads(Path(collection['decoderOutput']['path']).read_text())
    instructions = {job['address']:job['instructions'] for job in decoder}
    by_source = defaultdict(list)
    methods = []
    for row in collection['candidates']:
        address = int(row['native']['va'], 16)
        stream = instructions[address]
        if sum(item['length'] for item in stream) != row['native']['length'] or stream[-1]['flow'] != 'Return' or any(item['flow']!='Next' for item in stream[:-1]):
            raise ValueError('Native leaf does not contain a complete Next*/RET stream')
        field = row.get('field')
        compact_field = {key:field[key] for key in ('token','name','sourceName','nativeOffset','storageKind','fieldOffsetEntryFileOffset')} if field else None
        if compact_field:
            compact_field.update({'kind':field['type']['kind'],'typeIndex':field['typeIndex']})
        methods.append({'originalToken':row['originalToken'],'dummyToken':row['dummyToken'],'methodIndex':row['methodIndex'],
            'declaringType':row['declaringType'],'typeDefinitionIndex':row['typeDefinitionIndex'],'method':row['method'],'sourceFile':row['sourceFile'],
            'nativeRva':row['native']['rva'],'nativeFileOffset':row['native']['fileOffset'],'bytesHex':row['native']['bytesHex'],
            'pattern':row['pattern'],'returnKind':row['returnType']['kind'],'field':compact_field,'statement':row['statement']})
        by_source[row['sourceFile']].append(row)
    if len({row['originalToken'] for row in methods}) != len(methods):
        raise ValueError('Duplicate original member in promotion collection')
    baseline = subprocess.check_output(['git','rev-parse','HEAD'],cwd=ROOT,text=True).strip()
    tree = subprocess.check_output(['git','ls-tree','-rz',baseline,'--','src/RenderStack'],cwd=ROOT)
    blobs = {}
    for entry in tree.split(b'\0'):
        if not entry:
            continue
        metadata, path = entry.split(b'\t',1)
        blobs[path.decode()] = metadata.split()[-1].decode()
    snapshots = ROOT/'out/renderstack-leaf-accessors/source-before'
    sources = []
    # Validate every source before changing any of them.
    prepared = []
    for relative, rows in by_source.items():
        if relative in EXCLUDED:
            raise ValueError('Protected inventory source leaked into bulk promotion')
        path = (ROOT/'src/RenderStack'/relative).resolve()
        if not path.is_relative_to((ROOT/'src/RenderStack').resolve()):
            raise ValueError('Source path escapes game assembly')
        before = path.read_bytes()
        expected = {row['sourceBefore']['sha256'] for row in rows}
        if expected != {sha(before)}:
            raise ValueError('Source changed after native collection: '+relative)
        blob_id = hashlib.sha1(b'blob '+str(len(before)).encode()+b'\0'+before).hexdigest()
        if blobs.get('src/RenderStack/'+relative) != blob_id:
            raise ValueError('Source does not match committed recovery baseline: '+relative)
        text = before.decode('utf-8')
        changes = []
        for row in rows:
            matches = [match for match in THROW.finditer(text) if normalize(match['token'])==row['dummyToken']]
            if len(matches) != 1:
                raise ValueError('Selected source marker is missing or repeated')
            match = matches[0]
            indent = match['indent']
            inline = text[text.rfind('\n', 0, match.start())+1:match.start()].strip()
            prefix = '\n' if inline else ''
            if inline:
                line = text[text.rfind('\n', 0, match.start())+1:match.start()]
                indent = re.match(r'[ \t]*', line)[0]+'    '
            newline = '\r\n' if match['cr'] else '\n'
            replacement = (prefix+indent+'// Reimplemented token='+row['originalToken']+' nativeRVA='+row['native']['rva']+'.'+newline+
                           indent+'// Evidence: evidence/renderstack-leaf-accessors-recovery.json.'+newline+indent+row['statement']+match['cr'])
            changes.append((match.start(), match.end(), match[0], replacement))
        after_text = text
        for begin, end, old, replacement in sorted(changes,reverse=True):
            after_text = after_text[:begin]+replacement+after_text[end:]
        header = HEADER.search(after_text)
        header_change = None
        if header:
            newline = '\r\n' if '\r\n' in header[0] else '\n'
            replacement = header['bom']+'// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.'+newline+'// Evidence: evidence/renderstack-leaf-accessors-recovery.json.'
            header_change = (header[0], replacement)
            after_text = after_text[:header.start()]+replacement+after_text[header.end():]
        reverse = after_text
        if header_change:
            reverse = reverse.replace(header_change[1],header_change[0],1)
        for begin, end, old, replacement in changes:
            if reverse.count(replacement) != 1:
                raise ValueError('Cannot uniquely reverse selected source body')
            reverse = reverse.replace(replacement,old,1)
        if reverse.encode('utf-8') != before:
            raise ValueError('Unselected declarations/source text changed')
        after = after_text.encode('utf-8')
        prepared.append((path,relative,before,after))
        sources.append({'sourceFile':relative,'beforeSha256':sha(before),'afterSha256':sha(after),
                        'reversedSourceExactlyMatchesBaseline':True,'recoveredBodies':len(rows)})
    for path, relative, before, after in prepared:
        snapshot = (snapshots/relative).resolve()
        if not snapshot.is_relative_to((ROOT/'out').resolve()):
            raise ValueError('Snapshot path escapes output directory')
        snapshot.parent.mkdir(parents=True,exist_ok=True)
        if snapshot.exists() and snapshot.read_bytes()!=before:
            raise ValueError('An existing source-before snapshot differs')
        snapshot.write_bytes(before)
        path.write_bytes(after)
    # Format only the newly promoted files, then bind proof hashes to those exact bytes.
    changed_paths = [str(path) for path, _, _, _ in prepared]
    for start in range(0, len(changed_paths), 30):
        formatter = subprocess.run(['dotnet', 'csharpier', 'format', *changed_paths[start:start+30]], cwd=ROOT, capture_output=True, text=True, timeout=180)
        if formatter.returncode:
            raise ValueError('CSharpier rejected promoted RenderStack source: '+formatter.stdout+formatter.stderr)
    for entry in sources:
        path = ROOT/'src/RenderStack'/entry['sourceFile']
        entry['afterSha256'] = sha(path.read_bytes())
        entry['sourceFormattedWithPinnedCSharpier'] = True
        entry['reversalScope'] = 'Exact reversal before pinned CSharpier syntax-validated formatting.'
    proof = {'schemaVersion':1,'status':'native-reviewed; managed verification pending','assembly':'RenderStack',
        'scope':collection['scope'],'baselineCommit':baseline,'binary':collection['binary'],'metadata':collection['metadata'],
        'registration':collection['registration'],'nativeCollection':fingerprint(collection_path),'sourceInputs':collection['sourceInputs'],
        'decoderOutput':collection['decoderOutput'],'uniqueNativeBodies':collection['decodedUniqueBodies'],
        'methods':methods,'sourceFiles':sources,'summary':collection['summary'],
        'formatting': {'formatter': 'CSharpier 1.4.2', 'skipSyntaxTreeValidation': False,
                       'configurationInputs': [fingerprint(ROOT/'.editorconfig'), fingerprint(ROOT/'dotnet-tools.json')]},
        'limitations':['Only the selected straight-line native body templates are recovered; no complex behavior is inferred.',
            'Declared owner, exact native type/field offset, original module slot, source Token/Address and emitted field identifier are paired per member.',
            'The verification suite compiles actual recovered statements in isolated scalar/reference fixtures, not complete original classes.',
            'Original constructors, callers and external implementations are not executed; class/assembly completion is not implied.']}
    destination.write_text(json.dumps(proof,indent=2)+'\n')
    project = ROOT/'tools/verify-renderstack-leaf-accessors/VerifyRenderStackLeaves.csproj'
    test = subprocess.run(['dotnet','run','--project',str(project),'--configuration','Release','--verbosity','quiet'],cwd=ROOT,capture_output=True,text=True,timeout=180)
    log = ROOT/'out/renderstack-leaf-accessors/managed-verification.log'
    log.write_text(test.stdout+test.stderr)
    match = re.search(r'LEAF_ACCESSORS_OK methods=(\d+) cases=(\d+) checks=(\d+)',test.stdout)
    if test.returncode or not match or int(match[1])!=len(methods):
        raise ValueError('Actual-source leaf verification failed; inspect '+str(log))
    proof['status']='managed-verified'
    proof['managedVerification']={'methods':int(match[1]),'cases':int(match[2]),'checks':int(match[3]),'log':fingerprint(log),
        'sourceInputs':[fingerprint(path) for path in [project,project.with_name('Program.cs'),project.with_name('Prepare.py'),Path(__file__)]]}
    proof['memberStatusUpdates']={row['originalToken']:{'dummyToken':row['dummyToken'],'sourceFile':row['sourceFile'],
        'evidence':['evidence/renderstack-leaf-accessors-recovery.json'],'status':'managed-verified'} for row in methods}
    destination.write_text(json.dumps(proof,indent=2)+'\n')
    print(match[0])
    print('LEAF_SOURCE_REVERSAL_OK files='+str(len(sources))+' baseline='+baseline[:12])


if __name__ == '__main__':
    main()

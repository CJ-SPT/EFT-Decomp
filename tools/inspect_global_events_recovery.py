"""Validate the complete reconstructed GlobalEvents source without game execution.

Original IL2CPP bytes/metadata are read only. The focused managed verifier links
actual recovered source with explicit dependency fixtures and reviewed PoolTools.
"""
import argparse
import hashlib
import json
from pathlib import Path
import re
import shutil
import subprocess

from inspect_buffers_recovery import identity
from recovery_format_provenance import prepare as prepare_format_revision, attach as attach_format_revision

ROOT = Path(__file__).resolve().parent.parent
GAME = ROOT.parent.parent

BEHAVIOR = {
 1: 'Empty compiler EmbeddedAttribute constructor.',
 2: 'Compiler RefSafetyRulesAttribute constructor stores int32 Version at +0x10.',
 3: 'Atomic compare/exchange delegate-combine loop for the static InvokeAction event.',
 4: 'Atomic compare/exchange delegate-remove loop for the static InvokeAction event.',
 5: 'Dispatch to DataProvider CommonEventData using runtime GetType, then notify InvokeAction using a second GetType; notification failure leaves pending dispatch.',
 6: 'Abstract Reset declaration; no implementation claimed.',
 7: 'Virtual ParseParams is intentionally empty in the original native body.',
 8: 'Protected BaseEvent constructor has no additional work.',
 9: 'Abstract ref-writer serialization declaration.',
 10: 'Abstract ref-reader deserialization declaration.',
 11: 'Protected SyncEvent constructor has no additional work.',
 12: 'Read OriginPlayerRaidId backing int32 field at +0x14.',
 13: 'Write OriginPlayerRaidId backing int32 field at +0x14.',
 14: 'Protected SyncEventFromClient constructor has no additional work.',
 15: 'Protected SyncEventFromServer constructor has no additional work.',
 16: 'Read IsUpdated backing bool field at +0x10.',
 17: 'Write IsUpdated backing bool field at +0x10.',
 18: 'Return typeof(ISyncFromClientEvent), with no runtime-role flag.',
 19: 'Return typeof(ISyncFromServerEvent), with no runtime-role flag.',
 20: 'Construct six dictionaries, then scan every loaded assembly.GetTypes; register each concrete IEvent class. Reflection, constructor and registration failures propagate.',
 21: 'Generic Add<T> delegates to Add(typeof(T)); constraint IEvent.',
 22: 'Create twenty-entry pool through Activator closure if missing; register first short name; return for interface/value type; derive id using Type.Name.GetHashCode and first-wins outgoing type/incoming id maps. No Reset callbacks.',
 23: 'Withdraw typed BaseEvent, store current ID first, then increment int32 counter with unchecked wrap. Null result fails before counter increment.',
 24: 'Register missing Type pool, then Withdraw; no ID assignment or Reset.',
 25: 'Read Event key with TryGetValue then Convert.ToString; log exact error prefix for unknown short name, otherwise private-create, ParseParams and pending-dispatch. No BaseEvent.Invoke or public ID increment.',
 26: 'Generic Dispatch uses typeof(T), boxing value types, rather than runtime event type.',
 27: 'Append to pending list; create a new list for missing key or existing null value; no validation or IsUpdated update.',
 28: 'Typed TryGet delegates using typeof(T).',
 29: 'String TryGet indexes short-name map before typed retrieval; unknown names throw.',
 30: 'Missing/empty active list yields false/null. Otherwise assign new output list before checked cast-copy, preserving partial output on failure.',
 31: 'For every pending key, mark IsUpdated before copying nonempty outgoing events; append/copy to active list then null-conditional clear. Keep pending keys and existing update flag.',
 32: 'Return each active event to the pool keyed by dictionary event type if present, then clear that active list. No Reset or update/id/pending reset.',
 33: 'Snapshot outgoing active values using as ISyncEvent; for each write true, actual-runtime-type hash id, then virtual payload; finish false. Full-update argument ignored; ref writer replacement honored; no clearing or flag reset.',
 34: 'Loop bool/int tags, ignore unknown ids without payload skipping; create and deserialize known sync type, then set client origin; call virtual BaseEvent.Invoke when applicable, otherwise receiver Dispatch. Ref-reader replacement honored.',
 35: 'For every active object dispose the pool keyed by its actual GetType, clear its list; clear active dictionary; dispose every remaining pool and clear pools. Retain pending/name/id/update state and propagate partial failures.',
 36: 'Empty generated Add capture constructor.',
 37: 'Activator.CreateInstance(captured Type) then checked cast to IEvent.',
 38: 'Lazily create static controller; does not Initialize it.',
 39: 'Atomic compare/exchange delegate-combine loop for static OnEventInvoked.',
 40: 'Atomic compare/exchange delegate-remove loop for static OnEventInvoked.',
 41: 'If receiver already initialized return; CreateData<CommonEventData>(ApplicationLifecycle=0); subscribe static _instance.OnBaseEventInvoked, not receiver method; then mark receiver initialized. Propagate failures.',
 42: 'Notify global OnEventInvoked first, then exact-type callbacks in reverse index order from initial Count-1; mutations affect later indexing, and exceptions stop delivery.',
 43: 'Get CommonEventData then Create<T>; no singleton initialization.',
 44: 'Static Get CommonEventData then Create<T>; no singleton initialization.',
 45: 'Static Get CommonEventData then typed TryGet.',
 46: 'Static Get CommonEventData then string TryGet.',
 47: 'Get data-container type T then Create<G>, retaining both original generic constraints.',
 48: 'Create exact-type list if missing; add typed-cast callback closure; return removal closure. No null guard, deduplication or once-only unsubscribe state.',
 49: 'Get CommonEventData then Apply.',
 50: 'Get CommonEventData then Clear.',
 51: 'Initialize callback dictionary; no initialization or singleton assignment.',
 52: 'Empty generated subscription capture constructor.',
 53: 'Checked cast BaseEvent to captured generic T then invoke captured callback.',
 54: 'Look up controller dictionary by captured type then Remove captured callback; discard bool result.',
 55: 'IEvent Reset interface declaration.',
 56: 'IEvent ParseParams interface declaration.',
 57: 'ISyncFromClientEvent origin getter declaration.',
 58: 'ISyncFromClientEvent origin setter declaration.',
 59: 'ISyncEvent ref-writer serialization declaration.',
 60: 'ISyncEvent ref-reader deserialization declaration.',
}


def run(command, log):
    process = subprocess.run(command, cwd=ROOT, text=True, capture_output=True, timeout=180)
    log.write_text(process.stdout + process.stderr, encoding='utf-8')
    if process.returncode:
        raise ValueError(f'command failed; inspect {log}')
    return process.stdout


def shape(value, compiler_helper=False):
    if isinstance(value, list):
        return [shape(item, compiler_helper) for item in value]
    if isinstance(value, dict):
        helper = compiler_helper or value.get('name') in {
            'Microsoft.CodeAnalysis.EmbeddedAttribute',
            'System.Runtime.CompilerServices.RefSafetyRulesAttribute',
        }
        result = {key: shape(item, helper) for key, item in value.items() if key not in {'token', 'body'}}
        if helper and 'parameters' in result:
            for parameter in result['parameters']:
                parameter.pop('name', None)
        return result
    return value


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--format-journal', type=Path)
    args = parser.parse_args()
    revision = prepare_format_revision(ROOT, ROOT / 'evidence/global-events-recovery.json', args.format_journal)
    out = ROOT / 'out/global-events/final'
    out.mkdir(parents=True, exist_ok=True)
    native = ROOT / 'evidence/global-events-native.json'
    run(['python', str(ROOT / 'tools/inspect_global_events.py')], out / 'native-reader.log')
    n = json.loads(native.read_text())
    run(['dotnet', 'build', 'src/GlobalEvents/GlobalEvents.csproj', '-c', 'Release'], out / 'managed-build.log')
    verified = run(['dotnet', 'run', '--project', 'tools/verify-global-events/VerifyGlobalEvents.csproj', '-c', 'Release'], out / 'managed-verification.log')
    marker = re.search(r'^GLOBAL_EVENTS_MANAGED_OK checks=(\d+)$', verified, re.M)
    if not marker:
        raise ValueError('focused behavioral marker missing')
    assembly = ROOT / 'out/managed/GlobalEvents/Release/netstandard2.1/GlobalEvents.dll'
    snapshot = out / 'GlobalEvents.dll'
    shutil.copy2(assembly, snapshot)
    cecil = GAME / 'SPT_Runtime/Mono.Cecil.dll'
    reader = ROOT / 'tools/read_global_events_contracts.ps1'
    contract_path = out / 'managed-contracts.json'
    run(['pwsh', '-NoProfile', '-File', str(reader), '-CecilPath', str(cecil),
         '-OriginalPath', str(GAME / 'IL2CPP Dump/DummyDll/GlobalEvents.dll'),
         '-RecoveredPath', str(snapshot), '-OutputPath', str(contract_path)], out / 'contract-reader.log')
    original, recovered = json.loads(contract_path.read_text(encoding='utf-8-sig'))
    if shape(original['types']) != shape(recovered['types']) or original['identity'] != recovered['identity']:
        raise ValueError(f'logical declaration contract differs: {contract_path}')
    expected = {row['name'] for row in n['assemblyIdentity']['references']} - {'mscorlib'}
    actual = {row.split(',')[0] for row in recovered['references']} - {'netstandard'}
    if expected != actual:
        raise ValueError('original native non-framework dependency names differ')
    # Compare complete logical declarations before producing this physical-token map.
    type_tokens = []
    method_tokens = []
    recovered_types = {t['name']: t for t in recovered['types']}
    original_methods = {}
    for t in original['types']:
        rt = recovered_types[t['name']]
        type_tokens.append({'type': t['name'], 'originalToken': t['token'], 'managedToken': rt['token']})
        rm = {m['signature']: m for m in rt['methods']}
        for m in t['methods']:
            original_methods[int(m['token'], 16)] = (t, m)
            method_tokens.append({'method': m['signature'], 'originalToken': m['token'], 'managedToken': rm[m['signature']]['token']})
    methods = []
    for t in n['declarations']:
        for m in t['methods']:
            token = m['token']
            ct, cm = original_methods[token]
            abstract = bool(m['flags'] & 0x400)
            fragments = [b for b in n['nativeBodies'] if m['methodIndex'] in b['methodIndices']]
            if not abstract and not fragments:
                raise ValueError(f'concrete method lacks original native binding: {token:X}')
            if abstract and fragments:
                raise ValueError('abstract declaration unexpectedly bound to native implementation')
            compiler = ct['name'].startswith(('Microsoft.CodeAnalysis.', 'System.Runtime.CompilerServices.')) or '/<>c__' in ct['name']
            source_type = ct['name'].split('/')[0].rsplit('.', 1)[-1]
            source = None if ct['name'].startswith(('Microsoft.CodeAnalysis.', 'System.Runtime.CompilerServices.')) else f'src/GlobalEvents/EFT/GlobalEvents/{source_type}.cs'
            methods.append({'originalToken': f'0x{token:08X}', 'methodIndex': m['methodIndex'],
                'declaringType': ct['name'], 'method': m['name'], 'signature': cm['signature'],
                'status': 'abstract-declaration' if abstract else 'managed-verified',
                'implementationKind': 'abstract-or-interface' if abstract else ('compiler-generated-pattern' if compiler else 'reviewed-concrete-method'),
                'behavior': BEHAVIOR[token & 0xffffff], 'source': source,
                'nativeBodies': [{'rva': b['rva'], 'endExclusive': b['endExclusive'], 'sha256': b['sha256'], 'ownerEntryVA': b['ownerEntryVA']} for b in fragments]})
    methods.sort(key=lambda m: m['originalToken'])
    # Preserve the field-store/counter ordering that is observable on a null
    # withdrawal; deriving it from the whole native body avoids source guesses.
    native_bodies = json.loads(Path(n['retainedNativeAnalysis']['path']).read_text())
    create_body = next(b for b in native_bodies if b['va'] == '0x182AA4290')
    anchors = {
        0x182AA4333: 'test rbp,rbp',
        0x182AA4336: 'je short 0000000182AA4366h',
        0x182AA4348: 'mov ecx,[rsi+48h]',
        0x182AA4355: 'mov [rax+10h],ecx',
        0x182AA4358: 'inc dword ptr [rsi+48h]',
    }
    selected = [i for i in create_body['instructions'] if i['address'] in anchors]
    if {i['address']: i['text'] for i in selected} != anchors:
        raise ValueError('Create ID store/counter ordering instructions changed')
    if {int(m['originalToken'], 16) for m in methods} != set(original_methods):
        raise ValueError('native and original Cecil token sets differ')
    if len(methods) != 60 or sum(m['status'] == 'abstract-declaration' for m in methods) != 9:
        raise ValueError('original method coverage differs')
    paths = sorted((ROOT / 'src/GlobalEvents').rglob('*.cs')) + [ROOT / 'src/GlobalEvents/GlobalEvents.csproj', ROOT / 'src/GlobalEvents/.source-status.json']
    paths += sorted((ROOT / 'tools/verify-global-events').glob('*'))
    paths += [ROOT / 'src/PoolTools/Runtime/ObjectPool.cs', ROOT / 'Directory.Build.props']
    record_count = sum(1 + len(t['fields']) + len(t['properties']) + len(t['events']) + len(t['methods']) for t in original['types'])
    report = {
        'schemaVersion': 1,
        'scope': 'Complete original GlobalEvents managed source reconstruction; original project identity retained, external libraries are DLL references.',
        'evidenceKind': 'Ordinary offline native-byte/metadata/Cecil inspection and isolated reconstructed managed tests; not REA Evidence.',
        'nativeEvidence': identity(native), 'originalBinary': n['binary'], 'metadata': n['metadata'],
        'originalAssemblyIdentity': n['assemblyIdentity'],
        'sourceInputs': [identity(path) for path in paths if path.is_file()],
        'readerInputs': [identity(Path(__file__)), identity(ROOT / 'tools/inspect_global_events.py'), identity(reader), identity(cecil), identity(ROOT / 'tools/recovery_format_provenance.py')],
        'methods': methods,
        'nativeInstructionFindings': [{'originalToken': '0x06000017',
            'finding': 'Returned-object null failure precedes counter read; event ID field store precedes counter increment.',
            'instructions': [{'va': f"0x{i['address']:X}", 'text': i['text']} for i in selected],
            'regression': 'Public null Dispatch/Apply/Clear poisons the pool; null withdrawal must leave the next ID unconsumed.'}],
        'coverage': {'originalTypeDefinitions': 15, 'originalMethodDefinitions': 60, 'originalFields': 22,
            'originalProperties': 6, 'originalEvents': 2, 'authoredTypes': 10,
            'compilerGeneratedNamedTypes': 4, 'compilerModuleDefinitions': 1,
            'authoredConcreteMethods': 44, 'compilerGeneratedAttributeConstructors': 2,
            'compilerGeneratedClosureConstructors': 2, 'compilerGeneratedClosureMethods': 3,
            'concreteMethodBodies': 51, 'abstractMethods': 9, 'unsupportedPlaceholderBodies': 0,
            'wholeAssemblyImplementationComplete': True, 'status': 'managed-verified'},
        'managedVerification': {'status': 'passed', 'checks': int(marker.group(1)), 'marker': marker.group(0),
            'log': identity(out / 'managed-verification.log'), 'buildLog': identity(out / 'managed-build.log'),
            'artifactSnapshot': identity(snapshot),
            'scope': 'Verifier links actual live recovered GlobalEvents and PoolTools source. Explicit test-only DataProvider/BitPacking/Unity/Json shapes isolate callback and stream interactions; production project separately compiles against reviewed game project APIs and full original external DLL API references.',
            'cases': ['Pending/active state transitions, copied lists, null events and partial checked-cast output',
                'Twenty-object pool initialization, FIFO reuse without Reset, int32 ID wrap, null withdrawal field-store-before-counter ordering and disposal state',
                'JSON missing/unknown key, parse/log/constructor failure propagation',
                'Global-first reverse callbacks, exact event type, removal/addition/reentrancy and exception ordering',
                'Singleton getter versus Initialize and static-instance subscription target',
                'Outgoing snapshot, exact bool/int/payload/terminator trace, ignored full-update argument, callback and stream failures',
                'Incoming known/unknown tags, origin assignment after payload, virtual Invoke versus direct Dispatch, ref stream replacement',
                'Return/destructor failures preserve original partially modified containers']},
        'contractComparison': {'status': 'matched-logical-declarations', 'logicalRecordCount': record_count,
            'assemblyIdentity': recovered['identity'], 'details': identity(contract_path),
            'originalDummyAssembly': identity(GAME / 'IL2CPP Dump/DummyDll/GlobalEvents.dll'),
            'typeFieldsPropertiesEventsMethodOrderSignaturesFlagsConstraintsAttributesParameterNamesDefaults': 'matched',
            'originalTokenBindings': 'retained; compiled physical tokens mapped rather than claimed identical',
            'typeTokenMap': type_tokens, 'methodTokenMap': method_tokens,
            'originalNativeDependencyNames': sorted(expected), 'managedReferences': recovered['references'],
            'originalDummyReferences': original['references'], 'dummySyntheticHelperExcluded': True,
            'originalDummyAssemblyAttributes': original['attributes'], 'managedCompilerAssemblyAttributes': recovered['attributes'],
            'frameworkProfile': 'SDK netstandard2.1 represents original mscorlib profile; byte-identical framework identity is not claimed.',
            'compilerParameterNames': 'Original stripped compiler-helper parameter names are excluded; business and closure parameter names match.',
            'physicalTokens': 'Current Roslyn appends closure metadata definitions; token equality is excluded only after matching complete logical declarations. Native original token-to-body bindings remain unchanged.',
            'assemblyAttributes': 'DummyDll omits assembly compiler attributes. Reconstructed CLR compiler attributes are recorded, not attributed to original native metadata.'},
        'independentReview': {'status': 'passed-after-one-correction',
            'reviewers': ['registration_feasibility', 'metadata_reader'],
            'reviewedBehavior': ['Add Type guards/maps and runtime Name hash', 'Apply/Clear transfer and failure order',
                'Create null withdrawal and ID field-store/counter order', 'Controller callback and unsubscribe reentrancy',
                'Serialize snapshot and stream failure order', 'Deserialize tags/origin/virtual dispatch/ref replacement',
                'Dispose retained state and Initialize static delegate target'],
            'resolvedFinding': 'Create<T> originally consumed ID before a null object field-store failure. Live source now stores first, then increments; public null-poisoned-pool regression passes.',
            'nativeEvidenceSha256': identity(native)['sha256']},
        'executionBoundary': {'originalGameExecuted': False, 'originalNativeCodeExecuted': False,
            'unityEditorLaunched': False, 'externalDummyBodiesExecuted': False, 'gameOrNativeBuildRun': False,
            'reconstructedManagedSourceExecuted': True},
        'limitations': ['Original runtime behavior was not observed; native semantics are inferred from complete bounded method bodies, metadata, direct/generic registrations and interface slots.',
            'Test dependency fixtures are explicit behavioral interaction shapes, not recovered implementations of external DLLs or the full DataProvider.',
            'String.GetHashCode wire IDs and reflection enumeration order are supplied by the runtime; modern managed tests do not certify original-runtime wire hash values or process load order.',
            'Original physical source filenames, compiler inputs, method/type token ordering, native addresses and thread scheduling are not reconstructed.',
            'No added synchronization, validation, recovery on callback failure or disposal guard is introduced. No actual game compatibility or deployment is claimed.']}
    target = ROOT / 'evidence/global-events-recovery.json'
    attach_format_revision(report, revision)
    target.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'status': 'managed-verified', 'types': 15, 'methods': 60, 'concrete': 51,
        'abstract': 9, 'fields': 22, 'checks': int(marker.group(1)), 'logicalContractRecords': record_count}))


if __name__ == '__main__':
    main()

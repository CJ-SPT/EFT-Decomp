"""Verify recovered LoopedQueue source against declarations and native evidence.

Original binaries are inspected only. Managed behavioral tests link the actual
recovered source with explicit test-only dependency shapes; metadata-only DLL
bodies and original game/native methods are never executed.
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
from inspect_item_types import CECIL

ROOT=Path(__file__).resolve().parent.parent
GAME=ROOT.parent.parent

FINDINGS=[
    (1,'Compiler EmbeddedAttribute constructor has no field writes; C# 11 compiler pattern.', ['0x1806C2000']),
    (2,'Compiler RefSafetyRulesAttribute constructor stores its int32 Version argument at +0x10; C# 11 compiler pattern.', ['0x1806C2010']),
    (3,'Read Size backing field at +0x28.', ['0x18075EB90']),
    (4,'Write Size backing field at +0x28.', ['0x18075EBA0']),
    (5,'Return backing-array Length; no disposed/null guard.', ['0x180A98AD0']),
    (6,'Allocate T[length], then zero head, tail and Size; no eager length validation.', ['0x18361D3E0','0x18361E800']),
    (7,'Store pool first, call pool.Get once, store returned array without clearing/validation, then zero head/tail/Size.', ['0x18361D460','0x18361E8A0']),
    (8,'Allocate using list.Count; repeatedly compare i<list.Count and copy list[i]; independently reread Count for tail and Size. Tail is not reduced modulo length.', ['0x18361E100','0x18361E3AD','0x18361E3DE']),
    (9,'Capture pool, set _pool=null before callback, call Return(_array) if pool nonnull, then _array=null. Return failure leaves array and Size but consumes pool; indices/Size are never reset.', ['0x18361D830','0x18361D84F','0x18361D8B3','0x18361D8BC']),
    (10,'When Size equals array length, call Debug.LogError and throw OutOfMemoryException, both with literal "Can\'t enqueue data". Otherwise store at tail, advance tail modulo length, increment Size. No growth.', ['0x18361E410','0x18361E48F','0x18361E4C0']),
    (11,'Size==0 throws InvalidOperationException; otherwise copy front, clear its array slot to default(T), advance head modulo length, decrement Size and return copy.', ['0x18361E4E0','0x18361E519','0x18361E52D']),
    (12,'Size==0 throws InvalidOperationException; otherwise return array[head].', ['0x18361E580']),
    (13,'Size==0 throws InvalidOperationException; otherwise return array[(tail-1+length)%length] using signed int32 remainder.', ['0x18361E5F0','0x18361E614']),
    (14,'Only Size>0 accesses the back slot and returns true; otherwise write default(T) to out value and return false.', ['0x18361E670','0x18361E67E','0x18361E680']),
    (15,'Reject count>Size only. Clear from head, splitting at array end only when head>=tail and head+count>length; calculate newHead=(head+count)%length, decrement Size, then store newHead. No negative-count or zero-capacity guard.', ['0x18361DE10','0x18361DE2C','0x18361DE53','0x18361DEA3','0x18361DEA6','0x18361DEAE']),
    (16,'If head>=tail, clear [head,length) then [0,tail); otherwise clear Size from head. Set head,tail,Size=0 after successful clears. Equal head/tail clears full reserve, even empty.', ['0x18361DEF0','0x18361DEFC','0x18361DF37']),
    (17,'Reject index>=Size only, then return array[(head+index)%length]; signed negative indices retain their original physical-slot/error behavior.', ['0x18361E710','0x18361E719','0x18361E72D']),
    (18,'Reject index>=Size only, then assign array[(head+index)%length]; no added negative-index guard. Native reference path performs checked array store.', ['0x18361E790','0x18361E799','0x18361E7BC']),
]


def run(command,log):
    process=subprocess.run(command,cwd=ROOT,text=True,capture_output=True,timeout=90)
    log.write_text(process.stdout+process.stderr,encoding='utf-8')
    if process.returncode:raise ValueError(f'command failed; inspect {log}')
    return process.stdout


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--format-journal', type=Path)
    args = parser.parse_args()
    revision = prepare_format_revision(ROOT, ROOT / 'evidence/looped-queue-recovery.json', args.format_journal)
    out=ROOT/'out/looped-queue/final';out.mkdir(parents=True,exist_ok=True)
    native=ROOT/'evidence/looped-queue-native.json'
    run(['python',str(ROOT/'tools/inspect_looped_queue.py')],out/'native-reader.log')
    n=json.loads(native.read_text())
    build=run(['dotnet','build','src/LoopedQueue/LoopedQueue.csproj','--configuration','Release'],out/'managed-build.log')
    verify=run(['dotnet','run','--project','tools/verify-looped-queue/VerifyLoopedQueue.csproj','--configuration','Release'],out/'managed-verification.log')
    marker=re.search(r'^LOOPED_QUEUE_MANAGED_OK checks=(\d+)$',verify,re.M)
    if not marker:raise ValueError('verification marker missing')
    snapshots=out/'managed';snapshots.mkdir(exist_ok=True)
    assembly=ROOT/'out/managed/LoopedQueue/Release/netstandard2.1/LoopedQueue.dll'
    shutil.copy2(assembly,snapshots/'LoopedQueue.dll')
    script=CECIL.replace("@('ItemTemplate.Types','ItemComponent.Types')","@('LoopedQueue')")
    script=script.replace('implementationFlags=[int]$_.ImplAttributes;body=@',
        'implementationFlags=[int]$_.ImplAttributes;parameters=@($_.Parameters | ForEach-Object {[pscustomobject]@{name=$_.Name;type=$_.ParameterType.FullName;flags=[int]$_.Attributes}});body=@')
    ps=out/'read-contracts.ps1';ps.write_text(script,encoding='utf-8')
    cecil=GAME/'SPT_Runtime/Mono.Cecil.dll';contract_path=out/'managed-contracts.json'
    run(['pwsh','-NoProfile','-File',str(ps),'-CecilPath',str(cecil),'-DummyDirectory',str(GAME/'IL2CPP Dump/DummyDll'),
        '-ManagedDirectory',str(snapshots),'-OutputPath',str(contract_path)],out/'contract-reader.log')
    original,recovered=json.loads(contract_path.read_text(encoding='utf-8-sig'))
    def structural(record):
        types=json.loads(json.dumps(record['types']))
        for row in types:
            for method in row['methods']:
                method.pop('body')
                # Original compiler helper parameter names were stripped; the
                # compiler supplies its own names for these two implicit types.
                if row['name'] in {'Microsoft.CodeAnalysis.EmbeddedAttribute','System.Runtime.CompilerServices.RefSafetyRulesAttribute'}:
                    for parameter in method['parameters']:parameter.pop('name')
        return types
    if structural(original)!=structural(recovered) or original['identity']!=recovered['identity']:
        raise ValueError(f'exact source declaration contract differs: {contract_path}')
    expected_refs={row['name'] for row in n['assemblyIdentity']['references']}-{'mscorlib'}
    actual_refs={row.split(',')[0] for row in recovered['references']}-{'netstandard'}
    if actual_refs!=expected_refs:raise ValueError('original non-framework dependency identities differ')
    declarations=[(t,m) for t in n['declarations'] for m in t['methods']]
    methods=[]
    for token,behavior,anchors in FINDINGS:
        t,m=next((t,m) for t,m in declarations if m['token']==0x06000000+token)
        methods.append({'originalToken':f'0x060000{token:02X}','methodIndex':m['methodIndex'],
            'declaringType':t['name'],'method':m['name'],'status':'managed-verified',
            'implementationKind':'compiler-generated-pattern' if token<=2 else 'reviewed-concrete-method',
            'behavior':behavior,'nativeAnchors':anchors,
            'source':None if token<=2 else 'src/LoopedQueue/LoopedQueue.cs'})
    inputs=[ROOT/'src/LoopedQueue/LoopedQueue.cs',ROOT/'src/LoopedQueue/LoopedQueue.csproj',
        ROOT/'src/LoopedQueue/Runtime/AssemblyContracts.cs',ROOT/'src/LoopedQueue/Properties/AssemblyInfo.cs',
        ROOT/'tools/verify-looped-queue/VerifyLoopedQueue.csproj',ROOT/'tools/verify-looped-queue/Program.cs',
        ROOT/'tools/verify-looped-queue/DependencyFixtures.cs',ROOT/'Directory.Build.props']
    report={'schemaVersion':1,'scope':'Complete managed source reconstruction of original LoopedQueue assembly; external libraries remain DLL references.',
        'evidenceKind':'Ordinary offline native-byte/metadata/Cecil inspection plus reconstructed managed tests; not REA Evidence.',
        'nativeEvidence':identity(native),'originalBinary':n['binary'],'metadata':n['metadata'],
        'originalAssemblyIdentity':n['assemblyIdentity'],'sourceInputs':[identity(p) for p in inputs],
        'readerInputs':[identity(Path(__file__)),identity(ROOT/'tools/inspect_looped_queue.py'),identity(ROOT/'tools/inspect_item_types.py'),identity(cecil),identity(ROOT/'tools/recovery_format_provenance.py')],
        'methods':methods,'coverage':{'originalTypeDefinitions':4,'originalMethodDefinitions':18,'originalFields':6,
            'authoredTypes':1,'compilerGeneratedNamedTypes':2,'compilerModuleDefinitions':1,
            'authoredConcreteMethods':16,'compilerGeneratedConstructors':2,'abstractMethods':0,
            'unsupportedPlaceholderBodies':0,'wholeAssemblyImplementationComplete':True,'status':'managed-verified'},
        'managedVerification':{'status':'passed','checks':int(marker.group(1)),'marker':marker.group(0),
            'log':identity(out/'managed-verification.log'),'buildLog':identity(out/'managed-build.log'),
            'artifactSnapshot':identity(snapshots/'LoopedQueue.dll'),
            'scope':'Actual recovered source is linked into an isolated verifier with test-only ObjectPool/Debug shapes. Actual library separately compiles against original DLL API references; dummy DLL bodies are not executed.',
            'cases':['Reference/int/struct sequences and1500 deterministic operation steps','Fixed capacity, no growth, exact full-capacity log/exception',
                'Wrapped head/tail, split removal and storage release','Zero/one capacity and signed int32 invalid inputs',
                'Original negative-index physical slot behavior','Repeated IList.Count/index ordering and unwrapped constructor tail',
                'Dirty/null/covariant pooled arrays','Return failure/reentrant disposal/pool-consumption ordering']},
        'contractComparison':{'status':'matched','assemblyIdentity':recovered['identity'],
            'typesFieldsPropertiesGenericConstraintsFlagsMethodOrderSignaturesParameterFlags':'matched',
            'businessParameterNames':'matched','originalDummyReferences':original['references'],
            'managedReferences':recovered['references'],'originalNonFrameworkDependencyIdentities':'matched',
            'details':identity(contract_path),'helper':identity(ps),
            'frameworkProfile':'Original mscorlib4 core profile is represented by SDK netstandard2.1. This does not claim byte-identical framework reference identity.',
            'compilerParameterNames':'Original compiler helper constructor parameter names were stripped; C#11 supplies its own names, excluded from this one name comparison.'},
        'executionBoundary':{'originalGameExecuted':False,'originalNativeCodeExecuted':False,'unityEditorLaunched':False,
            'externalDummyBodiesExecuted':False,'gameOrNativeBuildRun':False,'reconstructedManagedSourceExecuted':True},
        'limitations':['Native behavior is inferred from the artifact-bound generic registrations/instructions; original runtime behavior was not observed.',
            'Test dependency shapes record virtual pool and logging interactions; they are not recovered implementations of external DLLs.',
            'Original physical filenames/compiler inputs and native instruction scheduling/addresses are not reconstructed.',
            'Framework Array semantics and allocation failures remain delegated to the target framework. No thread-safety or added input validation is introduced.']}
    output=ROOT/'evidence/looped-queue-recovery.json'
    attach_format_revision(report, revision)
    output.write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'status':'managed-verified','types':4,'methods':18,'fields':6,'checks':int(marker.group(1))}))


if __name__=='__main__':main()

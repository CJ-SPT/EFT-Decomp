"""Verify unchanged antialiasing callers with actual RenderStackUtils and target storage."""
import hashlib
import json
from pathlib import Path
import re
import subprocess
import xml.etree.ElementTree as ET
from inspect_buffers_recovery import identity

ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
FOLDER=ROOT/'tools/verify-renderstack-antialiasing-integration'
PROJECT=FOLDER/'VerifyRenderStackAntialiasingIntegration.csproj'
PROOF=ROOT/'evidence/renderstack-antialiasing-integration.json'
SOURCES={
    'TAA/JitterMath.cs','TAA/TemporalAntialiasing.cs','TAA/TemporalAntialiasingSettings.cs',
    'FXAA/FastApproximateAntialiasing.cs','FXAA/FastApproximateAntialiasingSettings.cs',
    'SuperSampling/SuperSamplingHelper.cs','SuperSampling/SuperSamplingSettings.cs','SuperSampling/SuperSamplingUpscaler.cs',
    'SuperSampling/ESuperSamplingMode.cs','UpscalerInput.cs','AntialiasingSettings.cs','UpscalerSettings.cs','IAntialiasing.cs','IUpscaler.cs',
    'Utils/RenderStackUtils.cs','Utils/TargetPool.cs','Core/DynamicRenderTarget.cs',
}


def check_inputs(rows):
    for row in rows:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Integration input changed during verification: '+row['path'])


def main():
    out=ROOT/'out/renderstack-antialiasing-integration';out.mkdir(exist_ok=True,parents=True)
    subprocess.run(['python',str(FOLDER/'Prepare.py')],cwd=ROOT,check=True)
    compilation=[(FOLDER/r.attrib['Include']).resolve()for r in ET.parse(PROJECT).getroot().iter('Compile')]
    source_root=ROOT/'src/RenderStack/RenderStackStructure';actual=[p for p in compilation if p.is_relative_to(source_root)]
    if len(compilation)!=len(set(compilation))or len(actual)!=17 or {p.relative_to(source_root).as_posix()for p in actual}!=SOURCES or any(not p.is_file()for p in compilation):raise ValueError('Exact unchanged actual-source integration inventory differs')
    fixtures=[p for p in compilation if p not in actual]
    for p in fixtures:
        text=p.read_text()
        if re.search(r'\bclass\s+(?:RenderStackUtils|DynamicRenderTarget|TemporalAntialiasing|FastApproximateAntialiasing|SuperSamplingUpscaler|TargetPool)\b',text):raise ValueError('A recovered game implementation was replaced by a fixture')
    dependencies=[ROOT/'evidence'/('renderstack-'+name+'-recovery.json')for name in ['render_utils','taa','resampling','camera-resources','utility-next']]
    for p in dependencies:
        report=json.loads(p.read_text())
        if report['assembly']!='RenderStack'or report['status']!='managed-verified':raise ValueError('Focused native/source dependency proof is not final: '+str(p))
    inputs=[Path(__file__),PROJECT,FOLDER/'Prepare.py',ROOT/'Directory.Build.props',ROOT/'tools/inspect_buffers_recovery.py',ROOT/'tools/Prepare-AnimationReferences.ps1',ROOT/'evidence/registration-feasibility.json']+compilation+dependencies
    inputs += [ROOT/'tools/verify-renderstack-camera-resources'/name for name in ['Fixtures.cs','CameraFixtures.cs']]
    inputs += [GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',GAME/'IL2CPP Dump/DummyDll/RenderStack.dll']
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']:
        inputs += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'),ROOT/'out/animation-reference-inputs'/(name+'.dll')]
    inputs += [ROOT/'out/animation-reference-inputs/reference-provenance.json']
    before=[identity(p)for p in dict.fromkeys(p.resolve()for p in inputs)];runs=[];assemblies=[]
    for config in ['Release','Debug']:
        process=subprocess.run(['dotnet','run','--project',str(PROJECT),'-c',config,'--verbosity','quiet'],cwd=ROOT,capture_output=True,text=True,timeout=180)
        log=out/(config+'.log');log.write_text(process.stdout+process.stderr,encoding='utf-8',newline='\n')
        marker=re.search(r'^RENDERSTACK_ANTIALIASING_INTEGRATION_OK checks=(\d+)$',process.stdout,re.M)
        if process.returncode or not marker or int(marker[1])!=66 or re.search(r'\bwarning [A-Z]+\d+:',process.stdout+process.stderr):raise ValueError('Actual antialiasing integration failed: '+str(log))
        runs.append({'configuration':config,'status':'passed','checks':66,'log':identity(log)})
        assemblies.append(identity(ROOT/('out/managed/VerifyRenderStackAntialiasingIntegration/'+config+'/net9.0/GameAssembly.RenderStackAntialiasingIntegration.Verification.dll')))
    check_inputs(before+assemblies)
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','promotedMethods':0,'promotedTypes':0,
        'scope':'17 original game sources link unchanged: actual RenderStackUtils, TAA/jitter/settings, FXAA/settings, supersampling/helper/settings, UpscalerInput, original bases/interfaces/enum, TargetPool and DynamicRenderTarget. FeatureContext and engine calls remain explicit boundaries; no original native/Unity/client/GPU code executes.',
        'project':str(PROJECT.relative_to(ROOT)),'proofTool':identity(Path(__file__)),'verificationInputs':before,
        'actualSources':[identity(p)for p in actual],'managedVerification':runs,'focusedNativeProofs':[identity(p)for p in dependencies],'verifierAssemblies':assemblies,
        'sourceLinkGuard':{'status':'passed','actualSources':17,'compileEntries':len(compilation),'recoveredImplementationFixtures':0,'scope':'Exact original source path inventory and bytes are retained and rechecked; no game source is copied, rewritten or injected. Explicit context/InjectionPoint/CameraPurpose boundary declarations remain outside the selected recovered implementation scope.'},
        'fixtureDerivation':{'tool':identity(FOLDER/'Prepare.py'),'inputs':[identity(ROOT/'tools/verify-renderstack-camera-resources'/name)for name in ['Fixtures.cs','CameraFixtures.cs']],
            'generated':[identity(p)for p in fixtures if p.is_relative_to(out)],'sharedEngineExtension':identity(ROOT/'tools/verify-renderstack-camera-resources/RenderUtilsFixtures.cs'),
            'scope':'Strict single-match replacements extend only engine recording fixtures under out: Shader becomes an instantiable controlled class with deterministic distinct IDs; camera projection gains a recording setter; vector/math/texture/identifier types receive legal extension points. All identifier fields share one declaration to avoid undefined partial-struct layout order. No existing frozen fixture or original game source is changed.'},
        'checkedBehavior':[
            'Actual TAA jitter and the actual UV helper connect pixel offsets to projection/shader operands. History reset allocates and publishes two buffers, uses the actual cached fullscreen mesh for copies, then actual Utils builds the solver MRT colors/depth with exact material/pass/property/subelement operands before caller blit/release/reset commit.',
            'Stable TAA frames reuse history and mesh, swap read/write roles and avoid extra copies. Mesh UV population failure retains the already-published live partial cache and history; retry exposes that cache. History resize draw failure retains replacement publication, skips old release and solver/ping commit; retry resizes only the remaining history. MRT target failure follows history/ping and temporary allocation but precedes release/reset commit.',
            'Actual FXAA calls the actual RTI helper for pass0/pass1 with DontCare/Store. Source passes through the original TargetPool temporary identifier; seeded first noise index, descriptor/noise ratios, luma/alpha and keywords reach recorded block/command calls. TAA and FXAA share one actual Utils mesh cache. Final-draw failure retains consumed noise and original missing temporary cleanup.',
            'Actual supersampling creates actual DynamicRenderTargets at floor-based dimensions, registers both auxiliary camera stages, captures built-in CameraTarget unless its input is already the camera target, and emits exact7-argument procedural draws. Downscale resizes only the low target and removes auxiliary buffers; NotifySizeChanged routes context-derived low size and explicit high size.',
            'Supersampling cleanup executes actual DynamicRenderTarget.Release and actual Utils.ReleaseAndDestroyRt/SafeDestroy in low/high/command/aux/material order. A high-target release failure preserves completed low release and prior unregister while aborting later command/aux/material cleanup; retry completes remaining cleanup.'
        ],
        'limitations':[
            'This integration promotes zero methods and types; independent native-backed focused proofs own every recovery claim. It checks selected cross-source behavior, not full RenderStack compilation or engine ABI equivalence.',
            'FeatureContext/InjectionPoint/CameraPurpose are explicit dependency boundaries. Engine camera/shader/material/texture/mesh/command/native-array APIs, object liveness, temporary allocation, tags, timers and callbacks are controlled recording fixtures. No original engine/native/client/Burst/GPU code or shader algorithm executes.',
            'Matrix4x4.Ortho returns a controlled matrix and the math fixtures implement selected host scalar/vector/matrix operations. Required numeric Floor/Round behavior inherits the focused proofs; host CRT/FPU control, NaN payloads, arbitrary engine reentry/concurrency and rendering/pixel equivalence remain unclaimed.',
            'The valid temporary and DynamicRenderTarget fixtures provide controlled allocation/lifetime states and failure hooks; external resource acceptance, disposal implementation and driver cleanup are not equated to the original engine.'
        ]}
    PROOF.write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'status':'passed','promotedMethods':0,'actualSources':17,'checksPerConfiguration':66,'output':str(PROOF.relative_to(ROOT))}))


if __name__=='__main__':main()

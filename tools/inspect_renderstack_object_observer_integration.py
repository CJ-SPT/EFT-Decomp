"""Verify unchanged recovered object/observer and full startup/camera sources together."""
import json
from pathlib import Path
import re
import subprocess
import xml.etree.ElementTree as ET
from inspect_buffers_recovery import identity

ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
FOLDER=ROOT/'tools/verify-renderstack-object-observer-integration'
PROJECT=FOLDER/'VerifyRenderStackObjectObserverIntegration.csproj'
PROOF=ROOT/'evidence/renderstack-object-observer-integration.json'


def main():
    subprocess.run(['python',str(FOLDER/'Prepare.py')],cwd=ROOT,check=True)
    compilation=[(FOLDER/x.attrib['Include']).resolve()for x in ET.parse(PROJECT).getroot().iter('Compile')]
    actual=[p for p in compilation if p.is_relative_to(ROOT/'src/RenderStack')]
    if len(actual)!=56 or len(set(compilation))!=len(compilation)or any(not p.is_file()for p in compilation):
        raise ValueError('Connected actual-source compilation inventory differs')
    required=['RenderStackObject','IRenderStackObjectHost','VolumeValueObserver','ResolutionSettings','RenderStackInstance','RenderStackBehavior','RenderStackSetup','RenderStack','FeatureSet','Profile','CameraRenderer','FeatureContext','ImageEffects','CameraConstantBuffer']
    if not set(required).issubset({p.stem for p in actual}):raise ValueError('Connected implementation source missing')
    inputs=[Path(__file__),PROJECT,FOLDER/'Prepare.py',ROOT/'Directory.Build.props',ROOT/'tools/inspect_buffers_recovery.py',
        ROOT/'tools/Prepare-AnimationReferences.ps1',ROOT/'tools/verify-renderstack-coordination/Prepare.py',
        ROOT/'tools/verify-renderstack-coordination/CoordinationFixtures.cs',ROOT/'evidence/registration-feasibility.json']+compilation
    inputs += [ROOT/'tools/verify-renderstack-feature-context'/name for name in ['Fixtures.cs','CameraFixtures.cs','ContextFixtures.cs']]
    dependency_proofs=[ROOT/'evidence'/('renderstack-'+name+'-recovery.json')for name in ['object-observer','lifecycle','coordination','rendering-profile','feature-set','camera-renderer','feature-context','image-effects','render-order','camera-resources','constant-buffer']]
    inputs+=dependency_proofs
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']:
        inputs += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'),ROOT/'out/animation-reference-inputs'/(name+'.dll')]
    inputs += [ROOT/'out/animation-reference-inputs/reference-provenance.json']
    before=[identity(p)for p in dict.fromkeys(p.resolve()for p in inputs)]
    out=ROOT/'out/renderstack-object-observer/integration';out.mkdir(parents=True,exist_ok=True);runs=[]
    for config in ['Release','Debug']:
        process=subprocess.run(['dotnet','run','--project',str(PROJECT),'-c',config,'--verbosity','quiet'],cwd=ROOT,capture_output=True,text=True,timeout=180)
        log=out/(config+'.log');log.write_text(process.stdout+process.stderr,encoding='utf-8',newline='\n')
        marker=re.search(r'^RENDERSTACK_OBJECT_OBSERVER_INTEGRATION_OK checks=(\d+)$',process.stdout,re.M)
        if process.returncode or not marker or int(marker[1])!=78:raise ValueError('Actual connected integration failed: '+str(log))
        runs.append({'configuration':config,'checks':78,'status':'passed','log':identity(log)})
    for row in before:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Connected input changed during verification: '+row['path'])
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','promotedMethods':0,
        'scope':'56 actual original game sources compile unchanged: objects/host/observer/resolution, Instance/Behavior/Setup, Root/Profile/FeatureSet and camera/render-order/image-effect/resource pipeline. Controlled external engine and volume-system lifecycle boundaries only. No native/client/Unity/GPU execution.',
        'project':str(PROJECT.relative_to(ROOT)),'proofTool':identity(Path(__file__)),'verificationInputs':before,
        'actualSources':[identity(p)for p in actual],'managedVerification':runs,'focusedNativeProofs':[identity(p)for p in dependency_proofs],
        'verifierAssemblies':[identity(ROOT/('out/managed/VerifyRenderStackObjectObserverIntegration/'+config+'/net9.0/GameAssembly.RenderStackObjectObserverIntegration.Verification.dll'))for config in ['Release','Debug']],
        'fixtureDerivation':{'tool':identity(FOLDER/'Prepare.py'),'scope':'Sibling coordination Prepare derives engine-only fixtures in this project by redirected output directory. Object and Component receive exact partial extensions; the duplicate nongeneric host fixture is removed and actual original host interfaces are linked. Original game source text is never copied, injected or rewritten. Additional external scene/lifecycle APIs record only boundary calls.'},
        'checkedBehavior':[
            'Actual Instance.Initialize constructs actual Root/Profile/FeatureSet, default host dispatch enumerates the scene object array including null, then scene volumes register/update before static publication and observer Changed selection.',
            'Actual object Host resolves through Instance, Root and FeatureSet; lifecycle and Refresh reach controlled host callbacks, and actual root FlushObjects dispatches the original host interface.',
            'Actual camera registration publishes CameraRenderer and Fov, CamerasChanged and static Changed bind the observer once. Actual camera callbacks execute renderer/context/order/image-effects/camera constants through recorded engine/GPU boundaries.',
            'RecordState clears static instance and unsubscribes camera events without Changed; an old current-value event detects frame mismatch and detaches. RestoreState resubscribes without Changed; later registration rebinds.',
            'Failed scene registration never publishes and actual catch disposes the actual root. Observer failure during Instance Changed is caught/logged and skips later multicast listeners; an actual CamerasChanged observer failure escapes after renderer publication and before static NotifyChanged.',
            'Actual Dispose clears the instance before observer notification; a reentrant replacement initialization stays published while the captured old root is disposed. Observer and object Host follow the replacement; old value and camera subscriptions remain detached.',
            'Actual Behavior/Setup initializes its private stack, registers an EmptyPresenter camera, forwards frames, then clears/disposes independently of the global instance. Resolution raw values compile and survive unchanged.'
        ],
        'limitations':[
            'The volume system lifecycle and scene-volume Register calls are controlled recording fixtures; spatial selection, blending and actual engine scene enumeration are not executed.',
            'Unity object/camera/texture/command-buffer/descriptor/math/profiler/native-array/allocator APIs and GPU effects remain explicit boundaries. Retained native evidence and focused proofs establish selected game contracts; this integration adds no external implementation or bit-exact arithmetic equivalence claim.',
            'Host and feature callbacks are controlled test implementations of original interfaces. Host BCL/runtime exception/delegate/collection behavior inherits the focused proofs and their concurrency limits.',
            'This maintained integration promotes zero methods and no types; coverage belongs only to the independent native-backed focused proofs.'
        ]}
    PROOF.write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'status':'passed','promotedMethods':0,'actualSources':56,'checksPerConfiguration':78,'output':str(PROOF.relative_to(ROOT))}))


if __name__=='__main__':main()

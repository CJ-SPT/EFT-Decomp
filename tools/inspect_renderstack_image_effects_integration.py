"""Verify unchanged recovered context/order/resource/image-effect source together."""
import hashlib
import json
from pathlib import Path
import re
import subprocess
import xml.etree.ElementTree as ET
from inspect_buffers_recovery import identity

ROOT = Path(__file__).resolve().parents[1]
FOLDER = ROOT / 'tools/verify-renderstack-image-effects-integration'
PROJECT = FOLDER / 'VerifyRenderStackImageEffectsIntegration.csproj'
PROOF = ROOT / 'evidence/renderstack-image-effects-integration.json'


def main():
    subprocess.run(['python', str(FOLDER / 'Prepare.py')], cwd=ROOT, check=True)
    compilation = [(FOLDER / element.attrib['Include']).resolve() for element in ET.parse(PROJECT).getroot().iter('Compile')]
    if any(not p.is_file() for p in compilation):
        raise ValueError('actual integration compilation input missing')
    inputs = [Path(__file__), ROOT / 'Directory.Build.props', PROJECT, FOLDER / 'Prepare.py',
        ROOT / 'tools/inspect_buffers_recovery.py', ROOT / 'tools/Prepare-AnimationReferences.ps1',
        ROOT / 'evidence/registration-feasibility.json', ROOT / 'evidence/renderstack-image-effects-recovery.json'] + compilation
    inputs += [ROOT / 'tools/verify-renderstack-feature-context' / name for name in ['Fixtures.cs', 'CameraFixtures.cs', 'ContextFixtures.cs']]
    inputs += [ROOT / 'out/animation-reference-inputs' / (name + '.dll') for name in ['Il2CppDummyDll', 'UnityEngine.CoreModule', 'UnityEngine.AnimationModule']]
    inputs += [ROOT / 'out/animation-reference-inputs/reference-provenance.json']
    before = [identity(p) for p in dict.fromkeys(inputs)]
    out = ROOT / 'out/renderstack-image-effects/integration'
    out.mkdir(parents=True, exist_ok=True)
    runs = []
    for config in ['Release', 'Debug']:
        process = subprocess.run(['dotnet', 'run', '--project', str(PROJECT), '-c', config], cwd=ROOT, capture_output=True, text=True, timeout=180)
        log = out / (config + '.log')
        log.write_text(process.stdout + process.stderr, encoding='utf-8', newline='\n')
        match = re.search(r'^RENDERSTACK_IMAGE_EFFECTS_INTEGRATION_OK checks=(\d+)$', process.stdout, re.M)
        if process.returncode or not match:
            raise ValueError('actual source integration failed: ' + str(log))
        runs.append({'configuration': config, 'checks': int(match[1]), 'status': 'passed', 'log': identity(log)})
    for row in before:
        if identity(Path(row['path']))['sha256'] != row['sha256']:
            raise ValueError('integration input changed: ' + row['path'])
    methods = [p for p in compilation if p.is_relative_to(ROOT / 'src/RenderStack')]
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-verified', 'promotedMethods': 0,
        'scope': 'Actual image effects/context/profiler/default interface and RenderResult sources execute with actual FeatureContext, RenderOrderManager, OrderedBufferCollection, handles/order data, TargetPool, camera data/resources, ConstantBuffer and Utils lifetime methods. No original source text is modified or injected; native/client/GPU code never executes.',
        'project': str(PROJECT.relative_to(ROOT)), 'proofTool': identity(Path(__file__)), 'verificationInputs': before,
        'actualSources': [identity(p) for p in methods], 'managedVerification': runs,
        'focusedNativeProof': identity(ROOT / 'evidence/renderstack-image-effects-recovery.json'),
        'fixtureDerivation': {'tool': identity(FOLDER / 'Prepare.py'), 'scope': 'Only external recording fixture text is copied from the sibling context verifier. Two exact class/struct declarations receive partial, and recorded CommandBuffer.Clear also clears added command/sample lists. Extras add descriptor construction, target conversion, Blit/sample/profiler APIs; original game sources compile unchanged.'},
        'checkedBehavior': ['Before/after-upscaler injection points select actual descriptor/source/final destination through original order comparisons.',
            'Skip and Execute produce the observed local ping-pong progression, actual context receives targets and profiler cache supplies samples.',
            'Actual DynamicRenderTarget recreation changes dimensions; actual Utils ReleaseAndDestroyRt releases/destroys replaced resources and clears ref fields.',
            'Actual render-order attachment prefixes the command name and updates camera buffers; disposal removes it after effect/resource cleanup.',
            'Effect callback failure skips sample/final-copy cleanup; camera remove failure preserves earlier caller mutations; Create failure follows publication of both replacement targets.'],
        'limitations': ['Unity texture/camera/descriptor/command-buffer/profiler/native-array/allocator boundaries are explicit recording fixtures. Engine/GPU/native execution, device behavior and ABI equivalence are not established.',
            'AA/upscaler implementations remain controlled interfaces using actual DynamicRenderTarget storage. Feature/effect-specific algorithms and full renderer orchestration are separate.',
            'This integration adds no method coverage; each actual source retains its separate native-backed proof.']}
    PROOF.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8', newline='\n')
    print(json.dumps({'output': str(PROOF.relative_to(ROOT)), 'promotedMethods': 0, 'actualSources': len(methods), 'checks': runs[0]['checks'], 'status': 'passed'}))


if __name__ == '__main__':
    main()

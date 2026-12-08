"""Check unchanged actual base/zone/player/global sources together; promote no methods."""
import json
from pathlib import Path
import re
from inspect_buffers_recovery import identity
from inspect_renderstack_blend_query_recovery import run

ROOT = Path(__file__).resolve().parents[1]
FOLDER = 'tools/verify-renderstack-volume-components-integration/'
PROJECT = FOLDER + 'VerifyRenderStackVolumeComponentsIntegration.csproj'


def main():
    out = ROOT / 'out/renderstack-volume-components-integration/final'
    out.mkdir(parents=True, exist_ok=True)
    source_names = ['RenderStackVolume', 'RenderStackVolumeZone', 'RenderStackPlayerVolume', 'RenderStackGlobalVolume']
    sources = [ROOT / 'src/RenderStack/RenderStackStructure/Volumes' / (name + '.cs') for name in source_names]
    inputs = sources + [Path(__file__), ROOT / PROJECT, ROOT / FOLDER / 'Prepare.py', ROOT / FOLDER / 'Program.cs', ROOT / FOLDER / 'Fixtures.cs',
                       ROOT / 'tools/verify-renderstack-volume-components/Fixtures.cs', ROOT / 'Directory.Build.props', ROOT / 'tools/Prepare-AnimationReferences.ps1']
    snapshots = [identity(p) for p in inputs]
    proofs = [ROOT / 'evidence/renderstack-volume-components-recovery.json', ROOT / 'evidence/renderstack-volume-base-recovery.json']
    proof_inputs = [identity(p) for p in proofs]
    for file in proofs:
        proof = json.loads(file.read_text())
        if proof['status'] != 'managed-verified':
            raise ValueError('underlying method proof is not verified')
        for record in proof['sourceFiles']:
            source = ROOT / 'src/RenderStack' / record.get('sourceFile', record.get('file'))
            if identity(source)['sha256'] != record['sha256']:
                raise ValueError('underlying method proof source is stale: ' + str(source))
    runs = []
    for configuration in ['Release', 'Debug']:
        log = out / (configuration + '.log')
        result = run(['dotnet', 'run', '--project', PROJECT, '--configuration', configuration], log)
        match = re.search(r'^RENDERSTACK_VOLUME_COMPONENTS_INTEGRATION_OK checks=(\d+)$', result, re.M)
        if not match:
            raise ValueError('combined actual-source marker absent')
        runs.append({'configuration': configuration, 'status': 'passed', 'checks': int(match[1]), 'log': identity(log)})
    for record in snapshots + proof_inputs:
        if identity(Path(record['path']))['sha256'] != record['sha256']:
            raise ValueError('integration input changed during verification: ' + record['path'])
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-integration-verified',
              'scope': 'Actual base volume, zone, player and global source compile unchanged together; lifecycle reaches actual zone search and actual base Add/Remove. No method coverage is promoted.',
              'methods': [], 'counts': {'newMethods': 0, 'actualSourceFiles': 4}, 'methodProofs': proof_inputs,
              'verificationInputs': snapshots, 'actualSourceFiles': [identity(p) for p in sources],
              'managedVerification': {'project': PROJECT, 'runs': runs,
                                      'fixtureDerivation': identity(ROOT / 'out/renderstack-volume-components-integration/fixture-derivation.json'),
                                      'derivedFixture': identity(ROOT / 'out/renderstack-volume-components-integration/EngineGeometryFixtures.cs')},
              'checks': ['Base enable binds zones through public Bind before system registration and enabled notification.',
                         'Actual base Add/Remove lists and configuration callbacks observe pointer/mutation ordering, including partial failures.',
                         'Zone disable removes actual attachment; same target does not duplicate it; base disable leaves attachment intact.',
                         'Destroy excludes current volume and reparents to eligible ancestor before clearing original zones.',
                         'Parent changes move actual lists before geometry notification; inactive zones detach without geometry.',
                         'Player/global overrides and defaults execute with actual base constructor and registration; both nonlocal ancestor categories stop search.'],
              'limitations': ['Engine hierarchy/liveness/matrix/discovery, geometry, property and system/registry behavior are explicit controlled boundaries.',
                             'Interpolation dependencies use a minimal abstract property boundary in this integration verifier; the separate base verifier executes actual property/parameter sources.',
                             'Original client/native code is not loaded or executed; static method recovery remains established by the separate method proofs.',
                             'Fixture derivation removes only the explicit base-volume stub and marks the fixture Object declaration partial. No original source is transformed or injected.']}
    target = ROOT / 'evidence/renderstack-volume-components-integration.json'
    target.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'output': str(target), 'status': 'passed', 'newMethods': 0, 'checksPerConfiguration': runs[0]['checks']}))


if __name__ == '__main__':
    main()

"""Derive engine/geometry fixtures, removing only the explicit base-volume stub."""
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
source = ROOT / 'tools/verify-renderstack-volume-components/Fixtures.cs'
text = source.read_text()
marker = '    public class RenderStackVolume : UnityEngine.MonoBehaviour'
if text.count(marker) != 1:
    raise ValueError('base-volume boundary fixture shape changed')
start = text.index(marker)
brace = text.index('{', start)
depth = 1
end = brace + 1
while depth:
    depth += (text[end] == '{') - (text[end] == '}')
    end += 1
removed = text[start:end]
text = text[:start] + text[end:]
if text.count('    public class Object\n') != 1:
    raise ValueError('engine object boundary declaration changed')
text = text.replace('    public class Object\n', '    public partial class Object\n')
out = ROOT / 'out/renderstack-volume-components-integration'
out.mkdir(parents=True, exist_ok=True)
target = out / 'EngineGeometryFixtures.cs'
target.write_text(text, encoding='utf-8')
(out / 'fixture-derivation.json').write_text(json.dumps({'source': str(source), 'sourceSha256': hashlib.sha256(source.read_bytes()).hexdigest(),
    'removedBoundary': marker.strip(), 'removedSha256': hashlib.sha256(removed.encode()).hexdigest(),
    'output': str(target), 'outputSha256': hashlib.sha256(target.read_bytes()).hexdigest(),
    'scope': 'The explicit base RenderStackVolume fixture class is removed and the fixture Object declaration is made partial to add scene-discovery controls; actual sources are neither rewritten nor injected.'}, indent=2) + '\n')

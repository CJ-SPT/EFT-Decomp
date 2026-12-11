"""Static recovery data and helpers for RenderStack render order."""
import ast
from pathlib import Path
import subprocess
ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
NATIVE = 'evidence/renderstack-render-order-native.json'
PROOF = 'evidence/renderstack-render-order-recovery.json'
RENAMES = {
    '<>c__DisplayClass10_0': '_003C_003Ec__DisplayClass10_0',
    '<>c__DisplayClass9_0': '_003C_003Ec__DisplayClass9_0',
    '<RemoveCommandBuffer>b__0': '_003CRemoveCommandBuffer_003Eb__0',
    '<AddCommandBuffer>b__0': '_003CAddCommandBuffer_003Eb__0',
    '<Point>k__BackingField': 'Point__BackingField',
    '<Buffer>k__BackingField': 'Buffer__BackingField',
    '<Order>k__BackingField': 'Order__BackingField',
}
BEHAVIOR = {
    0x18D1: 'Return the backing array through IEnumerable without copying or null substitution.',
    0x18D2: 'Store the event before Enumerable.ToArray; preserve null-source, enumeration and disposal failures.',
    0x18D3: 'Empty Object constructor; point array remains null.',
    0x18D4: 'Only the original ScriptableObject base constructor.',
    0x18D7: 'Allocate dictionary then container list before constructor assignments. Store order, camera and event, then enumerate points with increasing wrapping weights and indexer overwrite for duplicate keys.',
    0x18D8: 'Allocate original closure, execute and discard FirstOrDefault matching point/buffer, remove all current camera buffers, look up point weight, append a new container, sort by weight and reattach the entire list. Existing matches do not suppress insertion.',
    0x18D9: 'Find the first point/buffer match, remove its container before a single camera detach. Missing pairs do nothing. Unlike bulk paths, the camera is not null guarded.',
    0x18DA: 'Detach all buffers before clearing point weights, then container list. Failure preserves earlier partial effects; clearing also removes future point registration.',
    0x18DB: 'Dictionary index lookup, retaining missing/null key failures.',
    0x18DC: 'Managed camera-null check skips enumeration. Otherwise enumerate the live list and call RemoveCommandBuffer in current sorted order; callbacks and enumeration failures propagate.',
    0x18DD: 'Managed camera-null check skips enumeration. Otherwise enumerate the live list and call AddCommandBuffer in current sorted order; callbacks and enumeration failures propagate.',
    0x18E0: 'Store point, buffer and order, in that order, without validation.',
    0x18E1: 'Null compares below this container; otherwise signed Int32.CompareTo without subtracting and wrapping.',
    0x18E2: 'Empty compiler display-class constructor.',
    0x18E3: 'Short-circuit Unity object point equality before command-buffer managed reference equality.',
    0x18E4: 'Empty compiler display-class constructor.',
    0x18E5: 'Short-circuit Unity object point equality before command-buffer managed reference equality.',
    0x18E6: 'Allocate map first, enumerate profile collections, construct ordered collections with wrapping index*100, then enumerate points again and overwrite the map on duplicate keys. Empty groups still advance the collection index.',
    0x18E7: 'Enumerate map pairs and clear each referenced collection, including repeated references, before clearing map. Failures leave the map and earlier collection effects.',
    0x18E8: 'Require point map entry then delegate AddCommandBuffer.',
    0x18E9: 'TryGetValue then delegate RemoveCommandBuffer; unknown nonnull points do nothing.',
    0x18EA: 'Unity null/destroyed point returns Int32.MaxValue. Otherwise require map entry, read point weight before collection order, then wrapping addition.',
    0x18EB: 'Expose the nullable backing collection array without copying.',
    0x18EC: 'CreateInstance<T> precedes Enumerable.ToArray; publish the array only after materialization. Generic reference sharing is registration-bound, not inferred from an absent module slot.',
    0x18ED: 'Only the original ScriptableObject base constructor.',
    0x19C4: 'Store the camera reference without validation.',
    0x19C5: 'Unity camera liveness check precedes forwarding event and buffer unchanged to Camera.RemoveCommandBuffer.',
    0x19C6: 'Unity camera liveness check precedes forwarding event and buffer unchanged to Camera.AddCommandBuffer.',
}


def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8', newline='\n')
    if result.returncode:
        raise ValueError('verification failed: ' + str(log))
    return result.stdout


def readers(seeds):
    pending, found = list(seeds), set()
    while pending:
        p = pending.pop()
        if p in found:
            continue
        found.add(p)
        for node in ast.walk(ast.parse(p.read_text(encoding='utf-8-sig'))):
            names = [node.module] if isinstance(node, ast.ImportFrom) else [n.name for n in node.names] if isinstance(node, ast.Import) else []
            for name in names:
                candidate = ROOT / 'tools' / ((name or '').split('.')[0] + '.py')
                if candidate.is_file() and candidate not in found:
                    pending.append(candidate)
    return sorted(found)


def shape(value):
    if isinstance(value, str):
        for before, after in RENAMES.items():
            value = value.replace(before, after)
        return value
    if isinstance(value, list):
        return [shape(x) for x in value]
    if isinstance(value, dict):
        return {k: f'0x{int(v, 16):08X}' if k == 'annotationToken' else shape(v) for k, v in value.items() if k not in {'body', 'token'}}
    return value

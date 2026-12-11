"""Static recovery data and helpers for RenderStack blend query."""
from pathlib import Path
import subprocess
ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
FILENAME = 'RenderStackStructure/Volumes/VolumeBlendQuery.cs'
BEHAVIOR = {
    0xFB9: 'Order priority descending, world volume ascending and then volume index ascending. Unordered unequal world volumes return positive one, including two NaNs.',
    0xFBA: 'Compute distance outside the centered half-unit box in world-scale units. Nonpositive inverse blend distance gives hard inclusion or negative-one rejection. Otherwise reject squared distance greater than one and return one minus the float-rounded double square root. Preserve native max-with-zero and unordered cases.',
    0xFBB: 'Return the existing shared NativeList<BlendData> value.',
    0xFBC: 'Resize zone and volume buffers together when the zone buffer is absent or has a different volume count; copy no old entries. Create count/player buffers as needed, resize state masks, clear and grow blends, and optionally reset every zone sentinel and cached count. Preserve dependency-call and publication order.',
    0xFBD: 'Read old player count, compare incoming count, resize without clearing, then repeatedly query input Count and indexer. Compare start/count/weight and always write each layer. NaN weight is unequal to itself; earlier changes survive later indexer failures.',
    0xFBE: 'Clear blends before reading dependencies, populate the resolve job in observed dependency order and invoke synchronous IJobExtensions.Run.',
    0xFBF: 'Dispose zone, volume, count and mask arrays in order, then conditionally dispose and explicitly clear blend and player list handles.',
    0xFC0: 'Empty managed constructor; all resource handles retain default initialization.',
    0xFC1: 'Refresh active volume selection only when QueryZones is nonzero, then collect from the current cached active-volume count.',
    0xFC2: 'Clear only previously active zone slots; inspect caller-counted hit volumes and their wrapped-end zone ranges. Admit inclusive AABBs, select zones, populate priority/size sort data and sort only an unsorted prefix longer than one; publish active count after sorting.',
    0xFC3: 'For one volume choose the smallest eligible world-volume zone, breaking equal size by lower ZoneIndex. An outside candidate does not replace the previous zone. Admit edge opacity zero and NaN, append a volume only on first eligibility, and multiply edge opacity by trilinear opacity unless AllOpaque is any nonzero byte.',
    0xFC4: 'Inclusive ordered containment on all three coordinates; unordered position or bound comparisons fail.',
    0xFC5: 'Check adjacent active-volume comparisons, returning false for the first positive comparison; count at most one is sorted.',
    0xFC6: 'Zero all closed masks before the zero-field early return. Traverse players in input order, sorted zones and then the global range at full opacity. Stop zone traversal when all fields close, skip nonpositive zone opacity and preserve cached-zone use.',
    0xFC7: 'Filter set and additive masks by open state fields. Remove discrete set bits at opacity at most one-half, append surviving blends before closing fields, close all set bits at opacity at least one or just discrete set bits otherwise, subtract their population count and stop exactly at zero. Preserve NaN branches, wrapping range end and append-before-mask-update order.',
    0xFC8: 'Clamp local coordinates plus one-half, mapping unordered coordinates to one, and interpolate x then z on bottom/top corner values before interpolating y. Preserve unclamped opacity values and single-precision arithmetic order.',
    0xFC9: 'Use the same priority/size/index ordering for native sorting.',
    0xFCA: 'Compare start and count exactly and weight with ordered float equality; NaN is unequal and signed zeros compare equal.',
}


def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8')
    if result.returncode:
        raise ValueError(f'verification command failed: {log}')
    return result.stdout


def shape(value):
    if isinstance(value, list):
        return [shape(item) for item in value]
    if isinstance(value, dict):
        return {key: shape(item) for key, item in value.items() if key not in {'token', 'body'}}
    return value

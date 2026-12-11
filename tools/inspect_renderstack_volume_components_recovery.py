"""Static recovery data and helpers for RenderStack volume components."""
from pathlib import Path
ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
BEHAVIOR = {
    0xF19: 'Empty derived constructor invokes the original base constructor.',
    0xF1C: 'Clamp weight to [0,1], retaining unordered values and signed negative zero; no notification.',
    0xF1D: 'Initialize weight to one before the base constructor; field initializer preserves native pre-base publication order.',
    0xF8D: 'Clamp with native max(0,value), compare ordered equality, prepare before publication, snapshot geometry delegate after preparation, store distance and invoke. Preparation failure retains old distance; callback failure retains new distance.',
    0xF8E: 'Return bottom opacity by value.', 0xF8F: 'Return top opacity by value.',
    0xF90: 'Return byte one iff all eight components equal exactly one; unordered comparisons fail.',
    0xF91: 'Add blend delegate through Combine and a reference-based CompareExchange retry loop.',
    0xF92: 'Remove the last matching blend delegate through Remove and a reference-based CompareExchange retry loop.',
    0xF93: 'Add geometry delegate through Combine and a reference-based CompareExchange retry loop.',
    0xF94: 'Remove the last matching geometry delegate through Remove and a reference-based CompareExchange retry loop.',
    0xF95: 'Find eligible ancestor volume and bind it; preserve lookup before active-state coercion.',
    0xF96: 'Clamp one value, broadcast all eight components, exact compare and commit both vectors before blend notification.',
    0xF97: 'Clamp bottom and top independently, broadcast four components each, exact compare and commit before notification.',
    0xF98: 'Clamp value, read indexed corner before ordered equality, write selected vector element and invoke blend delegate. Invalid corner indexes preserve Vector4 dependency failures.',
    0xF99: 'Always prepare geometry before reading and invoking the geometry delegate, even when unsubscribed.',
    0xF9A: 'Route enum to integer indexer; indexes below four read bottom and remaining indexes read top at index minus four.',
    0xF9B: 'Compare all eight components exactly, snapshot delegate before writing both vectors and invoke afterward. No clamping; NaN is always a change.',
    0xF9C: 'Read activeAndEnabled first, coerce inactive target to null, no-op on reference equality, remove truthy old target before pointer assignment and add truthy new target after assignment. Callback failures preserve preceding side effects.',
    0xF9D: 'Read bottom index below four, otherwise top index minus four; delegate bounds failures to Vector4.',
    0xF9E: 'Prepare geometry using current blend distance.',
    0xF9F: 'Read transform twice, localToWorld then worldToLocal matrix, pass opacity vectors and distance to TryCreate, return data on success. On failure read object name before geometry error message and throw InvalidOperationException with original literals.',
    0xFA0: 'A nonexcluded own GameObject volume stops search and returns null. Otherwise climb parents until the first nonexcluded volume, returning it iff IsLocal; excluded volumes permit continued climbing and destroyed parents terminate.',
    0xFA1: 'Find and bind with null excluded volume.',
    0xFA2: 'Bind to null through normal active/read/removal path.',
    0xFA3: 'Snapshot default GetComponentsInChildren result, bind each in array order, then prepare/notify only active zones with truthy bound volumes. Failure stops later children.',
    0xFA4: 'Initialize both opacity vectors to Vector4.one before MonoBehaviour initialization; remaining fields default.',
}

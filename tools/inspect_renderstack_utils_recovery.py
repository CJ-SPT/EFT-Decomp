"""Static recovery data and helpers for RenderStack utils."""
from pathlib import Path
import subprocess
ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
NATIVE = 'evidence/renderstack-utils-native.json'
BEHAVIOR = {
    0x125D: 'Return the existing ranges array without copying.',
    0x125E: 'Read the number of flushed ranges.',
    0x125F: 'Read the accumulated dispatch group count.',
    0x1260: 'Reset flushed range/group counters and pending run count before ensuring the hinted array capacity; retain old slots and run starts.',
    0x1261: 'Ignore nonpositive counts. Merge an existing positive run only when both source and destination are adjacent under int32 wrapping; otherwise flush first. Pending count addition wraps.',
    0x1262: 'Ignore nonpositive pending runs. Compute signed rounded group count, ensure space, postincrement range count and write the range using the previous group start, then add groups and reset pending count.',
    0x1263: 'Read the current nonnull array length. If insufficient, choose at least sixteen and repeatedly grow by half with signed truncation and int32 wrapping; Array.Resize retains existing slots.',
    0x1264: 'Initialize the backing array with Array.Empty<GpuCopyRange>; all int fields retain zero initialization.',
    0x128A: 'Store all four signed arguments as their unchecked uint32 bit patterns.',
    0x128B: 'Return signed truncating division of unchecked(count + 63) by 64; overflow and negative inputs are preserved.',
    0x128C: 'Compute a single-precision radical-inverse sample by signed division/remainder. Return positive zero for nonpositive indices. Positive index with radix zero reaches integer division; radix one does not terminate.',
}


def run(command, log):
    process = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(process.stdout + process.stderr, encoding='utf-8')
    if process.returncode:
        raise ValueError(f'command failed: {log}')
    return process.stdout


def shape(value):
    if isinstance(value, list):
        return [shape(item) for item in value]
    if isinstance(value, dict):
        return {key: shape(item) for key, item in value.items() if key not in {'token', 'body'}}
    return value

"""Static recovery data and helpers for RenderStack texture lists."""
import ast
from pathlib import Path
import subprocess
ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
BEHAVIOR = {
    0x1AC4: 'Assign all five descriptor fields without validation.', 0x1AC5: 'Return static None value by copy.',
    0x1AC6: 'Only width, height and mip count must be positive; format and color-space flag do not participate in validity.',
    0x1AC7: 'Read virtual width, virtual height, virtual graphicsFormat, mipmapCount and isDataSRGB in that order; null reaches the original dependency failure.',
    0x1AC8: 'Exact equality of width, height, format, mip count and color-space flag.',
    0x1AC9: 'Only a boxed descriptor of the same original type is eligible for five-field value equality.',
    0x1ACA: 'Wrapping 397-multiply/xor hash in field order, with boolean encoded as zero or one.',
    0x1ACB: 'Initialize static None to default. Compiler-emitted static field initialization preserves original BeforeFieldInit type flags.',
    0x1ACC: 'Return number of distinct referenced texture keys, excluding freed keys.',
    0x1ACE: 'Allocate collections in native order and initialize mip state before validating descriptor; then retain descriptor, sampler and exact-capacity setting.',
    0x1ACF: 'Validate Unity liveness, increment existing reference count before returning cached slice, and validate descriptor only for new keys. Reuse freed slices LIFO or append, then add slice/ref maps, mark mip dirty, mark slice dirty and request growth only when backing slot count exceeds capacity. No disposed guard.',
    0x1AD0: 'Dictionary index lookup, preserving missing/null-key exceptions; no disposed guard.',
    0x1AD1: 'Only known slices are marked dirty, then mip selection is marked dirty; unknown nonnull keys do nothing.',
    0x1AD2: 'Wrapping decrement; positive counts are retained. Otherwise read slice, remove ref and slice maps, clear backing slot, remove dirty slice, push free index and mark mip selection dirty.',
    0x1AD3: 'Merge mip-settings dirty flag before writing out false; skip fully clean state. Select mip only when dirty, snapshot dirty count, publish arrayChanged before rebuild/copy, clear dirty state only after successful work and report array or content changes.',
    0x1AD4: 'Mark disposed before destroying published then pending arrays, clear pending then published handles, clear textures/slices/refs/dirty/free collections in order. Failed disposal is not retried.',
    0x1AD5: 'Maximum clamped source mip limit across live ref keys; any missing source prevents selection below previous mip limit. Preserve dictionary enumeration and external failures.',
    0x1AD6: 'Compute wrapping mip offset and exact/power-of-two capacity from backing slots, destroy previous pending handle before allocation, publish pending before flags/sampler/Apply and slice copies. Reuse eligible clean prior slices; otherwise copy from source. Destroy prior published array before committing pending, capacity/mip state and dirty/rebuild clears.',
    0x1AD7: 'Short-circuit previous liveness, upper slice bound, dirty membership, nonnegative mip offset and sufficient mip count. Negative slice is not independently rejected.',
    0x1AD8: 'Require array support and DifferentTypes copy bit before reading device layer limit. Size/mip dimensions shift with CLR masked count and clamp to at least one, retain original graphics format, flags five and default mipmap-limit descriptor.',
    0x1AD9: 'Read/clamp active source mip before array work, reject source limit exceeding target with original diagnostic, then copy source graphics texture at wrapping target-source mip offset.',
    0x1ADA: 'Read destination mip count on every loop test and destination graphics texture on every submitted copy. Copy source slice/mip+offset to destination slice/mip in ascending mip order.',
    0x1ADB: 'Read activeMipmapLimit before mipmapCount, clamp to [0,max(0,wrapping mipCount-1)].',
    0x1ADC: 'Return unique source list count.', 0x1ADF: 'Ready iff not disposed and automatic state is clean.', 0x1AE0: 'Return shared array list.',
    0x1AE2: 'Allocate seven collections in original order, retain nullable sampler and exact capacity, initialize global mip cache to minus one.',
    0x1AE3: 'Disposed check precedes liveness validation. Existing source IDs are stable and do not create references. Append source before inserting ID and marking automatic state dirty.',
    0x1AE4: 'Return cached source ID or minus one; delegate null-key failure to dictionary and allow lookup after disposal.',
    0x1AE5: 'Disposed check first; lazily construct and cache one manual list per descriptor after construction succeeds, without changing automatic dirty state.',
    0x1AE6: 'Disposed and quality-setting reads precede out initialization. Changed global mip with any sources disposes automatic state first. Update nonempty manual lists, then dirty automatic state; increment wrapping version only for array changes and commit global mip cache last.',
    0x1AE7: 'Mark disposed first, dispose automatic state then every manual list; clear manual/source/ID collections afterward. Failure preserves prior side effects and suppresses subsequent retries.',
    0x1AE8: 'Append grouping for new sources, update each automatic list and publish its array by index. Dispose/null old bindings before buffer construction, publish new structured buffer before SetData and clear dirty flag only after success.',
    0x1AE9: 'Resume from binding count, require live source, group by complete descriptor plus clamped active mip. Insert new group ID before constructing/appending list and null array slot. Add source to group before appending float(group,slice,0,0) binding.',
    0x1AEA: 'Dispose automatic lists in enumeration order, then clear automatic/group/binding/array collections, dispose binding buffer and finally null handle.',
    0x1AEB: 'Throw ObjectDisposedException naming Texture2DListStorage only when disposed.',
    0x1AEC: 'Retain six sampler values without clamping or validation, including floating-point bit patterns.',
    0x1AED: 'Write filter, U/V/W wrap, anisotropy and mip bias in order; setter failures preserve earlier mutations and skip later setters.',
}


def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8')
    if result.returncode:
        raise ValueError('verification failed: ' + str(log))
    return result.stdout


def shape(value):
    if isinstance(value, list):
        return [shape(x) for x in value]
    if isinstance(value, dict):
        return {k: shape(v) for k, v in value.items() if k not in {'body', 'token'}}
    return value


def imported_readers(seeds):
    pending, result = list(seeds), set()
    while pending:
        file = pending.pop()
        if file in result:
            continue
        result.add(file)
        tree = ast.parse(file.read_text(encoding='utf-8-sig'))
        for node in ast.walk(tree):
            modules = [node.module] if isinstance(node, ast.ImportFrom) else [v.name for v in node.names] if isinstance(node, ast.Import) else []
            for module in modules:
                candidate = ROOT / 'tools' / ((module or '').split('.')[0] + '.py')
                if candidate.is_file() and candidate not in result:
                    pending.append(candidate)
    return sorted(result)

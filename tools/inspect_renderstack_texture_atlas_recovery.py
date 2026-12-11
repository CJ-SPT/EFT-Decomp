"""Static recovery data and helpers for RenderStack texture atlas."""
import ast
from pathlib import Path
import subprocess
ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
FILENAME = 'RenderStackStructure/Core/Collections/Texture2DAtlas.cs'
BEHAVIOR = {
    0x1AA9: 'Allocate four collections before validating power-of-two page/min sizes and min range [4,page]. Retain original float Log-base-two and RoundToInt helper behavior for block-adjusted mip count before storing sampler.',
    0x1AAA: 'Validate Unity liveness, increment existing ref count with wrap and no revalidation. For first refs place region, insert reference count, then query clamped texture mip and monotonically raise cached source limit. Failures preserve preceding placement/ref mutations.',
    0x1AAB: 'Wrapping decrement; positive counts update only. Otherwise remove ref first, append old region to free list, remove region and dirty key. Missing-region failure occurs after ref removal; never coalesce or reduce page count.',
    0x1AAC: 'Known equal-size regions are marked dirty without format or mip revalidation. Changed size calls Place; unknown nonnull keys do nothing and null retains dictionary failure.',
    0x1AAD: 'Return raw rectangle width/height/x/y individually divided by float page size in scale-scale-offset-offset order.',
    0x1AAE: 'Return mapped page; preserve dictionary missing/null-key failure.',
    0x1AAF: 'Set out false before empty-region exit. Rebuild for missing/destroyed array, depth mismatch or changed clamped mip and set out true only after Rebuild succeeds. Enumerate dirty textures, copy only live ones through current region mapping, clear dirty only after successful enumeration and return content change even if all dirty sources were destroyed.',
    0x1AB0: 'SafeDestroy published array before nulling handle; retain all packing/reference/mip state and allow repeated disposal or later rebuild.',
    0x1AB1: 'Read virtual width before height into a size value.',
    0x1AB2: 'Validate first, append previous region to free list if present, allocate from freshly read size, replace mapping and mark dirty. Preserve assignment receiver evaluation and partial allocation effects.',
    0x1AB3: 'Short-circuit width then height power/range tests before format. None is an unset sentinel; initialize it from first valid texture, otherwise require exact graphics format. Original diagnostics read texture name only on failure. No mip-count or explicit liveness validation.',
    0x1AB4: 'Wrapping size-1 power-of-two test plus inclusive configured min/max bounds.',
    0x1AB5: 'Take best free region or increment page count, repeatedly split until exact raw size matches. Evaluate height ratio before width ratio; width ratio ties split width. Append second half before retaining first; private invalid inputs preserve divide-by-zero/overflow after prior mutation.',
    0x1AB6: 'Scan free list in order; candidates must fit both dimensions. Prefer lower page then smaller wrapping signed area; retain first ties.',
    0x1AB7: 'Read region before ordered RemoveAt and return copy.',
    0x1AB8: 'Return full square region on old page index and increment page count with wrap; do not append a free entry.',
    0x1AB9: 'Maximum of mutable minimum and sticky source mip, lower-clamped at zero then upper-clamped to wrapping pageMipCount-1.',
    0x1ABA: 'Capture previous array, create replacement completely before publishing it, then publish before old-page copies or all-source dirty union. Reuse old pages only when previous is live and mip becomes no finer. Destroy previous before committing new mip limit. Failure preserves publication and earlier side effects.',
    0x1ABB: 'Create shifted square array at current page count/format, exact flags five and pageMipCount-limit. Apply hide flags61, actual sampler then Apply(false,true) before returning; no device-support checks or invented allocation cleanup.',
    0x1ABC: 'Reread source depth each outer iteration and destination mip count each inner iteration. Copy square destination.width>>mip from source mip+offset to matching page/mip; preserve unchecked shifts and argument order.',
    0x1ABD: 'Snapshot mip offset from initial atlas limit and clamped active source limit, snapshot min(texture.mipCount-atlasLimit,array.mipCount), region and page. Reread atlas mip and array each copy, shifting cached rectangle coordinates/dimensions. Preserve negative source offsets rather than inventing validation.',
    0x1ABE: 'Retain page and rectangle without validation.', 0x1ABF: 'Return page value.', 0x1AC0: 'Return rectangle by copy.',
    0x1AC1: 'Inclusive signed width then height fit; no normalization or rotation.',
    0x1AC2: 'Lower signed page wins, otherwise compare wrapping signed width-times-height area; location and shape do not break ties.',
    0x1AC3: 'Halve selected dimension with signed division truncating toward zero and emit equal-size first/second rectangles at old position and wrapping offset. Odd remainders are discarded; no page change.',
}


def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8', newline='\n')
    if result.returncode:
        raise ValueError('verification failed: ' + str(log))
    return result.stdout


def shape(value):
    if isinstance(value, list):
        return [shape(x) for x in value]
    if isinstance(value, dict):
        return {k: shape(v) for k, v in value.items() if k not in {'token', 'body'}}
    return value


def imported_readers(seeds):
    pending, seen = list(seeds), set()
    while pending:
        file = pending.pop()
        if file in seen:
            continue
        seen.add(file)
        for node in ast.walk(ast.parse(file.read_text(encoding='utf-8-sig'))):
            modules = [node.module] if isinstance(node, ast.ImportFrom) else [v.name for v in node.names] if isinstance(node, ast.Import) else []
            for module in modules:
                candidate = ROOT / 'tools' / ((module or '').split('.')[0] + '.py')
                if candidate.is_file() and candidate not in seen:
                    pending.append(candidate)
    return sorted(seen)

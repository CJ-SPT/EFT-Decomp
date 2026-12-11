"""Static recovery data and helpers for RenderStack utility next."""
from pathlib import Path
import subprocess
ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
NATIVE = 'evidence/renderstack-utility-next-native.json'
BEHAVIOR = {
    0x1265: 'Store min and max float2 bit patterns without normalization.',
    0x1266: 'Return component-wise center minus radius and center plus radius with single-precision arithmetic, retaining negative radii, infinities and NaNs.',
    0x1267: 'Test both ordered inclusive endpoint comparisons on both axes; NaN in any compared component fails the overlap.',
    0x12AA: 'Merge the caller-counted sorted input prefixes. Equal indices consume one from each side; emit unequal elements in encounter order and preserve duplicate multiplicity. Append remaining tails, then write added and removed counts to slots zero and one. Negative counts behave as empty prefixes. Does not sort or validate caller buffers.',
    0x12AB: 'Create an empty List<int>, request/reserve index zero through the private getter, then increment the cursor only after successful resolution.',
    0x12AC: 'Resolve the current index, increment cursor after success with int32 wrapping, and return the resolved identifier.',
    0x12AD: 'While the pool count is at most the requested index, resolve Shader.PropertyToID of the metadata string _TargetPool plus that requested index formatted using current culture, and append. Gaps repeat the same requested identifier. Return the indexed pool entry; negative indices throw through List indexing.',
    0x12AE: 'Set the cursor to zero, retaining cached identifiers.',
}
EXPECTED_BODIES = {'0x06001265': 'Min = min;\n        Max = max;', '0x06001266': 'return new Bounds2(new float2(center.x - radius, center.y - radius), new float2(center.x + radius, center.y + radius));', '0x06001267': 'return (Max.x >= other.Min.x & Max.y >= other.Min.y) & (other.Max.x >= Min.x & other.Max.y >= Min.y);', '0x060012AA': 'int oldIndex = 0;\n        int newIndex = 0;\n        int addedCount = 0;\n        int removedCount = 0;\n\n        while (oldIndex < OldCount && newIndex < NewCount)\n        {\n            int oldValue = OldIndices[oldIndex];\n            int newValue = NewIndices[newIndex];\n            if (oldValue == newValue)\n            {\n                oldIndex++;\n                newIndex++;\n            }\n            else if (oldValue < newValue)\n            {\n                RemovedIndices[removedCount++] = oldValue;\n                oldIndex++;\n            }\n            else\n            {\n                AddedIndices[addedCount++] = newValue;\n                newIndex++;\n            }\n        }\n\n        while (oldIndex < OldCount)\n        {\n            RemovedIndices[removedCount++] = OldIndices[oldIndex++];\n        }\n        while (newIndex < NewCount)\n        {\n            AddedIndices[addedCount++] = NewIndices[newIndex++];\n        }\n\n        Counts[0] = addedCount;\n        Counts[1] = removedCount;', '0x060012AB': 'm_Pool = new List<int>();\n        Get(m_Current);\n        m_Current = unchecked(m_Current + 1);', '0x060012AC': 'int result = Get(m_Current);\n        m_Current = unchecked(m_Current + 1);\n        return result;', '0x060012AD': 'while (m_Pool.Count <= i)\n        {\n            m_Pool.Add(Shader.PropertyToID("_TargetPool" + i));\n        }\n        return m_Pool[i];', '0x060012AE': 'm_Current = 0;'}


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

"""Static recovery data and helpers for RenderStack bindings."""
from pathlib import Path
import subprocess
ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
PROOF = 'evidence/renderstack-bindings-recovery.json'
EXPECTED = {'0x0600101F': 'Binding<T> binding = new Binding<T>(this, resolve);\nbinding.SetSource(value);\n_bindings.Add(binding);', '0x06001020': '_bindings.Add(new Binding<T>(this, resolve, collect));', '0x06001021': '_bindings.Add(new Binding<T>(this, resolve, select: select));', '0x06001022': 'return parameter.Resolve(this, baseline);', '0x06001039': '_values = new List<VolumeValue<T>>();\n_entries = Array.Empty<VolumeValue<T>>();\n_owner = owner;\n_resolve = resolve;\n_collect = collect;\n_select = select;', '0x0600103A': 'foreach (VolumeValue<T> value in _entries)\n{\n    if (enabled)\n    {\n        value.Bind();\n    }\n    else\n    {\n        value.Unbind();\n    }\n}', '0x0600103B': '_values.Clear();\nif (value != null)\n{\n    _values.Add(value);\n}\nBindValues();', '0x0600103C': 'if (_collect == null)\n{\n    ((IBinding)this).Refresh(stack);\n    return;\n}\n_values.Clear();\n_collect(stack, _values);\nBindValues();', '0x0600103D': 'if (_select != null)\n{\n    SetSource(stack != null ? _select(stack) : null);\n}', '0x0600103E': 'foreach (VolumeValue<T> value in _entries)\n{\n    value.Stage();\n}', '0x0600103F': 'foreach (VolumeValue<T> value in _entries)\n{\n    _resolve(state, ref value.Staged);\n}', '0x06001040': 'foreach (VolumeValue<T> value in _entries)\n{\n    value.ApplyStaged();\n}', '0x06001041': 'foreach (VolumeValue<T> value in _entries)\n{\n    Unbind(value);\n}\n_entries = Array.Empty<VolumeValue<T>>();\n_values.Clear();', '0x06001042': 'for (int i = 0; i < _values.Count; i++)\n{\n    if (_values[i] == null || _values.IndexOf(_values[i]) != i)\n    {\n        _values.RemoveAt(i--);\n    }\n}\nbool unchanged = _values.Count == _entries.Length;\nif (unchanged)\n{\n    for (int i = 0; i < _values.Count; i++)\n    {\n        unchanged = _values[i] == _entries[i];\n        if (!unchanged)\n        {\n            break;\n        }\n    }\n}\nif (unchanged)\n{\n    return;\n}\nVolumeValue<T>[] entries = _values.ToArray();\nforeach (VolumeValue<T> value in entries)\n{\n    if (Array.IndexOf(_entries, value) < 0)\n    {\n        if (_owner.Enabled)\n        {\n            value.Bind();\n        }\n        value.BaselineChanged += _owner.OnBaselineChanged;\n    }\n}\nforeach (VolumeValue<T> value in _entries)\n{\n    if (!_values.Contains(value))\n    {\n        Unbind(value);\n    }\n}\n_entries = entries;\n_owner.OnBaselineChanged();', '0x06001043': 'value.BaselineChanged -= _owner.OnBaselineChanged;\nif (_owner.Enabled)\n{\n    value.Unbind();\n}'}


def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8')
    if result.returncode:
        raise ValueError('Command failed: ' + str(log))
    return result.stdout


def shape(method):
    result = {k: v for k, v in method.items() if k not in {'body', 'token', 'annotationToken'}}
    return result

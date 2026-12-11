"""Static recovery data and helpers for RenderStack volume state."""
from pathlib import Path
import subprocess
ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
PROOF = 'evidence/renderstack-volume-state-recovery.json'
EXPECTED = {'0x06001018': 'State = state;', '0x06001019': 'Start = start;\nCount = count;', '0x0600101A': 'Volume = volume;\nRange = range;', '0x06001004': 'Ranges__BackingField = value;', '0x06001005': 'return GlobalRange__BackingField;', '0x06001006': 'GlobalRange__BackingField = value;', '0x06001007': 'return _players;', '0x0600101B': 'return _parameters[parameter.Index];', '0x0600101D': 'if (_enabled == value)\n{\n    return;\n}\n_enabled = value;\nforeach (IBinding binding in _bindings)\n{\n    binding.SetEnabled(value);\n}\n_mask = 0;\n_appliedMask = 0;\n_applyBaseline = false;\n_baselineDirty = value;', '0x0600101E': '_bindings = new List<IBinding>();\n_enabled = true;\n_applyWithoutOverrides = applyWithoutOverrides;\nVolumeParameter[] parameters = property.Parameters;\n_parameters = new VolumeParameter.State[parameters.Length];\nfor (int i = 0; i < parameters.Length; i++)\n{\n    _parameters[i] = parameters[i].CreateState();\n}', '0x06001023': 'return _parameters[parameter.Index].Active;', '0x06001024': 'return _parameters[parameter.Index].Scale;', '0x06001025': '_stack = renderStack;\nforeach (IBinding binding in _bindings)\n{\n    binding.Bind(renderStack);\n}', '0x06001026': 'foreach (IBinding binding in _bindings)\n{\n    binding.Refresh(_stack);\n}\nreturn _baselineDirty;', '0x06001027': '_mask = 0;\nforeach (VolumeParameter.State parameter in _parameters)\n{\n    parameter.Reset();\n}', '0x06001028': '_mask |= setMask | addMask;\nVolumeParameter[] parameters = property.Parameters;\nuint mask = setMask | addMask;\nfor (int i = 0; i < parameters.Length; i++)\n{\n    uint bit = 1u << i;\n    if ((mask & bit) != 0)\n    {\n        _parameters[i].Blend(parameters[i], opacity, (addMask & bit) != 0);\n    }\n}', '0x06001029': 'foreach (IBinding binding in _bindings)\n{\n    binding.Stage();\n}', '0x0600102A': '_applyBaseline |= _baselineDirty;\n_baselineDirty = false;\nforeach (IBinding binding in _bindings)\n{\n    binding.Evaluate(this);\n}', '0x0600102B': 'if ((_appliedMask | _mask) != 0 || _applyWithoutOverrides || _applyBaseline)\n{\n    _applyBaseline = false;\n    foreach (IBinding binding in _bindings)\n    {\n        binding.Apply();\n    }\n}\n_appliedMask = _mask;', '0x0600102C': 'foreach (IBinding binding in _bindings)\n{\n    binding.Dispose();\n}\n_bindings.Clear();\n_stack = null;\n_baselineDirty = false;\n_applyBaseline = false;', '0x0600102D': '_baselineDirty = true;'}


def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8')
    if result.returncode:
        raise ValueError('Command failed: ' + str(log))
    return result.stdout


def shape(method):
    return {k: v for k, v in method.items() if k not in {'body', 'token', 'annotationToken'}}

"""Static recovery data and helpers for RenderStack volume value."""
from pathlib import Path
import subprocess
ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
SOURCE = 'RenderStackStructure/Core/VolumeValue.cs'
PROOF = 'evidence/renderstack-volume-value-recovery.json'
EXPECTED = {'0x060019C7': 'return _baseline;',
 '0x060019C8': '_normalize(ref value);\n'
               'if (_baseline.Equals(value))\n'
               '{\n'
               '    return;\n'
               '}\n'
               '_baseline = value;\n'
               'if (_bindings == 0 || !_applied)\n'
               '{\n'
               '    SetCurrent(in value);\n'
               '}\n'
               'm_BaselineChanged?.Invoke();',
 '0x060019C9': 'return ref _current;',
 '0x060019CA': 'Action observed = m_BaselineChanged;\n'
               'Action expected;\n'
               'do\n'
               '{\n'
               '    expected = observed;\n'
               '    Action updated = (Action)Delegate.Combine(expected, value);\n'
               '    observed = Interlocked.CompareExchange(ref m_BaselineChanged, updated, expected);\n'
               '}\n'
               'while (!ReferenceEquals(observed, expected));',
 '0x060019CB': 'Action observed = m_BaselineChanged;\n'
               'Action expected;\n'
               'do\n'
               '{\n'
               '    expected = observed;\n'
               '    Action updated = (Action)Delegate.Remove(expected, value);\n'
               '    observed = Interlocked.CompareExchange(ref m_BaselineChanged, updated, expected);\n'
               '}\n'
               'while (!ReferenceEquals(observed, expected));',
 '0x060019CC': 'Action observed = m_CurrentChanged;\n'
               'Action expected;\n'
               'do\n'
               '{\n'
               '    expected = observed;\n'
               '    Action updated = (Action)Delegate.Combine(expected, value);\n'
               '    observed = Interlocked.CompareExchange(ref m_CurrentChanged, updated, expected);\n'
               '}\n'
               'while (!ReferenceEquals(observed, expected));',
 '0x060019CD': 'Action observed = m_CurrentChanged;\n'
               'Action expected;\n'
               'do\n'
               '{\n'
               '    expected = observed;\n'
               '    Action updated = (Action)Delegate.Remove(expected, value);\n'
               '    observed = Interlocked.CompareExchange(ref m_CurrentChanged, updated, expected);\n'
               '}\n'
               'while (!ReferenceEquals(observed, expected));',
 '0x060019CE': '_normalize = normalize ?? throw new ArgumentNullException(nameof(normalize));\n'
               '_normalize(ref value);\n'
               '_baseline = value;\n'
               '_current = value;',
 '0x060019CF': '_bindings = unchecked(_bindings + 1);',
 '0x060019D0': 'if (_bindings == 0)\n'
               '{\n'
               '    throw new InvalidOperationException("Volume value is not bound");\n'
               '}\n'
               '_bindings = unchecked(_bindings - 1);\n'
               'if (_bindings == 0)\n'
               '{\n'
               '    _applied = false;\n'
               '    SetCurrent(in _baseline);\n'
               '}',
 '0x060019D1': 'Staged = _baseline;',
 '0x060019D2': '_normalize(ref Staged);\n_applied = true;\nSetCurrent(in Staged);',
 '0x060019D3': 'm_BaselineChanged = null;\nm_CurrentChanged = null;',
 '0x060019D4': 'if (_current.Equals(value))\n{\n    return;\n}\n_current = value;\nm_CurrentChanged?.Invoke();'}


def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8')
    if result.returncode:
        raise ValueError(f'command failed: {log}')
    return result.stdout


def shape(value):
    if isinstance(value, list):
        return [shape(row) for row in value]
    if isinstance(value, dict):
        return {key: shape(row) for key, row in value.items() if key not in {'token', 'body'}}
    return value

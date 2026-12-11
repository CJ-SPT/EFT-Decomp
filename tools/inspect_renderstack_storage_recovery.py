"""Static recovery data and helpers for RenderStack storage."""
from pathlib import Path
import subprocess
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
NATIVE='evidence/renderstack-storage-native.json'
PROOF='evidence/renderstack-storage-recovery.json'
SOURCE='RenderStackStructure/Core/Collections/Storage.cs'
EXPECTED={'0x06001A8C': 'Action<T> current = m__onAdd;\n'
               'Action<T> previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action<T> updated = (Action<T>)Delegate.Combine(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m__onAdd, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06001A8D': 'Action<T> current = m__onAdd;\n'
               'Action<T> previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action<T> updated = (Action<T>)Delegate.Remove(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m__onAdd, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06001A8E': 'Action<int, T> current = m__onRemove;\n'
               'Action<int, T> previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action<int, T> updated = (Action<int, T>)Delegate.Combine(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m__onRemove, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06001A8F': 'Action<int, T> current = m__onRemove;\n'
               'Action<int, T> previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action<int, T> updated = (Action<int, T>)Delegate.Remove(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m__onRemove, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06001A90': 'Action<int, T> current = m__onChanged;\n'
               'Action<int, T> previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action<int, T> updated = (Action<int, T>)Delegate.Combine(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m__onChanged, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06001A91': 'Action<int, T> current = m__onChanged;\n'
               'Action<int, T> previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action<int, T> updated = (Action<int, T>)Delegate.Remove(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m__onChanged, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06001A92': 'return _items.Count;',
 '0x06001A93': 'if (_indices.ContainsKey(item))\n'
               '{\n'
               '    return false;\n'
               '}\n'
               'int index = _items.Count;\n'
               '_items.Add(item);\n'
               '_indices.Add(item, index);\n'
               'm__onAdd?.Invoke(item);\n'
               'return true;',
 '0x06001A94': 'if (!_indices.TryGetValue(item, out int index))\n'
               '{\n'
               '    return false;\n'
               '}\n'
               'int last = _items.Count - 1;\n'
               'if (last < 0)\n'
               '{\n'
               '    return false;\n'
               '}\n'
               'if (index != last)\n'
               '{\n'
               '    T moved = _items[last];\n'
               '    _items[index] = moved;\n'
               '    _indices[moved] = index;\n'
               '}\n'
               '_items.RemoveAt(last);\n'
               '_indices.Remove(item);\n'
               'm__onRemove?.Invoke(index, item);\n'
               'return true;',
 '0x06001A95': 'int count = _items.Count;\n'
               'for (int index = count - 1; index >= 0; index--)\n'
               '{\n'
               '    if (match(_items[index]))\n'
               '    {\n'
               '        Remove(_items[index]);\n'
               '    }\n'
               '}\n'
               'return count - _items.Count;',
 '0x06001A96': 'if (!_indices.TryGetValue(item, out int index))\n'
               '{\n'
               '    return false;\n'
               '}\n'
               'm__onChanged?.Invoke(index, item);\n'
               'return true;',
 '0x06001A97': '_items.Clear();\n_indices.Clear();\nm__onChanged = null;\nm__onAdd = null;\nm__onRemove = null;',
 '0x06001A98': 'return _indices.TryGetValue(item, out index);',
 '0x06001A99': 'return new ReadOnly(this);',
 '0x06001A9A': '_items = new List<T>();\n_indices = new Dictionary<T, int>();',
 '0x06001A9B': '_storage = storage;',
 '0x06001A9C': '_storage._onAdd += value;',
 '0x06001A9D': '_storage._onAdd -= value;',
 '0x06001A9E': '_storage._onRemove += value;',
 '0x06001A9F': '_storage._onRemove -= value;',
 '0x06001AA0': '_storage._onChanged += value;',
 '0x06001AA1': '_storage._onChanged -= value;',
 '0x06001AA2': 'return _storage._indices;',
 '0x06001AA3': 'return _storage._items;',
 '0x06001AA4': 'return _storage.Count;',
 '0x06001AA5': 'return _storage.TryGetIndex(item, out index);'}


def run(command,log):
    result=subprocess.run(command,cwd=ROOT,capture_output=True,text=True,timeout=180)
    log.write_text(result.stdout+result.stderr,encoding='utf-8')
    if result.returncode:raise ValueError('Verification command failed: '+str(log))
    return result.stdout
RENAMES={'m__onAdd':'_onAdd','m__onRemove':'_onRemove','m__onChanged':'_onChanged'}


def shape(value):
    if isinstance(value,str):
        for before,after in RENAMES.items():value=value.replace(before,after)
        return value
    if isinstance(value,list):return [shape(v) for v in value]
    if isinstance(value,dict):return {k:shape(v) for k,v in value.items() if k not in {'body','token','annotationToken'}}
    return value

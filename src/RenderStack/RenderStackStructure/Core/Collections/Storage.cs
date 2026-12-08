// Reviewed generic storage, compacting removal, event forwarding and original declarations.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Il2CppDummyDll;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003F0")]
public sealed class Storage<T>
    where T : class
{
    [Token(Token = "0x20003F1")]
    public readonly struct ReadOnly
    {
        [Token(Token = "0x40019A4")]
        [FieldOffset(Offset = "0x0")]
        private readonly Storage<T> _storage;

        [Token(Token = "0x17000969")]
        public IReadOnlyDictionary<T, int> Indices
        {
            [Token(Token = "0x6001AA2")]
            get
            {
                // Reimplemented token=0x06001AA2; native variants in evidence/renderstack-storage-native.json.
                // Evidence: evidence/renderstack-storage-recovery.json.
                return _storage._indices;
            }
        }

        [Token(Token = "0x1700096A")]
        public IReadOnlyList<T> Data
        {
            [Token(Token = "0x6001AA3")]
            get
            {
                // Reimplemented token=0x06001AA3; native variants in evidence/renderstack-storage-native.json.
                // Evidence: evidence/renderstack-storage-recovery.json.
                return _storage._items;
            }
        }

        [Token(Token = "0x1700096B")]
        public int Count
        {
            [Token(Token = "0x6001AA4")]
            get
            {
                // Reimplemented token=0x06001AA4; native variants in evidence/renderstack-storage-native.json.
                // Evidence: evidence/renderstack-storage-recovery.json.
                return _storage.Count;
            }
        }

        [Token(Token = "0x14000026")]
        public event Action<T> OnAdd
        {
            [Token(Token = "0x6001A9C")]
            add
            {
                // Reimplemented token=0x06001A9C; native variants in evidence/renderstack-storage-native.json.
                // Evidence: evidence/renderstack-storage-recovery.json.
                _storage._onAdd += value;
            }
            [Token(Token = "0x6001A9D")]
            remove
            {
                // Reimplemented token=0x06001A9D; native variants in evidence/renderstack-storage-native.json.
                // Evidence: evidence/renderstack-storage-recovery.json.
                _storage._onAdd -= value;
            }
        }

        [Token(Token = "0x14000027")]
        public event Action<int, T> OnRemove
        {
            [Token(Token = "0x6001A9E")]
            add
            {
                // Reimplemented token=0x06001A9E; native variants in evidence/renderstack-storage-native.json.
                // Evidence: evidence/renderstack-storage-recovery.json.
                _storage._onRemove += value;
            }
            [Token(Token = "0x6001A9F")]
            remove
            {
                // Reimplemented token=0x06001A9F; native variants in evidence/renderstack-storage-native.json.
                // Evidence: evidence/renderstack-storage-recovery.json.
                _storage._onRemove -= value;
            }
        }

        [Token(Token = "0x14000028")]
        public event Action<int, T> OnChanged
        {
            [Token(Token = "0x6001AA0")]
            add
            {
                // Reimplemented token=0x06001AA0; native variants in evidence/renderstack-storage-native.json.
                // Evidence: evidence/renderstack-storage-recovery.json.
                _storage._onChanged += value;
            }
            [Token(Token = "0x6001AA1")]
            remove
            {
                // Reimplemented token=0x06001AA1; native variants in evidence/renderstack-storage-native.json.
                // Evidence: evidence/renderstack-storage-recovery.json.
                _storage._onChanged -= value;
            }
        }

        [Token(Token = "0x6001A9B")]
        internal ReadOnly(Storage<T> storage)
        {
            // Reimplemented token=0x06001A9B; native variants in evidence/renderstack-storage-native.json.
            // Evidence: evidence/renderstack-storage-recovery.json.
            _storage = storage;
        }

        [Token(Token = "0x6001AA5")]
        public bool TryGetIndex(T item, out int index)
        {
            // Reimplemented token=0x06001AA5; native variants in evidence/renderstack-storage-native.json.
            // Evidence: evidence/renderstack-storage-recovery.json.
            return _storage.TryGetIndex(item, out index);
        }
    }

    [Token(Token = "0x400199F")]
    [FieldOffset(Offset = "0x0")]
    private readonly List<T> _items;

    [Token(Token = "0x40019A0")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<T, int> _indices;

    [Token(Token = "0x40019A1")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<T> m__onAdd;

    [Token(Token = "0x40019A2")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<int, T> m__onRemove;

    [Token(Token = "0x40019A3")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<int, T> m__onChanged;

    [Token(Token = "0x17000968")]
    public int Count
    {
        [Token(Token = "0x6001A92")]
        get
        {
            // Reimplemented token=0x06001A92; native variants in evidence/renderstack-storage-native.json.
            // Evidence: evidence/renderstack-storage-recovery.json.
            return _items.Count;
        }
    }

    [Token(Token = "0x14000023")]
    private event Action<T> _onAdd
    {
        [Token(Token = "0x6001A8C")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x06001A8C; native variants in evidence/renderstack-storage-native.json.
            // Evidence: evidence/renderstack-storage-recovery.json.
            Action<T> current = m__onAdd;
            Action<T> previous;
            do
            {
                previous = current;
                Action<T> updated = (Action<T>)Delegate.Combine(previous, value);
                current = Interlocked.CompareExchange(ref m__onAdd, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
        [Token(Token = "0x6001A8D")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x06001A8D; native variants in evidence/renderstack-storage-native.json.
            // Evidence: evidence/renderstack-storage-recovery.json.
            Action<T> current = m__onAdd;
            Action<T> previous;
            do
            {
                previous = current;
                Action<T> updated = (Action<T>)Delegate.Remove(previous, value);
                current = Interlocked.CompareExchange(ref m__onAdd, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
    }

    [Token(Token = "0x14000024")]
    private event Action<int, T> _onRemove
    {
        [Token(Token = "0x6001A8E")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x06001A8E; native variants in evidence/renderstack-storage-native.json.
            // Evidence: evidence/renderstack-storage-recovery.json.
            Action<int, T> current = m__onRemove;
            Action<int, T> previous;
            do
            {
                previous = current;
                Action<int, T> updated = (Action<int, T>)Delegate.Combine(previous, value);
                current = Interlocked.CompareExchange(ref m__onRemove, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
        [Token(Token = "0x6001A8F")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x06001A8F; native variants in evidence/renderstack-storage-native.json.
            // Evidence: evidence/renderstack-storage-recovery.json.
            Action<int, T> current = m__onRemove;
            Action<int, T> previous;
            do
            {
                previous = current;
                Action<int, T> updated = (Action<int, T>)Delegate.Remove(previous, value);
                current = Interlocked.CompareExchange(ref m__onRemove, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
    }

    [Token(Token = "0x14000025")]
    private event Action<int, T> _onChanged
    {
        [Token(Token = "0x6001A90")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x06001A90; native variants in evidence/renderstack-storage-native.json.
            // Evidence: evidence/renderstack-storage-recovery.json.
            Action<int, T> current = m__onChanged;
            Action<int, T> previous;
            do
            {
                previous = current;
                Action<int, T> updated = (Action<int, T>)Delegate.Combine(previous, value);
                current = Interlocked.CompareExchange(ref m__onChanged, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
        [Token(Token = "0x6001A91")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x06001A91; native variants in evidence/renderstack-storage-native.json.
            // Evidence: evidence/renderstack-storage-recovery.json.
            Action<int, T> current = m__onChanged;
            Action<int, T> previous;
            do
            {
                previous = current;
                Action<int, T> updated = (Action<int, T>)Delegate.Remove(previous, value);
                current = Interlocked.CompareExchange(ref m__onChanged, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
    }

    [Token(Token = "0x6001A93")]
    public bool Add(T item)
    {
        // Reimplemented token=0x06001A93; native variants in evidence/renderstack-storage-native.json.
        // Evidence: evidence/renderstack-storage-recovery.json.
        if (_indices.ContainsKey(item))
        {
            return false;
        }
        int index = _items.Count;
        _items.Add(item);
        _indices.Add(item, index);
        m__onAdd?.Invoke(item);
        return true;
    }

    [Token(Token = "0x6001A94")]
    public bool Remove(T item)
    {
        // Reimplemented token=0x06001A94; native variants in evidence/renderstack-storage-native.json.
        // Evidence: evidence/renderstack-storage-recovery.json.
        if (!_indices.TryGetValue(item, out int index))
        {
            return false;
        }
        int last = _items.Count - 1;
        if (last < 0)
        {
            return false;
        }
        if (index != last)
        {
            T moved = _items[last];
            _items[index] = moved;
            _indices[moved] = index;
        }
        _items.RemoveAt(last);
        _indices.Remove(item);
        m__onRemove?.Invoke(index, item);
        return true;
    }

    [Token(Token = "0x6001A95")]
    public int RemoveAll(Predicate<T> match)
    {
        // Reimplemented token=0x06001A95; native variants in evidence/renderstack-storage-native.json.
        // Evidence: evidence/renderstack-storage-recovery.json.
        int count = _items.Count;
        for (int index = count - 1; index >= 0; index--)
        {
            if (match(_items[index]))
            {
                Remove(_items[index]);
            }
        }
        return count - _items.Count;
    }

    [Token(Token = "0x6001A96")]
    public bool Changed(T item)
    {
        // Reimplemented token=0x06001A96; native variants in evidence/renderstack-storage-native.json.
        // Evidence: evidence/renderstack-storage-recovery.json.
        if (!_indices.TryGetValue(item, out int index))
        {
            return false;
        }
        m__onChanged?.Invoke(index, item);
        return true;
    }

    [Token(Token = "0x6001A97")]
    public void Clear()
    {
        // Reimplemented token=0x06001A97; native variants in evidence/renderstack-storage-native.json.
        // Evidence: evidence/renderstack-storage-recovery.json.
        _items.Clear();
        _indices.Clear();
        m__onChanged = null;
        m__onAdd = null;
        m__onRemove = null;
    }

    [Token(Token = "0x6001A98")]
    public bool TryGetIndex(T item, out int index)
    {
        // Reimplemented token=0x06001A98; native variants in evidence/renderstack-storage-native.json.
        // Evidence: evidence/renderstack-storage-recovery.json.
        return _indices.TryGetValue(item, out index);
    }

    [Token(Token = "0x6001A99")]
    public ReadOnly GetAccess()
    {
        // Reimplemented token=0x06001A99; native variants in evidence/renderstack-storage-native.json.
        // Evidence: evidence/renderstack-storage-recovery.json.
        return new ReadOnly(this);
    }

    [Token(Token = "0x6001A9A")]
    public Storage()
    {
        // Reimplemented token=0x06001A9A; native variants in evidence/renderstack-storage-native.json.
        // Evidence: evidence/renderstack-storage-recovery.json.
        _items = new List<T>();
        _indices = new Dictionary<T, int>();
    }
}

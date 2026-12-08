// Reviewed generic volume-value behavior reconstructed from matching native artifacts.
// Evidence: evidence/renderstack-volume-value-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Il2CppDummyDll;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003D1")]
public sealed class VolumeValue<T>
    where T : struct, IEquatable<T>
{
    [Token(Token = "0x20003D2")]
    public delegate void Normalizer(ref T value);

    [Token(Token = "0x400190E")]
    [FieldOffset(Offset = "0x0")]
    private T _baseline;

    [Token(Token = "0x400190F")]
    [FieldOffset(Offset = "0x0")]
    private T _current;

    [Token(Token = "0x4001910")]
    [FieldOffset(Offset = "0x0")]
    internal T Staged;

    [Token(Token = "0x4001911")]
    [FieldOffset(Offset = "0x0")]
    private readonly Normalizer _normalize;

    [Token(Token = "0x4001912")]
    [FieldOffset(Offset = "0x0")]
    private int _bindings;

    [Token(Token = "0x4001913")]
    [FieldOffset(Offset = "0x0")]
    private bool _applied;

    [Token(Token = "0x4001914")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_BaselineChanged;

    [Token(Token = "0x4001915")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_CurrentChanged;

    [Token(Token = "0x1700094D")]
    public T Baseline
    {
        [Token(Token = "0x60019C7")]
        get
        {
            // Reimplemented token=0x060019C7; native variants in evidence/renderstack-volume-value-native.json.
            // Evidence: evidence/renderstack-volume-value-recovery.json.
            return _baseline;
        }
        [Token(Token = "0x60019C8")]
        set
        {
            // Reimplemented token=0x060019C8; native variants in evidence/renderstack-volume-value-native.json.
            // Evidence: evidence/renderstack-volume-value-recovery.json.
            _normalize(ref value);
            if (_baseline.Equals(value))
            {
                return;
            }
            _baseline = value;
            if (_bindings == 0 || !_applied)
            {
                SetCurrent(in value);
            }
            m_BaselineChanged?.Invoke();
        }
    }

    [Token(Token = "0x1700094E")]
    public ref readonly T Current
    {
        [Token(Token = "0x60019C9")]
        get
        {
            // Reimplemented token=0x060019C9; native variants in evidence/renderstack-volume-value-native.json.
            // Evidence: evidence/renderstack-volume-value-recovery.json.
            return ref _current;
        }
    }

    [Token(Token = "0x14000020")]
    internal event Action BaselineChanged
    {
        [Token(Token = "0x60019CA")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x060019CA; native variants in evidence/renderstack-volume-value-native.json.
            // Evidence: evidence/renderstack-volume-value-recovery.json.
            Action observed = m_BaselineChanged;
            Action expected;
            do
            {
                expected = observed;
                Action updated = (Action)Delegate.Combine(expected, value);
                observed = Interlocked.CompareExchange(ref m_BaselineChanged, updated, expected);
            } while (!ReferenceEquals(observed, expected));
        }
        [Token(Token = "0x60019CB")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x060019CB; native variants in evidence/renderstack-volume-value-native.json.
            // Evidence: evidence/renderstack-volume-value-recovery.json.
            Action observed = m_BaselineChanged;
            Action expected;
            do
            {
                expected = observed;
                Action updated = (Action)Delegate.Remove(expected, value);
                observed = Interlocked.CompareExchange(ref m_BaselineChanged, updated, expected);
            } while (!ReferenceEquals(observed, expected));
        }
    }

    [Token(Token = "0x14000021")]
    public event Action CurrentChanged
    {
        [Token(Token = "0x60019CC")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x060019CC; native variants in evidence/renderstack-volume-value-native.json.
            // Evidence: evidence/renderstack-volume-value-recovery.json.
            Action observed = m_CurrentChanged;
            Action expected;
            do
            {
                expected = observed;
                Action updated = (Action)Delegate.Combine(expected, value);
                observed = Interlocked.CompareExchange(ref m_CurrentChanged, updated, expected);
            } while (!ReferenceEquals(observed, expected));
        }
        [Token(Token = "0x60019CD")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x060019CD; native variants in evidence/renderstack-volume-value-native.json.
            // Evidence: evidence/renderstack-volume-value-recovery.json.
            Action observed = m_CurrentChanged;
            Action expected;
            do
            {
                expected = observed;
                Action updated = (Action)Delegate.Remove(expected, value);
                observed = Interlocked.CompareExchange(ref m_CurrentChanged, updated, expected);
            } while (!ReferenceEquals(observed, expected));
        }
    }

    [Token(Token = "0x60019CE")]
    public VolumeValue(T value, Normalizer normalize)
    {
        // Reimplemented token=0x060019CE; native variants in evidence/renderstack-volume-value-native.json.
        // Evidence: evidence/renderstack-volume-value-recovery.json.
        _normalize = normalize ?? throw new ArgumentNullException(nameof(normalize));
        _normalize(ref value);
        _baseline = value;
        _current = value;
    }

    [Token(Token = "0x60019CF")]
    internal void Bind()
    {
        // Reimplemented token=0x060019CF; native variants in evidence/renderstack-volume-value-native.json.
        // Evidence: evidence/renderstack-volume-value-recovery.json.
        _bindings = unchecked(_bindings + 1);
    }

    [Token(Token = "0x60019D0")]
    internal void Unbind()
    {
        // Reimplemented token=0x060019D0; native variants in evidence/renderstack-volume-value-native.json.
        // Evidence: evidence/renderstack-volume-value-recovery.json.
        if (_bindings == 0)
        {
            throw new InvalidOperationException("Volume value is not bound");
        }
        _bindings = unchecked(_bindings - 1);
        if (_bindings == 0)
        {
            _applied = false;
            SetCurrent(in _baseline);
        }
    }

    [Token(Token = "0x60019D1")]
    internal void Stage()
    {
        // Reimplemented token=0x060019D1; native variants in evidence/renderstack-volume-value-native.json.
        // Evidence: evidence/renderstack-volume-value-recovery.json.
        Staged = _baseline;
    }

    [Token(Token = "0x60019D2")]
    internal void ApplyStaged()
    {
        // Reimplemented token=0x060019D2; native variants in evidence/renderstack-volume-value-native.json.
        // Evidence: evidence/renderstack-volume-value-recovery.json.
        _normalize(ref Staged);
        _applied = true;
        SetCurrent(in Staged);
    }

    [Token(Token = "0x60019D3")]
    internal void Dispose()
    {
        // Reimplemented token=0x060019D3; native variants in evidence/renderstack-volume-value-native.json.
        // Evidence: evidence/renderstack-volume-value-recovery.json.
        m_BaselineChanged = null;
        m_CurrentChanged = null;
    }

    [Token(Token = "0x60019D4")]
    private void SetCurrent(in T value)
    {
        // Reimplemented token=0x060019D4; native variants in evidence/renderstack-volume-value-native.json.
        // Evidence: evidence/renderstack-volume-value-recovery.json.
        if (_current.Equals(value))
        {
            return;
        }
        _current = value;
        m_CurrentChanged?.Invoke();
    }
}

// REIMPLEMENTED GAME SOURCE. Original object/observer declarations and native-backed managed bodies.
// Evidence: evidence/renderstack-object-observer-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Il2CppDummyDll;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003D3")]
public sealed class VolumeValueObserver<T> : IDisposable
    where T : struct, IEquatable<T>
{
    [Token(Token = "0x20003D4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x400191B")]
        [FieldOffset(Offset = "0x0")]
        public VolumeValueObserver<T> _003C_003E4__this;

        [Token(Token = "0x400191C")]
        [FieldOffset(Offset = "0x0")]
        public VolumeValue<T> value;

        [Token(Token = "0x60019E0")]
        public _003C_003Ec__DisplayClass11_0()
        {
            // Reimplemented token=0x060019E0; native variants in evidence/renderstack-object-observer-native.json.
            // Evidence: evidence/renderstack-object-observer-recovery.json.
        }

        [Token(Token = "0x60019E1")]
        internal void _003CRefresh_003Eb__0()
        {
            // Reimplemented token=0x060019E1; native variants in evidence/renderstack-object-observer-native.json.
            // Evidence: evidence/renderstack-object-observer-recovery.json.
            _003C_003E4__this.OnCurrentChanged(value);
        }
    }

    [Token(Token = "0x4001916")]
    [FieldOffset(Offset = "0x0")]
    private readonly Func<RenderStack, VolumeValue<T>> _getValue;

    [Token(Token = "0x4001917")]
    [FieldOffset(Offset = "0x0")]
    private RenderStack _stack;

    [Token(Token = "0x4001918")]
    [FieldOffset(Offset = "0x0")]
    private VolumeValue<T> _value;

    [Token(Token = "0x4001919")]
    [FieldOffset(Offset = "0x0")]
    private Action _valueChanged;

    [Token(Token = "0x400191A")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<T> m_CurrentChanged;

    [Token(Token = "0x1700094F")]
    public VolumeValue<T> Value
    {
        [Token(Token = "0x60019D9")]
        get
        {
            // Reimplemented token=0x060019D9; native variants in evidence/renderstack-object-observer-native.json.
            // Evidence: evidence/renderstack-object-observer-recovery.json.
            return _value;
        }
    }

    [Token(Token = "0x14000022")]
    public event Action<T> CurrentChanged
    {
        [Token(Token = "0x60019DA")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x060019DA; native variants in evidence/renderstack-object-observer-native.json.
            // Evidence: evidence/renderstack-object-observer-recovery.json.
            Action<T> current = m_CurrentChanged;
            Action<T> snapshot;
            do
            {
                snapshot = current;
                Action<T> updated = (Action<T>)Delegate.Combine(snapshot, value);
                current = Interlocked.CompareExchange(ref m_CurrentChanged, updated, snapshot);
            } while (!ReferenceEquals(current, snapshot));
        }
        [Token(Token = "0x60019DB")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x060019DB; native variants in evidence/renderstack-object-observer-native.json.
            // Evidence: evidence/renderstack-object-observer-recovery.json.
            Action<T> current = m_CurrentChanged;
            Action<T> snapshot;
            do
            {
                snapshot = current;
                Action<T> updated = (Action<T>)Delegate.Remove(snapshot, value);
                current = Interlocked.CompareExchange(ref m_CurrentChanged, updated, snapshot);
            } while (!ReferenceEquals(current, snapshot));
        }
    }

    [Token(Token = "0x60019DC")]
    public VolumeValueObserver(Func<RenderStack, VolumeValue<T>> getValue)
    {
        // Reimplemented token=0x060019DC; native variants in evidence/renderstack-object-observer-native.json.
        // Evidence: evidence/renderstack-object-observer-recovery.json.
        if (getValue == null)
        {
            throw new ArgumentNullException("getValue");
        }
        _getValue = getValue;
        Refresh();
        RenderStackInstance.Changed += Refresh;
    }

    [Token(Token = "0x60019DD")]
    public void Dispose()
    {
        // Reimplemented token=0x060019DD; native variants in evidence/renderstack-object-observer-native.json.
        // Evidence: evidence/renderstack-object-observer-recovery.json.
        RenderStackInstance.Changed -= Refresh;
        if (_stack != null)
        {
            _stack.CamerasChanged -= Refresh;
        }
        _stack = null;
        if (_value != null)
        {
            _value.CurrentChanged -= _valueChanged;
        }
        _value = null;
        _valueChanged = null;
        m_CurrentChanged = null;
    }

    [Token(Token = "0x60019DE")]
    private void Refresh()
    {
        // Reimplemented token=0x060019DE; native variants in evidence/renderstack-object-observer-native.json.
        // Evidence: evidence/renderstack-object-observer-recovery.json.
        var state = new _003C_003Ec__DisplayClass11_0 { _003C_003E4__this = this };
        RenderStack stack = RenderStackInstance.Instance;
        state.value = stack == null ? null : _getValue(stack);
        if (!ReferenceEquals(_stack, stack))
        {
            if (_stack != null)
            {
                _stack.CamerasChanged -= Refresh;
            }
            _stack = stack;
            if (_stack != null)
            {
                _stack.CamerasChanged += Refresh;
            }
        }
        if (!ReferenceEquals(_value, state.value))
        {
            if (_value != null)
            {
                _value.CurrentChanged -= _valueChanged;
            }
            _value = state.value;
            _valueChanged = null;
            if (_value != null)
            {
                _valueChanged = state._003CRefresh_003Eb__0;
                _value.CurrentChanged += _valueChanged;
                OnCurrentChanged(state.value);
            }
        }
    }

    [Token(Token = "0x60019DF")]
    private void OnCurrentChanged(VolumeValue<T> value)
    {
        // Reimplemented token=0x060019DF; native variants in evidence/renderstack-object-observer-native.json.
        // Evidence: evidence/renderstack-object-observer-recovery.json.
        if (ReferenceEquals(_value, value))
        {
            if (ReferenceEquals(_stack, RenderStackInstance.Instance))
            {
                m_CurrentChanged?.Invoke(value.Current);
            }
            else
            {
                Refresh();
            }
        }
    }
}

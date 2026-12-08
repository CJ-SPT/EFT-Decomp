// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.InputSystem;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003C6C")]
public sealed class NumberSlider : UIInputNode, IValueUpdatable<float>
{
    [Token(Token = "0x2003C6D")]
    private enum EFocusState
    {
        [Token(Token = "0x4013870")]
        NotInFocus,

        [Token(Token = "0x4013871")]
        InFocus,

        [Token(Token = "0x4013872")]
        AfterFocusFrame,
    }

    [Token(Token = "0x4013865")]
    private const string NUMBERS_AFTER_DOT_REGEX = "(?<=\\.)(\\d+)";

    [Token(Token = "0x4013866")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Slider _slider;

    [Token(Token = "0x4013867")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TMP_InputField _valueInput;

    [Token(Token = "0x4013868")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private string _format;

    [Token(Token = "0x4013869")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private float _maxValue;

    [Token(Token = "0x401386A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
    private float _minValue;

    [Token(Token = "0x401386B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private string _cachedOriginalText;

    [Token(Token = "0x401386C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private Action<float> _onValueChanged;

    [Token(Token = "0x401386D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private bool _rollbackRequired;

    [Token(Token = "0x401386E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB4")]
    private EFocusState _focusState;

    [Token(Token = "0x6016F95")]
    [Address(RVA = "0x174A140", Offset = "0x1748B40", VA = "0x18174A140")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F95 token=0x6016F95 RVA=0x174A140");
    }

    [Token(Token = "0x6016F96")]
    [Address(RVA = "0x174A2F0", Offset = "0x1748CF0", VA = "0x18174A2F0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F96 token=0x6016F96 RVA=0x174A2F0");
    }

    [Token(Token = "0x6016F97")]
    [Address(RVA = "0x174A340", Offset = "0x1748D40", VA = "0x18174A340")]
    private void SetStringValue(string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F97 token=0x6016F97 RVA=0x174A340");
    }

    [Token(Token = "0x6016F98")]
    [Address(RVA = "0x174A4A0", Offset = "0x1748EA0", VA = "0x18174A4A0")]
    public void Show(float minValue, float maxValue, string format)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F98 token=0x6016F98 RVA=0x174A4A0");
    }

    [Token(Token = "0x6016F99")]
    [Address(RVA = "0x174A7D0", Offset = "0x17491D0", VA = "0x18174A7D0")]
    private string FormattedValue(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F99 token=0x6016F99 RVA=0x174A7D0");
    }

    [Token(Token = "0x6016F9A")]
    [Address(RVA = "0x174A900", Offset = "0x1749300", VA = "0x18174A900")]
    private void SetCurrentValue(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F9A token=0x6016F9A RVA=0x174A900");
    }

    [Token(Token = "0x6016F9B")]
    [Address(RVA = "0x174AD10", Offset = "0x1749710", VA = "0x18174AD10", Slot = "24")]
    public void UpdateValue(
        float value,
        [Optional] [DefaultParameterValue(true)] bool sendCallback,
        [Optional] float? min,
        [Optional] float? max
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F9B token=0x6016F9B RVA=0x174AD10");
    }

    [Token(Token = "0x6016F9C")]
    [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60", Slot = "25")]
    public void Bind(Action<float> valueChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F9C token=0x6016F9C RVA=0x722B60");
    }

    [Token(Token = "0x6016F9D")]
    [Address(RVA = "0x174AE40", Offset = "0x1749840", VA = "0x18174AE40", Slot = "26")]
    public float CurrentValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F9D token=0x6016F9D RVA=0x174AE40");
    }

    [Token(Token = "0x6016F9E")]
    [Address(RVA = "0x174AE70", Offset = "0x1749870", VA = "0x18174AE70")]
    private void RevertOriginalValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F9E token=0x6016F9E RVA=0x174AE70");
    }

    [Token(Token = "0x6016F9F")]
    [Address(RVA = "0x174AE80", Offset = "0x1749880", VA = "0x18174AE80")]
    public void DeSelect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F9F token=0x6016F9F RVA=0x174AE80");
    }

    [Token(Token = "0x6016FA0")]
    [Address(RVA = "0x174AFE0", Offset = "0x17499E0", VA = "0x18174AFE0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FA0 token=0x6016FA0 RVA=0x174AFE0");
    }

    [Token(Token = "0x6016FA1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FA1 token=0x6016FA1 RVA=0x6C2000");
    }

    [Token(Token = "0x6016FA2")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FA2 token=0x6016FA2 RVA=0x6C36F0");
    }

    [Token(Token = "0x6016FA3")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    public NumberSlider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FA3 token=0x6016FA3 RVA=0xDC8C00");
    }

    [Token(Token = "0x6016FA4")]
    [Address(RVA = "0x174B060", Offset = "0x1749A60", VA = "0x18174B060")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__11_0(string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FA4 token=0x6016FA4 RVA=0x174B060");
    }

    [Token(Token = "0x6016FA5")]
    [Address(RVA = "0x174B0F0", Offset = "0x1749AF0", VA = "0x18174B0F0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__11_1(string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FA5 token=0x6016FA5 RVA=0x174B0F0");
    }
}

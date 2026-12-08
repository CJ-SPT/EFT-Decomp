// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003C79")]
public sealed class SelectSlider : UIElement, IValueUpdatable<int>
{
    [Token(Token = "0x40138A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Slider _slider;

    [Token(Token = "0x40138AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _valueText;

    [Token(Token = "0x40138AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _notchTemplate;

    [Token(Token = "0x40138AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private RectTransform _notchContainer;

    [Token(Token = "0x40138AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly List<GameObject> _notches;

    [Token(Token = "0x40138AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private Action<int> _onValueChanged;

    [Token(Token = "0x40138AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private Func<string[]> _valuesGetter;

    [Token(Token = "0x40138B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private bool _isPrepareToShow;

    [Token(Token = "0x40138B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private string[] _values;

    [Token(Token = "0x6016FE7")]
    [Address(RVA = "0x174F760", Offset = "0x174E160", VA = "0x18174F760")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FE7 token=0x6016FE7 RVA=0x174F760");
    }

    [Token(Token = "0x6016FE8")]
    [Address(RVA = "0x174F890", Offset = "0x174E290", VA = "0x18174F890")]
    public void Show(string[] values)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FE8 token=0x6016FE8 RVA=0x174F890");
    }

    [Token(Token = "0x6016FE9")]
    [Address(RVA = "0x174FB10", Offset = "0x174E510", VA = "0x18174FB10")]
    public void Show(Func<string[]> values)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FE9 token=0x6016FE9 RVA=0x174FB10");
    }

    [Token(Token = "0x6016FEA")]
    [Address(RVA = "0x174FD40", Offset = "0x174E740", VA = "0x18174FD40")]
    private void UpdateValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FEA token=0x6016FEA RVA=0x174FD40");
    }

    [Token(Token = "0x6016FEB")]
    [Address(RVA = "0x174FE10", Offset = "0x174E810", VA = "0x18174FE10", Slot = "19")]
    public void UpdateValue(int value, [Optional] [DefaultParameterValue(true)] bool sendCallback, [Optional] int? min, [Optional] int? max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FEB token=0x6016FEB RVA=0x174FE10");
    }

    [Token(Token = "0x6016FEC")]
    [Address(RVA = "0x1750120", Offset = "0x174EB20", VA = "0x181750120")]
    internal void SetLabelText(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FEC token=0x6016FEC RVA=0x1750120");
    }

    [Token(Token = "0x6016FED")]
    [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0", Slot = "20")]
    public void Bind([CanBeNull] Action<int> valueChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FED token=0x6016FED RVA=0x722AA0");
    }

    [Token(Token = "0x6016FEE")]
    [Address(RVA = "0x1750170", Offset = "0x174EB70", VA = "0x181750170", Slot = "21")]
    public int CurrentValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FEE token=0x6016FEE RVA=0x1750170");
    }

    [Token(Token = "0x6016FEF")]
    [Address(RVA = "0x17501A0", Offset = "0x174EBA0", VA = "0x1817501A0")]
    private void ClearNotches()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FEF token=0x6016FEF RVA=0x17501A0");
    }

    [Token(Token = "0x6016FF0")]
    [Address(RVA = "0x17503C0", Offset = "0x174EDC0", VA = "0x1817503C0")]
    public SelectSlider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FF0 token=0x6016FF0 RVA=0x17503C0");
    }

    [Token(Token = "0x6016FF1")]
    [Address(RVA = "0x1750490", Offset = "0x174EE90", VA = "0x181750490")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__9_0(float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FF1 token=0x6016FF1 RVA=0x1750490");
    }
}

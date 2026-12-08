// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003CA6")]
public sealed class UpdatableToggle : Toggle, IValueUpdatable<bool>
{
    [Token(Token = "0x4013947")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private Action<bool> _onValueChanged;

    [Token(Token = "0x60170E4")]
    [Address(RVA = "0x175B3D0", Offset = "0x1759DD0", VA = "0x18175B3D0", Slot = "4")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170E4 token=0x60170E4 RVA=0x175B3D0");
    }

    [Token(Token = "0x60170E5")]
    [Address(RVA = "0x175B490", Offset = "0x1759E90", VA = "0x18175B490", Slot = "51")]
    public void UpdateValue(
        bool value,
        [Optional] [DefaultParameterValue(true)] bool sendCallback,
        [Optional] bool? min,
        [Optional] bool? max
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170E5 token=0x60170E5 RVA=0x175B490");
    }

    [Token(Token = "0x60170E6")]
    [Address(RVA = "0x723230", Offset = "0x721C30", VA = "0x180723230", Slot = "52")]
    public void Bind(Action<bool> valueChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170E6 token=0x60170E6 RVA=0x723230");
    }

    [Token(Token = "0x60170E7")]
    [Address(RVA = "0x702E20", Offset = "0x701820", VA = "0x180702E20", Slot = "53")]
    public bool CurrentValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170E7 token=0x60170E7 RVA=0x702E20");
    }

    [Token(Token = "0x60170E8")]
    [Address(RVA = "0x1485530", Offset = "0x1483F30", VA = "0x181485530")]
    public UpdatableToggle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170E8 token=0x60170E8 RVA=0x1485530");
    }

    [Token(Token = "0x60170E9")]
    [Address(RVA = "0x175B590", Offset = "0x1759F90", VA = "0x18175B590")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__1_0(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170E9 token=0x60170E9 RVA=0x175B590");
    }
}

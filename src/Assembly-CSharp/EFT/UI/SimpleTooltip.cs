// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using System.Threading;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.UI;

[Token(Token = "0x2003A96")]
public class SimpleTooltip : Tooltip
{
    [Token(Token = "0x4012E89")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private readonly Vector2 _defaultOffset;

    [Token(Token = "0x4012E8A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [FormerlySerializedAs("_text")]
    [SerializeField]
    private TextMeshProUGUI _label;

    [Token(Token = "0x60165C2")]
    [Address(RVA = "0x1640520", Offset = "0x163EF20", VA = "0x181640520")]
    public CancellationToken Show(
        string text,
        [Optional] Vector2? offset,
        [Optional] [DefaultParameterValue(0f)] float delay,
        [Optional] float? maxWidth,
        bool locked = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165C2 token=0x60165C2 RVA=0x1640520");
    }

    [Token(Token = "0x60165C3")]
    [Address(RVA = "0x1640700", Offset = "0x163F100", VA = "0x181640700")]
    public void ShowInventoryError(InventoryError error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165C3 token=0x60165C3 RVA=0x1640700");
    }

    [Token(Token = "0x60165C4")]
    [Address(RVA = "0x16407D0", Offset = "0x163F1D0", VA = "0x1816407D0")]
    public void ShowWarning(InventoryError warning)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165C4 token=0x60165C4 RVA=0x16407D0");
    }

    [Token(Token = "0x60165C5")]
    [Address(RVA = "0x16408A0", Offset = "0x163F2A0", VA = "0x1816408A0")]
    public void SetText(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165C5 token=0x60165C5 RVA=0x16408A0");
    }

    [Token(Token = "0x60165C6")]
    [Address(RVA = "0x159AF20", Offset = "0x1599920", VA = "0x18159AF20")]
    public SimpleTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060165C6 token=0x60165C6 RVA=0x159AF20");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003AB7")]
public class StatItemView : UIElement
{
    [Token(Token = "0x4012F32")]
    public const string UNITS_LITERS = "UI/ProfileStats/Liters";

    [Token(Token = "0x4012F33")]
    public const string UNITS_METERS = "UI/ProfileStats/Meters";

    [Token(Token = "0x4012F34")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CustomTextMeshProUGUI _caption;

    [Token(Token = "0x4012F35")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CustomTextMeshProUGUI _value;

    [Token(Token = "0x6016683")]
    [Address(RVA = "0x1650B50", Offset = "0x164F550", VA = "0x181650B50")]
    public void Show(ProfileStats.StatInfo statItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016683 token=0x6016683 RVA=0x1650B50");
    }

    [Token(Token = "0x6016684")]
    [Address(RVA = "0x1650CC0", Offset = "0x164F6C0", VA = "0x181650CC0")]
    private static string GetStatSuffix(ProfileStats.EStatType statType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016684 token=0x6016684 RVA=0x1650CC0");
    }

    [Token(Token = "0x6016685")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public StatItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016685 token=0x6016685 RVA=0xBD6320");
    }
}

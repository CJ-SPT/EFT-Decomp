// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Hideout;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x200240E")]
public class HideoutAreaNotification : HideoutNotification
{
    [Token(Token = "0x400CCBE")]
    [FieldOffset(Offset = "0x50")]
    private readonly string _areaName;

    [Token(Token = "0x170020C3")]
    public override string Description
    {
        [Token(Token = "0x600E3ED")]
        [Address(RVA = "0xCA1190", Offset = "0xC9FB90", VA = "0x180CA1190", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3ED token=0x600E3ED RVA=0xCA1190"); }
    }

    [Token(Token = "0x600E3EC")]
    [Address(RVA = "0xCA0EA0", Offset = "0xC9F8A0", VA = "0x180CA0EA0")]
    public HideoutAreaNotification(EHideoutNotificationType eventType, AreaTemplate areaTemplate, Action onClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3EC token=0x600E3EC RVA=0xCA0EA0");
    }
}

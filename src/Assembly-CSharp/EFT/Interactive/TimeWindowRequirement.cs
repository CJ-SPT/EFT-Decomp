// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Serializable]
[Token(Token = "0x2003521")]
public sealed class TimeWindowRequirement : TransitRequirement
{
    [Token(Token = "0x4010FD6")]
    [FieldOffset(Offset = "0x18")]
    public int FromHour;

    [Token(Token = "0x4010FD7")]
    [FieldOffset(Offset = "0x1C")]
    public int ToHour;

    [Token(Token = "0x601458F")]
    [Address(RVA = "0x1364260", Offset = "0x1362C60", VA = "0x181364260", Slot = "9")]
    public override bool Met(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601458F token=0x601458F RVA=0x1364260");
    }

    [Token(Token = "0x6014590")]
    [Address(RVA = "0x1364270", Offset = "0x1362C70", VA = "0x181364270")]
    public static bool CheckGameTime(int fromHour, int toHour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014590 token=0x6014590 RVA=0x1364270");
    }

    [Token(Token = "0x6014591")]
    [Address(RVA = "0x1364410", Offset = "0x1362E10", VA = "0x181364410", Slot = "8")]
    public override string GetLocalizedTip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014591 token=0x6014591 RVA=0x1364410");
    }

    [Token(Token = "0x6014592")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TimeWindowRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014592 token=0x6014592 RVA=0x6C2000");
    }
}

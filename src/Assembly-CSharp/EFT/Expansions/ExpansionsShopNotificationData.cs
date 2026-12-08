// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Expansions;

[Token(Token = "0x200236A")]
public sealed class ExpansionsShopNotificationData
{
    [Token(Token = "0x400CB07")]
    [FieldOffset(Offset = "0x10")]
    public EExpansionsShopNotificationSource Source;

    [Token(Token = "0x400CB08")]
    [FieldOffset(Offset = "0x14")]
    public EExpansionsNotificationType NotificationType;

    [Token(Token = "0x400CB09")]
    [FieldOffset(Offset = "0x18")]
    public string Title;

    [Token(Token = "0x400CB0A")]
    [FieldOffset(Offset = "0x20")]
    public string Description;

    [Token(Token = "0x400CB0B")]
    [FieldOffset(Offset = "0x28")]
    public string[] DescriptionArgs;

    [Token(Token = "0x400CB0C")]
    [FieldOffset(Offset = "0x30")]
    public string IconName;

    [Token(Token = "0x400CB0D")]
    [FieldOffset(Offset = "0x38")]
    public int? Balance;

    [Token(Token = "0x400CB0E")]
    [FieldOffset(Offset = "0x40")]
    public int? BalanceDelta;

    [Token(Token = "0x400CB0F")]
    [FieldOffset(Offset = "0x48")]
    public EBonusType[] BonusTypes;

    [Token(Token = "0x600E1C0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ExpansionsShopNotificationData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1C0 token=0x600E1C0 RVA=0x6C2000");
    }
}

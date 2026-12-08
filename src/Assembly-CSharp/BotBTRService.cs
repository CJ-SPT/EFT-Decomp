// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200035F")]
public class BotBTRService
{
    [Token(Token = "0x40011BA")]
    [FieldOffset(Offset = "0x10")]
    private List<IPlayer> _friendlyPlayersByBtrSupport;

    [Token(Token = "0x40011BB")]
    [FieldOffset(Offset = "0x18")]
    private List<IPlayer> _betrayers;

    [Token(Token = "0x40011BC")]
    [FieldOffset(Offset = "0x20")]
    private BotOwner _btrOwner;

    [Token(Token = "0x170004EB")]
    public bool BtrSupportPurchased
    {
        [Token(Token = "0x6001610")]
        [Address(RVA = "0xC12970", Offset = "0xC11370", VA = "0x180C12970")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001610 token=0x6001610 RVA=0xC12970"); }
    }

    [Token(Token = "0x6001611")]
    [Address(RVA = "0xC129C0", Offset = "0xC113C0", VA = "0x180C129C0")]
    public BotBTRService()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001611 token=0x6001611 RVA=0xC129C0");
    }

    [Token(Token = "0x6001612")]
    [Address(RVA = "0xC12B00", Offset = "0xC11500", VA = "0x180C12B00")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001612 token=0x6001612 RVA=0xC12B00");
    }

    [Token(Token = "0x6001613")]
    [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
    public void RegisterBotBTR(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001613 token=0x6001613 RVA=0x710A20");
    }

    [Token(Token = "0x6001614")]
    [Address(RVA = "0xC12BE0", Offset = "0xC115E0", VA = "0x180C12BE0")]
    public void OnBTRSupportPurchased(List<Player> passengers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001614 token=0x6001614 RVA=0xC12BE0");
    }

    [Token(Token = "0x6001615")]
    [Address(RVA = "0xC13120", Offset = "0xC11B20", VA = "0x180C13120")]
    public bool IsFriendlyPlayersByBtrSupport(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001615 token=0x6001615 RVA=0xC13120");
    }

    [Token(Token = "0x6001616")]
    [Address(RVA = "0xC13180", Offset = "0xC11B80", VA = "0x180C13180")]
    private void AddFriendlyPlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001616 token=0x6001616 RVA=0xC13180");
    }

    [Token(Token = "0x6001617")]
    [Address(RVA = "0xC13200", Offset = "0xC11C00", VA = "0x180C13200")]
    private void AddBetrayer(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001617 token=0x6001617 RVA=0xC13200");
    }

    [Token(Token = "0x6001618")]
    [Address(RVA = "0xC132D0", Offset = "0xC11CD0", VA = "0x180C132D0")]
    public void OnBTRSupportStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001618 token=0x6001618 RVA=0xC132D0");
    }

    [Token(Token = "0x6001619")]
    [Address(RVA = "0xC13340", Offset = "0xC11D40", VA = "0x180C13340")]
    public void OnBTRSupportInterruptedByBetrayer(IPlayer betrayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001619 token=0x6001619 RVA=0xC13340");
    }

    [Token(Token = "0x600161A")]
    [Address(RVA = "0xC135F0", Offset = "0xC11FF0", VA = "0x180C135F0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600161A token=0x600161A RVA=0xC135F0");
    }
}

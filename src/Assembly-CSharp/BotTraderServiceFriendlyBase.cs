// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.Game.Spawning;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000360")]
public abstract class BotTraderServiceFriendlyBase
{
    [Token(Token = "0x40011BD")]
    [FieldOffset(Offset = "0x10")]
    protected Player friendlyPlayer;

    [Token(Token = "0x40011BE")]
    [FieldOffset(Offset = "0x18")]
    protected List<Player> friendlyTeam;

    [Token(Token = "0x40011BF")]
    [FieldOffset(Offset = "0x20")]
    protected BotLighthouseKeeperServices services;

    [Token(Token = "0x40011C0")]
    [FieldOffset(Offset = "0x28")]
    protected IPlayersCollection allBots;

    [Token(Token = "0x40011C1")]
    [FieldOffset(Offset = "0x30")]
    protected TimerManager.ITimer reactivateTimer;

    [Token(Token = "0x170004EC")]
    public string PlayerProfileId
    {
        [Token(Token = "0x600161B")]
        [Address(RVA = "0xC13680", Offset = "0xC12080", VA = "0x180C13680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600161B token=0x600161B RVA=0xC13680"); }
    }

    [Token(Token = "0x170004ED")]
    public int PlayerId
    {
        [Token(Token = "0x600161C")]
        [Address(RVA = "0xC13780", Offset = "0xC12180", VA = "0x180C13780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600161C token=0x600161C RVA=0xC13780"); }
    }

    [Token(Token = "0x170004EE")]
    public string PlayerGroupId
    {
        [Token(Token = "0x600161D")]
        [Address(RVA = "0xC137A0", Offset = "0xC121A0", VA = "0x180C137A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600161D token=0x600161D RVA=0xC137A0"); }
    }

    [Token(Token = "0x600161E")]
    [Address(RVA = "0xC138A0", Offset = "0xC122A0", VA = "0x180C138A0")]
    public BotTraderServiceFriendlyBase(BotLighthouseKeeperServices services, IPlayersCollection allBots, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600161E token=0x600161E RVA=0xC138A0");
    }

    [Token(Token = "0x600161F")]
    [Address(RVA = "0xC13A20", Offset = "0xC12420", VA = "0x180C13A20")]
    protected bool IsZryachiyOrFollower(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600161F token=0x600161F RVA=0xC13A20");
    }

    [Token(Token = "0x6001620")]
    [Address(RVA = "0xC13B60", Offset = "0xC12560", VA = "0x180C13B60")]
    protected bool IsExUsec(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001620 token=0x6001620 RVA=0xC13B60");
    }

    [Token(Token = "0x6001621")]
    protected abstract bool OutOfRange(Vector3 position);

    [Token(Token = "0x6001622")]
    protected abstract void ActivateService(Player playerServiceOwner, bool reactivate);
}

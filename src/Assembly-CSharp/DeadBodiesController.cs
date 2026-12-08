// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20005AF")]
public class DeadBodiesController
{
    [Token(Token = "0x4001F0D")]
    [FieldOffset(Offset = "0x10")]
    public List<DeadBody> Bodies;

    [Token(Token = "0x4001F0E")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<BotsGroup, List<DeadBody>> Bodiesgroups;

    [Token(Token = "0x4001F0F")]
    [FieldOffset(Offset = "0x20")]
    private readonly BotZoneGroupsDictionary _groups;

    [Token(Token = "0x17000692")]
    public int BodiesCount
    {
        [Token(Token = "0x6002A51")]
        [Address(RVA = "0x1B2F300", Offset = "0x1B2DD00", VA = "0x181B2F300")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A51 token=0x6002A51 RVA=0x1B2F300"); }
    }

    [Token(Token = "0x6002A52")]
    [Address(RVA = "0x1B2F350", Offset = "0x1B2DD50", VA = "0x181B2F350")]
    public DeadBodiesController(BotZoneGroupsDictionary groups)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A52 token=0x6002A52 RVA=0x1B2F350");
    }

    [Token(Token = "0x6002A53")]
    [Address(RVA = "0x1B2F6B0", Offset = "0x1B2E0B0", VA = "0x181B2F6B0")]
    public void RemoveBody(DeadBody body)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A53 token=0x6002A53 RVA=0x1B2F6B0");
    }

    [Token(Token = "0x6002A54")]
    [Address(RVA = "0x1B2FA40", Offset = "0x1B2E440", VA = "0x181B2FA40")]
    public List<DeadBody> BodiesByGroup(BotsGroup botsGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A54 token=0x6002A54 RVA=0x1B2FA40");
    }

    [Token(Token = "0x6002A55")]
    [Address(RVA = "0x1B2FB80", Offset = "0x1B2E580", VA = "0x181B2FB80")]
    public void AddBody(BotsGroup botsGroup, DeadBody body)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A55 token=0x6002A55 RVA=0x1B2FB80");
    }

    [Token(Token = "0x6002A56")]
    [Address(RVA = "0x1B2FDC0", Offset = "0x1B2E7C0", VA = "0x181B2FDC0")]
    public bool HaveBody(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A56 token=0x6002A56 RVA=0x1B2FDC0");
    }

    [Token(Token = "0x6002A57")]
    [Address(RVA = "0x1B30080", Offset = "0x1B2EA80", VA = "0x181B30080")]
    public void AddBody(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A57 token=0x6002A57 RVA=0x1B30080");
    }
}

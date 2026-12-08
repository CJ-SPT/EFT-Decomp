// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20006C6")]
public class NavMeshCutController
{
    [Token(Token = "0x40028B0")]
    [FieldOffset(Offset = "0x10")]
    private List<NavMeshCutElement> _cutElements;

    [Token(Token = "0x40028B1")]
    [FieldOffset(Offset = "0x18")]
    private BotsController _botsController;

    [Token(Token = "0x40028B2")]
    [FieldOffset(Offset = "0x20")]
    public Action<BotOwner, NavMeshCutElement> OnCutComplete;

    [Token(Token = "0x6003257")]
    [Address(RVA = "0x1BEC310", Offset = "0x1BEAD10", VA = "0x181BEC310")]
    public void Init(BotsController botsController, BotZone[] botZones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003257 token=0x6003257 RVA=0x1BEC310");
    }

    [Token(Token = "0x6003258")]
    [Address(RVA = "0x1BEC8D0", Offset = "0x1BEB2D0", VA = "0x181BEC8D0")]
    private void OnBotRemove(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003258 token=0x6003258 RVA=0x1BEC8D0");
    }

    [Token(Token = "0x6003259")]
    [Address(RVA = "0x1BECB40", Offset = "0x1BEB540", VA = "0x181BECB40")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003259 token=0x6003259 RVA=0x1BECB40");
    }

    [Token(Token = "0x600325A")]
    [Address(RVA = "0x1BECBE0", Offset = "0x1BEB5E0", VA = "0x181BECBE0")]
    public NavMeshCutController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600325A token=0x600325A RVA=0x1BECBE0");
    }
}

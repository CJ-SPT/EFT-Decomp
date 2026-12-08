// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Token(Token = "0x2003596")]
public sealed class SniperFireTargetManager : PlayersWithImmuneToSniperFire
{
    [Token(Token = "0x4011256")]
    [FieldOffset(Offset = "0x28")]
    private readonly HashSet<int> _markedAggressors;

    [Token(Token = "0x60148C5")]
    [Address(RVA = "0x139EFC0", Offset = "0x139D9C0", VA = "0x18139EFC0", Slot = "4")]
    public override void AddImmunePlayer(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148C5 token=0x60148C5 RVA=0x139EFC0");
    }

    [Token(Token = "0x60148C6")]
    [Address(RVA = "0x139F070", Offset = "0x139DA70", VA = "0x18139F070")]
    public void MarkAggressor(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148C6 token=0x60148C6 RVA=0x139F070");
    }

    [Token(Token = "0x60148C7")]
    [Address(RVA = "0x139F120", Offset = "0x139DB20", VA = "0x18139F120", Slot = "5")]
    public override bool IsPlayerImmuneForFire(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148C7 token=0x60148C7 RVA=0x139F120");
    }

    [Token(Token = "0x60148C8")]
    [Address(RVA = "0x139F1C0", Offset = "0x139DBC0", VA = "0x18139F1C0")]
    public SniperFireTargetManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060148C8 token=0x60148C8 RVA=0x139F1C0");
    }
}

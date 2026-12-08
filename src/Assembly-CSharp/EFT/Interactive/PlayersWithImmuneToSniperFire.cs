// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200358A")]
public class PlayersWithImmuneToSniperFire : MonoBehaviour
{
    [Token(Token = "0x4011226")]
    [FieldOffset(Offset = "0x20")]
    protected HashSet<int> playersWithImmune;

    [Token(Token = "0x6014881")]
    [Address(RVA = "0x1398EC0", Offset = "0x13978C0", VA = "0x181398EC0", Slot = "4")]
    public virtual void AddImmunePlayer(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014881 token=0x6014881 RVA=0x1398EC0");
    }

    [Token(Token = "0x6014882")]
    [Address(RVA = "0x1398F30", Offset = "0x1397930", VA = "0x181398F30")]
    public void RemoveImmunePlayer(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014882 token=0x6014882 RVA=0x1398F30");
    }

    [Token(Token = "0x6014883")]
    [Address(RVA = "0x1398F90", Offset = "0x1397990", VA = "0x181398F90", Slot = "5")]
    public virtual bool IsPlayerImmuneForFire(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014883 token=0x6014883 RVA=0x1398F90");
    }

    [Token(Token = "0x6014884")]
    [Address(RVA = "0x1398FF0", Offset = "0x13979F0", VA = "0x181398FF0", Slot = "6")]
    public virtual bool IsPlayerImmuneForFire(string profileID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014884 token=0x6014884 RVA=0x1398FF0");
    }

    [Token(Token = "0x6014885")]
    [Address(RVA = "0x13990B0", Offset = "0x1397AB0", VA = "0x1813990B0")]
    public PlayersWithImmuneToSniperFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014885 token=0x6014885 RVA=0x13990B0");
    }
}

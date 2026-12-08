// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.Vehicle;
using Il2CppDummyDll;

[Token(Token = "0x20002C2")]
public class BotBewareBTR : BotData
{
    [Token(Token = "0x4000E2B")]
    [FieldOffset(Offset = "0x18")]
    public Action<Grenade> OnBewareGrenade;

    [Token(Token = "0x4000E2C")]
    [FieldOffset(Offset = "0x20")]
    private float _endPeriodOfIgnore;

    [Token(Token = "0x4000E2D")]
    [FieldOffset(Offset = "0x24")]
    private float _nextPossibleRunTime;

    [Token(Token = "0x4000E2E")]
    [FieldOffset(Offset = "0x28")]
    private readonly float DELTA_CALC_TIME;

    [Token(Token = "0x4000E2F")]
    [FieldOffset(Offset = "0x2C")]
    private float deltaGoCheck;

    [Token(Token = "0x17000420")]
    private BTRVehicle BTRVehicle
    {
        [Token(Token = "0x6001062")]
        [Address(RVA = "0x243FFE0", Offset = "0x243E9E0", VA = "0x18243FFE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001062 token=0x6001062 RVA=0x243FFE0"); }
    }

    [Token(Token = "0x6001063")]
    [Address(RVA = "0x2440070", Offset = "0x243EA70", VA = "0x182440070")]
    public BotBewareBTR(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001063 token=0x6001063 RVA=0x2440070");
    }

    [Token(Token = "0x6001064")]
    [Address(RVA = "0x24400D0", Offset = "0x243EAD0", VA = "0x1824400D0")]
    public bool ShallRunAway()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001064 token=0x6001064 RVA=0x24400D0");
    }

    [Token(Token = "0x6001065")]
    [Address(RVA = "0x2440380", Offset = "0x243ED80", VA = "0x182440380")]
    public void UpdateByNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001065 token=0x6001065 RVA=0x2440380");
    }

    [Token(Token = "0x6001066")]
    [Address(RVA = "0x24403D0", Offset = "0x243EDD0", VA = "0x1824403D0")]
    private void CalcToCoverBTR()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001066 token=0x6001066 RVA=0x24403D0");
    }

    [Token(Token = "0x6001067")]
    [Address(RVA = "0x24409A0", Offset = "0x243F3A0", VA = "0x1824409A0")]
    private CustomNavigationPoint DoExtraSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001067 token=0x6001067 RVA=0x24409A0");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005D4")]
public class GrenadeDangerPoint
{
    [Token(Token = "0x4001FCA")]
    [FieldOffset(Offset = "0x10")]
    public Grenade Grenade;

    [Token(Token = "0x4001FCB")]
    [FieldOffset(Offset = "0x18")]
    public float StartTime;

    [Token(Token = "0x4001FCC")]
    [FieldOffset(Offset = "0x1C")]
    public float EndTime;

    [Token(Token = "0x4001FCD")]
    [FieldOffset(Offset = "0x20")]
    private float _nextCheck;

    [Token(Token = "0x4001FCE")]
    [FieldOffset(Offset = "0x24")]
    public bool SafePlaceFound;

    [Token(Token = "0x4001FCF")]
    [FieldOffset(Offset = "0x28")]
    private readonly Vector3 _rndPoint;

    [Token(Token = "0x4001FD0")]
    [FieldOffset(Offset = "0x38")]
    private readonly BotOwner _owner;

    [Token(Token = "0x4001FD1")]
    [FieldOffset(Offset = "0x40")]
    private bool _destroyNextFrame;

    [Token(Token = "0x4001FD2")]
    [FieldOffset(Offset = "0x41")]
    private bool _lastSafeResult;

    [Token(Token = "0x170006D3")]
    public Vector3 DangerPoint
    {
        [Token(Token = "0x6002B9B")]
        [Address(RVA = "0x1B4C910", Offset = "0x1B4B310", VA = "0x181B4C910")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B9B token=0x6002B9B RVA=0x1B4C910"); }
    }

    [Token(Token = "0x6002B9C")]
    [Address(RVA = "0x1B4CC60", Offset = "0x1B4B660", VA = "0x181B4CC60")]
    public GrenadeDangerPoint(Vector3 point, Grenade grenade, BotOwner owner, float startDelay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B9C token=0x6002B9C RVA=0x1B4CC60");
    }

    [Token(Token = "0x6002B9D")]
    [Address(RVA = "0x1B4CEB0", Offset = "0x1B4B8B0", VA = "0x181B4CEB0")]
    public bool ShallDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B9D token=0x6002B9D RVA=0x1B4CEB0");
    }

    [Token(Token = "0x6002B9E")]
    [Address(RVA = "0x1B4CFF0", Offset = "0x1B4B9F0", VA = "0x181B4CFF0")]
    public bool ShallRunAway()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B9E token=0x6002B9E RVA=0x1B4CFF0");
    }

    [Token(Token = "0x6002B9F")]
    [Address(RVA = "0x1B4D170", Offset = "0x1B4BB70", VA = "0x181B4D170")]
    public bool IsActive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B9F token=0x6002B9F RVA=0x1B4D170");
    }

    [Token(Token = "0x6002BA0")]
    [Address(RVA = "0x1B4D1D0", Offset = "0x1B4BBD0", VA = "0x181B4D1D0")]
    private void OnBlowUp(Throwable arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BA0 token=0x6002BA0 RVA=0x1B4D1D0");
    }

    [Token(Token = "0x6002BA1")]
    [Address(RVA = "0x1B4D3B0", Offset = "0x1B4BDB0", VA = "0x181B4D3B0")]
    public bool IsCoverSafe(Vector3 posOnFloor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BA1 token=0x6002BA1 RVA=0x1B4D3B0");
    }

    [Token(Token = "0x6002BA2")]
    [Address(RVA = "0x1B4D740", Offset = "0x1B4C140", VA = "0x181B4D740")]
    private void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BA2 token=0x6002BA2 RVA=0x1B4D740");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002C3")]
public class BotBewareGas : BotData, IDisposable
{
    [Token(Token = "0x4000E30")]
    [FieldOffset(Offset = "0x18")]
    public Vector3 GasPoint;

    [Token(Token = "0x4000E31")]
    [FieldOffset(Offset = "0x24")]
    public float SafeRad;

    [Token(Token = "0x4000E32")]
    [FieldOffset(Offset = "0x28")]
    public float GasStopAffected;

    [Token(Token = "0x4000E33")]
    [FieldOffset(Offset = "0x2C")]
    private bool _isCurGasAffected;

    [Token(Token = "0x4000E34")]
    [FieldOffset(Offset = "0x30")]
    private float _affectedByGasUntil;

    [Token(Token = "0x4000E35")]
    [FieldOffset(Offset = "0x34")]
    private bool _subscribed;

    [Token(Token = "0x17000421")]
    public bool AffectedByGas
    {
        [Token(Token = "0x6001069")]
        [Address(RVA = "0x2440AC0", Offset = "0x243F4C0", VA = "0x182440AC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001069 token=0x6001069 RVA=0x2440AC0"); }
    }

    [Token(Token = "0x6001068")]
    [Address(RVA = "0x2440A60", Offset = "0x243F460", VA = "0x182440A60")]
    public BotBewareGas(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001068 token=0x6001068 RVA=0x2440A60");
    }

    [Token(Token = "0x600106A")]
    [Address(RVA = "0x2440B20", Offset = "0x243F520", VA = "0x182440B20")]
    public void AddAffectedByGasUntil(float period, Vector3 gasPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600106A token=0x600106A RVA=0x2440B20");
    }

    [Token(Token = "0x600106B")]
    [Address(RVA = "0x2440F10", Offset = "0x243F910", VA = "0x182440F10")]
    public bool IsBewaringGas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600106B token=0x600106B RVA=0x2440F10");
    }

    [Token(Token = "0x600106C")]
    [Address(RVA = "0x2440FD0", Offset = "0x243F9D0", VA = "0x182440FD0")]
    public CustomNavigationPoint FoundSafePoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600106C token=0x600106C RVA=0x2440FD0");
    }

    [Token(Token = "0x600106D")]
    [Address(RVA = "0x2441290", Offset = "0x243FC90", VA = "0x182441290")]
    public bool ShallRunAway()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600106D token=0x600106D RVA=0x2441290");
    }

    [Token(Token = "0x600106E")]
    [Address(RVA = "0x24412A0", Offset = "0x243FCA0", VA = "0x1824412A0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600106E token=0x600106E RVA=0x24412A0");
    }

    [Token(Token = "0x600106F")]
    [Address(RVA = "0x24412B0", Offset = "0x243FCB0", VA = "0x1824412B0")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600106F token=0x600106F RVA=0x24412B0");
    }

    [Token(Token = "0x6001070")]
    [Address(RVA = "0x2441500", Offset = "0x243FF00", VA = "0x182441500")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001070 token=0x6001070 RVA=0x2441500");
    }

    [Token(Token = "0x6001071")]
    [Address(RVA = "0x2441750", Offset = "0x2440150", VA = "0x182441750")]
    private void OnPlayerTouchGas(Vector3 gasSourcePosition, IObserverToPlayerBridge aggressor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001071 token=0x6001071 RVA=0x2441750");
    }
}

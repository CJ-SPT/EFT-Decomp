// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200053B")]
public class BotObserverVertical : BotData
{
    [Token(Token = "0x4001CDD")]
    [FieldOffset(Offset = "0x18")]
    private float MinAng;

    [Token(Token = "0x4001CDE")]
    [FieldOffset(Offset = "0x1C")]
    private float MaxAng;

    [Token(Token = "0x4001CDF")]
    [FieldOffset(Offset = "0x20")]
    private float MinPeriod;

    [Token(Token = "0x4001CE0")]
    [FieldOffset(Offset = "0x24")]
    private float MaxPeriod;

    [Token(Token = "0x4001CE1")]
    [FieldOffset(Offset = "0x28")]
    private float Speed;

    [Token(Token = "0x4001CE2")]
    [FieldOffset(Offset = "0x2C")]
    public float PeriodNoOffsetCoef;

    [Token(Token = "0x4001CE3")]
    [FieldOffset(Offset = "0x30")]
    public float PeriodWithOffsettCoef;

    [Token(Token = "0x4001CE4")]
    [FieldOffset(Offset = "0x34")]
    private float _curOffset;

    [Token(Token = "0x4001CE5")]
    [FieldOffset(Offset = "0x38")]
    private float _targetOffset;

    [Token(Token = "0x4001CE6")]
    [FieldOffset(Offset = "0x3C")]
    private bool _curStateOffset;

    [Token(Token = "0x4001CE7")]
    [FieldOffset(Offset = "0x3D")]
    private bool _isOffsetCompleted;

    [Token(Token = "0x4001CE8")]
    [FieldOffset(Offset = "0x40")]
    private float _nextChnageState;

    [Token(Token = "0x4001CE9")]
    [FieldOffset(Offset = "0x44")]
    private int _lastSing;

    [Token(Token = "0x600272A")]
    [Address(RVA = "0x1AE7760", Offset = "0x1AE6160", VA = "0x181AE7760")]
    public BotObserverVertical(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600272A token=0x600272A RVA=0x1AE7760");
    }

    [Token(Token = "0x600272B")]
    [Address(RVA = "0x1AE77F0", Offset = "0x1AE61F0", VA = "0x181AE77F0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600272B token=0x600272B RVA=0x1AE77F0");
    }

    [Token(Token = "0x600272C")]
    [Address(RVA = "0x1AE7A60", Offset = "0x1AE6460", VA = "0x181AE7A60")]
    public void VertialUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600272C token=0x600272C RVA=0x1AE7A60");
    }

    [Token(Token = "0x600272D")]
    [Address(RVA = "0x1AE7B50", Offset = "0x1AE6550", VA = "0x181AE7B50")]
    public float GetVerAng()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600272D token=0x600272D RVA=0x1AE7B50");
    }
}

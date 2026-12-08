// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Ballistics;

[Token(Token = "0x2003649")]
public class TrajectoryCalculator
{
    [Token(Token = "0x4011630")]
    [FieldOffset(Offset = "0x10")]
    private TrajectoryInfo zeroPoint;

    [Token(Token = "0x4011631")]
    [FieldOffset(Offset = "0x30")]
    protected int cursorIndex;

    [Token(Token = "0x4011632")]
    [FieldOffset(Offset = "0x34")]
    private float bulletMassKg;

    [Token(Token = "0x4011633")]
    [FieldOffset(Offset = "0x38")]
    private float bulletDiameterM;

    [Token(Token = "0x4011634")]
    [FieldOffset(Offset = "0x3C")]
    protected float bulletMassKgX2;

    [Token(Token = "0x4011635")]
    [FieldOffset(Offset = "0x40")]
    protected float bulletBallisticCoefficient;

    [Token(Token = "0x4011636")]
    [FieldOffset(Offset = "0x44")]
    private float bulletArea;

    [Token(Token = "0x4011637")]
    [FieldOffset(Offset = "0x48")]
    protected float bulletSlowdown;

    [Token(Token = "0x4011638")]
    [FieldOffset(Offset = "0x4C")]
    private Vector3 gravity;

    [Token(Token = "0x4011639")]
    [FieldOffset(Offset = "0x58")]
    protected TrajectoryInfo[] history;

    [Token(Token = "0x401163A")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private TrajectoryInfo Current__BackingField;

    [Token(Token = "0x401163B")]
    [FieldOffset(Offset = "0x80")]
    private bool _isBot;

    [Token(Token = "0x17003691")]
    public int MaxAllowedLength
    {
        [Token(Token = "0x6014D0A")]
        [Address(RVA = "0x14134E0", Offset = "0x1411EE0", VA = "0x1814134E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D0A token=0x6014D0A RVA=0x14134E0"); }
    }

    [Token(Token = "0x17003692")]
    public TrajectoryInfo Current
    {
        [Token(Token = "0x6014D0B")]
        [Address(RVA = "0x1413500", Offset = "0x1411F00", VA = "0x181413500")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D0B token=0x6014D0B RVA=0x1413500"); }
        [Token(Token = "0x6014D0C")]
        [Address(RVA = "0x1413520", Offset = "0x1411F20", VA = "0x181413520")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D0C token=0x6014D0C RVA=0x1413520"); }
    }

    [Token(Token = "0x17003693")]
    public TrajectoryInfo this[int index]
    {
        [Token(Token = "0x6014D11")]
        [Address(RVA = "0x1413FE0", Offset = "0x14129E0", VA = "0x181413FE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D11 token=0x6014D11 RVA=0x1413FE0"); }
    }

    [Token(Token = "0x6014D0D")]
    [Address(RVA = "0x1413530", Offset = "0x1411F30", VA = "0x181413530")]
    public void Initialize(
        Vector3 zeroPosition,
        Vector3 zeroVelocity,
        float bulletMassGram,
        float bulletDiameterMilimeters,
        float ballisticCoefficient,
        bool isBotShot = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D0D token=0x6014D0D RVA=0x1413530");
    }

    [Token(Token = "0x6014D0E")]
    [Address(RVA = "0x1413870", Offset = "0x1412270", VA = "0x181413870")]
    private TrajectoryInfo Next()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D0E token=0x6014D0E RVA=0x1413870");
    }

    [Token(Token = "0x6014D0F")]
    [Address(RVA = "0x14138B0", Offset = "0x14122B0", VA = "0x1814138B0")]
    private TrajectoryInfo NextForPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D0F token=0x6014D0F RVA=0x14138B0");
    }

    [Token(Token = "0x6014D10")]
    [Address(RVA = "0x1413C60", Offset = "0x1412660", VA = "0x181413C60")]
    private TrajectoryInfo NextForBot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D10 token=0x6014D10 RVA=0x1413C60");
    }

    [Token(Token = "0x6014D12")]
    [Address(RVA = "0x14140A0", Offset = "0x1412AA0", VA = "0x1814140A0")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D12 token=0x6014D12 RVA=0x14140A0");
    }

    [Token(Token = "0x6014D13")]
    [Address(RVA = "0x14140C0", Offset = "0x1412AC0", VA = "0x1814140C0")]
    public void ClearClass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D13 token=0x6014D13 RVA=0x14140C0");
    }

    [Token(Token = "0x6014D14")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TrajectoryCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D14 token=0x6014D14 RVA=0x6C2000");
    }
}

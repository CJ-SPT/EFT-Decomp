// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Animations;

[Serializable]
[Token(Token = "0x20029A6")]
public class Spring
{
    [Token(Token = "0x20029A7")]
    public enum VecComponent
    {
        [Token(Token = "0x400E66C")]
        X,

        [Token(Token = "0x400E66D")]
        Y,

        [Token(Token = "0x400E66E")]
        Z,
    }

    [Token(Token = "0x400E656")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 Zero;

    [Token(Token = "0x400E657")]
    [FieldOffset(Offset = "0x1C")]
    public float InputIntensity;

    [Token(Token = "0x400E658")]
    [FieldOffset(Offset = "0x20")]
    public float ReturnSpeed;

    [Token(Token = "0x400E659")]
    [FieldOffset(Offset = "0x24")]
    public float Damping;

    [Token(Token = "0x400E65A")]
    [FieldOffset(Offset = "0x28")]
    public Vector3 Min;

    [Token(Token = "0x400E65B")]
    [FieldOffset(Offset = "0x34")]
    public Vector3 Max;

    [Token(Token = "0x400E65C")]
    [FieldOffset(Offset = "0x40")]
    public float AccelerationMax;

    [Token(Token = "0x400E65D")]
    [FieldOffset(Offset = "0x48")]
    private AnimationCurve _curveLimitX;

    [Token(Token = "0x400E65E")]
    [FieldOffset(Offset = "0x50")]
    private AnimationCurve _curveLimitY;

    [Token(Token = "0x400E65F")]
    [FieldOffset(Offset = "0x58")]
    private AnimationCurve _curveLimitZ;

    [Token(Token = "0x400E660")]
    [FieldOffset(Offset = "0x60")]
    protected float CurveTime;

    [Token(Token = "0x400E661")]
    [FieldOffset(Offset = "0x64")]
    public bool Refrash;

    [Token(Token = "0x400E662")]
    [FieldOffset(Offset = "0x68")]
    public float Softness;

    [Token(Token = "0x400E663")]
    [FieldOffset(Offset = "0x6C")]
    public VecComponent X;

    [Token(Token = "0x400E664")]
    [FieldOffset(Offset = "0x70")]
    public VecComponent Y;

    [Token(Token = "0x400E665")]
    [FieldOffset(Offset = "0x74")]
    public VecComponent Z;

    [Token(Token = "0x400E666")]
    [FieldOffset(Offset = "0x78")]
    public Vector3 Velocity;

    [Token(Token = "0x400E667")]
    [FieldOffset(Offset = "0x84")]
    public Vector3 Current;

    [Token(Token = "0x400E668")]
    [FieldOffset(Offset = "0x90")]
    protected Vector3 ForceAccumulator;

    [Token(Token = "0x400E669")]
    [FieldOffset(Offset = "0x9C")]
    protected Vector3 ForceAccumulatorLimitless;

    [Token(Token = "0x400E66A")]
    [FieldOffset(Offset = "0xA8")]
    public bool _update;

    [Token(Token = "0x601038E")]
    [Address(RVA = "0xF030C0", Offset = "0xF01AC0", VA = "0x180F030C0", Slot = "4")]
    public virtual void FixedUpdate(float dt, int nFixedFrames = 1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601038E token=0x601038E RVA=0xF030C0");
    }

    [Token(Token = "0x601038F")]
    [Address(RVA = "0xF03330", Offset = "0xF01D30", VA = "0x180F03330")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601038F token=0x601038F RVA=0xF03330");
    }

    [Token(Token = "0x6010390")]
    [Address(RVA = "0xF03390", Offset = "0xF01D90", VA = "0x180F03390")]
    public Vector3 Get()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010390 token=0x6010390 RVA=0xF03390");
    }

    [Token(Token = "0x6010391")]
    [Address(RVA = "0xF033E0", Offset = "0xF01DE0", VA = "0x180F033E0")]
    public Vector3 GetRelative()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010391 token=0x6010391 RVA=0xF033E0");
    }

    [Token(Token = "0x6010392")]
    [Address(RVA = "0xF03400", Offset = "0xF01E00", VA = "0x180F03400")]
    public Vector3 GetWithRedirection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010392 token=0x6010392 RVA=0xF03400");
    }

    [Token(Token = "0x6010393")]
    [Address(RVA = "0xF03590", Offset = "0xF01F90", VA = "0x180F03590")]
    private Vector3 SoftLimit(Vector3 vec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010393 token=0x6010393 RVA=0xF03590");
    }

    [Token(Token = "0x6010394")]
    [Address(RVA = "0xF03870", Offset = "0xF02270", VA = "0x180F03870")]
    private static AnimationCurve GetCurve(float min, float max, float softness = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010394 token=0x6010394 RVA=0xF03870");
    }

    [Token(Token = "0x6010395")]
    [Address(RVA = "0xF03AD0", Offset = "0xF024D0", VA = "0x180F03AD0")]
    public void AddAcceleration(int comp, float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010395 token=0x6010395 RVA=0xF03AD0");
    }

    [Token(Token = "0x6010396")]
    [Address(RVA = "0xF03B30", Offset = "0xF02530", VA = "0x180F03B30")]
    public void AddZero()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010396 token=0x6010396 RVA=0xF03B30");
    }

    [Token(Token = "0x6010397")]
    [Address(RVA = "0xF03B40", Offset = "0xF02540", VA = "0x180F03B40")]
    public void AddAcceleration(Vector3 acceleration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010397 token=0x6010397 RVA=0xF03B40");
    }

    [Token(Token = "0x6010398")]
    [Address(RVA = "0xF03B90", Offset = "0xF02590", VA = "0x180F03B90")]
    public void AddAccelerationLimitless(int comp, float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010398 token=0x6010398 RVA=0xF03B90");
    }

    [Token(Token = "0x6010399")]
    [Address(RVA = "0xF03BF0", Offset = "0xF025F0", VA = "0x180F03BF0")]
    public void AddAccelerationLimitless(Vector3 acceleration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010399 token=0x6010399 RVA=0xF03BF0");
    }

    [Token(Token = "0x601039A")]
    [Address(RVA = "0xF03C40", Offset = "0xF02640", VA = "0x180F03C40")]
    public Spring()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601039A token=0x601039A RVA=0xF03C40");
    }
}

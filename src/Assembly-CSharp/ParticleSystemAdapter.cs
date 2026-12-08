// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E10")]
public class ParticleSystemAdapter : Emitter
{
    [Token(Token = "0x40055B1")]
    [FieldOffset(Offset = "0x20")]
    public ParticleSystem ParticleSystemObject;

    [Token(Token = "0x40055B2")]
    [FieldOffset(Offset = "0x28")]
    public RundomRange Lifetime;

    [Token(Token = "0x40055B3")]
    [FieldOffset(Offset = "0x30")]
    public RundomRange Speed;

    [Token(Token = "0x40055B4")]
    [FieldOffset(Offset = "0x38")]
    public RundomRange Size;

    [Token(Token = "0x40055B5")]
    [FieldOffset(Offset = "0x40")]
    public bool RotationRandom;

    [Token(Token = "0x40055B6")]
    [FieldOffset(Offset = "0x44")]
    public float Rotation;

    [Token(Token = "0x40055B7")]
    [FieldOffset(Offset = "0x48")]
    public Color32 Color;

    [Token(Token = "0x40055B8")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int MAXRNDNUMBERS;

    [Token(Token = "0x40055B9")]
    [FieldOffset(Offset = "0x4C")]
    private int _iterator;

    [Token(Token = "0x40055BA")]
    [FieldOffset(Offset = "0x50")]
    private float[] _lifeTimes;

    [Token(Token = "0x40055BB")]
    [FieldOffset(Offset = "0x58")]
    private float[] _speeds;

    [Token(Token = "0x40055BC")]
    [FieldOffset(Offset = "0x60")]
    private float[] _sizes;

    [Token(Token = "0x40055BD")]
    [FieldOffset(Offset = "0x68")]
    private float[] _rotations;

    [Token(Token = "0x40055BE")]
    [FieldOffset(Offset = "0x70")]
    private uint[] _rotationSeeds;

    [Token(Token = "0x6005FC4")]
    [Address(RVA = "0x2006C60", Offset = "0x2005660", VA = "0x182006C60")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FC4 token=0x6005FC4 RVA=0x2006C60");
    }

    [Token(Token = "0x6005FC5")]
    [Address(RVA = "0x2006DF0", Offset = "0x20057F0", VA = "0x182006DF0", Slot = "4")]
    public override void Emit(Vector3 pos, Vector3 vel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FC5 token=0x6005FC5 RVA=0x2006DF0");
    }

    [Token(Token = "0x6005FC6")]
    [Address(RVA = "0x2007110", Offset = "0x2005B10", VA = "0x182007110")]
    public void Emit(Vector3 pos, Vector3 vel, float sizeMult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FC6 token=0x6005FC6 RVA=0x2007110");
    }

    [Token(Token = "0x6005FC7")]
    [Address(RVA = "0x2007440", Offset = "0x2005E40", VA = "0x182007440")]
    private void FillValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FC7 token=0x6005FC7 RVA=0x2007440");
    }

    [Token(Token = "0x6005FC8")]
    [Address(RVA = "0x20079D0", Offset = "0x20063D0", VA = "0x1820079D0")]
    public ParticleSystemAdapter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FC8 token=0x6005FC8 RVA=0x20079D0");
    }

    [Token(Token = "0x6005FC9")]
    [Address(RVA = "0x2007CB0", Offset = "0x20066B0", VA = "0x182007CB0")]
    static ParticleSystemAdapter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FC9 token=0x6005FC9 RVA=0x2007CB0");
    }
}

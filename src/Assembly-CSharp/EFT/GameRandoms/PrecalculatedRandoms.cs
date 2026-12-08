// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameRandoms;

[Token(Token = "0x2003631")]
public class PrecalculatedRandoms : IRandom
{
    [Token(Token = "0x4011551")]
    [FieldOffset(Offset = "0x10")]
    private readonly PrecalculatedQaternionRandoms _randomQuaternions;

    [Token(Token = "0x4011552")]
    [FieldOffset(Offset = "0x18")]
    private readonly PrecalculatedFloatRandoms _randomFloats;

    [Token(Token = "0x4011553")]
    [FieldOffset(Offset = "0x20")]
    private readonly PrecalculatedVector3Randoms _randomVector3s;

    [Token(Token = "0x4011554")]
    [FieldOffset(Offset = "0x28")]
    private readonly PrecalculatedNormalDistributedRandoms _randomNormalDistributedRandoms;

    [Token(Token = "0x4011555")]
    [FieldOffset(Offset = "0x30")]
    private int _seed;

    [Token(Token = "0x4011556")]
    [FieldOffset(Offset = "0x34")]
    private int _randomsCount;

    [Token(Token = "0x6014C59")]
    [Address(RVA = "0x1403280", Offset = "0x1401C80", VA = "0x181403280")]
    public PrecalculatedRandoms(int randomsCount, int seed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C59 token=0x6014C59 RVA=0x1403280");
    }

    [Token(Token = "0x6014C5A")]
    [Address(RVA = "0x1403800", Offset = "0x1402200", VA = "0x181403800", Slot = "4")]
    public Quaternion GetRandomRotation(int random)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C5A token=0x6014C5A RVA=0x1403800");
    }

    [Token(Token = "0x6014C5B")]
    [Address(RVA = "0x1403890", Offset = "0x1402290", VA = "0x181403890", Slot = "5")]
    public float GetRandomFloat(int random)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C5B token=0x6014C5B RVA=0x1403890");
    }

    [Token(Token = "0x6014C5C")]
    [Address(RVA = "0x1403900", Offset = "0x1402300", VA = "0x181403900", Slot = "7")]
    public float GetNormalDistributedRandomFloat(int random, float mean, float stdDiviation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C5C token=0x6014C5C RVA=0x1403900");
    }

    [Token(Token = "0x6014C5D")]
    [Address(RVA = "0x1403950", Offset = "0x1402350", VA = "0x181403950", Slot = "6")]
    public Vector3 GetRandomDirection(int random)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C5D token=0x6014C5D RVA=0x1403950");
    }

    [Token(Token = "0x6014C5E")]
    [Address(RVA = "0x14039F0", Offset = "0x14023F0", VA = "0x1814039F0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C5E token=0x6014C5E RVA=0x14039F0");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200085E")]
public class BTRBodySpring
{
    [Token(Token = "0x40030A2")]
    [FieldOffset(Offset = "0x10")]
    public float ReturnSpeed;

    [Token(Token = "0x40030A3")]
    [FieldOffset(Offset = "0x14")]
    public float Damping;

    [Token(Token = "0x40030A4")]
    [FieldOffset(Offset = "0x18")]
    public float Intensity;

    [Token(Token = "0x40030A5")]
    [FieldOffset(Offset = "0x1C")]
    public bool UseOffset;

    [Token(Token = "0x40030A6")]
    [FieldOffset(Offset = "0x20")]
    [HideInInspector]
    public Vector3 Offset;

    [Token(Token = "0x40030A7")]
    [FieldOffset(Offset = "0x2C")]
    [HideInInspector]
    public Vector3 Velocity;

    [Token(Token = "0x40030A8")]
    [FieldOffset(Offset = "0x38")]
    [HideInInspector]
    public Vector3 Current;

    [Token(Token = "0x40030A9")]
    [FieldOffset(Offset = "0x44")]
    [HideInInspector]
    public Vector3 ForceAccumulatorLimitless;

    [Token(Token = "0x40030AA")]
    [FieldOffset(Offset = "0x50")]
    [HideInInspector]
    public bool NeedUpdate;

    [Token(Token = "0x40030AB")]
    [FieldOffset(Offset = "0x51")]
    [HideInInspector]
    public bool StableOn;

    [Token(Token = "0x6003B67")]
    [Address(RVA = "0x1CB9EE0", Offset = "0x1CB88E0", VA = "0x181CB9EE0", Slot = "4")]
    public virtual void Update(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B67 token=0x6003B67 RVA=0x1CB9EE0");
    }

    [Token(Token = "0x6003B68")]
    [Address(RVA = "0xEE5010", Offset = "0xEE3A10", VA = "0x180EE5010", Slot = "5")]
    public virtual void AddAccelerationLimitless(int comp, float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B68 token=0x6003B68 RVA=0xEE5010");
    }

    [Token(Token = "0x6003B69")]
    [Address(RVA = "0xEE5060", Offset = "0xEE3A60", VA = "0x180EE5060", Slot = "6")]
    public virtual Vector3 GetValue(bool useOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B69 token=0x6003B69 RVA=0xEE5060");
    }

    [Token(Token = "0x6003B6A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BTRBodySpring()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B6A token=0x6003B6A RVA=0x6C2000");
    }
}

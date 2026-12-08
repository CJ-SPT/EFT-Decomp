// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x2001526")]
public abstract class Poser : MonoBehaviour
{
    [Token(Token = "0x40080F4")]
    [FieldOffset(Offset = "0x20")]
    public Transform poseRoot;

    [Token(Token = "0x40080F5")]
    [FieldOffset(Offset = "0x28")]
    [Range(0f, 1f)]
    public float weight;

    [Token(Token = "0x40080F6")]
    [FieldOffset(Offset = "0x2C")]
    [Range(0f, 1f)]
    public float localRotationWeight;

    [Token(Token = "0x40080F7")]
    [FieldOffset(Offset = "0x30")]
    [Range(0f, 1f)]
    public float localPositionWeight;

    [Token(Token = "0x40080F8")]
    [FieldOffset(Offset = "0x34")]
    public bool fixTransforms;

    [Token(Token = "0x6008941")]
    public abstract void AutoMapping();

    [Token(Token = "0x6008942")]
    public abstract void StoreDefaultState();

    [Token(Token = "0x6008943")]
    public abstract void FixTransforms();

    [Token(Token = "0x6008944")]
    [Address(RVA = "0x23FF730", Offset = "0x23FE130", VA = "0x1823FF730")]
    protected Poser()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008944 token=0x6008944 RVA=0x23FF730");
    }
}

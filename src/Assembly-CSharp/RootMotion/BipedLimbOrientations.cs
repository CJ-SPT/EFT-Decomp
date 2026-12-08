// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion;

[Serializable]
[Token(Token = "0x20014AA")]
public class BipedLimbOrientations
{
    [Serializable]
    [Token(Token = "0x20014AB")]
    public class LimbOrientation
    {
        [Token(Token = "0x4007D7D")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 upperBoneForwardAxis;

        [Token(Token = "0x4007D7E")]
        [FieldOffset(Offset = "0x1C")]
        public Vector3 lowerBoneForwardAxis;

        [Token(Token = "0x4007D7F")]
        [FieldOffset(Offset = "0x28")]
        public Vector3 lastBoneLeftAxis;

        [Token(Token = "0x6008515")]
        [Address(RVA = "0x2378430", Offset = "0x2376E30", VA = "0x182378430")]
        public LimbOrientation(Vector3 upperBoneForwardAxis, Vector3 lowerBoneForwardAxis, Vector3 lastBoneLeftAxis)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008515 token=0x6008515 RVA=0x2378430");
        }
    }

    [Token(Token = "0x4007D79")]
    [FieldOffset(Offset = "0x10")]
    public LimbOrientation leftArm;

    [Token(Token = "0x4007D7A")]
    [FieldOffset(Offset = "0x18")]
    public LimbOrientation rightArm;

    [Token(Token = "0x4007D7B")]
    [FieldOffset(Offset = "0x20")]
    public LimbOrientation leftLeg;

    [Token(Token = "0x4007D7C")]
    [FieldOffset(Offset = "0x28")]
    public LimbOrientation rightLeg;

    [Token(Token = "0x170013A6")]
    public static BipedLimbOrientations UMA
    {
        [Token(Token = "0x6008513")]
        [Address(RVA = "0x2377B50", Offset = "0x2376550", VA = "0x182377B50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008513 token=0x6008513 RVA=0x2377B50"); }
    }

    [Token(Token = "0x170013A7")]
    public static BipedLimbOrientations MaxBiped
    {
        [Token(Token = "0x6008514")]
        [Address(RVA = "0x2377FC0", Offset = "0x23769C0", VA = "0x182377FC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008514 token=0x6008514 RVA=0x2377FC0"); }
    }

    [Token(Token = "0x6008512")]
    [Address(RVA = "0xC7D540", Offset = "0xC7BF40", VA = "0x180C7D540")]
    public BipedLimbOrientations(LimbOrientation leftArm, LimbOrientation rightArm, LimbOrientation leftLeg, LimbOrientation rightLeg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008512 token=0x6008512 RVA=0xC7D540");
    }
}

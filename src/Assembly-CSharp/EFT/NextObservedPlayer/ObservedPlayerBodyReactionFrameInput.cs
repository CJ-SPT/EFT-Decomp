// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Mathematics;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A83")]
public struct ObservedPlayerBodyReactionFrameInput
{
    [Token(Token = "0x400EAC5")]
    [FieldOffset(Offset = "0x0")]
    public float3 Spine3EulerDegrees;

    [Token(Token = "0x400EAC6")]
    [FieldOffset(Offset = "0xC")]
    public float3 Spine1EulerDegrees;

    [Token(Token = "0x400EAC7")]
    [FieldOffset(Offset = "0x18")]
    public quaternion Spine3AnimBaselineLocal;

    [Token(Token = "0x400EAC8")]
    [FieldOffset(Offset = "0x28")]
    public quaternion Spine1AnimBaselineLocal;

    [Token(Token = "0x400EAC9")]
    [FieldOffset(Offset = "0x38")]
    public Transform Spine3;

    [Token(Token = "0x400EACA")]
    [FieldOffset(Offset = "0x40")]
    public Transform Spine1;

    [Token(Token = "0x400EACB")]
    [FieldOffset(Offset = "0x48")]
    public Transform Pelvis;

    [Token(Token = "0x400EACC")]
    [FieldOffset(Offset = "0x50")]
    public Transform LeftThigh;

    [Token(Token = "0x400EACD")]
    [FieldOffset(Offset = "0x58")]
    public Transform LeftCalf;

    [Token(Token = "0x400EACE")]
    [FieldOffset(Offset = "0x60")]
    public Transform LeftFoot;

    [Token(Token = "0x400EACF")]
    [FieldOffset(Offset = "0x68")]
    public Transform RightThigh;

    [Token(Token = "0x400EAD0")]
    [FieldOffset(Offset = "0x70")]
    public Transform RightCalf;

    [Token(Token = "0x400EAD1")]
    [FieldOffset(Offset = "0x78")]
    public Transform RightFoot;

    [Token(Token = "0x400EAD2")]
    [FieldOffset(Offset = "0x80")]
    public float3 PelvisLocalOffsetMeters;

    [Token(Token = "0x400EAD3")]
    [FieldOffset(Offset = "0x8C")]
    public bool SuppressBodyPositionApply;

    [Token(Token = "0x17002850")]
    public static ObservedPlayerBodyReactionFrameInput Default
    {
        [Token(Token = "0x6010A28")]
        [Address(RVA = "0xF77AF0", Offset = "0xF764F0", VA = "0x180F77AF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A28 token=0x6010A28 RVA=0xF77AF0"); }
    }

    [Token(Token = "0x17002851")]
    public bool HasSpineReaction
    {
        [Token(Token = "0x6010A29")]
        [Address(RVA = "0xF77B20", Offset = "0xF76520", VA = "0x180F77B20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A29 token=0x6010A29 RVA=0xF77B20"); }
    }

    [Token(Token = "0x17002852")]
    public bool HasPelvisReaction
    {
        [Token(Token = "0x6010A2A")]
        [Address(RVA = "0xF77CA0", Offset = "0xF766A0", VA = "0x180F77CA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A2A token=0x6010A2A RVA=0xF77CA0"); }
    }
}

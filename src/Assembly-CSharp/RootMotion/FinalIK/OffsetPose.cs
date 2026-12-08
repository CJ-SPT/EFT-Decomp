// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x2001544")]
public class OffsetPose : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2001545")]
    public class EffectorLink
    {
        [Token(Token = "0x400818D")]
        [FieldOffset(Offset = "0x10")]
        public FullBodyBipedEffector effector;

        [Token(Token = "0x400818E")]
        [FieldOffset(Offset = "0x14")]
        public Vector3 offset;

        [Token(Token = "0x400818F")]
        [FieldOffset(Offset = "0x20")]
        public Vector3 pin;

        [Token(Token = "0x4008190")]
        [FieldOffset(Offset = "0x2C")]
        public Vector3 pinWeight;

        [Token(Token = "0x60089EA")]
        [Address(RVA = "0x240E8D0", Offset = "0x240D2D0", VA = "0x18240E8D0")]
        public void Apply(IKSolverFullBodyBiped solver, float weight, Quaternion rotation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089EA token=0x60089EA RVA=0x240E8D0");
        }

        [Token(Token = "0x60089EB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public EffectorLink()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089EB token=0x60089EB RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400818C")]
    [FieldOffset(Offset = "0x20")]
    public EffectorLink[] effectorLinks;

    [Token(Token = "0x60089E7")]
    [Address(RVA = "0x240E5C0", Offset = "0x240CFC0", VA = "0x18240E5C0")]
    public void Apply(IKSolverFullBodyBiped solver, float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089E7 token=0x60089E7 RVA=0x240E5C0");
    }

    [Token(Token = "0x60089E8")]
    [Address(RVA = "0x240E740", Offset = "0x240D140", VA = "0x18240E740")]
    public void Apply(IKSolverFullBodyBiped solver, float weight, Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089E8 token=0x60089E8 RVA=0x240E740");
    }

    [Token(Token = "0x60089E9")]
    [Address(RVA = "0x240E800", Offset = "0x240D200", VA = "0x18240E800")]
    public OffsetPose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089E9 token=0x60089E9 RVA=0x240E800");
    }
}

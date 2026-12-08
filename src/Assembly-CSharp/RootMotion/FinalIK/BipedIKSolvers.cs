// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x20014CC")]
public class BipedIKSolvers
{
    [Token(Token = "0x4007E56")]
    [FieldOffset(Offset = "0x10")]
    public IKSolverLimb leftFoot;

    [Token(Token = "0x4007E57")]
    [FieldOffset(Offset = "0x18")]
    public IKSolverLimb rightFoot;

    [Token(Token = "0x4007E58")]
    [FieldOffset(Offset = "0x20")]
    public IKSolverLimb leftHand;

    [Token(Token = "0x4007E59")]
    [FieldOffset(Offset = "0x28")]
    public IKSolverLimb rightHand;

    [Token(Token = "0x4007E5A")]
    [FieldOffset(Offset = "0x30")]
    public IKSolverFABRIK spine;

    [Token(Token = "0x4007E5B")]
    [FieldOffset(Offset = "0x38")]
    public IKSolverLookAt lookAt;

    [Token(Token = "0x4007E5C")]
    [FieldOffset(Offset = "0x40")]
    public IKSolverAim aim;

    [Token(Token = "0x4007E5D")]
    [FieldOffset(Offset = "0x48")]
    public Constraints pelvis;

    [Token(Token = "0x4007E5E")]
    [FieldOffset(Offset = "0x50")]
    private IKSolverLimb[] _limbs;

    [Token(Token = "0x4007E5F")]
    [FieldOffset(Offset = "0x58")]
    private IKSolver[] _ikSolvers;

    [Token(Token = "0x170013B2")]
    public IKSolverLimb[] limbs
    {
        [Token(Token = "0x60085F6")]
        [Address(RVA = "0x2392A90", Offset = "0x2391490", VA = "0x182392A90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085F6 token=0x60085F6 RVA=0x2392A90"); }
    }

    [Token(Token = "0x170013B3")]
    public IKSolver[] ikSolvers
    {
        [Token(Token = "0x60085F7")]
        [Address(RVA = "0x2392C60", Offset = "0x2391660", VA = "0x182392C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085F7 token=0x60085F7 RVA=0x2392C60"); }
    }

    [Token(Token = "0x60085F8")]
    [Address(RVA = "0x2392EF0", Offset = "0x23918F0", VA = "0x182392EF0")]
    public void AssignReferences(BipedReferences references)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085F8 token=0x60085F8 RVA=0x2392EF0");
    }

    [Token(Token = "0x60085F9")]
    [Address(RVA = "0x2393160", Offset = "0x2391B60", VA = "0x182393160")]
    public BipedIKSolvers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085F9 token=0x60085F9 RVA=0x2393160");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x20014F6")]
public class IKMappingBone : IKMapping
{
    [Token(Token = "0x4007FAB")]
    [FieldOffset(Offset = "0x10")]
    public Transform bone;

    [Token(Token = "0x4007FAC")]
    [FieldOffset(Offset = "0x18")]
    [Range(0f, 1f)]
    public float maintainRotationWeight;

    [Token(Token = "0x4007FAD")]
    [FieldOffset(Offset = "0x20")]
    private BoneMap boneMap;

    [Token(Token = "0x6008760")]
    [Address(RVA = "0x23C2DE0", Offset = "0x23C17E0", VA = "0x1823C2DE0", Slot = "4")]
    public override bool IsValid(IKSolver solver, ref string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008760 token=0x6008760 RVA=0x23C2DE0");
    }

    [Token(Token = "0x6008761")]
    [Address(RVA = "0x23C2F20", Offset = "0x23C1920", VA = "0x1823C2F20")]
    public IKMappingBone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008761 token=0x6008761 RVA=0x23C2F20");
    }

    [Token(Token = "0x6008762")]
    [Address(RVA = "0x23C2FE0", Offset = "0x23C19E0", VA = "0x1823C2FE0")]
    public IKMappingBone(Transform bone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008762 token=0x6008762 RVA=0x23C2FE0");
    }

    [Token(Token = "0x6008763")]
    [Address(RVA = "0x23C3110", Offset = "0x23C1B10", VA = "0x1823C3110")]
    public void StoreDefaultLocalState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008763 token=0x6008763 RVA=0x23C3110");
    }

    [Token(Token = "0x6008764")]
    [Address(RVA = "0x23C3130", Offset = "0x23C1B30", VA = "0x1823C3130")]
    public void FixTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008764 token=0x6008764 RVA=0x23C3130");
    }

    [Token(Token = "0x6008765")]
    [Address(RVA = "0x23C3160", Offset = "0x23C1B60", VA = "0x1823C3160", Slot = "5")]
    public override void Initiate(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008765 token=0x6008765 RVA=0x23C3160");
    }

    [Token(Token = "0x6008766")]
    [Address(RVA = "0x23C32C0", Offset = "0x23C1CC0", VA = "0x1823C32C0")]
    public void ReadPose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008766 token=0x6008766 RVA=0x23C32C0");
    }

    [Token(Token = "0x6008767")]
    [Address(RVA = "0x23C32E0", Offset = "0x23C1CE0", VA = "0x1823C32E0")]
    public void WritePose(float solverWeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008767 token=0x6008767 RVA=0x23C32E0");
    }
}

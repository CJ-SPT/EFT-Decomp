// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x20014F9")]
public class IKMappingSpine : IKMapping
{
    [Token(Token = "0x4007FBD")]
    [FieldOffset(Offset = "0x10")]
    public Transform[] spineBones;

    [Token(Token = "0x4007FBE")]
    [FieldOffset(Offset = "0x18")]
    public Transform leftUpperArmBone;

    [Token(Token = "0x4007FBF")]
    [FieldOffset(Offset = "0x20")]
    public Transform rightUpperArmBone;

    [Token(Token = "0x4007FC0")]
    [FieldOffset(Offset = "0x28")]
    public Transform leftThighBone;

    [Token(Token = "0x4007FC1")]
    [FieldOffset(Offset = "0x30")]
    public Transform rightThighBone;

    [Token(Token = "0x4007FC2")]
    [FieldOffset(Offset = "0x38")]
    [Range(1f, 3f)]
    public int iterations;

    [Token(Token = "0x4007FC3")]
    [FieldOffset(Offset = "0x3C")]
    [Range(0f, 1f)]
    public float twistWeight;

    [Token(Token = "0x4007FC4")]
    [FieldOffset(Offset = "0x40")]
    private int rootNodeIndex;

    [Token(Token = "0x4007FC5")]
    [FieldOffset(Offset = "0x48")]
    private BoneMap[] spine;

    [Token(Token = "0x4007FC6")]
    [FieldOffset(Offset = "0x50")]
    private BoneMap leftUpperArm;

    [Token(Token = "0x4007FC7")]
    [FieldOffset(Offset = "0x58")]
    private BoneMap rightUpperArm;

    [Token(Token = "0x4007FC8")]
    [FieldOffset(Offset = "0x60")]
    private BoneMap leftThigh;

    [Token(Token = "0x4007FC9")]
    [FieldOffset(Offset = "0x68")]
    private BoneMap rightThigh;

    [Token(Token = "0x4007FCA")]
    [FieldOffset(Offset = "0x70")]
    private bool useFABRIK;

    [Token(Token = "0x6008773")]
    [Address(RVA = "0x23C5330", Offset = "0x23C3D30", VA = "0x1823C5330", Slot = "4")]
    public override bool IsValid(IKSolver solver, ref string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008773 token=0x6008773 RVA=0x23C5330");
    }

    [Token(Token = "0x6008774")]
    [Address(RVA = "0x23C5B10", Offset = "0x23C4510", VA = "0x1823C5B10")]
    public IKMappingSpine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008774 token=0x6008774 RVA=0x23C5B10");
    }

    [Token(Token = "0x6008775")]
    [Address(RVA = "0x23C5DD0", Offset = "0x23C47D0", VA = "0x1823C5DD0")]
    public IKMappingSpine(
        Transform[] spineBones,
        Transform leftUpperArmBone,
        Transform rightUpperArmBone,
        Transform leftThighBone,
        Transform rightThighBone
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008775 token=0x6008775 RVA=0x23C5DD0");
    }

    [Token(Token = "0x6008776")]
    [Address(RVA = "0x1284C80", Offset = "0x1283680", VA = "0x181284C80")]
    public void SetBones(
        Transform[] spineBones,
        Transform leftUpperArmBone,
        Transform rightUpperArmBone,
        Transform leftThighBone,
        Transform rightThighBone
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008776 token=0x6008776 RVA=0x1284C80");
    }

    [Token(Token = "0x6008777")]
    [Address(RVA = "0x23C60E0", Offset = "0x23C4AE0", VA = "0x1823C60E0")]
    public void StoreDefaultLocalState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008777 token=0x6008777 RVA=0x23C60E0");
    }

    [Token(Token = "0x6008778")]
    [Address(RVA = "0x23C62D0", Offset = "0x23C4CD0", VA = "0x1823C62D0")]
    public void FixTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008778 token=0x6008778 RVA=0x23C62D0");
    }

    [Token(Token = "0x6008779")]
    [Address(RVA = "0x23C6360", Offset = "0x23C4D60", VA = "0x1823C6360", Slot = "5")]
    public override void Initiate(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008779 token=0x6008779 RVA=0x23C6360");
    }

    [Token(Token = "0x600877A")]
    [Address(RVA = "0x23C70F0", Offset = "0x23C5AF0", VA = "0x1823C70F0")]
    private bool UseFABRIK()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600877A token=0x600877A RVA=0x23C70F0");
    }

    [Token(Token = "0x600877B")]
    [Address(RVA = "0x23C7120", Offset = "0x23C5B20", VA = "0x1823C7120")]
    public void ReadPose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600877B token=0x600877B RVA=0x23C7120");
    }

    [Token(Token = "0x600877C")]
    [Address(RVA = "0x23C7640", Offset = "0x23C6040", VA = "0x1823C7640")]
    public void WritePose(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600877C token=0x600877C RVA=0x23C7640");
    }

    [Token(Token = "0x600877D")]
    [Address(RVA = "0x23C7BE0", Offset = "0x23C65E0", VA = "0x1823C7BE0")]
    public void ForwardReach(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600877D token=0x600877D RVA=0x23C7BE0");
    }

    [Token(Token = "0x600877E")]
    [Address(RVA = "0x23C7E30", Offset = "0x23C6830", VA = "0x1823C7E30")]
    private void BackwardReach(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600877E token=0x600877E RVA=0x23C7E30");
    }

    [Token(Token = "0x600877F")]
    [Address(RVA = "0x23C8060", Offset = "0x23C6A60", VA = "0x1823C8060")]
    private void MapToSolverPositions(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600877F token=0x600877F RVA=0x23C8060");
    }
}

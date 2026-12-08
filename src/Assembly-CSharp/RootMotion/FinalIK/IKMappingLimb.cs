// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x20014F7")]
public class IKMappingLimb : IKMapping
{
    [Serializable]
    [Token(Token = "0x20014F8")]
    public enum BoneMapType
    {
        [Token(Token = "0x4007FB9")]
        Parent,

        [Token(Token = "0x4007FBA")]
        Bone1,

        [Token(Token = "0x4007FBB")]
        Bone2,

        [Token(Token = "0x4007FBC")]
        Bone3,
    }

    [Token(Token = "0x4007FAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public Transform parentBone;

    [Token(Token = "0x4007FAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public Transform bone1;

    [Token(Token = "0x4007FB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public Transform bone2;

    [Token(Token = "0x4007FB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public Transform bone3;

    [Token(Token = "0x4007FB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [Range(0f, 1f)]
    public float maintainRotationWeight;

    [Token(Token = "0x4007FB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    [Range(0f, 1f)]
    public float weight;

    [Token(Token = "0x4007FB4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private BoneMap boneMapParent;

    [Token(Token = "0x4007FB5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private BoneMap boneMap1;

    [Token(Token = "0x4007FB6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private BoneMap boneMap2;

    [Token(Token = "0x4007FB7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private BoneMap boneMap3;

    [Token(Token = "0x6008768")]
    [Address(RVA = "0x23C3310", Offset = "0x23C1D10", VA = "0x1823C3310", Slot = "4")]
    public override bool IsValid(IKSolver solver, ref string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008768 token=0x6008768 RVA=0x23C3310");
    }

    [Token(Token = "0x6008769")]
    [Address(RVA = "0x23C33B0", Offset = "0x23C1DB0", VA = "0x1823C33B0")]
    public BoneMap GetBoneMap(BoneMapType boneMap)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008769 token=0x6008769 RVA=0x23C33B0");
    }

    [Token(Token = "0x600876A")]
    [Address(RVA = "0x23C34F0", Offset = "0x23C1EF0", VA = "0x1823C34F0")]
    public void SetLimbOrientation(Vector3 upper, Vector3 lower)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600876A token=0x600876A RVA=0x23C34F0");
    }

    [Token(Token = "0x600876B")]
    [Address(RVA = "0x23C41E0", Offset = "0x23C2BE0", VA = "0x1823C41E0")]
    public IKMappingLimb()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600876B token=0x600876B RVA=0x23C41E0");
    }

    [Token(Token = "0x600876C")]
    [Address(RVA = "0x23C4430", Offset = "0x23C2E30", VA = "0x1823C4430")]
    public IKMappingLimb(Transform bone1, Transform bone2, Transform bone3, [Optional] Transform parentBone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600876C token=0x600876C RVA=0x23C4430");
    }

    [Token(Token = "0x600876D")]
    [Address(RVA = "0x23C46C0", Offset = "0x23C30C0", VA = "0x1823C46C0")]
    public void SetBones(Transform bone1, Transform bone2, Transform bone3, [Optional] Transform parentBone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600876D token=0x600876D RVA=0x23C46C0");
    }

    [Token(Token = "0x600876E")]
    [Address(RVA = "0x23C4810", Offset = "0x23C3210", VA = "0x1823C4810")]
    public void StoreDefaultLocalState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600876E token=0x600876E RVA=0x23C4810");
    }

    [Token(Token = "0x600876F")]
    [Address(RVA = "0x23C4920", Offset = "0x23C3320", VA = "0x1823C4920")]
    public void FixTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600876F token=0x600876F RVA=0x23C4920");
    }

    [Token(Token = "0x6008770")]
    [Address(RVA = "0x23C4A40", Offset = "0x23C3440", VA = "0x1823C4A40", Slot = "5")]
    public override void Initiate(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008770 token=0x6008770 RVA=0x23C4A40");
    }

    [Token(Token = "0x6008771")]
    [Address(RVA = "0x23C50B0", Offset = "0x23C3AB0", VA = "0x1823C50B0")]
    public void ReadPose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008771 token=0x6008771 RVA=0x23C50B0");
    }

    [Token(Token = "0x6008772")]
    [Address(RVA = "0x23C5120", Offset = "0x23C3B20", VA = "0x1823C5120")]
    public void WritePose(IKSolverFullBody solver, bool fullBody)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008772 token=0x6008772 RVA=0x23C5120");
    }
}

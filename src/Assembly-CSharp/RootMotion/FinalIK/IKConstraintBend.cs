// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x20014F2")]
public class IKConstraintBend
{
    [Token(Token = "0x4007F64")]
    [FieldOffset(Offset = "0x10")]
    public Transform bone1;

    [Token(Token = "0x4007F65")]
    [FieldOffset(Offset = "0x18")]
    public Transform bone2;

    [Token(Token = "0x4007F66")]
    [FieldOffset(Offset = "0x20")]
    public Transform bone3;

    [Token(Token = "0x4007F67")]
    [FieldOffset(Offset = "0x28")]
    public Transform bendGoal;

    [Token(Token = "0x4007F68")]
    [FieldOffset(Offset = "0x30")]
    public Vector3 direction;

    [Token(Token = "0x4007F69")]
    [FieldOffset(Offset = "0x3C")]
    public Quaternion rotationOffset;

    [Token(Token = "0x4007F6A")]
    [FieldOffset(Offset = "0x4C")]
    [Range(0f, 1f)]
    public float weight;

    [Token(Token = "0x4007F6B")]
    [FieldOffset(Offset = "0x50")]
    public Vector3 defaultLocalDirection;

    [Token(Token = "0x4007F6C")]
    [FieldOffset(Offset = "0x5C")]
    public Vector3 defaultChildDirection;

    [NonSerialized]
    [Token(Token = "0x4007F6D")]
    [FieldOffset(Offset = "0x68")]
    public float clampF;

    [Token(Token = "0x4007F6E")]
    [FieldOffset(Offset = "0x6C")]
    private int chainIndex1;

    [Token(Token = "0x4007F6F")]
    [FieldOffset(Offset = "0x70")]
    private int nodeIndex1;

    [Token(Token = "0x4007F70")]
    [FieldOffset(Offset = "0x74")]
    private int chainIndex2;

    [Token(Token = "0x4007F71")]
    [FieldOffset(Offset = "0x78")]
    private int nodeIndex2;

    [Token(Token = "0x4007F72")]
    [FieldOffset(Offset = "0x7C")]
    private int chainIndex3;

    [Token(Token = "0x4007F73")]
    [FieldOffset(Offset = "0x80")]
    private int nodeIndex3;

    [Token(Token = "0x4007F74")]
    [FieldOffset(Offset = "0x84")]
    [CompilerGenerated]
    private bool initiated__BackingField;

    [Token(Token = "0x170013D1")]
    public bool initiated
    {
        [Token(Token = "0x6008727")]
        [Address(RVA = "0xE486A0", Offset = "0xE470A0", VA = "0x180E486A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008727 nativeRVA=0xE486A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.initiated__BackingField;
        }
        [Token(Token = "0x6008728")]
        [Address(RVA = "0x23B8350", Offset = "0x23B6D50", VA = "0x1823B8350")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008728 nativeRVA=0x23B8350.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.initiated__BackingField = value;
        }
    }

    [Token(Token = "0x6008726")]
    [Address(RVA = "0x23B7F90", Offset = "0x23B6990", VA = "0x1823B7F90")]
    public bool IsValid(IKSolverFullBody solver, Warning.Logger logger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008726 token=0x6008726 RVA=0x23B7F90");
    }

    [Token(Token = "0x6008729")]
    [Address(RVA = "0x23B8360", Offset = "0x23B6D60", VA = "0x1823B8360")]
    public IKConstraintBend()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008729 token=0x6008729 RVA=0x23B8360");
    }

    [Token(Token = "0x600872A")]
    [Address(RVA = "0x23B83C0", Offset = "0x23B6DC0", VA = "0x1823B83C0")]
    public IKConstraintBend(Transform bone1, Transform bone2, Transform bone3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600872A token=0x600872A RVA=0x23B83C0");
    }

    [Token(Token = "0x600872B")]
    [Address(RVA = "0x8E6B80", Offset = "0x8E5580", VA = "0x1808E6B80")]
    public void SetBones(Transform bone1, Transform bone2, Transform bone3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600872B token=0x600872B RVA=0x8E6B80");
    }

    [Token(Token = "0x600872C")]
    [Address(RVA = "0x23B8460", Offset = "0x23B6E60", VA = "0x1823B8460")]
    public void Initiate(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600872C token=0x600872C RVA=0x23B8460");
    }

    [Token(Token = "0x600872D")]
    [Address(RVA = "0x23B8FE0", Offset = "0x23B79E0", VA = "0x1823B8FE0")]
    public void SetLimbOrientation(Vector3 upper, Vector3 lower, Vector3 last)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600872D token=0x600872D RVA=0x23B8FE0");
    }

    [Token(Token = "0x600872E")]
    [Address(RVA = "0x23B9280", Offset = "0x23B7C80", VA = "0x1823B9280")]
    public void LimitBend(float solverWeight, float positionWeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600872E token=0x600872E RVA=0x23B9280");
    }

    [Token(Token = "0x600872F")]
    [Address(RVA = "0x23BA110", Offset = "0x23B8B10", VA = "0x1823BA110")]
    public Vector3 GetDir(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600872F token=0x600872F RVA=0x23BA110");
    }

    [Token(Token = "0x6008730")]
    [Address(RVA = "0x23BB170", Offset = "0x23B9B70", VA = "0x1823BB170")]
    private Vector3 OrthoToLimb(IKSolverFullBody solver, Vector3 tangent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008730 token=0x6008730 RVA=0x23BB170");
    }

    [Token(Token = "0x6008731")]
    [Address(RVA = "0x23BB2E0", Offset = "0x23B9CE0", VA = "0x1823BB2E0")]
    private Vector3 OrthoToBone1(IKSolverFullBody solver, Vector3 tangent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008731 token=0x6008731 RVA=0x23BB2E0");
    }
}

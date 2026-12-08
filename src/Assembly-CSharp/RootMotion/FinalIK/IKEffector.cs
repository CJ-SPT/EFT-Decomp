// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x20014F3")]
public class IKEffector
{
    [Token(Token = "0x4007F75")]
    [FieldOffset(Offset = "0x10")]
    public Transform bone;

    [Token(Token = "0x4007F76")]
    [FieldOffset(Offset = "0x18")]
    public Transform target;

    [Token(Token = "0x4007F77")]
    [FieldOffset(Offset = "0x20")]
    [Range(0f, 1f)]
    public float positionWeight;

    [Token(Token = "0x4007F78")]
    [FieldOffset(Offset = "0x24")]
    [Range(0f, 1f)]
    public float rotationWeight;

    [Token(Token = "0x4007F79")]
    [FieldOffset(Offset = "0x28")]
    public Vector3 position;

    [Token(Token = "0x4007F7A")]
    [FieldOffset(Offset = "0x34")]
    public Quaternion rotation;

    [Token(Token = "0x4007F7B")]
    [FieldOffset(Offset = "0x44")]
    public Vector3 positionOffset;

    [Token(Token = "0x4007F7C")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private bool isEndEffector__BackingField;

    [Token(Token = "0x4007F7D")]
    [FieldOffset(Offset = "0x51")]
    public bool effectChildNodes;

    [Token(Token = "0x4007F7E")]
    [FieldOffset(Offset = "0x54")]
    [Range(0f, 1f)]
    public float maintainRelativePositionWeight;

    [Token(Token = "0x4007F7F")]
    [FieldOffset(Offset = "0x58")]
    public Transform[] childBones;

    [Token(Token = "0x4007F80")]
    [FieldOffset(Offset = "0x60")]
    public Transform planeBone1;

    [Token(Token = "0x4007F81")]
    [FieldOffset(Offset = "0x68")]
    public Transform planeBone2;

    [Token(Token = "0x4007F82")]
    [FieldOffset(Offset = "0x70")]
    public Transform planeBone3;

    [Token(Token = "0x4007F83")]
    [FieldOffset(Offset = "0x78")]
    public Quaternion planeRotationOffset;

    [Token(Token = "0x4007F84")]
    [FieldOffset(Offset = "0x88")]
    private float posW;

    [Token(Token = "0x4007F85")]
    [FieldOffset(Offset = "0x8C")]
    private float rotW;

    [Token(Token = "0x4007F86")]
    [FieldOffset(Offset = "0x90")]
    private Vector3[] localPositions;

    [Token(Token = "0x4007F87")]
    [FieldOffset(Offset = "0x98")]
    private bool usePlaneNodes;

    [Token(Token = "0x4007F88")]
    [FieldOffset(Offset = "0x9C")]
    private Quaternion animatedPlaneRotation;

    [Token(Token = "0x4007F89")]
    [FieldOffset(Offset = "0xAC")]
    private Vector3 animatedPosition;

    [Token(Token = "0x4007F8A")]
    [FieldOffset(Offset = "0xB8")]
    private bool firstUpdate;

    [Token(Token = "0x4007F8B")]
    [FieldOffset(Offset = "0xBC")]
    private int chainIndex;

    [Token(Token = "0x4007F8C")]
    [FieldOffset(Offset = "0xC0")]
    private int nodeIndex;

    [Token(Token = "0x4007F8D")]
    [FieldOffset(Offset = "0xC4")]
    private int plane1ChainIndex;

    [Token(Token = "0x4007F8E")]
    [FieldOffset(Offset = "0xC8")]
    private int plane1NodeIndex;

    [Token(Token = "0x4007F8F")]
    [FieldOffset(Offset = "0xCC")]
    private int plane2ChainIndex;

    [Token(Token = "0x4007F90")]
    [FieldOffset(Offset = "0xD0")]
    private int plane2NodeIndex;

    [Token(Token = "0x4007F91")]
    [FieldOffset(Offset = "0xD4")]
    private int plane3ChainIndex;

    [Token(Token = "0x4007F92")]
    [FieldOffset(Offset = "0xD8")]
    private int plane3NodeIndex;

    [Token(Token = "0x4007F93")]
    [FieldOffset(Offset = "0xE0")]
    private int[] childChainIndexes;

    [Token(Token = "0x4007F94")]
    [FieldOffset(Offset = "0xE8")]
    private int[] childNodeIndexes;

    [Token(Token = "0x170013D2")]
    public bool isEndEffector
    {
        [Token(Token = "0x6008733")]
        [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008733 nativeRVA=0x7187F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.isEndEffector__BackingField;
        }
        [Token(Token = "0x6008734")]
        [Address(RVA = "0x718800", Offset = "0x717200", VA = "0x180718800")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008734 nativeRVA=0x718800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.isEndEffector__BackingField = value;
        }
    }

    [Token(Token = "0x6008732")]
    [Address(RVA = "0x23BB450", Offset = "0x23B9E50", VA = "0x1823BB450")]
    public IKSolver.Node GetNode(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008732 token=0x6008732 RVA=0x23BB450");
    }

    [Token(Token = "0x6008735")]
    [Address(RVA = "0x23BB4B0", Offset = "0x23B9EB0", VA = "0x1823BB4B0")]
    public void PinToBone(float positionWeight, float rotationWeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008735 token=0x6008735 RVA=0x23BB4B0");
    }

    [Token(Token = "0x6008736")]
    [Address(RVA = "0x23BB690", Offset = "0x23BA090", VA = "0x1823BB690")]
    public IKEffector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008736 token=0x6008736 RVA=0x23BB690");
    }

    [Token(Token = "0x6008737")]
    [Address(RVA = "0x23BB9A0", Offset = "0x23BA3A0", VA = "0x1823BB9A0")]
    public IKEffector(Transform bone, Transform[] childBones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008737 token=0x6008737 RVA=0x23BB9A0");
    }

    [Token(Token = "0x6008738")]
    [Address(RVA = "0x23BBDA0", Offset = "0x23BA7A0", VA = "0x1823BBDA0")]
    public bool IsValid(IKSolver solver, ref string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008738 token=0x6008738 RVA=0x23BBDA0");
    }

    [Token(Token = "0x6008739")]
    [Address(RVA = "0x23BC3C0", Offset = "0x23BADC0", VA = "0x1823BC3C0")]
    public void Initiate(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008739 token=0x6008739 RVA=0x23BC3C0");
    }

    [Token(Token = "0x600873A")]
    [Address(RVA = "0x23BCB70", Offset = "0x23BB570", VA = "0x1823BCB70")]
    public void ResetOffset(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600873A token=0x600873A RVA=0x23BCB70");
    }

    [Token(Token = "0x600873B")]
    [Address(RVA = "0x23BCD60", Offset = "0x23BB760", VA = "0x1823BCD60")]
    public void SetToTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600873B token=0x600873B RVA=0x23BCD60");
    }

    [Token(Token = "0x600873C")]
    [Address(RVA = "0x23BCF90", Offset = "0x23BB990", VA = "0x1823BCF90")]
    public void OnPreSolve(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600873C token=0x600873C RVA=0x23BCF90");
    }

    [Token(Token = "0x600873D")]
    [Address(RVA = "0x23BDBA0", Offset = "0x23BC5A0", VA = "0x1823BDBA0")]
    public void OnPostWrite()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600873D token=0x600873D RVA=0x23BDBA0");
    }

    [Token(Token = "0x600873E")]
    [Address(RVA = "0x23BDBF0", Offset = "0x23BC5F0", VA = "0x1823BDBF0")]
    private Quaternion GetPlaneRotation(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600873E token=0x600873E RVA=0x23BDBF0");
    }

    [Token(Token = "0x600873F")]
    [Address(RVA = "0x23BDF70", Offset = "0x23BC970", VA = "0x1823BDF70")]
    public void Update(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600873F token=0x600873F RVA=0x23BDF70");
    }

    [Token(Token = "0x6008740")]
    [Address(RVA = "0x23BE400", Offset = "0x23BCE00", VA = "0x1823BE400")]
    private Vector3 GetPosition(IKSolverFullBody solver, out Quaternion planeRotationOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008740 token=0x6008740 RVA=0x23BE400");
    }
}

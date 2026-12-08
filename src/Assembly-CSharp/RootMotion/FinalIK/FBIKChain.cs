// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x20014EF")]
public class FBIKChain
{
    [Serializable]
    [Token(Token = "0x20014F0")]
    public class ChildConstraint
    {
        [Token(Token = "0x4007F56")]
        [FieldOffset(Offset = "0x10")]
        public float pushElasticity;

        [Token(Token = "0x4007F57")]
        [FieldOffset(Offset = "0x14")]
        public float pullElasticity;

        [Token(Token = "0x4007F58")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        private Transform bone1;

        [Token(Token = "0x4007F59")]
        [FieldOffset(Offset = "0x20")]
        [SerializeField]
        private Transform bone2;

        [Token(Token = "0x4007F5A")]
        [FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private float nominalDistance__BackingField;

        [Token(Token = "0x4007F5B")]
        [FieldOffset(Offset = "0x2C")]
        [CompilerGenerated]
        private bool isRigid__BackingField;

        [Token(Token = "0x4007F5C")]
        [FieldOffset(Offset = "0x30")]
        private float crossFade;

        [Token(Token = "0x4007F5D")]
        [FieldOffset(Offset = "0x34")]
        private float inverseCrossFade;

        [Token(Token = "0x4007F5E")]
        [FieldOffset(Offset = "0x38")]
        private int chain1Index;

        [Token(Token = "0x4007F5F")]
        [FieldOffset(Offset = "0x3C")]
        private int chain2Index;

        [Token(Token = "0x170013CF")]
        public float nominalDistance
        {
            [Token(Token = "0x600871E")]
            [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600871E nativeRVA=0x8BCB50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.nominalDistance__BackingField;
            }
            [Token(Token = "0x600871F")]
            [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600871F nativeRVA=0x8BCB60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.nominalDistance__BackingField = value;
            }
        }

        [Token(Token = "0x170013D0")]
        public bool isRigid
        {
            [Token(Token = "0x6008720")]
            [Address(RVA = "0xDACED0", Offset = "0xDAB8D0", VA = "0x180DACED0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06008720 nativeRVA=0xDACED0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.isRigid__BackingField;
            }
            [Token(Token = "0x6008721")]
            [Address(RVA = "0xE2FEF0", Offset = "0xE2E8F0", VA = "0x180E2FEF0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06008721 nativeRVA=0xE2FEF0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.isRigid__BackingField = value;
            }
        }

        [Token(Token = "0x6008722")]
        [Address(RVA = "0x23B77F0", Offset = "0x23B61F0", VA = "0x1823B77F0")]
        public ChildConstraint(Transform bone1, Transform bone2, float pushElasticity = 0f, float pullElasticity = 0f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008722 token=0x6008722 RVA=0x23B77F0");
        }

        [Token(Token = "0x6008723")]
        [Address(RVA = "0x23B78B0", Offset = "0x23B62B0", VA = "0x1823B78B0")]
        public void Initiate(IKSolverFullBody solver)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008723 token=0x6008723 RVA=0x23B78B0");
        }

        [Token(Token = "0x6008724")]
        [Address(RVA = "0x23B7910", Offset = "0x23B6310", VA = "0x1823B7910")]
        public void OnPreSolve(IKSolverFullBody solver)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008724 token=0x6008724 RVA=0x23B7910");
        }

        [Token(Token = "0x6008725")]
        [Address(RVA = "0x23B7C50", Offset = "0x23B6650", VA = "0x1823B7C50")]
        public void Solve(IKSolverFullBody solver)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008725 token=0x6008725 RVA=0x23B7C50");
        }
    }

    [Serializable]
    [Token(Token = "0x20014F1")]
    public enum Smoothing
    {
        [Token(Token = "0x4007F61")]
        None,

        [Token(Token = "0x4007F62")]
        Exponential,

        [Token(Token = "0x4007F63")]
        Cubic,
    }

    [Token(Token = "0x4007F3F")]
    [FieldOffset(Offset = "0x10")]
    [Range(0f, 1f)]
    public float pin;

    [Token(Token = "0x4007F40")]
    [FieldOffset(Offset = "0x14")]
    [Range(0f, 1f)]
    public float pull;

    [Token(Token = "0x4007F41")]
    [FieldOffset(Offset = "0x18")]
    [Range(0f, 1f)]
    public float push;

    [Token(Token = "0x4007F42")]
    [FieldOffset(Offset = "0x1C")]
    [Range(-1f, 1f)]
    public float pushParent;

    [Token(Token = "0x4007F43")]
    [FieldOffset(Offset = "0x20")]
    [Range(0f, 1f)]
    public float reach;

    [Token(Token = "0x4007F44")]
    [FieldOffset(Offset = "0x24")]
    public Smoothing reachSmoothing;

    [Token(Token = "0x4007F45")]
    [FieldOffset(Offset = "0x28")]
    public Smoothing pushSmoothing;

    [Token(Token = "0x4007F46")]
    [FieldOffset(Offset = "0x30")]
    public IKSolver.Node[] nodes;

    [Token(Token = "0x4007F47")]
    [FieldOffset(Offset = "0x38")]
    public int[] children;

    [Token(Token = "0x4007F48")]
    [FieldOffset(Offset = "0x40")]
    public ChildConstraint[] childConstraints;

    [Token(Token = "0x4007F49")]
    [FieldOffset(Offset = "0x48")]
    public IKConstraintBend bendConstraint;

    [Token(Token = "0x4007F4A")]
    [FieldOffset(Offset = "0x50")]
    private float rootLength;

    [Token(Token = "0x4007F4B")]
    [FieldOffset(Offset = "0x54")]
    private bool initiated;

    [Token(Token = "0x4007F4C")]
    [FieldOffset(Offset = "0x58")]
    private float length;

    [Token(Token = "0x4007F4D")]
    [FieldOffset(Offset = "0x5C")]
    private float distance;

    [Token(Token = "0x4007F4E")]
    [FieldOffset(Offset = "0x60")]
    private IKSolver.Point p;

    [Token(Token = "0x4007F4F")]
    [FieldOffset(Offset = "0x68")]
    private float reachForce;

    [Token(Token = "0x4007F50")]
    [FieldOffset(Offset = "0x6C")]
    private float pullParentSum;

    [Token(Token = "0x4007F51")]
    [FieldOffset(Offset = "0x70")]
    private float[] crossFades;

    [Token(Token = "0x4007F52")]
    [FieldOffset(Offset = "0x78")]
    private float sqrMag1;

    [Token(Token = "0x4007F53")]
    [FieldOffset(Offset = "0x7C")]
    private float sqrMag2;

    [Token(Token = "0x4007F54")]
    [FieldOffset(Offset = "0x80")]
    private float sqrMagDif;

    [Token(Token = "0x4007F55")]
    private const float maxLimbLength = 0.99999f;

    [Token(Token = "0x600870A")]
    [Address(RVA = "0x23B3670", Offset = "0x23B2070", VA = "0x1823B3670")]
    public FBIKChain()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600870A token=0x600870A RVA=0x23B3670");
    }

    [Token(Token = "0x600870B")]
    [Address(RVA = "0x23B38D0", Offset = "0x23B22D0", VA = "0x1823B38D0")]
    public FBIKChain(float pin, float pull, params Transform[] nodeTransforms)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600870B token=0x600870B RVA=0x23B38D0");
    }

    [Token(Token = "0x600870C")]
    [Address(RVA = "0x23B3BC0", Offset = "0x23B25C0", VA = "0x1823B3BC0")]
    public void SetNodes(params Transform[] boneTransforms)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600870C token=0x600870C RVA=0x23B3BC0");
    }

    [Token(Token = "0x600870D")]
    [Address(RVA = "0x23B3E20", Offset = "0x23B2820", VA = "0x1823B3E20")]
    public int GetNodeIndex(Transform boneTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600870D token=0x600870D RVA=0x23B3E20");
    }

    [Token(Token = "0x600870E")]
    [Address(RVA = "0x23B3FC0", Offset = "0x23B29C0", VA = "0x1823B3FC0")]
    public bool IsValid(ref string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600870E token=0x600870E RVA=0x23B3FC0");
    }

    [Token(Token = "0x600870F")]
    [Address(RVA = "0x23B4190", Offset = "0x23B2B90", VA = "0x1823B4190")]
    public void Initiate(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600870F token=0x600870F RVA=0x23B4190");
    }

    [Token(Token = "0x6008710")]
    [Address(RVA = "0x23B4470", Offset = "0x23B2E70", VA = "0x1823B4470")]
    public void ReadPose(IKSolverFullBody solver, bool fullBody)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008710 token=0x6008710 RVA=0x23B4470");
    }

    [Token(Token = "0x6008711")]
    [Address(RVA = "0x23B4BC0", Offset = "0x23B35C0", VA = "0x1823B4BC0")]
    private void CalculateBoneLengths(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008711 token=0x6008711 RVA=0x23B4BC0");
    }

    [Token(Token = "0x6008712")]
    [Address(RVA = "0x23B53E0", Offset = "0x23B3DE0", VA = "0x1823B53E0")]
    public void Reach(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008712 token=0x6008712 RVA=0x23B53E0");
    }

    [Token(Token = "0x6008713")]
    [Address(RVA = "0x23B57B0", Offset = "0x23B41B0", VA = "0x1823B57B0")]
    public Vector3 Push(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008713 token=0x6008713 RVA=0x23B57B0");
    }

    [Token(Token = "0x6008714")]
    [Address(RVA = "0x23B5C10", Offset = "0x23B4610", VA = "0x1823B5C10")]
    public void SolveTrigonometric(IKSolverFullBody solver, bool calculateBendDirection = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008714 token=0x6008714 RVA=0x23B5C10");
    }

    [Token(Token = "0x6008715")]
    [Address(RVA = "0x23B5FC0", Offset = "0x23B49C0", VA = "0x1823B5FC0")]
    public void Stage1(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008715 token=0x6008715 RVA=0x23B5FC0");
    }

    [Token(Token = "0x6008716")]
    [Address(RVA = "0x23B6490", Offset = "0x23B4E90", VA = "0x1823B6490")]
    public void Stage2(IKSolverFullBody solver, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008716 token=0x6008716 RVA=0x23B6490");
    }

    [Token(Token = "0x6008717")]
    [Address(RVA = "0x23B6610", Offset = "0x23B5010", VA = "0x1823B6610")]
    public void SolveConstraintSystems(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008717 token=0x6008717 RVA=0x23B6610");
    }

    [Token(Token = "0x6008718")]
    [Address(RVA = "0x23B6930", Offset = "0x23B5330", VA = "0x1823B6930")]
    private Vector3 SolveFABRIKJoint(Vector3 pos1, Vector3 pos2, float length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008718 token=0x6008718 RVA=0x23B6930");
    }

    [Token(Token = "0x6008719")]
    [Address(RVA = "0x23B6A70", Offset = "0x23B5470", VA = "0x1823B6A70")]
    protected Vector3 GetDirToBendPoint(Vector3 direction, Vector3 bendDirection, float directionMagnitude)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008719 token=0x6008719 RVA=0x23B6A70");
    }

    [Token(Token = "0x600871A")]
    [Address(RVA = "0x23B6CF0", Offset = "0x23B56F0", VA = "0x1823B6CF0")]
    private void SolveChildConstraints(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600871A token=0x600871A RVA=0x23B6CF0");
    }

    [Token(Token = "0x600871B")]
    [Address(RVA = "0x23B70D0", Offset = "0x23B5AD0", VA = "0x1823B70D0")]
    private void SolveLinearConstraint(IKSolver.Node node1, IKSolver.Node node2, float crossFade, float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600871B token=0x600871B RVA=0x23B70D0");
    }

    [Token(Token = "0x600871C")]
    [Address(RVA = "0x23B72D0", Offset = "0x23B5CD0", VA = "0x1823B72D0")]
    public void ForwardReach(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600871C token=0x600871C RVA=0x23B72D0");
    }

    [Token(Token = "0x600871D")]
    [Address(RVA = "0x23B7510", Offset = "0x23B5F10", VA = "0x1823B7510")]
    private void BackwardReach(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600871D token=0x600871D RVA=0x23B7510");
    }
}

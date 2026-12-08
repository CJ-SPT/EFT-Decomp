// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x2001508")]
public class IKSolverHeuristic : IKSolver
{
    [Token(Token = "0x4008020")]
    [FieldOffset(Offset = "0x58")]
    public Transform target;

    [Token(Token = "0x4008021")]
    [FieldOffset(Offset = "0x60")]
    public float tolerance;

    [Token(Token = "0x4008022")]
    [FieldOffset(Offset = "0x64")]
    public int maxIterations;

    [Token(Token = "0x4008023")]
    [FieldOffset(Offset = "0x68")]
    public bool useRotationLimits;

    [Token(Token = "0x4008024")]
    [FieldOffset(Offset = "0x69")]
    public bool XY;

    [Token(Token = "0x4008025")]
    [FieldOffset(Offset = "0x70")]
    public Bone[] bones;

    [Token(Token = "0x4008026")]
    [FieldOffset(Offset = "0x78")]
    protected Vector3 lastLocalDirection;

    [Token(Token = "0x4008027")]
    [FieldOffset(Offset = "0x84")]
    protected float chainLength;

    [Token(Token = "0x170013F0")]
    protected virtual int minBones
    {
        [Token(Token = "0x6008832")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "12")]
        get
        {
            // Reimplemented token=0x06008832 nativeRVA=0x90B070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 2;
        }
    }

    [Token(Token = "0x170013F1")]
    protected virtual bool boneLengthCanBeZero
    {
        [Token(Token = "0x6008833")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "13")]
        get
        {
            // Reimplemented token=0x06008833 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170013F2")]
    protected virtual bool allowCommonParent
    {
        [Token(Token = "0x6008834")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "14")]
        get
        {
            // Reimplemented token=0x06008834 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170013F3")]
    protected virtual Vector3 localDirection
    {
        [Token(Token = "0x6008838")]
        [Address(RVA = "0x23DFAF0", Offset = "0x23DE4F0", VA = "0x1823DFAF0", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008838 token=0x6008838 RVA=0x23DFAF0"); }
    }

    [Token(Token = "0x170013F4")]
    protected float positionOffset
    {
        [Token(Token = "0x6008839")]
        [Address(RVA = "0x23DFDC0", Offset = "0x23DE7C0", VA = "0x1823DFDC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008839 token=0x6008839 RVA=0x23DFDC0"); }
    }

    [Token(Token = "0x600882B")]
    [Address(RVA = "0x23DDE90", Offset = "0x23DC890", VA = "0x1823DDE90")]
    public bool SetChain(Transform[] hierarchy, Transform root)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600882B token=0x600882B RVA=0x23DDE90");
    }

    [Token(Token = "0x600882C")]
    [Address(RVA = "0x23DE090", Offset = "0x23DCA90", VA = "0x1823DE090")]
    public void AddBone(Transform bone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600882C token=0x600882C RVA=0x23DE090");
    }

    [Token(Token = "0x600882D")]
    [Address(RVA = "0x23DE270", Offset = "0x23DCC70", VA = "0x1823DE270", Slot = "9")]
    public override void StoreDefaultLocalState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600882D token=0x600882D RVA=0x23DE270");
    }

    [Token(Token = "0x600882E")]
    [Address(RVA = "0x23DE460", Offset = "0x23DCE60", VA = "0x1823DE460", Slot = "8")]
    public override void FixTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600882E token=0x600882E RVA=0x23DE460");
    }

    [Token(Token = "0x600882F")]
    [Address(RVA = "0x23DE860", Offset = "0x23DD260", VA = "0x1823DE860", Slot = "4")]
    public override bool IsValid(ref string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600882F token=0x600882F RVA=0x23DE860");
    }

    [Token(Token = "0x6008830")]
    [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "6")]
    public override Point[] GetPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008830 token=0x6008830 RVA=0x6F3AD0");
    }

    [Token(Token = "0x6008831")]
    [Address(RVA = "0x23DEFC0", Offset = "0x23DD9C0", VA = "0x1823DEFC0", Slot = "7")]
    public override Point GetPoint(Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008831 token=0x6008831 RVA=0x23DEFC0");
    }

    [Token(Token = "0x6008835")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    protected override void OnInitiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008835 token=0x6008835 RVA=0x6C2000");
    }

    [Token(Token = "0x6008836")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    protected override void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008836 token=0x6008836 RVA=0x6C2000");
    }

    [Token(Token = "0x6008837")]
    [Address(RVA = "0x23DF170", Offset = "0x23DDB70", VA = "0x1823DF170")]
    protected void InitiateBones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008837 token=0x6008837 RVA=0x23DF170");
    }

    [Token(Token = "0x600883A")]
    [Address(RVA = "0x23DFE30", Offset = "0x23DE830", VA = "0x1823DFE30")]
    protected Vector3 GetSingularityOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600883A token=0x600883A RVA=0x23DFE30");
    }

    [Token(Token = "0x600883B")]
    [Address(RVA = "0x23E03A0", Offset = "0x23DEDA0", VA = "0x1823E03A0")]
    private bool SingularityDetected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600883B token=0x600883B RVA=0x23E03A0");
    }

    [Token(Token = "0x600883C")]
    [Address(RVA = "0x23E08A0", Offset = "0x23DF2A0", VA = "0x1823E08A0")]
    public IKSolverHeuristic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600883C token=0x600883C RVA=0x23E08A0");
    }
}

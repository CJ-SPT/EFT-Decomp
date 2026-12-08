// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x2001509")]
public class IKSolverLimb : IKSolverTrigonometric
{
    [Serializable]
    [Token(Token = "0x200150A")]
    public enum BendModifier
    {
        [Token(Token = "0x4008039")]
        Animation,

        [Token(Token = "0x400803A")]
        Target,

        [Token(Token = "0x400803B")]
        Parent,

        [Token(Token = "0x400803C")]
        Arm,

        [Token(Token = "0x400803D")]
        Goal,

        [Token(Token = "0x400803E")]
        Custom,
    }

    [Serializable]
    [Token(Token = "0x200150B")]
    public struct AxisDirection
    {
        [Token(Token = "0x400803F")]
        [FieldOffset(Offset = "0x0")]
        public Vector3 direction;

        [Token(Token = "0x4008040")]
        [FieldOffset(Offset = "0xC")]
        public Vector3 axis;

        [Token(Token = "0x4008041")]
        [FieldOffset(Offset = "0x18")]
        public float dot;

        [Token(Token = "0x6008849")]
        [Address(RVA = "0x23E4300", Offset = "0x23E2D00", VA = "0x1823E4300")]
        public AxisDirection(Vector3 direction, Vector3 axis)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008849 token=0x6008849 RVA=0x23E4300");
        }
    }

    [Token(Token = "0x4008028")]
    [FieldOffset(Offset = "0xA8")]
    public AvatarIKGoal goal;

    [Token(Token = "0x4008029")]
    [FieldOffset(Offset = "0xAC")]
    public BendModifier bendModifier;

    [Token(Token = "0x400802A")]
    [FieldOffset(Offset = "0xB0")]
    [Range(0f, 1f)]
    public float maintainRotationWeight;

    [Token(Token = "0x400802B")]
    [FieldOffset(Offset = "0xB4")]
    [Range(0f, 1f)]
    public float bendModifierWeight;

    [Token(Token = "0x400802C")]
    [FieldOffset(Offset = "0xB8")]
    public Transform bendGoal;

    [Token(Token = "0x400802D")]
    [FieldOffset(Offset = "0xC0")]
    private bool maintainBendFor1Frame;

    [Token(Token = "0x400802E")]
    [FieldOffset(Offset = "0xC1")]
    private bool maintainRotationFor1Frame;

    [Token(Token = "0x400802F")]
    [FieldOffset(Offset = "0xC4")]
    private Quaternion defaultRootRotation;

    [Token(Token = "0x4008030")]
    [FieldOffset(Offset = "0xD4")]
    private Quaternion parentDefaultRotation;

    [Token(Token = "0x4008031")]
    [FieldOffset(Offset = "0xE4")]
    private Quaternion bone3RotationBeforeSolve;

    [Token(Token = "0x4008032")]
    [FieldOffset(Offset = "0xF4")]
    private Quaternion maintainRotation;

    [Token(Token = "0x4008033")]
    [FieldOffset(Offset = "0x104")]
    private Quaternion bone3DefaultRotation;

    [Token(Token = "0x4008034")]
    [FieldOffset(Offset = "0x114")]
    private Vector3 _bendNormal;

    [Token(Token = "0x4008035")]
    [FieldOffset(Offset = "0x120")]
    private Vector3 animationNormal;

    [Token(Token = "0x4008036")]
    [FieldOffset(Offset = "0x130")]
    private AxisDirection[] axisDirectionsLeft;

    [Token(Token = "0x4008037")]
    [FieldOffset(Offset = "0x138")]
    private AxisDirection[] axisDirectionsRight;

    [Token(Token = "0x170013F5")]
    private AxisDirection[] axisDirections
    {
        [Token(Token = "0x6008844")]
        [Address(RVA = "0x23E1A70", Offset = "0x23E0470", VA = "0x1823E1A70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008844 token=0x6008844 RVA=0x23E1A70"); }
    }

    [Token(Token = "0x600883D")]
    [Address(RVA = "0x23E0950", Offset = "0x23DF350", VA = "0x1823E0950")]
    public void MaintainRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600883D token=0x600883D RVA=0x23E0950");
    }

    [Token(Token = "0x600883E")]
    [Address(RVA = "0x23E0A40", Offset = "0x23DF440", VA = "0x1823E0A40")]
    public void MaintainBend()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600883E token=0x600883E RVA=0x23E0A40");
    }

    [Token(Token = "0x600883F")]
    [Address(RVA = "0x23E0A90", Offset = "0x23DF490", VA = "0x1823E0A90", Slot = "13")]
    protected override void OnInitiateVirtual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600883F token=0x600883F RVA=0x23E0A90");
    }

    [Token(Token = "0x6008840")]
    [Address(RVA = "0x23E1440", Offset = "0x23DFE40", VA = "0x1823E1440", Slot = "14")]
    protected override void OnUpdateVirtual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008840 token=0x6008840 RVA=0x23E1440");
    }

    [Token(Token = "0x6008841")]
    [Address(RVA = "0x23E15E0", Offset = "0x23DFFE0", VA = "0x1823E15E0", Slot = "15")]
    protected override void OnPostSolveVirtual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008841 token=0x6008841 RVA=0x23E15E0");
    }

    [Token(Token = "0x6008842")]
    [Address(RVA = "0x23E1820", Offset = "0x23E0220", VA = "0x1823E1820")]
    public IKSolverLimb()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008842 token=0x6008842 RVA=0x23E1820");
    }

    [Token(Token = "0x6008843")]
    [Address(RVA = "0x23E1940", Offset = "0x23E0340", VA = "0x1823E1940")]
    public IKSolverLimb(AvatarIKGoal goal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008843 token=0x6008843 RVA=0x23E1940");
    }

    [Token(Token = "0x6008845")]
    [Address(RVA = "0x23E1A90", Offset = "0x23E0490", VA = "0x1823E1A90")]
    private void StoreAxisDirections(ref AxisDirection[] axisDirections)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008845 token=0x6008845 RVA=0x23E1A90");
    }

    [Token(Token = "0x6008846")]
    [Address(RVA = "0x23E2030", Offset = "0x23E0A30", VA = "0x1823E2030")]
    private Vector3 GetModifiedBendNormal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008846 token=0x6008846 RVA=0x23E2030");
    }

    [Token(Token = "0x6008847")]
    [Address(RVA = "0x23E37E0", Offset = "0x23E21E0", VA = "0x1823E37E0")]
    public void PrepareParallelSolve(out Vector3 effectiveBendNormal, out Quaternion maintainRotationReference)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008847 token=0x6008847 RVA=0x23E37E0");
    }

    [Token(Token = "0x6008848")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public override void SetBendGoalPosition(Vector3 goalPosition, float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008848 token=0x6008848 RVA=0x6C2000");
    }
}

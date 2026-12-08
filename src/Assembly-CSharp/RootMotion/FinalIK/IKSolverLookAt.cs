// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x200150C")]
public class IKSolverLookAt : IKSolver
{
    [Serializable]
    [Token(Token = "0x200150D")]
    public class LookAtBone : Bone
    {
        [Token(Token = "0x170013FC")]
        public Vector3 forward
        {
            [Token(Token = "0x6008868")]
            [Address(RVA = "0x23E8230", Offset = "0x23E6C30", VA = "0x1823E8230")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008868 token=0x6008868 RVA=0x23E8230"); }
        }

        [Token(Token = "0x6008864")]
        [Address(RVA = "0x23E7B80", Offset = "0x23E6580", VA = "0x1823E7B80")]
        public LookAtBone()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008864 token=0x6008864 RVA=0x23E7B80");
        }

        [Token(Token = "0x6008865")]
        [Address(RVA = "0x23E7B90", Offset = "0x23E6590", VA = "0x1823E7B90")]
        public LookAtBone(Transform transform)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008865 token=0x6008865 RVA=0x23E7B90");
        }

        [Token(Token = "0x6008866")]
        [Address(RVA = "0x23E7C00", Offset = "0x23E6600", VA = "0x1823E7C00")]
        public void Initiate(Transform root)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008866 token=0x6008866 RVA=0x23E7C00");
        }

        [Token(Token = "0x6008867")]
        [Address(RVA = "0x23E7E40", Offset = "0x23E6840", VA = "0x1823E7E40")]
        public void LookAt(Vector3 direction, float weight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008867 token=0x6008867 RVA=0x23E7E40");
        }
    }

    [Token(Token = "0x4008042")]
    [FieldOffset(Offset = "0x58")]
    public Transform target;

    [Token(Token = "0x4008043")]
    [FieldOffset(Offset = "0x60")]
    public LookAtBone[] spine;

    [Token(Token = "0x4008044")]
    [FieldOffset(Offset = "0x68")]
    public LookAtBone head;

    [Token(Token = "0x4008045")]
    [FieldOffset(Offset = "0x70")]
    public LookAtBone[] eyes;

    [Token(Token = "0x4008046")]
    [FieldOffset(Offset = "0x78")]
    [Range(0f, 1f)]
    public float bodyWeight;

    [Token(Token = "0x4008047")]
    [FieldOffset(Offset = "0x7C")]
    [Range(0f, 1f)]
    public float headWeight;

    [Token(Token = "0x4008048")]
    [FieldOffset(Offset = "0x80")]
    [Range(0f, 1f)]
    public float eyesWeight;

    [Token(Token = "0x4008049")]
    [FieldOffset(Offset = "0x84")]
    [Range(0f, 1f)]
    public float clampWeight;

    [Token(Token = "0x400804A")]
    [FieldOffset(Offset = "0x88")]
    [Range(0f, 1f)]
    public float clampWeightHead;

    [Token(Token = "0x400804B")]
    [FieldOffset(Offset = "0x8C")]
    [Range(0f, 1f)]
    public float clampWeightEyes;

    [Token(Token = "0x400804C")]
    [FieldOffset(Offset = "0x90")]
    [Range(0f, 2f)]
    public int clampSmoothing;

    [Token(Token = "0x400804D")]
    [FieldOffset(Offset = "0x98")]
    public AnimationCurve spineWeightCurve;

    [Token(Token = "0x400804E")]
    [FieldOffset(Offset = "0xA0")]
    private Vector3[] spineForwards;

    [Token(Token = "0x400804F")]
    [FieldOffset(Offset = "0xA8")]
    private Vector3[] headForwards;

    [Token(Token = "0x4008050")]
    [FieldOffset(Offset = "0xB0")]
    private Vector3[] eyeForward;

    [Token(Token = "0x170013F6")]
    private bool spineIsValid
    {
        [Token(Token = "0x6008858")]
        [Address(RVA = "0x23E6120", Offset = "0x23E4B20", VA = "0x1823E6120")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008858 token=0x6008858 RVA=0x23E6120"); }
    }

    [Token(Token = "0x170013F7")]
    private bool spineIsEmpty
    {
        [Token(Token = "0x6008859")]
        [Address(RVA = "0x23E6280", Offset = "0x23E4C80", VA = "0x1823E6280")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008859 token=0x6008859 RVA=0x23E6280"); }
    }

    [Token(Token = "0x170013F8")]
    private bool headIsValid
    {
        [Token(Token = "0x600885B")]
        [Address(RVA = "0x23E65D0", Offset = "0x23E4FD0", VA = "0x1823E65D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600885B token=0x600885B RVA=0x23E65D0"); }
    }

    [Token(Token = "0x170013F9")]
    private bool headIsEmpty
    {
        [Token(Token = "0x600885C")]
        [Address(RVA = "0x23E65E0", Offset = "0x23E4FE0", VA = "0x1823E65E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600885C token=0x600885C RVA=0x23E65E0"); }
    }

    [Token(Token = "0x170013FA")]
    private bool eyesIsValid
    {
        [Token(Token = "0x600885E")]
        [Address(RVA = "0x23E6B90", Offset = "0x23E5590", VA = "0x1823E6B90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600885E token=0x600885E RVA=0x23E6B90"); }
    }

    [Token(Token = "0x170013FB")]
    private bool eyesIsEmpty
    {
        [Token(Token = "0x600885F")]
        [Address(RVA = "0x23E6CF0", Offset = "0x23E56F0", VA = "0x1823E6CF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600885F token=0x600885F RVA=0x23E6CF0"); }
    }

    [Token(Token = "0x600884A")]
    [Address(RVA = "0x205BE50", Offset = "0x205A850", VA = "0x18205BE50")]
    public void SetLookAtWeight(float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600884A token=0x600884A RVA=0x205BE50");
    }

    [Token(Token = "0x600884B")]
    [Address(RVA = "0x23E4360", Offset = "0x23E2D60", VA = "0x1823E4360")]
    public void SetLookAtWeight(float weight, float bodyWeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600884B token=0x600884B RVA=0x23E4360");
    }

    [Token(Token = "0x600884C")]
    [Address(RVA = "0x23E43A0", Offset = "0x23E2DA0", VA = "0x1823E43A0")]
    public void SetLookAtWeight(float weight, float bodyWeight, float headWeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600884C token=0x600884C RVA=0x23E43A0");
    }

    [Token(Token = "0x600884D")]
    [Address(RVA = "0x23E43F0", Offset = "0x23E2DF0", VA = "0x1823E43F0")]
    public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600884D token=0x600884D RVA=0x23E43F0");
    }

    [Token(Token = "0x600884E")]
    [Address(RVA = "0x23E4470", Offset = "0x23E2E70", VA = "0x1823E4470")]
    public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600884E token=0x600884E RVA=0x23E4470");
    }

    [Token(Token = "0x600884F")]
    [Address(RVA = "0x23E4510", Offset = "0x23E2F10", VA = "0x1823E4510")]
    public void SetLookAtWeight(
        float weight,
        float bodyWeight = 0f,
        float headWeight = 1f,
        float eyesWeight = 0.5f,
        float clampWeight = 0.5f,
        float clampWeightHead = 0.5f,
        float clampWeightEyes = 0.3f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600884F token=0x600884F RVA=0x23E4510");
    }

    [Token(Token = "0x6008850")]
    [Address(RVA = "0x23E45E0", Offset = "0x23E2FE0", VA = "0x1823E45E0", Slot = "9")]
    public override void StoreDefaultLocalState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008850 token=0x6008850 RVA=0x23E45E0");
    }

    [Token(Token = "0x6008851")]
    [Address(RVA = "0x23E47C0", Offset = "0x23E31C0", VA = "0x1823E47C0", Slot = "8")]
    public override void FixTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008851 token=0x6008851 RVA=0x23E47C0");
    }

    [Token(Token = "0x6008852")]
    [Address(RVA = "0x23E49B0", Offset = "0x23E33B0", VA = "0x1823E49B0", Slot = "4")]
    public override bool IsValid(ref string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008852 token=0x6008852 RVA=0x23E49B0");
    }

    [Token(Token = "0x6008853")]
    [Address(RVA = "0x23E4F30", Offset = "0x23E3930", VA = "0x1823E4F30", Slot = "6")]
    public override Point[] GetPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008853 token=0x6008853 RVA=0x23E4F30");
    }

    [Token(Token = "0x6008854")]
    [Address(RVA = "0x23E5380", Offset = "0x23E3D80", VA = "0x1823E5380", Slot = "7")]
    public override Point GetPoint(Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008854 token=0x6008854 RVA=0x23E5380");
    }

    [Token(Token = "0x6008855")]
    [Address(RVA = "0x23E5720", Offset = "0x23E4120", VA = "0x1823E5720")]
    public bool SetChain(Transform[] spine, Transform head, Transform[] eyes, Transform root)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008855 token=0x6008855 RVA=0x23E5720");
    }

    [Token(Token = "0x6008856")]
    [Address(RVA = "0x23E5820", Offset = "0x23E4220", VA = "0x1823E5820", Slot = "10")]
    protected override void OnInitiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008856 token=0x6008856 RVA=0x23E5820");
    }

    [Token(Token = "0x6008857")]
    [Address(RVA = "0x23E5F40", Offset = "0x23E4940", VA = "0x1823E5F40", Slot = "11")]
    protected override void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008857 token=0x6008857 RVA=0x23E5F40");
    }

    [Token(Token = "0x600885A")]
    [Address(RVA = "0x23E62A0", Offset = "0x23E4CA0", VA = "0x1823E62A0")]
    private void SolveSpine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600885A token=0x600885A RVA=0x23E62A0");
    }

    [Token(Token = "0x600885D")]
    [Address(RVA = "0x23E66C0", Offset = "0x23E50C0", VA = "0x1823E66C0")]
    private void SolveHead()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600885D token=0x600885D RVA=0x23E66C0");
    }

    [Token(Token = "0x6008860")]
    [Address(RVA = "0x23E6D10", Offset = "0x23E5710", VA = "0x1823E6D10")]
    private void SolveEyes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008860 token=0x6008860 RVA=0x23E6D10");
    }

    [Token(Token = "0x6008861")]
    [Address(RVA = "0x23E7110", Offset = "0x23E5B10", VA = "0x1823E7110")]
    private Vector3[] GetForwards(ref Vector3[] forwards, Vector3 baseForward, Vector3 targetForward, int bones, float clamp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008861 token=0x6008861 RVA=0x23E7110");
    }

    [Token(Token = "0x6008862")]
    [Address(RVA = "0x23E7520", Offset = "0x23E5F20", VA = "0x1823E7520")]
    private void SetBones(Transform[] array, ref LookAtBone[] bones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008862 token=0x6008862 RVA=0x23E7520");
    }

    [Token(Token = "0x6008863")]
    [Address(RVA = "0x23E7740", Offset = "0x23E6140", VA = "0x1823E7740")]
    public IKSolverLookAt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008863 token=0x6008863 RVA=0x23E7740");
    }
}

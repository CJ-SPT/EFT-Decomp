// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x200150E")]
public class IKSolverTrigonometric : IKSolver
{
    [Serializable]
    [Token(Token = "0x200150F")]
    public class TrigonometricBone : Bone
    {
        [Token(Token = "0x400805A")]
        [FieldOffset(Offset = "0x80")]
        private Quaternion targetToLocalSpace;

        [Token(Token = "0x400805B")]
        [FieldOffset(Offset = "0x90")]
        private Vector3 defaultLocalBendNormal;

        [Token(Token = "0x170013FE")]
        public Quaternion TargetToLocalSpace
        {
            [Token(Token = "0x6008884")]
            [Address(RVA = "0x23EDB30", Offset = "0x23EC530", VA = "0x1823EDB30")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008884 token=0x6008884 RVA=0x23EDB30"); }
        }

        [Token(Token = "0x170013FF")]
        public Vector3 DefaultLocalBendNormal
        {
            [Token(Token = "0x6008885")]
            [Address(RVA = "0x1AB2430", Offset = "0x1AB0E30", VA = "0x181AB2430")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008885 token=0x6008885 RVA=0x1AB2430"); }
        }

        [Token(Token = "0x6008886")]
        [Address(RVA = "0x23EDB40", Offset = "0x23EC540", VA = "0x1823EDB40")]
        public void Initiate(Vector3 childPosition, Vector3 bendNormal)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008886 token=0x6008886 RVA=0x23EDB40");
        }

        [Token(Token = "0x6008887")]
        [Address(RVA = "0x23EE060", Offset = "0x23ECA60", VA = "0x1823EE060")]
        public Quaternion GetRotation(Vector3 direction, Vector3 bendNormal)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008887 token=0x6008887 RVA=0x23EE060");
        }

        [Token(Token = "0x6008888")]
        [Address(RVA = "0x23EE280", Offset = "0x23ECC80", VA = "0x1823EE280")]
        public Vector3 GetBendNormalFromCurrentRotation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008888 token=0x6008888 RVA=0x23EE280");
        }

        [Token(Token = "0x6008889")]
        [Address(RVA = "0x23E7B80", Offset = "0x23E6580", VA = "0x1823E7B80")]
        public TrigonometricBone()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008889 token=0x6008889 RVA=0x23E7B80");
        }
    }

    [Token(Token = "0x4008051")]
    [FieldOffset(Offset = "0x58")]
    public Transform target;

    [Token(Token = "0x4008052")]
    [FieldOffset(Offset = "0x60")]
    [Range(0f, 1f)]
    public float IKRotationWeight;

    [Token(Token = "0x4008053")]
    [FieldOffset(Offset = "0x64")]
    public Quaternion IKRotation;

    [Token(Token = "0x4008054")]
    [FieldOffset(Offset = "0x74")]
    public Vector3 bendNormal;

    [Token(Token = "0x4008055")]
    [FieldOffset(Offset = "0x80")]
    public TrigonometricBone bone1;

    [Token(Token = "0x4008056")]
    [FieldOffset(Offset = "0x88")]
    public TrigonometricBone bone2;

    [Token(Token = "0x4008057")]
    [FieldOffset(Offset = "0x90")]
    public TrigonometricBone bone3;

    [Token(Token = "0x4008058")]
    [FieldOffset(Offset = "0x98")]
    protected Vector3 weightIKPosition;

    [Token(Token = "0x4008059")]
    [FieldOffset(Offset = "0xA4")]
    protected bool directHierarchy;

    [Token(Token = "0x170013FD")]
    public bool DirectHierarchy
    {
        [Token(Token = "0x6008881")]
        [Address(RVA = "0xA8CCF0", Offset = "0xA8B6F0", VA = "0x180A8CCF0")]
        get
        {
            // Reimplemented token=0x06008881 nativeRVA=0xA8CCF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.directHierarchy;
        }
    }

    [Token(Token = "0x6008869")]
    [Address(RVA = "0x23E84E0", Offset = "0x23E6EE0", VA = "0x1823E84E0", Slot = "12")]
    public virtual void SetBendGoalPosition(Vector3 goalPosition, float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008869 token=0x6008869 RVA=0x23E84E0");
    }

    [Token(Token = "0x600886A")]
    [Address(RVA = "0x23E88A0", Offset = "0x23E72A0", VA = "0x1823E88A0")]
    public void SetBendGoalPosition(Vector3 goalPosition, Vector3 ikPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600886A token=0x600886A RVA=0x23E88A0");
    }

    [Token(Token = "0x600886B")]
    [Address(RVA = "0x23E8BC0", Offset = "0x23E75C0", VA = "0x1823E8BC0")]
    public void SetBendPlaneToCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600886B token=0x600886B RVA=0x23E8BC0");
    }

    [Token(Token = "0x600886C")]
    [Address(RVA = "0x23E8FD0", Offset = "0x23E79D0", VA = "0x1823E8FD0")]
    public void SetIKRotation(Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600886C token=0x600886C RVA=0x23E8FD0");
    }

    [Token(Token = "0x600886D")]
    [Address(RVA = "0x205D8E0", Offset = "0x205C2E0", VA = "0x18205D8E0")]
    public void SetIKRotationWeight(float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600886D token=0x600886D RVA=0x205D8E0");
    }

    [Token(Token = "0x600886E")]
    [Address(RVA = "0x23E8FE0", Offset = "0x23E79E0", VA = "0x1823E8FE0")]
    public Quaternion GetIKRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600886E token=0x600886E RVA=0x23E8FE0");
    }

    [Token(Token = "0x600886F")]
    [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
    public float GetIKRotationWeight()
    {
        // Reimplemented token=0x0600886F nativeRVA=0xBE6AA0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.IKRotationWeight;
    }

    [Token(Token = "0x6008870")]
    [Address(RVA = "0x23E8FF0", Offset = "0x23E79F0", VA = "0x1823E8FF0", Slot = "6")]
    public override Point[] GetPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008870 token=0x6008870 RVA=0x23E8FF0");
    }

    [Token(Token = "0x6008871")]
    [Address(RVA = "0x23E9120", Offset = "0x23E7B20", VA = "0x1823E9120", Slot = "7")]
    public override Point GetPoint(Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008871 token=0x6008871 RVA=0x23E9120");
    }

    [Token(Token = "0x6008872")]
    [Address(RVA = "0x23E9470", Offset = "0x23E7E70", VA = "0x1823E9470", Slot = "9")]
    public override void StoreDefaultLocalState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008872 token=0x6008872 RVA=0x23E9470");
    }

    [Token(Token = "0x6008873")]
    [Address(RVA = "0x23E94C0", Offset = "0x23E7EC0", VA = "0x1823E94C0", Slot = "8")]
    public override void FixTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008873 token=0x6008873 RVA=0x23E94C0");
    }

    [Token(Token = "0x6008874")]
    [Address(RVA = "0x23E9510", Offset = "0x23E7F10", VA = "0x1823E9510", Slot = "4")]
    public override bool IsValid(ref string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008874 token=0x6008874 RVA=0x23E9510");
    }

    [Token(Token = "0x6008875")]
    [Address(RVA = "0x23E9BB0", Offset = "0x23E85B0", VA = "0x1823E9BB0")]
    public bool SetChain(Transform bone1, Transform bone2, Transform bone3, Transform root)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008875 token=0x6008875 RVA=0x23E9BB0");
    }

    [Token(Token = "0x6008876")]
    [Address(RVA = "0x23E9D10", Offset = "0x23E8710", VA = "0x1823E9D10")]
    public static void Solve(Transform bone1, Transform bone2, Transform bone3, Vector3 targetPosition, Vector3 bendNormal, float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008876 token=0x6008876 RVA=0x23E9D10");
    }

    [Token(Token = "0x6008877")]
    [Address(RVA = "0x23EABD0", Offset = "0x23E95D0", VA = "0x1823EABD0")]
    public static void SolveVirtual(
        Bone[] bones,
        int first,
        int second,
        int third,
        Vector3 targetPosition,
        Vector3 bendNormal,
        float weight
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008877 token=0x6008877 RVA=0x23EABD0");
    }

    [Token(Token = "0x6008878")]
    [Address(RVA = "0x23EB200", Offset = "0x23E9C00", VA = "0x1823EB200")]
    public static void SolveVirtualPositions(Bone bone1, Bone bone2, Bone bone3, Vector3 targetPosition, Vector3 bendNormal, float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008878 token=0x6008878 RVA=0x23EB200");
    }

    [Token(Token = "0x6008879")]
    [Address(RVA = "0x23EB720", Offset = "0x23EA120", VA = "0x1823EB720")]
    private static Vector3 GetDirectionToBendPoint(
        Vector3 direction,
        float directionMag,
        Vector3 bendDirection,
        float sqrMag1,
        float sqrMag2
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008879 token=0x6008879 RVA=0x23EB720");
    }

    [Token(Token = "0x600887A")]
    [Address(RVA = "0x23EB9A0", Offset = "0x23EA3A0", VA = "0x1823EB9A0", Slot = "10")]
    protected override void OnInitiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600887A token=0x600887A RVA=0x23EB9A0");
    }

    [Token(Token = "0x600887B")]
    [Address(RVA = "0x23EBC30", Offset = "0x23EA630", VA = "0x1823EBC30")]
    private bool IsDirectHierarchy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600887B token=0x600887B RVA=0x23EBC30");
    }

    [Token(Token = "0x600887C")]
    [Address(RVA = "0x23EBEA0", Offset = "0x23EA8A0", VA = "0x1823EBEA0")]
    private void InitiateBones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600887C token=0x600887C RVA=0x23EBEA0");
    }

    [Token(Token = "0x600887D")]
    [Address(RVA = "0x23EC0D0", Offset = "0x23EAAD0", VA = "0x1823EC0D0", Slot = "11")]
    protected override void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600887D token=0x600887D RVA=0x23EC0D0");
    }

    [Token(Token = "0x600887E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    protected virtual void OnInitiateVirtual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600887E token=0x600887E RVA=0x6C2000");
    }

    [Token(Token = "0x600887F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    protected virtual void OnUpdateVirtual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600887F token=0x600887F RVA=0x6C2000");
    }

    [Token(Token = "0x6008880")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "15")]
    protected virtual void OnPostSolveVirtual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008880 token=0x6008880 RVA=0x6C2000");
    }

    [Token(Token = "0x6008882")]
    [Address(RVA = "0x23ED4E0", Offset = "0x23EBEE0", VA = "0x1823ED4E0")]
    protected Vector3 GetBendDirection(Vector3 IKPosition, Vector3 bendNormal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008882 token=0x6008882 RVA=0x23ED4E0");
    }

    [Token(Token = "0x6008883")]
    [Address(RVA = "0x23ED940", Offset = "0x23EC340", VA = "0x1823ED940")]
    public IKSolverTrigonometric()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008883 token=0x6008883 RVA=0x23ED940");
    }
}

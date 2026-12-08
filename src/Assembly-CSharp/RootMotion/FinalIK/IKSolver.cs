// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x20014FA")]
public abstract class IKSolver
{
    [Serializable]
    [Token(Token = "0x20014FB")]
    public class Point
    {
        [Token(Token = "0x4007FD5")]
        [FieldOffset(Offset = "0x10")]
        public Transform transform;

        [Token(Token = "0x4007FD6")]
        [FieldOffset(Offset = "0x18")]
        [Range(0f, 1f)]
        public float weight;

        [Token(Token = "0x4007FD7")]
        [FieldOffset(Offset = "0x1C")]
        public Vector3 solverPosition;

        [Token(Token = "0x4007FD8")]
        [FieldOffset(Offset = "0x28")]
        public Quaternion solverRotation;

        [Token(Token = "0x4007FD9")]
        [FieldOffset(Offset = "0x38")]
        public Vector3 defaultLocalPosition;

        [Token(Token = "0x4007FDA")]
        [FieldOffset(Offset = "0x44")]
        public Quaternion defaultLocalRotation;

        [Token(Token = "0x6008798")]
        [Address(RVA = "0x23C9430", Offset = "0x23C7E30", VA = "0x1823C9430")]
        public void StoreDefaultLocalState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008798 token=0x6008798 RVA=0x23C9430");
        }

        [Token(Token = "0x6008799")]
        [Address(RVA = "0x23C95A0", Offset = "0x23C7FA0", VA = "0x1823C95A0")]
        public void FixTransform()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008799 token=0x6008799 RVA=0x23C95A0");
        }

        [Token(Token = "0x600879A")]
        [Address(RVA = "0x23C9900", Offset = "0x23C8300", VA = "0x1823C9900")]
        public void UpdateSolverPosition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600879A token=0x600879A RVA=0x23C9900");
        }

        [Token(Token = "0x600879B")]
        [Address(RVA = "0x23C99D0", Offset = "0x23C83D0", VA = "0x1823C99D0")]
        public void UpdateSolverLocalPosition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600879B token=0x600879B RVA=0x23C99D0");
        }

        [Token(Token = "0x600879C")]
        [Address(RVA = "0x23C9AA0", Offset = "0x23C84A0", VA = "0x1823C9AA0")]
        public void UpdateSolverState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600879C token=0x600879C RVA=0x23C9AA0");
        }

        [Token(Token = "0x600879D")]
        [Address(RVA = "0x23C9C10", Offset = "0x23C8610", VA = "0x1823C9C10")]
        public void UpdateSolverLocalState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600879D token=0x600879D RVA=0x23C9C10");
        }

        [Token(Token = "0x600879E")]
        [Address(RVA = "0x23C9D80", Offset = "0x23C8780", VA = "0x1823C9D80")]
        public Point()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600879E token=0x600879E RVA=0x23C9D80");
        }
    }

    [Serializable]
    [Token(Token = "0x20014FC")]
    public class Bone : Point
    {
        [Token(Token = "0x4007FDB")]
        [FieldOffset(Offset = "0x58")]
        public float length;

        [Token(Token = "0x4007FDC")]
        [FieldOffset(Offset = "0x5C")]
        public float sqrMag;

        [Token(Token = "0x4007FDD")]
        [FieldOffset(Offset = "0x60")]
        public Vector3 axis;

        [Token(Token = "0x4007FDE")]
        [FieldOffset(Offset = "0x70")]
        private RotationLimit _rotationLimit;

        [Token(Token = "0x4007FDF")]
        [FieldOffset(Offset = "0x78")]
        private bool isLimited;

        [Token(Token = "0x170013D7")]
        public RotationLimit rotationLimit
        {
            [Token(Token = "0x600879F")]
            [Address(RVA = "0x23C9DD0", Offset = "0x23C87D0", VA = "0x1823C9DD0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600879F token=0x600879F RVA=0x23C9DD0"); }
            [Token(Token = "0x60087A0")]
            [Address(RVA = "0x23C9FE0", Offset = "0x23C89E0", VA = "0x1823C9FE0")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087A0 token=0x60087A0 RVA=0x23C9FE0"); }
        }

        [Token(Token = "0x60087A1")]
        [Address(RVA = "0x23CA110", Offset = "0x23C8B10", VA = "0x1823CA110")]
        public void Swing(Vector3 swingTarget, float weight = 1f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087A1 token=0x60087A1 RVA=0x23CA110");
        }

        [Token(Token = "0x60087A2")]
        [Address(RVA = "0x23CA880", Offset = "0x23C9280", VA = "0x1823CA880")]
        public void SolverSwing(Bone[] bones, int index, Vector3 swingTarget, float weight = 1f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087A2 token=0x60087A2 RVA=0x23CA880");
        }

        [Token(Token = "0x60087A3")]
        [Address(RVA = "0x23CAD80", Offset = "0x23C9780", VA = "0x1823CAD80")]
        public void Swing2D(Vector3 swingTarget, float weight = 1f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087A3 token=0x60087A3 RVA=0x23CAD80");
        }

        [Token(Token = "0x60087A4")]
        [Address(RVA = "0x23CB2A0", Offset = "0x23C9CA0", VA = "0x1823CB2A0")]
        public Quaternion GetSolverSwing(Vector3 swingTarget, float weight = 1f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087A4 token=0x60087A4 RVA=0x23CB2A0");
        }

        [Token(Token = "0x60087A5")]
        [Address(RVA = "0x23CB4A0", Offset = "0x23C9EA0", VA = "0x1823CB4A0")]
        public void SetToSolverPosition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087A5 token=0x60087A5 RVA=0x23CB4A0");
        }

        [Token(Token = "0x60087A6")]
        [Address(RVA = "0x23CB560", Offset = "0x23C9F60", VA = "0x1823CB560")]
        public Bone()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087A6 token=0x60087A6 RVA=0x23CB560");
        }

        [Token(Token = "0x60087A7")]
        [Address(RVA = "0x23CB610", Offset = "0x23CA010", VA = "0x1823CB610")]
        public Bone(Transform transform)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087A7 token=0x60087A7 RVA=0x23CB610");
        }

        [Token(Token = "0x60087A8")]
        [Address(RVA = "0x23CB720", Offset = "0x23CA120", VA = "0x1823CB720")]
        public Bone(Transform transform, float weight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087A8 token=0x60087A8 RVA=0x23CB720");
        }
    }

    [Serializable]
    [Token(Token = "0x20014FD")]
    public class Node : Point
    {
        [Token(Token = "0x4007FE0")]
        [FieldOffset(Offset = "0x58")]
        public float length;

        [Token(Token = "0x4007FE1")]
        [FieldOffset(Offset = "0x5C")]
        public float effectorPositionWeight;

        [Token(Token = "0x4007FE2")]
        [FieldOffset(Offset = "0x60")]
        public float effectorRotationWeight;

        [Token(Token = "0x4007FE3")]
        [FieldOffset(Offset = "0x64")]
        public Vector3 offset;

        [Token(Token = "0x60087A9")]
        [Address(RVA = "0x23C9D80", Offset = "0x23C8780", VA = "0x1823C9D80")]
        public Node()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087A9 token=0x60087A9 RVA=0x23C9D80");
        }

        [Token(Token = "0x60087AA")]
        [Address(RVA = "0x23CB840", Offset = "0x23CA240", VA = "0x1823CB840")]
        public Node(Transform transform)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087AA token=0x60087AA RVA=0x23CB840");
        }

        [Token(Token = "0x60087AB")]
        [Address(RVA = "0x23CB8E0", Offset = "0x23CA2E0", VA = "0x1823CB8E0")]
        public Node(Transform transform, float weight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087AB token=0x60087AB RVA=0x23CB8E0");
        }
    }

    [Token(Token = "0x20014FE")]
    public delegate void UpdateDelegate();

    [Token(Token = "0x20014FF")]
    public delegate void IterationDelegate(int i);

    [Token(Token = "0x4007FCB")]
    [FieldOffset(Offset = "0x10")]
    public bool Quick;

    [Token(Token = "0x4007FCC")]
    [FieldOffset(Offset = "0x14")]
    [HideInInspector]
    public Vector3 IKPosition;

    [Token(Token = "0x4007FCD")]
    [FieldOffset(Offset = "0x20")]
    [Range(0f, 1f)]
    public float IKPositionWeight;

    [Token(Token = "0x4007FCE")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private bool initiated__BackingField;

    [Token(Token = "0x4007FCF")]
    [FieldOffset(Offset = "0x28")]
    public UpdateDelegate OnPreInitiate;

    [Token(Token = "0x4007FD0")]
    [FieldOffset(Offset = "0x30")]
    public UpdateDelegate OnPostInitiate;

    [Token(Token = "0x4007FD1")]
    [FieldOffset(Offset = "0x38")]
    public UpdateDelegate OnPreUpdate;

    [Token(Token = "0x4007FD2")]
    [FieldOffset(Offset = "0x40")]
    public UpdateDelegate OnPostUpdate;

    [Token(Token = "0x4007FD3")]
    [FieldOffset(Offset = "0x48")]
    protected bool firstInitiation;

    [Token(Token = "0x4007FD4")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [HideInInspector]
    protected Transform root;

    [Token(Token = "0x170013D6")]
    public bool initiated
    {
        [Token(Token = "0x6008789")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008789 nativeRVA=0x6C3560.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.initiated__BackingField;
        }
        [Token(Token = "0x600878A")]
        [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600878A nativeRVA=0x6C3570.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.initiated__BackingField = value;
        }
    }

    [Token(Token = "0x6008780")]
    [Address(RVA = "0x23C8440", Offset = "0x23C6E40", VA = "0x1823C8440")]
    public bool IsValid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008780 token=0x6008780 RVA=0x23C8440");
    }

    [Token(Token = "0x6008781")]
    public abstract bool IsValid(ref string message);

    [Token(Token = "0x6008782")]
    [Address(RVA = "0x23C8480", Offset = "0x23C6E80", VA = "0x1823C8480")]
    public void Initiate(Transform root)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008782 token=0x6008782 RVA=0x23C8480");
    }

    [Token(Token = "0x6008783")]
    [Address(RVA = "0x23C86A0", Offset = "0x23C70A0", VA = "0x1823C86A0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008783 token=0x6008783 RVA=0x23C86A0");
    }

    [Token(Token = "0x6008784")]
    [Address(RVA = "0xE7E5C0", Offset = "0xE7CFC0", VA = "0x180E7E5C0", Slot = "5")]
    public virtual Vector3 GetIKPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008784 token=0x6008784 RVA=0xE7E5C0");
    }

    [Token(Token = "0x6008785")]
    [Address(RVA = "0xEB8E70", Offset = "0xEB7870", VA = "0x180EB8E70")]
    public void SetIKPosition(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008785 token=0x6008785 RVA=0xEB8E70");
    }

    [Token(Token = "0x6008786")]
    [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
    public float GetIKPositionWeight()
    {
        // Reimplemented token=0x06008786 nativeRVA=0x7D5CA0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.IKPositionWeight;
    }

    [Token(Token = "0x6008787")]
    [Address(RVA = "0x205BE50", Offset = "0x205A850", VA = "0x18205BE50")]
    public void SetIKPositionWeight(float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008787 token=0x6008787 RVA=0x205BE50");
    }

    [Token(Token = "0x6008788")]
    [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
    public Transform GetRoot()
    {
        // Reimplemented token=0x06008788 nativeRVA=0x7226E0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.root;
    }

    [Token(Token = "0x600878B")]
    public abstract Point[] GetPoints();

    [Token(Token = "0x600878C")]
    public abstract Point GetPoint(Transform transform);

    [Token(Token = "0x600878D")]
    public abstract void FixTransforms();

    [Token(Token = "0x600878E")]
    public abstract void StoreDefaultLocalState();

    [Token(Token = "0x600878F")]
    protected abstract void OnInitiate();

    [Token(Token = "0x6008790")]
    protected abstract void OnUpdate();

    [Token(Token = "0x6008791")]
    [Address(RVA = "0x23C8720", Offset = "0x23C7120", VA = "0x1823C8720")]
    protected void LogWarning(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008791 token=0x6008791 RVA=0x23C8720");
    }

    [Token(Token = "0x6008792")]
    [Address(RVA = "0x23C87D0", Offset = "0x23C71D0", VA = "0x1823C87D0")]
    public static Transform ContainsDuplicateBone(Bone[] bones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008792 token=0x6008792 RVA=0x23C87D0");
    }

    [Token(Token = "0x6008793")]
    [Address(RVA = "0x23C89D0", Offset = "0x23C73D0", VA = "0x1823C89D0")]
    public static bool HierarchyIsValid(Bone[] bones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008793 token=0x6008793 RVA=0x23C89D0");
    }

    [Token(Token = "0x6008794")]
    [Address(RVA = "0x23C8A70", Offset = "0x23C7470", VA = "0x1823C8A70")]
    protected static float PreSolveBones(ref Bone[] bones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008794 token=0x6008794 RVA=0x23C8A70");
    }

    [Token(Token = "0x6008795")]
    [Address(RVA = "0x23C90B0", Offset = "0x23C7AB0", VA = "0x1823C90B0")]
    public static void SolverRotateBonesAroundPoint(Bone[] bones, int index, Vector3 point, Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008795 token=0x6008795 RVA=0x23C90B0");
    }

    [Token(Token = "0x6008796")]
    [Address(RVA = "0x23C9360", Offset = "0x23C7D60", VA = "0x1823C9360")]
    public static void SolverRotate(Bone[] bones, int index, Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008796 token=0x6008796 RVA=0x23C9360");
    }

    [Token(Token = "0x6008797")]
    [Address(RVA = "0x23C9420", Offset = "0x23C7E20", VA = "0x1823C9420")]
    protected IKSolver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008797 token=0x6008797 RVA=0x23C9420");
    }
}

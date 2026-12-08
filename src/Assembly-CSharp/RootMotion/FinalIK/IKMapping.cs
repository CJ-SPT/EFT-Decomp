// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x20014F4")]
public class IKMapping
{
    [Serializable]
    [Token(Token = "0x20014F5")]
    public class BoneMap
    {
        [Token(Token = "0x4007F95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Transform transform;

        [Token(Token = "0x4007F96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int chainIndex;

        [Token(Token = "0x4007F97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public int nodeIndex;

        [Token(Token = "0x4007F98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Vector3 defaultLocalPosition;

        [Token(Token = "0x4007F99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public Quaternion defaultLocalRotation;

        [Token(Token = "0x4007F9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public Vector3 localSwingAxis;

        [Token(Token = "0x4007F9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Vector3 localTwistAxis;

        [Token(Token = "0x4007F9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
        public Vector3 planePosition;

        [Token(Token = "0x4007F9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public Vector3 ikPosition;

        [Token(Token = "0x4007F9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
        public Quaternion defaultLocalTargetRotation;

        [Token(Token = "0x4007F9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
        private Quaternion maintainRotation;

        [Token(Token = "0x4007FA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
        public float length;

        [Token(Token = "0x4007FA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public Quaternion animatedRotation;

        [Token(Token = "0x4007FA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        private Transform planeBone1;

        [Token(Token = "0x4007FA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        private Transform planeBone2;

        [Token(Token = "0x4007FA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        private Transform planeBone3;

        [Token(Token = "0x4007FA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        private int plane1ChainIndex;

        [Token(Token = "0x4007FA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
        private int plane1NodeIndex;

        [Token(Token = "0x4007FA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        private int plane2ChainIndex;

        [Token(Token = "0x4007FA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
        private int plane2NodeIndex;

        [Token(Token = "0x4007FA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        private int plane3ChainIndex;

        [Token(Token = "0x4007FAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xCC")]
        private int plane3NodeIndex;

        [Token(Token = "0x170013D3")]
        public Vector3 swingDirection
        {
            [Token(Token = "0x6008747")]
            [Address(RVA = "0x23BEE00", Offset = "0x23BD800", VA = "0x1823BEE00")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008747 token=0x6008747 RVA=0x23BEE00"); }
        }

        [Token(Token = "0x170013D4")]
        public bool isNodeBone
        {
            [Token(Token = "0x600874A")]
            [Address(RVA = "0x23BF390", Offset = "0x23BDD90", VA = "0x1823BF390")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600874A token=0x600874A RVA=0x23BF390"); }
        }

        [Token(Token = "0x170013D5")]
        private Quaternion lastAnimatedTargetRotation
        {
            [Token(Token = "0x600875E")]
            [Address(RVA = "0x23C2880", Offset = "0x23C1280", VA = "0x1823C2880")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600875E token=0x600875E RVA=0x23C2880"); }
        }

        [Token(Token = "0x6008746")]
        [Address(RVA = "0x23BED70", Offset = "0x23BD770", VA = "0x1823BED70")]
        public void Initiate(Transform transform, IKSolverFullBody solver)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008746 token=0x6008746 RVA=0x23BED70");
        }

        [Token(Token = "0x6008748")]
        [Address(RVA = "0x23BF0B0", Offset = "0x23BDAB0", VA = "0x1823BF0B0")]
        public void StoreDefaultLocalState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008748 token=0x6008748 RVA=0x23BF0B0");
        }

        [Token(Token = "0x6008749")]
        [Address(RVA = "0x23BF220", Offset = "0x23BDC20", VA = "0x1823BF220")]
        public void FixTransform(bool position)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008749 token=0x6008749 RVA=0x23BF220");
        }

        [Token(Token = "0x600874B")]
        [Address(RVA = "0x23BF3A0", Offset = "0x23BDDA0", VA = "0x1823BF3A0")]
        public void SetLength(BoneMap nextBone)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600874B token=0x600874B RVA=0x23BF3A0");
        }

        [Token(Token = "0x600874C")]
        [Address(RVA = "0x23BF5B0", Offset = "0x23BDFB0", VA = "0x1823BF5B0")]
        public void SetLocalSwingAxis(BoneMap swingTarget)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600874C token=0x600874C RVA=0x23BF5B0");
        }

        [Token(Token = "0x600874D")]
        [Address(RVA = "0x23BF5C0", Offset = "0x23BDFC0", VA = "0x1823BF5C0")]
        public void SetLocalSwingAxis(BoneMap bone1, BoneMap bone2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600874D token=0x600874D RVA=0x23BF5C0");
        }

        [Token(Token = "0x600874E")]
        [Address(RVA = "0x23BFA30", Offset = "0x23BE430", VA = "0x1823BFA30")]
        public void SetLocalTwistAxis(Vector3 twistDirection, Vector3 normalDirection)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600874E token=0x600874E RVA=0x23BFA30");
        }

        [Token(Token = "0x600874F")]
        [Address(RVA = "0x23BFD90", Offset = "0x23BE790", VA = "0x1823BFD90")]
        public void SetPlane(IKSolverFullBody solver, Transform planeBone1, Transform planeBone2, Transform planeBone3)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600874F token=0x600874F RVA=0x23BFD90");
        }

        [Token(Token = "0x6008750")]
        [Address(RVA = "0x23BFF60", Offset = "0x23BE960", VA = "0x1823BFF60")]
        public void UpdatePlane(bool rotation, bool position)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008750 token=0x6008750 RVA=0x23BFF60");
        }

        [Token(Token = "0x6008751")]
        [Address(RVA = "0x23C03F0", Offset = "0x23BEDF0", VA = "0x1823C03F0")]
        public void SetIKPosition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008751 token=0x6008751 RVA=0x23C03F0");
        }

        [Token(Token = "0x6008752")]
        [Address(RVA = "0x23C04C0", Offset = "0x23BEEC0", VA = "0x1823C04C0")]
        public void MaintainRotation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008752 token=0x6008752 RVA=0x23C04C0");
        }

        [Token(Token = "0x6008753")]
        [Address(RVA = "0x23C0580", Offset = "0x23BEF80", VA = "0x1823C0580")]
        public void SetToIKPosition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008753 token=0x6008753 RVA=0x23C0580");
        }

        [Token(Token = "0x6008754")]
        [Address(RVA = "0x23C0640", Offset = "0x23BF040", VA = "0x1823C0640")]
        public void FixToNode(IKSolverFullBody solver, float weight, [Optional] IKSolver.Node fixNode)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008754 token=0x6008754 RVA=0x23C0640");
        }

        [Token(Token = "0x6008755")]
        [Address(RVA = "0x23C0930", Offset = "0x23BF330", VA = "0x1823C0930")]
        public Vector3 GetPlanePosition(IKSolverFullBody solver)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008755 token=0x6008755 RVA=0x23C0930");
        }

        [Token(Token = "0x6008756")]
        [Address(RVA = "0x23C0BD0", Offset = "0x23BF5D0", VA = "0x1823C0BD0")]
        public void PositionToPlane(IKSolverFullBody solver)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008756 token=0x6008756 RVA=0x23C0BD0");
        }

        [Token(Token = "0x6008757")]
        [Address(RVA = "0x23C0CA0", Offset = "0x23BF6A0", VA = "0x1823C0CA0")]
        public void RotateToPlane(IKSolverFullBody solver, float weight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008757 token=0x6008757 RVA=0x23C0CA0");
        }

        [Token(Token = "0x6008758")]
        [Address(RVA = "0x23C10B0", Offset = "0x23BFAB0", VA = "0x1823C10B0")]
        public void Swing(Vector3 swingTarget, float weight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008758 token=0x6008758 RVA=0x23C10B0");
        }

        [Token(Token = "0x6008759")]
        [Address(RVA = "0x23C11D0", Offset = "0x23BFBD0", VA = "0x1823C11D0")]
        public void Swing(Vector3 pos1, Vector3 pos2, float weight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008759 token=0x6008759 RVA=0x23C11D0");
        }

        [Token(Token = "0x600875A")]
        [Address(RVA = "0x23C18E0", Offset = "0x23C02E0", VA = "0x1823C18E0")]
        public void Twist(Vector3 twistDirection, Vector3 normalDirection, float weight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600875A token=0x600875A RVA=0x23C18E0");
        }

        [Token(Token = "0x600875B")]
        [Address(RVA = "0x23C2030", Offset = "0x23C0A30", VA = "0x1823C2030")]
        public void RotateToMaintain(float weight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600875B token=0x600875B RVA=0x23C2030");
        }

        [Token(Token = "0x600875C")]
        [Address(RVA = "0x23C2220", Offset = "0x23C0C20", VA = "0x1823C2220")]
        public void RotateToEffector(IKSolverFullBody solver, float weight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600875C token=0x600875C RVA=0x23C2220");
        }

        [Token(Token = "0x600875D")]
        [Address(RVA = "0x23C25D0", Offset = "0x23C0FD0", VA = "0x1823C25D0")]
        private Quaternion GetTargetRotation(IKSolverFullBody solver)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600875D token=0x600875D RVA=0x23C25D0");
        }

        [Token(Token = "0x600875F")]
        [Address(RVA = "0x23C2DB0", Offset = "0x23C17B0", VA = "0x1823C2DB0")]
        public BoneMap()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600875F token=0x600875F RVA=0x23C2DB0");
        }
    }

    [Token(Token = "0x6008741")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
    public virtual bool IsValid(IKSolver solver, ref string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008741 token=0x6008741 RVA=0x746A10");
    }

    [Token(Token = "0x6008742")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public virtual void Initiate(IKSolverFullBody solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008742 token=0x6008742 RVA=0x6C2000");
    }

    [Token(Token = "0x6008743")]
    [Address(RVA = "0x23BEB20", Offset = "0x23BD520", VA = "0x1823BEB20")]
    protected bool BoneIsValid(Transform bone, IKSolver solver, ref string message, [Optional] Warning.Logger logger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008743 token=0x6008743 RVA=0x23BEB20");
    }

    [Token(Token = "0x6008744")]
    [Address(RVA = "0x23B6930", Offset = "0x23B5330", VA = "0x1823B6930")]
    protected Vector3 SolveFABRIKJoint(Vector3 pos1, Vector3 pos2, float length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008744 token=0x6008744 RVA=0x23B6930");
    }

    [Token(Token = "0x6008745")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public IKMapping()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008745 token=0x6008745 RVA=0x6C2000");
    }
}

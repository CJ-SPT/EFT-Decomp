// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x200152E")]
[HelpURL("http://www.root-motion.com/finalikdox/html/page12.html")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Polygonal")]
public class RotationLimitPolygonal : RotationLimit
{
    [Serializable]
    [Token(Token = "0x200152F")]
    public class ReachCone
    {
        [Token(Token = "0x400812B")]
        [FieldOffset(Offset = "0x10")]
        public Vector3[] tetrahedron;

        [Token(Token = "0x400812C")]
        [FieldOffset(Offset = "0x18")]
        public float volume;

        [Token(Token = "0x400812D")]
        [FieldOffset(Offset = "0x1C")]
        public Vector3 S;

        [Token(Token = "0x400812E")]
        [FieldOffset(Offset = "0x28")]
        public Vector3 B;

        [Token(Token = "0x17001416")]
        public Vector3 o
        {
            [Token(Token = "0x600898F")]
            [Address(RVA = "0x24089A0", Offset = "0x24073A0", VA = "0x1824089A0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600898F token=0x600898F RVA=0x24089A0"); }
        }

        [Token(Token = "0x17001417")]
        public Vector3 a
        {
            [Token(Token = "0x6008990")]
            [Address(RVA = "0x24089E0", Offset = "0x24073E0", VA = "0x1824089E0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008990 token=0x6008990 RVA=0x24089E0"); }
        }

        [Token(Token = "0x17001418")]
        public Vector3 b
        {
            [Token(Token = "0x6008991")]
            [Address(RVA = "0x2408A20", Offset = "0x2407420", VA = "0x182408A20")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008991 token=0x6008991 RVA=0x2408A20"); }
        }

        [Token(Token = "0x17001419")]
        public Vector3 c
        {
            [Token(Token = "0x6008992")]
            [Address(RVA = "0x2408A60", Offset = "0x2407460", VA = "0x182408A60")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008992 token=0x6008992 RVA=0x2408A60"); }
        }

        [Token(Token = "0x1700141A")]
        public bool isValid
        {
            [Token(Token = "0x6008994")]
            [Address(RVA = "0x2408C80", Offset = "0x2407680", VA = "0x182408C80")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008994 token=0x6008994 RVA=0x2408C80"); }
        }

        [Token(Token = "0x6008993")]
        [Address(RVA = "0x2408AA0", Offset = "0x24074A0", VA = "0x182408AA0")]
        public ReachCone(Vector3 _o, Vector3 _a, Vector3 _b, Vector3 _c)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008993 token=0x6008993 RVA=0x2408AA0");
        }

        [Token(Token = "0x6008995")]
        [Address(RVA = "0x2408C90", Offset = "0x2407690", VA = "0x182408C90")]
        public void Calculate()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008995 token=0x6008995 RVA=0x2408C90");
        }
    }

    [Serializable]
    [Token(Token = "0x2001530")]
    public class LimitPoint
    {
        [Token(Token = "0x400812F")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 point;

        [Token(Token = "0x4008130")]
        [FieldOffset(Offset = "0x1C")]
        public float tangentWeight;

        [Token(Token = "0x6008996")]
        [Address(RVA = "0x2408FB0", Offset = "0x24079B0", VA = "0x182408FB0")]
        public LimitPoint()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008996 token=0x6008996 RVA=0x2408FB0");
        }
    }

    [Token(Token = "0x4008126")]
    [FieldOffset(Offset = "0x40")]
    [Range(0f, 180f)]
    public float twistLimit;

    [Token(Token = "0x4008127")]
    [FieldOffset(Offset = "0x44")]
    [Range(0f, 3f)]
    public int smoothIterations;

    [Token(Token = "0x4008128")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [HideInInspector]
    public LimitPoint[] points;

    [Token(Token = "0x4008129")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [HideInInspector]
    public Vector3[] P;

    [Token(Token = "0x400812A")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [HideInInspector]
    public ReachCone[] reachCones;

    [Token(Token = "0x600897F")]
    [Address(RVA = "0x2405E80", Offset = "0x2404880", VA = "0x182405E80")]
    [ContextMenu("User Manual")]
    private void OpenUserManual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600897F token=0x600897F RVA=0x2405E80");
    }

    [Token(Token = "0x6008980")]
    [Address(RVA = "0x2405EE0", Offset = "0x24048E0", VA = "0x182405EE0")]
    [ContextMenu("Scrpt Reference")]
    private void OpenScriptReference()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008980 token=0x6008980 RVA=0x2405EE0");
    }

    [Token(Token = "0x6008981")]
    [Address(RVA = "0x2405F40", Offset = "0x2404940", VA = "0x182405F40")]
    [ContextMenu("Support Group")]
    private void SupportGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008981 token=0x6008981 RVA=0x2405F40");
    }

    [Token(Token = "0x6008982")]
    [Address(RVA = "0x2405FA0", Offset = "0x24049A0", VA = "0x182405FA0")]
    [ContextMenu("Asset Store Thread")]
    private void ASThread()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008982 token=0x6008982 RVA=0x2405FA0");
    }

    [Token(Token = "0x6008983")]
    [Address(RVA = "0x2406000", Offset = "0x2404A00", VA = "0x182406000")]
    public void SetLimitPoints(LimitPoint[] points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008983 token=0x6008983 RVA=0x2406000");
    }

    [Token(Token = "0x6008984")]
    [Address(RVA = "0x24060E0", Offset = "0x2404AE0", VA = "0x1824060E0", Slot = "4")]
    protected override Quaternion LimitRotation(Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008984 token=0x6008984 RVA=0x24060E0");
    }

    [Token(Token = "0x6008985")]
    [Address(RVA = "0x24061C0", Offset = "0x2404BC0", VA = "0x1824061C0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008985 token=0x6008985 RVA=0x24061C0");
    }

    [Token(Token = "0x6008986")]
    [Address(RVA = "0x24063F0", Offset = "0x2404DF0", VA = "0x1824063F0")]
    public void ResetToDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008986 token=0x6008986 RVA=0x24063F0");
    }

    [Token(Token = "0x6008987")]
    [Address(RVA = "0x2407230", Offset = "0x2405C30", VA = "0x182407230")]
    public void BuildReachCones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008987 token=0x6008987 RVA=0x2407230");
    }

    [Token(Token = "0x6008988")]
    [Address(RVA = "0x24078B0", Offset = "0x24062B0", VA = "0x1824078B0")]
    private Vector3[] SmoothPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008988 token=0x6008988 RVA=0x24078B0");
    }

    [Token(Token = "0x6008989")]
    [Address(RVA = "0x2407F50", Offset = "0x2406950", VA = "0x182407F50")]
    private float GetScalar(int k)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008989 token=0x6008989 RVA=0x2407F50");
    }

    [Token(Token = "0x600898A")]
    [Address(RVA = "0x2407FA0", Offset = "0x24069A0", VA = "0x182407FA0")]
    private Vector3 PointToTangentPlane(Vector3 p, float r)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600898A token=0x600898A RVA=0x2407FA0");
    }

    [Token(Token = "0x600898B")]
    [Address(RVA = "0x2408080", Offset = "0x2406A80", VA = "0x182408080")]
    private Vector3 TangentPointToSphere(Vector3 q, float r)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600898B token=0x600898B RVA=0x2408080");
    }

    [Token(Token = "0x600898C")]
    [Address(RVA = "0x2408190", Offset = "0x2406B90", VA = "0x182408190")]
    private Quaternion LimitSwing(Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600898C token=0x600898C RVA=0x2408190");
    }

    [Token(Token = "0x600898D")]
    [Address(RVA = "0x24087D0", Offset = "0x24071D0", VA = "0x1824087D0")]
    private int GetReachCone(Vector3 L)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600898D token=0x600898D RVA=0x24087D0");
    }

    [Token(Token = "0x600898E")]
    [Address(RVA = "0x2408900", Offset = "0x2407300", VA = "0x182408900")]
    public RotationLimitPolygonal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600898E token=0x600898E RVA=0x2408900");
    }
}

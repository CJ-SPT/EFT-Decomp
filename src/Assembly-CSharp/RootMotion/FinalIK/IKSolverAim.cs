// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x2001500")]
public class IKSolverAim : IKSolverHeuristic
{
    [Token(Token = "0x4007FE4")]
    [FieldOffset(Offset = "0x88")]
    public Transform transform;

    [Token(Token = "0x4007FE5")]
    [FieldOffset(Offset = "0x90")]
    public Vector3 axis;

    [Token(Token = "0x4007FE6")]
    [FieldOffset(Offset = "0x9C")]
    public Vector3 poleAxis;

    [Token(Token = "0x4007FE7")]
    [FieldOffset(Offset = "0xA8")]
    public Vector3 polePosition;

    [Token(Token = "0x4007FE8")]
    [FieldOffset(Offset = "0xB4")]
    [Range(0f, 1f)]
    public float poleWeight;

    [Token(Token = "0x4007FE9")]
    [FieldOffset(Offset = "0xB8")]
    public Transform poleTarget;

    [Token(Token = "0x4007FEA")]
    [FieldOffset(Offset = "0xC0")]
    [Range(0f, 1f)]
    public float clampWeight;

    [Token(Token = "0x4007FEB")]
    [FieldOffset(Offset = "0xC4")]
    [Range(0f, 2f)]
    public int clampSmoothing;

    [Token(Token = "0x4007FEC")]
    [FieldOffset(Offset = "0xC8")]
    public IterationDelegate OnPreIteration;

    [Token(Token = "0x4007FED")]
    [FieldOffset(Offset = "0xD0")]
    private float step;

    [Token(Token = "0x4007FEE")]
    [FieldOffset(Offset = "0xD4")]
    private Vector3 clampedIKPosition;

    [Token(Token = "0x4007FEF")]
    [FieldOffset(Offset = "0xE0")]
    private RotationLimit transformLimit;

    [Token(Token = "0x4007FF0")]
    [FieldOffset(Offset = "0xE8")]
    private Transform lastTransform;

    [Token(Token = "0x170013D8")]
    public Vector3 transformAxis
    {
        [Token(Token = "0x60087B5")]
        [Address(RVA = "0x23CBAF0", Offset = "0x23CA4F0", VA = "0x1823CBAF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087B5 token=0x60087B5 RVA=0x23CBAF0"); }
    }

    [Token(Token = "0x170013D9")]
    public Vector3 transformPoleAxis
    {
        [Token(Token = "0x60087B6")]
        [Address(RVA = "0x23CBDA0", Offset = "0x23CA7A0", VA = "0x1823CBDA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087B6 token=0x60087B6 RVA=0x23CBDA0"); }
    }

    [Token(Token = "0x170013DA")]
    protected override int minBones
    {
        [Token(Token = "0x60087B9")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "12")]
        get
        {
            // Reimplemented token=0x060087B9 nativeRVA=0xB5B000.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 1;
        }
    }

    [Token(Token = "0x170013DB")]
    protected override Vector3 localDirection
    {
        [Token(Token = "0x60087BD")]
        [Address(RVA = "0x23CEB70", Offset = "0x23CD570", VA = "0x1823CEB70", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087BD token=0x60087BD RVA=0x23CEB70"); }
    }

    [Token(Token = "0x60087B4")]
    [Address(RVA = "0x23CB9A0", Offset = "0x23CA3A0", VA = "0x1823CB9A0")]
    public float GetAngle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087B4 token=0x60087B4 RVA=0x23CB9A0");
    }

    [Token(Token = "0x60087B7")]
    [Address(RVA = "0x23CC050", Offset = "0x23CAA50", VA = "0x1823CC050", Slot = "10")]
    protected override void OnInitiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087B7 token=0x60087B7 RVA=0x23CC050");
    }

    [Token(Token = "0x60087B8")]
    [Address(RVA = "0x23CC5B0", Offset = "0x23CAFB0", VA = "0x1823CC5B0", Slot = "11")]
    protected override void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087B8 token=0x60087B8 RVA=0x23CC5B0");
    }

    [Token(Token = "0x60087BA")]
    [Address(RVA = "0x23CD260", Offset = "0x23CBC60", VA = "0x1823CD260")]
    private void Solve()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087BA token=0x60087BA RVA=0x23CD260");
    }

    [Token(Token = "0x60087BB")]
    [Address(RVA = "0x23CD3C0", Offset = "0x23CBDC0", VA = "0x1823CD3C0")]
    private Vector3 GetClampedIKPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087BB token=0x60087BB RVA=0x23CD3C0");
    }

    [Token(Token = "0x60087BC")]
    [Address(RVA = "0x23CDA50", Offset = "0x23CC450", VA = "0x1823CDA50")]
    private void RotateToTarget(Vector3 targetPosition, Bone bone, float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087BC token=0x60087BC RVA=0x23CDA50");
    }

    [Token(Token = "0x60087BE")]
    [Address(RVA = "0x23CECC0", Offset = "0x23CD6C0", VA = "0x1823CECC0")]
    public IKSolverAim()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087BE token=0x60087BE RVA=0x23CECC0");
    }
}

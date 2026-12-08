// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x2001502")]
public class IKSolverFABRIK : IKSolverHeuristic
{
    [Token(Token = "0x4007FF2")]
    [FieldOffset(Offset = "0x88")]
    public IterationDelegate OnPreIteration;

    [Token(Token = "0x4007FF3")]
    [FieldOffset(Offset = "0x90")]
    private bool[] limitedBones;

    [Token(Token = "0x4007FF4")]
    [FieldOffset(Offset = "0x98")]
    private Vector3[] solverLocalPositions;

    [Token(Token = "0x170013DC")]
    protected override bool boneLengthCanBeZero
    {
        [Token(Token = "0x60087CA")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "13")]
        get
        {
            // Reimplemented token=0x060087CA nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x60087C5")]
    [Address(RVA = "0x23D0500", Offset = "0x23CEF00", VA = "0x1823D0500")]
    public void SolveForward(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087C5 token=0x60087C5 RVA=0x23D0500");
    }

    [Token(Token = "0x60087C6")]
    [Address(RVA = "0x23D05B0", Offset = "0x23CEFB0", VA = "0x1823D05B0")]
    public void SolveBackward(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087C6 token=0x60087C6 RVA=0x23D05B0");
    }

    [Token(Token = "0x60087C7")]
    [Address(RVA = "0x23D06B0", Offset = "0x23CF0B0", VA = "0x1823D06B0", Slot = "5")]
    public override Vector3 GetIKPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087C7 token=0x60087C7 RVA=0x23D06B0");
    }

    [Token(Token = "0x60087C8")]
    [Address(RVA = "0x23D0850", Offset = "0x23CF250", VA = "0x1823D0850", Slot = "10")]
    protected override void OnInitiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087C8 token=0x60087C8 RVA=0x23D0850");
    }

    [Token(Token = "0x60087C9")]
    [Address(RVA = "0x23D10D0", Offset = "0x23CFAD0", VA = "0x1823D10D0", Slot = "11")]
    protected override void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087C9 token=0x60087C9 RVA=0x23D10D0");
    }

    [Token(Token = "0x60087CB")]
    [Address(RVA = "0x23D1670", Offset = "0x23D0070", VA = "0x1823D1670")]
    private Vector3 SolveJoint(Vector3 pos1, Vector3 pos2, float length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087CB token=0x60087CB RVA=0x23D1670");
    }

    [Token(Token = "0x60087CC")]
    [Address(RVA = "0x23D17C0", Offset = "0x23D01C0", VA = "0x1823D17C0")]
    private void OnPreSolve()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087CC token=0x60087CC RVA=0x23D17C0");
    }

    [Token(Token = "0x60087CD")]
    [Address(RVA = "0x23D2050", Offset = "0x23D0A50", VA = "0x1823D2050")]
    private void OnPostSolve()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087CD token=0x60087CD RVA=0x23D2050");
    }

    [Token(Token = "0x60087CE")]
    [Address(RVA = "0x23D20A0", Offset = "0x23D0AA0", VA = "0x1823D20A0")]
    private void Solve(Vector3 targetPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087CE token=0x60087CE RVA=0x23D20A0");
    }

    [Token(Token = "0x60087CF")]
    [Address(RVA = "0x23D21F0", Offset = "0x23D0BF0", VA = "0x1823D21F0")]
    private void ForwardReach(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087CF token=0x60087CF RVA=0x23D21F0");
    }

    [Token(Token = "0x60087D0")]
    [Address(RVA = "0x23D2560", Offset = "0x23D0F60", VA = "0x1823D2560")]
    private void SolverMove(int index, Vector3 offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087D0 token=0x60087D0 RVA=0x23D2560");
    }

    [Token(Token = "0x60087D1")]
    [Address(RVA = "0x23D2610", Offset = "0x23D1010", VA = "0x1823D2610")]
    private void SolverRotate(int index, Quaternion rotation, bool recursive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087D1 token=0x60087D1 RVA=0x23D2610");
    }

    [Token(Token = "0x60087D2")]
    [Address(RVA = "0x23D2810", Offset = "0x23D1210", VA = "0x1823D2810")]
    private void SolverRotateChildren(int index, Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087D2 token=0x60087D2 RVA=0x23D2810");
    }

    [Token(Token = "0x60087D3")]
    [Address(RVA = "0x23D29F0", Offset = "0x23D13F0", VA = "0x1823D29F0")]
    private void SolverMoveChildrenAroundPoint(int index, Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087D3 token=0x60087D3 RVA=0x23D29F0");
    }

    [Token(Token = "0x60087D4")]
    [Address(RVA = "0x23D2CD0", Offset = "0x23D16D0", VA = "0x1823D2CD0")]
    private Quaternion GetParentSolverRotation(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087D4 token=0x60087D4 RVA=0x23D2CD0");
    }

    [Token(Token = "0x60087D5")]
    [Address(RVA = "0x23D2F30", Offset = "0x23D1930", VA = "0x1823D2F30")]
    private Vector3 GetParentSolverPosition(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087D5 token=0x60087D5 RVA=0x23D2F30");
    }

    [Token(Token = "0x60087D6")]
    [Address(RVA = "0x23D31B0", Offset = "0x23D1BB0", VA = "0x1823D31B0")]
    private Quaternion GetLimitedRotation(int index, Quaternion q, out bool changed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087D6 token=0x60087D6 RVA=0x23D31B0");
    }

    [Token(Token = "0x60087D7")]
    [Address(RVA = "0x23D3570", Offset = "0x23D1F70", VA = "0x1823D3570")]
    private void LimitForward(int rotateBone, int limitBone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087D7 token=0x60087D7 RVA=0x23D3570");
    }

    [Token(Token = "0x60087D8")]
    [Address(RVA = "0x23D3CA0", Offset = "0x23D26A0", VA = "0x1823D3CA0")]
    private void BackwardReach(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087D8 token=0x60087D8 RVA=0x23D3CA0");
    }

    [Token(Token = "0x60087D9")]
    [Address(RVA = "0x23D3CE0", Offset = "0x23D26E0", VA = "0x1823D3CE0")]
    private void BackwardReachUnlimited(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087D9 token=0x60087D9 RVA=0x23D3CE0");
    }

    [Token(Token = "0x60087DA")]
    [Address(RVA = "0x23D3F40", Offset = "0x23D2940", VA = "0x1823D3F40")]
    private void BackwardReachLimited(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087DA token=0x60087DA RVA=0x23D3F40");
    }

    [Token(Token = "0x60087DB")]
    [Address(RVA = "0x23D4C70", Offset = "0x23D3670", VA = "0x1823D4C70")]
    private void MapToSolverPositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087DB token=0x60087DB RVA=0x23D4C70");
    }

    [Token(Token = "0x60087DC")]
    [Address(RVA = "0x23D4E90", Offset = "0x23D3890", VA = "0x1823D4E90")]
    private void MapToSolverPositionsLimited()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087DC token=0x60087DC RVA=0x23D4E90");
    }

    [Token(Token = "0x60087DD")]
    [Address(RVA = "0x23D50B0", Offset = "0x23D3AB0", VA = "0x1823D50B0")]
    public IKSolverFABRIK()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087DD token=0x60087DD RVA=0x23D50B0");
    }
}

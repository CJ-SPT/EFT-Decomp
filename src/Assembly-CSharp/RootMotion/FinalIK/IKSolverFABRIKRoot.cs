// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x2001503")]
public class IKSolverFABRIKRoot : IKSolver
{
    [Token(Token = "0x4007FF5")]
    [FieldOffset(Offset = "0x58")]
    public int iterations;

    [Token(Token = "0x4007FF6")]
    [FieldOffset(Offset = "0x5C")]
    [Range(0f, 1f)]
    public float rootPin;

    [Token(Token = "0x4007FF7")]
    [FieldOffset(Offset = "0x60")]
    public FABRIKChain[] chains;

    [Token(Token = "0x4007FF8")]
    [FieldOffset(Offset = "0x68")]
    private bool zeroWeightApplied;

    [Token(Token = "0x4007FF9")]
    [FieldOffset(Offset = "0x70")]
    private bool[] isRoot;

    [Token(Token = "0x4007FFA")]
    [FieldOffset(Offset = "0x78")]
    private Vector3 rootDefaultPosition;

    [Token(Token = "0x60087DE")]
    [Address(RVA = "0x23D51D0", Offset = "0x23D3BD0", VA = "0x1823D51D0", Slot = "4")]
    public override bool IsValid(ref string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087DE token=0x60087DE RVA=0x23D51D0");
    }

    [Token(Token = "0x60087DF")]
    [Address(RVA = "0x23D5BE0", Offset = "0x23D45E0", VA = "0x1823D5BE0", Slot = "9")]
    public override void StoreDefaultLocalState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087DF token=0x60087DF RVA=0x23D5BE0");
    }

    [Token(Token = "0x60087E0")]
    [Address(RVA = "0x23D5D30", Offset = "0x23D4730", VA = "0x1823D5D30", Slot = "8")]
    public override void FixTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087E0 token=0x60087E0 RVA=0x23D5D30");
    }

    [Token(Token = "0x60087E1")]
    [Address(RVA = "0x23D5E80", Offset = "0x23D4880", VA = "0x1823D5E80", Slot = "10")]
    protected override void OnInitiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087E1 token=0x60087E1 RVA=0x23D5E80");
    }

    [Token(Token = "0x60087E2")]
    [Address(RVA = "0x23D6090", Offset = "0x23D4A90", VA = "0x1823D6090")]
    private bool IsRoot(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087E2 token=0x60087E2 RVA=0x23D6090");
    }

    [Token(Token = "0x60087E3")]
    [Address(RVA = "0x23D6120", Offset = "0x23D4B20", VA = "0x1823D6120", Slot = "11")]
    protected override void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087E3 token=0x60087E3 RVA=0x23D6120");
    }

    [Token(Token = "0x60087E4")]
    [Address(RVA = "0x23D6410", Offset = "0x23D4E10", VA = "0x1823D6410", Slot = "6")]
    public override Point[] GetPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087E4 token=0x60087E4 RVA=0x23D6410");
    }

    [Token(Token = "0x60087E5")]
    [Address(RVA = "0x23D64D0", Offset = "0x23D4ED0", VA = "0x1823D64D0", Slot = "7")]
    public override Point GetPoint(Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087E5 token=0x60087E5 RVA=0x23D64D0");
    }

    [Token(Token = "0x60087E6")]
    [Address(RVA = "0x23D6590", Offset = "0x23D4F90", VA = "0x1823D6590")]
    private void AddPointsToArray(ref Point[] array, FABRIKChain chain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087E6 token=0x60087E6 RVA=0x23D6590");
    }

    [Token(Token = "0x60087E7")]
    [Address(RVA = "0x23D6770", Offset = "0x23D5170", VA = "0x1823D6770")]
    private Vector3 GetCentroid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087E7 token=0x60087E7 RVA=0x23D6770");
    }

    [Token(Token = "0x60087E8")]
    [Address(RVA = "0x23D6BB0", Offset = "0x23D55B0", VA = "0x1823D6BB0")]
    public IKSolverFABRIKRoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087E8 token=0x60087E8 RVA=0x23D6BB0");
    }
}

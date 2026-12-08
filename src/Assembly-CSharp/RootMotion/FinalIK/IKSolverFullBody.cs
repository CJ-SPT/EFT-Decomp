// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x2001504")]
public class IKSolverFullBody : IKSolver
{
    [Token(Token = "0x4007FFB")]
    [FieldOffset(Offset = "0x58")]
    [Range(0f, 10f)]
    public int iterations;

    [Token(Token = "0x4007FFC")]
    [FieldOffset(Offset = "0x60")]
    public FBIKChain[] chain;

    [Token(Token = "0x4007FFD")]
    [FieldOffset(Offset = "0x68")]
    public IKEffector[] effectors;

    [Token(Token = "0x4007FFE")]
    [FieldOffset(Offset = "0x70")]
    public IKMappingSpine spineMapping;

    [Token(Token = "0x4007FFF")]
    [FieldOffset(Offset = "0x78")]
    public IKMappingBone[] boneMappings;

    [Token(Token = "0x4008000")]
    [FieldOffset(Offset = "0x80")]
    public IKMappingLimb[] limbMappings;

    [Token(Token = "0x4008001")]
    [FieldOffset(Offset = "0x88")]
    private int[] endEffectorIndices;

    [Token(Token = "0x4008002")]
    [FieldOffset(Offset = "0x90")]
    private int[] nonEndEffectorIndices;

    [Token(Token = "0x4008003")]
    [FieldOffset(Offset = "0x98")]
    public UpdateDelegate OnPreRead;

    [Token(Token = "0x4008004")]
    [FieldOffset(Offset = "0xA0")]
    public UpdateDelegate OnPreSolve;

    [Token(Token = "0x4008005")]
    [FieldOffset(Offset = "0xA8")]
    public IterationDelegate OnPreIteration;

    [Token(Token = "0x4008006")]
    [FieldOffset(Offset = "0xB0")]
    public IterationDelegate OnPostIteration;

    [Token(Token = "0x4008007")]
    [FieldOffset(Offset = "0xB8")]
    public UpdateDelegate OnPreBend;

    [Token(Token = "0x4008008")]
    [FieldOffset(Offset = "0xC0")]
    public UpdateDelegate OnPostSolve;

    [Token(Token = "0x4008009")]
    [FieldOffset(Offset = "0xC8")]
    public UpdateDelegate OnStoreDefaultLocalState;

    [Token(Token = "0x400800A")]
    [FieldOffset(Offset = "0xD0")]
    public UpdateDelegate OnFixTransforms;

    [Token(Token = "0x60087E9")]
    [Address(RVA = "0x23D6C50", Offset = "0x23D5650", VA = "0x1823D6C50")]
    public IKEffector GetEffector(Transform t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087E9 token=0x60087E9 RVA=0x23D6C50");
    }

    [Token(Token = "0x60087EA")]
    [Address(RVA = "0x23D6E00", Offset = "0x23D5800", VA = "0x1823D6E00")]
    public FBIKChain GetChain(Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087EA token=0x60087EA RVA=0x23D6E00");
    }

    [Token(Token = "0x60087EB")]
    [Address(RVA = "0x23D6E50", Offset = "0x23D5850", VA = "0x1823D6E50")]
    public int GetChainIndex(Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087EB token=0x60087EB RVA=0x23D6E50");
    }

    [Token(Token = "0x60087EC")]
    [Address(RVA = "0x23D7040", Offset = "0x23D5A40", VA = "0x1823D7040")]
    public Node GetNode(int chainIndex, int nodeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087EC token=0x60087EC RVA=0x23D7040");
    }

    [Token(Token = "0x60087ED")]
    [Address(RVA = "0x23D7090", Offset = "0x23D5A90", VA = "0x1823D7090")]
    public void GetChainAndNodeIndexes(Transform transform, out int chainIndex, out int nodeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087ED token=0x60087ED RVA=0x23D7090");
    }

    [Token(Token = "0x60087EE")]
    [Address(RVA = "0x23D7110", Offset = "0x23D5B10", VA = "0x1823D7110", Slot = "6")]
    public override Point[] GetPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087EE token=0x60087EE RVA=0x23D7110");
    }

    [Token(Token = "0x60087EF")]
    [Address(RVA = "0x23D72E0", Offset = "0x23D5CE0", VA = "0x1823D72E0", Slot = "7")]
    public override Point GetPoint(Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087EF token=0x60087EF RVA=0x23D72E0");
    }

    [Token(Token = "0x60087F0")]
    [Address(RVA = "0x23D7500", Offset = "0x23D5F00", VA = "0x1823D7500", Slot = "4")]
    public override bool IsValid(ref string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087F0 token=0x60087F0 RVA=0x23D7500");
    }

    [Token(Token = "0x60087F1")]
    [Address(RVA = "0x23D7810", Offset = "0x23D6210", VA = "0x1823D7810", Slot = "9")]
    public override void StoreDefaultLocalState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087F1 token=0x60087F1 RVA=0x23D7810");
    }

    [Token(Token = "0x60087F2")]
    [Address(RVA = "0x23D7A50", Offset = "0x23D6450", VA = "0x1823D7A50", Slot = "8")]
    public override void FixTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087F2 token=0x60087F2 RVA=0x23D7A50");
    }

    [Token(Token = "0x60087F3")]
    [Address(RVA = "0x23D7D20", Offset = "0x23D6720", VA = "0x1823D7D20", Slot = "10")]
    protected override void OnInitiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087F3 token=0x60087F3 RVA=0x23D7D20");
    }

    [Token(Token = "0x60087F4")]
    [Address(RVA = "0x23D7EE0", Offset = "0x23D68E0", VA = "0x1823D7EE0")]
    private void CacheEffectorIndexes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087F4 token=0x60087F4 RVA=0x23D7EE0");
    }

    [Token(Token = "0x60087F5")]
    [Address(RVA = "0x23D8120", Offset = "0x23D6B20", VA = "0x1823D8120")]
    private void UpdateEndEffectors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087F5 token=0x60087F5 RVA=0x23D8120");
    }

    [Token(Token = "0x60087F6")]
    [Address(RVA = "0x23D81C0", Offset = "0x23D6BC0", VA = "0x1823D81C0")]
    private void UpdateNonEndEffectors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087F6 token=0x60087F6 RVA=0x23D81C0");
    }

    [Token(Token = "0x60087F7")]
    [Address(RVA = "0x23D8260", Offset = "0x23D6C60", VA = "0x1823D8260", Slot = "11")]
    protected override void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087F7 token=0x60087F7 RVA=0x23D8260");
    }

    [Token(Token = "0x60087F8")]
    [Address(RVA = "0x23D84A0", Offset = "0x23D6EA0", VA = "0x1823D84A0", Slot = "12")]
    protected virtual void ReadPose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087F8 token=0x60087F8 RVA=0x23D84A0");
    }

    [Token(Token = "0x60087F9")]
    [Address(RVA = "0x23D8860", Offset = "0x23D7260", VA = "0x1823D8860", Slot = "13")]
    protected virtual void Solve()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087F9 token=0x60087F9 RVA=0x23D8860");
    }

    [Token(Token = "0x60087FA")]
    [Address(RVA = "0x23D8AD0", Offset = "0x23D74D0", VA = "0x1823D8AD0", Slot = "14")]
    protected virtual void ApplyBendConstraints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087FA token=0x60087FA RVA=0x23D8AD0");
    }

    [Token(Token = "0x60087FB")]
    [Address(RVA = "0x23D8B10", Offset = "0x23D7510", VA = "0x1823D8B10", Slot = "15")]
    protected virtual void WritePose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087FB token=0x60087FB RVA=0x23D8B10");
    }

    [Token(Token = "0x60087FC")]
    [Address(RVA = "0x23D8C50", Offset = "0x23D7650", VA = "0x1823D8C50")]
    public IKSolverFullBody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060087FC token=0x60087FC RVA=0x23D8C50");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x20014CD")]
public abstract class Constraint
{
    [Token(Token = "0x4007E60")]
    [FieldOffset(Offset = "0x10")]
    public Transform transform;

    [Token(Token = "0x4007E61")]
    [FieldOffset(Offset = "0x18")]
    public float weight;

    [Token(Token = "0x170013B4")]
    public bool isValid
    {
        [Token(Token = "0x60085FA")]
        [Address(RVA = "0x2393560", Offset = "0x2391F60", VA = "0x182393560")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085FA token=0x60085FA RVA=0x2393560"); }
    }

    [Token(Token = "0x60085FB")]
    public abstract void UpdateConstraint();

    [Token(Token = "0x60085FC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected Constraint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085FC token=0x60085FC RVA=0x6C2000");
    }
}

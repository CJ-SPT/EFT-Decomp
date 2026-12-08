// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x20014EB")]
public class FABRIKChain
{
    [Token(Token = "0x4007F03")]
    [FieldOffset(Offset = "0x10")]
    public FABRIK ik;

    [Token(Token = "0x4007F04")]
    [FieldOffset(Offset = "0x18")]
    [Range(0f, 1f)]
    public float pull;

    [Token(Token = "0x4007F05")]
    [FieldOffset(Offset = "0x1C")]
    [Range(0f, 1f)]
    public float pin;

    [Token(Token = "0x4007F06")]
    [FieldOffset(Offset = "0x20")]
    public int[] children;

    [Token(Token = "0x60086EE")]
    [Address(RVA = "0x23AAC90", Offset = "0x23A9690", VA = "0x1823AAC90")]
    public bool IsValid(ref string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086EE token=0x60086EE RVA=0x23AAC90");
    }

    [Token(Token = "0x60086EF")]
    [Address(RVA = "0x23AAE20", Offset = "0x23A9820", VA = "0x1823AAE20")]
    public void Initiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086EF token=0x60086EF RVA=0x23AAE20");
    }

    [Token(Token = "0x60086F0")]
    [Address(RVA = "0x23AAE50", Offset = "0x23A9850", VA = "0x1823AAE50")]
    public void Stage1(FABRIKChain[] chain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086F0 token=0x60086F0 RVA=0x23AAE50");
    }

    [Token(Token = "0x60086F1")]
    [Address(RVA = "0x23AB0B0", Offset = "0x23A9AB0", VA = "0x1823AB0B0")]
    public void Stage2(Vector3 rootPosition, FABRIKChain[] chain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086F1 token=0x60086F1 RVA=0x23AB0B0");
    }

    [Token(Token = "0x60086F2")]
    [Address(RVA = "0x23AB370", Offset = "0x23A9D70", VA = "0x1823AB370")]
    private Vector3 GetCentroid(FABRIKChain[] chain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086F2 token=0x60086F2 RVA=0x23AB370");
    }

    [Token(Token = "0x60086F3")]
    [Address(RVA = "0x23AB640", Offset = "0x23AA040", VA = "0x1823AB640")]
    public FABRIKChain()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086F3 token=0x60086F3 RVA=0x23AB640");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Unity.Mathematics;
using UnityEngine;

namespace EFT.WboitSmoke;

[Token(Token = "0x2002216")]
internal sealed class EnvironmentStencilCache
{
    [Token(Token = "0x400C404")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<Vector3Int, float> _stencilFactorByCell;

    [Token(Token = "0x400C405")]
    [FieldOffset(Offset = "0x18")]
    private readonly float _cellSize;

    [Token(Token = "0x600DB82")]
    [Address(RVA = "0xBE6C80", Offset = "0xBE5680", VA = "0x180BE6C80")]
    public EnvironmentStencilCache(float cellSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB82 token=0x600DB82 RVA=0xBE6C80");
    }

    [Token(Token = "0x600DB83")]
    [Address(RVA = "0xBE6E00", Offset = "0xBE5800", VA = "0x180BE6E00")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB83 token=0x600DB83 RVA=0xBE6E00");
    }

    [Token(Token = "0x600DB84")]
    [Address(RVA = "0xBE6E50", Offset = "0xBE5850", VA = "0x180BE6E50")]
    public float GetStencilFactor(float3 worldPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB84 token=0x600DB84 RVA=0xBE6E50");
    }

    [Token(Token = "0x600DB85")]
    [Address(RVA = "0xBE7150", Offset = "0xBE5B50", VA = "0x180BE7150")]
    private Vector3Int GetCell(float3 worldPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB85 token=0x600DB85 RVA=0xBE7150");
    }

    [Token(Token = "0x600DB86")]
    [Address(RVA = "0xBE71E0", Offset = "0xBE5BE0", VA = "0x180BE71E0")]
    private static Vector3 ToVector3(float3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB86 token=0x600DB86 RVA=0xBE71E0");
    }
}

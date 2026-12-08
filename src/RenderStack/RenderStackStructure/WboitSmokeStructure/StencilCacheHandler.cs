// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Unity.Mathematics;
using UnityEngine;

namespace RenderStackStructure.WboitSmokeStructure;

[Token(Token = "0x20000EE")]
internal sealed class StencilCacheHandler
{
    [Token(Token = "0x4000718")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<Vector3Int, float> _stencilFactor;

    [Token(Token = "0x4000719")]
    [FieldOffset(Offset = "0x18")]
    private readonly float _cellSize;

    [Token(Token = "0x6000642")]
    [Address(RVA = "0x4AB6DE0", Offset = "0x4AB57E0", VA = "0x184AB6DE0")]
    public StencilCacheHandler(float cellSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000642 token=0x6000642 RVA=0x4AB6DE0");
    }

    [Token(Token = "0x6000643")]
    [Address(RVA = "0x4AB6F60", Offset = "0x4AB5960", VA = "0x184AB6F60")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000643 token=0x6000643 RVA=0x4AB6F60");
    }

    [Token(Token = "0x6000644")]
    [Address(RVA = "0x4AB6FB0", Offset = "0x4AB59B0", VA = "0x184AB6FB0")]
    public float GetStencilFactor(float3 worldPos, bool indoor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000644 token=0x6000644 RVA=0x4AB6FB0");
    }

    [Token(Token = "0x6000645")]
    [Address(RVA = "0xBE7150", Offset = "0xBE5B50", VA = "0x180BE7150")]
    private Vector3Int GetCell(float3 worldPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000645 token=0x6000645 RVA=0xBE7150");
    }

    [Token(Token = "0x6000646")]
    [Address(RVA = "0xBE71E0", Offset = "0xBE5BE0", VA = "0x180BE71E0")]
    private static Vector3 ToVector3(float3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000646 token=0x6000646 RVA=0xBE71E0");
    }
}

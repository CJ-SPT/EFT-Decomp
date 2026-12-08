// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001146")]
public readonly struct SourceBoundsCache
{
    [Token(Token = "0x40069E5")]
    [FieldOffset(Offset = "0x0")]
    public readonly Vector3 center;

    [Token(Token = "0x40069E6")]
    [FieldOffset(Offset = "0xC")]
    private readonly Vector3 _min;

    [Token(Token = "0x40069E7")]
    [FieldOffset(Offset = "0x18")]
    private readonly Vector3 _max;

    [Token(Token = "0x40069E8")]
    [FieldOffset(Offset = "0x24")]
    private readonly Vector3 _size;

    [Token(Token = "0x60071FF")]
    [Address(RVA = "0x21DB4C0", Offset = "0x21D9EC0", VA = "0x1821DB4C0")]
    public SourceBoundsCache(Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071FF token=0x60071FF RVA=0x21DB4C0");
    }

    [Token(Token = "0x6007200")]
    [Address(RVA = "0x21DB550", Offset = "0x21D9F50", VA = "0x1821DB550")]
    public Bounds ToBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007200 token=0x6007200 RVA=0x21DB550");
    }

    [Token(Token = "0x6007201")]
    [Address(RVA = "0x21DB5C0", Offset = "0x21D9FC0", VA = "0x1821DB5C0")]
    public bool IntersectsOBB(in AudioRoomAreaColliderCache cache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007201 token=0x6007201 RVA=0x21DB5C0");
    }
}

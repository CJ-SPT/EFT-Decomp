// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.VolumePropagation;

[Token(Token = "0x2002772")]
public sealed class PlayerCollisionProbe
{
    [Token(Token = "0x400DD49")]
    private const int COLLIDER_BUFFER_SIZE = 64;

    [Token(Token = "0x400DD4A")]
    [FieldOffset(Offset = "0x10")]
    private readonly Collider[] _buffer;

    [Token(Token = "0x400DD4B")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<IPlayer> _scratch;

    [Token(Token = "0x400DD4C")]
    [FieldOffset(Offset = "0x20")]
    private readonly HashSet<IPlayer> _dedup;

    [Token(Token = "0x600F6B0")]
    [Address(RVA = "0xE2F5B0", Offset = "0xE2DFB0", VA = "0x180E2F5B0")]
    public IReadOnlyList<IPlayer> Probe(Vector3 center, float radius)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6B0 token=0x600F6B0 RVA=0xE2F5B0");
    }

    [Token(Token = "0x600F6B1")]
    [Address(RVA = "0xE2F9F0", Offset = "0xE2E3F0", VA = "0x180E2F9F0")]
    public bool IntersectsAnyFilled(IPlayer player, VolumePropagationSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6B1 token=0x600F6B1 RVA=0xE2F9F0");
    }

    [Token(Token = "0x600F6B2")]
    [Address(RVA = "0xE2FD20", Offset = "0xE2E720", VA = "0x180E2FD20")]
    public PlayerCollisionProbe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6B2 token=0x600F6B2 RVA=0xE2FD20");
    }
}

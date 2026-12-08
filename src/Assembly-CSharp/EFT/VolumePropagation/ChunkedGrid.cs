// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.VolumePropagation;

[Token(Token = "0x200276A")]
public sealed class ChunkedGrid
{
    [Token(Token = "0x200276B")]
    private sealed class ChunkBits
    {
        [Token(Token = "0x400DD37")]
        [FieldOffset(Offset = "0x10")]
        public readonly BitArray Visited;

        [Token(Token = "0x400DD38")]
        [FieldOffset(Offset = "0x18")]
        public readonly BitArray Wall;

        [Token(Token = "0x400DD39")]
        [FieldOffset(Offset = "0x20")]
        public readonly BitArray InFrontier;

        [Token(Token = "0x600F67E")]
        [Address(RVA = "0xE2D590", Offset = "0xE2BF90", VA = "0x180E2D590")]
        public ChunkBits()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F67E token=0x600F67E RVA=0xE2D590");
        }
    }

    [Token(Token = "0x400DD36")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<long, ChunkBits> _chunks;

    [Token(Token = "0x600F671")]
    [Address(RVA = "0xE2C6E0", Offset = "0xE2B0E0", VA = "0x180E2C6E0")]
    public bool IsVisited(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F671 token=0x600F671 RVA=0xE2C6E0");
    }

    [Token(Token = "0x600F672")]
    [Address(RVA = "0xE2C810", Offset = "0xE2B210", VA = "0x180E2C810")]
    public bool IsWall(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F672 token=0x600F672 RVA=0xE2C810");
    }

    [Token(Token = "0x600F673")]
    [Address(RVA = "0xE2C940", Offset = "0xE2B340", VA = "0x180E2C940")]
    public bool IsInFrontier(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F673 token=0x600F673 RVA=0xE2C940");
    }

    [Token(Token = "0x600F674")]
    [Address(RVA = "0xE2CA70", Offset = "0xE2B470", VA = "0x180E2CA70")]
    public bool IsFilled(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F674 token=0x600F674 RVA=0xE2CA70");
    }

    [Token(Token = "0x600F675")]
    [Address(RVA = "0xE2CBC0", Offset = "0xE2B5C0", VA = "0x180E2CBC0")]
    public void SetVisited(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F675 token=0x600F675 RVA=0xE2CBC0");
    }

    [Token(Token = "0x600F676")]
    [Address(RVA = "0xE2CC90", Offset = "0xE2B690", VA = "0x180E2CC90")]
    public void ClearVisited(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F676 token=0x600F676 RVA=0xE2CC90");
    }

    [Token(Token = "0x600F677")]
    [Address(RVA = "0xE2CDC0", Offset = "0xE2B7C0", VA = "0x180E2CDC0")]
    public void SetWall(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F677 token=0x600F677 RVA=0xE2CDC0");
    }

    [Token(Token = "0x600F678")]
    [Address(RVA = "0xE2CE90", Offset = "0xE2B890", VA = "0x180E2CE90")]
    public void ClearWall(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F678 token=0x600F678 RVA=0xE2CE90");
    }

    [Token(Token = "0x600F679")]
    [Address(RVA = "0xE2CFC0", Offset = "0xE2B9C0", VA = "0x180E2CFC0")]
    public void SetInFrontier(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F679 token=0x600F679 RVA=0xE2CFC0");
    }

    [Token(Token = "0x600F67A")]
    [Address(RVA = "0xE2D090", Offset = "0xE2BA90", VA = "0x180E2D090")]
    public void ClearInFrontier(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F67A token=0x600F67A RVA=0xE2D090");
    }

    [Token(Token = "0x600F67B")]
    [Address(RVA = "0xE2D1C0", Offset = "0xE2BBC0", VA = "0x180E2D1C0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F67B token=0x600F67B RVA=0xE2D1C0");
    }

    [Token(Token = "0x600F67C")]
    [Address(RVA = "0xE2D250", Offset = "0xE2BC50", VA = "0x180E2D250")]
    private ChunkBits GetOrCreate(long key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F67C token=0x600F67C RVA=0xE2D250");
    }

    [Token(Token = "0x600F67D")]
    [Address(RVA = "0xE2D4D0", Offset = "0xE2BED0", VA = "0x180E2D4D0")]
    public ChunkedGrid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F67D token=0x600F67D RVA=0xE2D4D0");
    }
}

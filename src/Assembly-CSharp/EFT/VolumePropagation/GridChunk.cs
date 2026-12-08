// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.VolumePropagation;

[Token(Token = "0x200276E")]
public static class GridChunk
{
    [Token(Token = "0x400DD40")]
    public const int CHUNK_SIZE = 16;

    [Token(Token = "0x400DD41")]
    public const int CHUNK_BITS = 4096;

    [Token(Token = "0x400DD42")]
    public const int CELL_MASK = 15;

    [Token(Token = "0x400DD43")]
    public const int CHUNK_SHIFT = 4;

    [Token(Token = "0x400DD44")]
    [FieldOffset(Offset = "0x0")]
    public static readonly sbyte[] Dir26X;

    [Token(Token = "0x400DD45")]
    [FieldOffset(Offset = "0x8")]
    public static readonly sbyte[] Dir26Y;

    [Token(Token = "0x400DD46")]
    [FieldOffset(Offset = "0x10")]
    public static readonly sbyte[] Dir26Z;

    [Token(Token = "0x400DD47")]
    [FieldOffset(Offset = "0x18")]
    public static readonly byte[] Dir26DownPriorityOrder;

    [Token(Token = "0x400DD48")]
    [FieldOffset(Offset = "0x20")]
    public static readonly byte[] Dir26DefaultOrder;

    [Token(Token = "0x600F68D")]
    [Address(RVA = "0xE2F080", Offset = "0xE2DA80", VA = "0x180E2F080")]
    public static long ChunkKey(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F68D token=0x600F68D RVA=0xE2F080");
    }

    [Token(Token = "0x600F68E")]
    [Address(RVA = "0xE2F0B0", Offset = "0xE2DAB0", VA = "0x180E2F0B0")]
    public static int CellInChunk(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F68E token=0x600F68E RVA=0xE2F0B0");
    }

    [Token(Token = "0x600F68F")]
    [Address(RVA = "0xE2F0D0", Offset = "0xE2DAD0", VA = "0x180E2F0D0")]
    public static long PackPos(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F68F token=0x600F68F RVA=0xE2F0D0");
    }

    [Token(Token = "0x600F690")]
    [Address(RVA = "0xE2F0F0", Offset = "0xE2DAF0", VA = "0x180E2F0F0")]
    public static void UnpackPos(long packed, out int x, out int y, out int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F690 token=0x600F690 RVA=0xE2F0F0");
    }

    [Token(Token = "0x600F691")]
    [Address(RVA = "0xE2F110", Offset = "0xE2DB10", VA = "0x180E2F110")]
    public static int Dot26(int dirIdx, int dx, int dy, int dz)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F691 token=0x600F691 RVA=0xE2F110");
    }

    [Token(Token = "0x600F692")]
    [Address(RVA = "0xE2F1E0", Offset = "0xE2DBE0", VA = "0x180E2F1E0")]
    static GridChunk()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F692 token=0x600F692 RVA=0xE2F1E0");
    }
}

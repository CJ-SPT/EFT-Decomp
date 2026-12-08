// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Unity.Collections.LowLevel.Unsafe;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002C7")]
internal static class DetailChunkDecoding
{
    [Token(Token = "0x20002C8")]
    public struct WorkItem
    {
        [Token(Token = "0x4001286")]
        [FieldOffset(Offset = "0x0")]
        public uint Packed;

        [Token(Token = "0x4001287")]
        [FieldOffset(Offset = "0x4")]
        public uint OutputBase;

        [Token(Token = "0x4001288")]
        [FieldOffset(Offset = "0x8")]
        public uint UploadIndex;

        [Token(Token = "0x4001289")]
        [FieldOffset(Offset = "0xC")]
        public uint SourceCount;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x60012BD")]
        [Address(RVA = "0x4B7A410", Offset = "0x4B78E10", VA = "0x184B7A410")]
        public static uint Pack(int texelIndex, int prototypeIndex, int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012BD token=0x60012BD RVA=0x4B7A410");
        }
    }

    [Token(Token = "0x20002C9")]
    internal struct PayloadCursor
    {
        [Token(Token = "0x400128A")]
        [FieldOffset(Offset = "0x0")]
        [NativeDisableUnsafePtrRestriction]
        private readonly unsafe byte* _payload;

        [Token(Token = "0x400128B")]
        [FieldOffset(Offset = "0x8")]
        private readonly int _length;

        [Token(Token = "0x400128C")]
        [FieldOffset(Offset = "0xC")]
        public int Offset;

        [Token(Token = "0x1700074A")]
        public bool AtEnd
        {
            [Token(Token = "0x60012C1")]
            [Address(RVA = "0x4B7A5D0", Offset = "0x4B78FD0", VA = "0x184B7A5D0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C1 token=0x60012C1 RVA=0x4B7A5D0"); }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x60012BE")]
        [Address(RVA = "0x4B7A430", Offset = "0x4B78E30", VA = "0x184B7A430")]
        public unsafe PayloadCursor(byte* payload, int length)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012BE token=0x60012BE RVA=0x4B7A430");
        }

        [Token(Token = "0x60012BF")]
        [Address(RVA = "0x4B7A440", Offset = "0x4B78E40", VA = "0x184B7A440")]
        public unsafe bool CopyHeights(int texelsPerChunk, uint* packedHeights, int packedHeightsCapacity, out int error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012BF token=0x60012BF RVA=0x4B7A440");
        }

        [Token(Token = "0x60012C0")]
        [Address(RVA = "0x4B7A580", Offset = "0x4B78F80", VA = "0x184B7A580")]
        public bool TrySkipHeights(int texelsPerChunk, out int error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C0 token=0x60012C0 RVA=0x4B7A580");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x60012C2")]
        [Address(RVA = "0x4B7A5E0", Offset = "0x4B78FE0", VA = "0x184B7A5E0")]
        public void SkipPairs(int pairCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C2 token=0x60012C2 RVA=0x4B7A5E0");
        }

        [Token(Token = "0x60012C3")]
        [Address(RVA = "0x4B7A5F0", Offset = "0x4B78FF0", VA = "0x184B7A5F0")]
        private static long HeightBlockBytes(int texelsPerChunk)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C3 token=0x60012C3 RVA=0x4B7A5F0");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x60012C4")]
        [Address(RVA = "0x4B7A620", Offset = "0x4B79020", VA = "0x184B7A620")]
        public bool TryReadUsedPrototypes(out int usedPrototypes, out int error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C4 token=0x60012C4 RVA=0x4B7A620");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x60012C5")]
        [Address(RVA = "0x4B7A660", Offset = "0x4B79060", VA = "0x184B7A660")]
        public bool TryReadPrototype(int prototypeCount, out int prototypeIndex, out int pairCount, out int error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C5 token=0x60012C5 RVA=0x4B7A660");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x60012C6")]
        [Address(RVA = "0x4B7A720", Offset = "0x4B79120", VA = "0x184B7A720")]
        public void ReadPair(out int texelIndex, out int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C6 token=0x60012C6 RVA=0x4B7A720");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Token(Token = "0x60012C7")]
        [Address(RVA = "0x4B7A750", Offset = "0x4B79150", VA = "0x184B7A750")]
        private uint ReadUShort(int offset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C7 token=0x60012C7 RVA=0x4B7A750");
        }
    }

    [Token(Token = "0x400127B")]
    public const int ErrorPackedHeightsCapacity = 1;

    [Token(Token = "0x400127C")]
    public const int ErrorShortHeightBlock = 2;

    [Token(Token = "0x400127D")]
    public const int ErrorPrototypeHeader = 3;

    [Token(Token = "0x400127E")]
    public const int ErrorPrototypeIndex = 4;

    [Token(Token = "0x400127F")]
    public const int ErrorPairStream = 5;

    [Token(Token = "0x4001280")]
    public const int ErrorWorkItemCapacity = 6;

    [Token(Token = "0x4001281")]
    public const int ErrorInstanceCountMismatch = 7;

    [Token(Token = "0x4001282")]
    public const int ErrorWorkItemCountMismatch = 8;

    [Token(Token = "0x4001283")]
    public const int ErrorCellIndex = 9;

    [Token(Token = "0x4001284")]
    public const int ErrorTrailingBytes = 10;

    [Token(Token = "0x4001285")]
    public const int ErrorCountOverflow = 11;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x60012BB")]
    [Address(RVA = "0x4B7A3F0", Offset = "0x4B78DF0", VA = "0x184B7A3F0")]
    public static int HeightSampleCount(int texelsPerChunk)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012BB token=0x60012BB RVA=0x4B7A3F0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x60012BC")]
    [Address(RVA = "0x4B7A400", Offset = "0x4B78E00", VA = "0x184B7A400")]
    public static int PackedHeightUintCount(int texelsPerChunk)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012BC token=0x60012BC RVA=0x4B7A400");
    }
}

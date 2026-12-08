// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002CB")]
internal static class DetailChunkScan
{
    [Token(Token = "0x20002CC")]
    public struct Result
    {
        [Token(Token = "0x400128D")]
        [FieldOffset(Offset = "0x0")]
        public int WorkItems;

        [Token(Token = "0x400128E")]
        [FieldOffset(Offset = "0x4")]
        public int Instances;

        [Token(Token = "0x400128F")]
        [FieldOffset(Offset = "0x8")]
        public int MaxPrototype;

        [Token(Token = "0x4001290")]
        [FieldOffset(Offset = "0xC")]
        public int VisibleWorkItems;

        [Token(Token = "0x4001291")]
        [FieldOffset(Offset = "0x10")]
        public int VisibleInstances;
    }

    [Token(Token = "0x60012C9")]
    [Address(RVA = "0x4B7A8A0", Offset = "0x4B792A0", VA = "0x184B7A8A0")]
    public static unsafe bool TryMeasure(
        byte* chunk,
        int length,
        int texelsPerChunk,
        int bakedPrototypeCount,
        int visiblePrototypeCount,
        out Result result,
        out int error
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C9 token=0x60012C9 RVA=0x4B7A8A0");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.Utils;

[Token(Token = "0x20002BE")]
internal readonly struct GpuCopyRange
{
    [Token(Token = "0x400125E")]
    public const int ItemsPerGroup = 64;

    [Token(Token = "0x400125F")]
    [FieldOffset(Offset = "0x0")]
    public readonly uint SourceStart;

    [Token(Token = "0x4001260")]
    [FieldOffset(Offset = "0x4")]
    public readonly uint DestinationStart;

    [Token(Token = "0x4001261")]
    [FieldOffset(Offset = "0x8")]
    public readonly uint Count;

    [Token(Token = "0x4001262")]
    [FieldOffset(Offset = "0xC")]
    public readonly uint GroupStart;

    [Token(Token = "0x600128A")]
    [Address(RVA = "0x9093A0", Offset = "0x907DA0", VA = "0x1809093A0")]
    public GpuCopyRange(int sourceStart, int destinationStart, int count, int groupStart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600128A token=0x600128A RVA=0x9093A0");
    }

    [Token(Token = "0x600128B")]
    [Address(RVA = "0x4B76510", Offset = "0x4B74F10", VA = "0x184B76510")]
    public static int GroupCount(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600128B token=0x600128B RVA=0x4B76510");
    }
}

// Recovered from the matching RenderStack metadata and native instructions.
// Evidence: evidence/renderstack-utils-native.json and evidence/renderstack-utils-recovery.json.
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
        // Reimplemented token=0x600128A nativeRVA=0x9093A0.
        // Evidence: evidence/renderstack-utils-native.json.
        SourceStart = unchecked((uint)sourceStart);
        DestinationStart = unchecked((uint)destinationStart);
        Count = unchecked((uint)count);
        GroupStart = unchecked((uint)groupStart);
    }

    [Token(Token = "0x600128B")]
    [Address(RVA = "0x4B76510", Offset = "0x4B74F10", VA = "0x184B76510")]
    public static int GroupCount(int count)
    {
        // Reimplemented token=0x600128B nativeRVA=0x4B76510.
        // Evidence: evidence/renderstack-utils-native.json.
        return unchecked(count + ItemsPerGroup - 1) / ItemsPerGroup;
    }
}

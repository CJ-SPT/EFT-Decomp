// REVIEWED GAME SOURCE. Selected managed utility behavior recovered from native code.
// Evidence: evidence/renderstack-utility-next-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Unity.Mathematics;

namespace RenderStackStructure.Utils;

[Token(Token = "0x20002B6")]
internal readonly struct Bounds2
{
    [Token(Token = "0x400122C")]
    [FieldOffset(Offset = "0x0")]
    public readonly float2 Min;

    [Token(Token = "0x400122D")]
    [FieldOffset(Offset = "0x8")]
    public readonly float2 Max;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001265")]
    [Address(RVA = "0x26A9840", Offset = "0x26A8240", VA = "0x1826A9840")]
    public Bounds2(float2 min, float2 max)
    {
        // Reimplemented token=0x06001265 nativeRVA=0x26A9840.
        // Evidence: evidence/renderstack-utility-next-native.json.
        Min = min;
        Max = max;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001266")]
    [Address(RVA = "0x4B73E80", Offset = "0x4B72880", VA = "0x184B73E80")]
    public static Bounds2 FromCenterRadius(float2 center, float radius)
    {
        // Reimplemented token=0x06001266 nativeRVA=0x4B73E80.
        // Evidence: evidence/renderstack-utility-next-native.json.
        return new Bounds2(new float2(center.x - radius, center.y - radius), new float2(center.x + radius, center.y + radius));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6001267")]
    [Address(RVA = "0x4B73EC0", Offset = "0x4B728C0", VA = "0x184B73EC0")]
    public bool Overlaps(in Bounds2 other)
    {
        // Reimplemented token=0x06001267 nativeRVA=0x4B73EC0.
        // Evidence: evidence/renderstack-utility-next-native.json.
        return (Max.x >= other.Min.x & Max.y >= other.Min.y) & (other.Max.x >= Min.x & other.Max.y >= Min.y);
    }
}

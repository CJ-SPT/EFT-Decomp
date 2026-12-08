// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Unity.Collections;

namespace Audio.SpatialSystem.SpatialAudioCalculator;

[Token(Token = "0x20011CF")]
public struct ShortestPathResultData
{
    [Token(Token = "0x4006D65")]
    [FieldOffset(Offset = "0x0")]
    public float pathLength;

    [Token(Token = "0x4006D66")]
    [FieldOffset(Offset = "0x4")]
    public float energy;

    [Token(Token = "0x4006D67")]
    [FieldOffset(Offset = "0x8")]
    public int rayIndex;

    [Token(Token = "0x4006D68")]
    [FieldOffset(Offset = "0xC")]
    public bool found;

    [Token(Token = "0x4006D69")]
    [FieldOffset(Offset = "0x10")]
    public FixedList128Bytes<PathPointInfo> pathPoints;
}

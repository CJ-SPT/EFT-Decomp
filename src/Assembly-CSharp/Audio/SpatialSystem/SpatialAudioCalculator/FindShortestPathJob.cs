// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Audio.SpatialSystem.SpatialAudioCalculator;

[Token(Token = "0x20011C6")]
[BurstCompile]
public struct FindShortestPathJob : IJob
{
    [Token(Token = "0x4006D0B")]
    private const float INITIAL_SHORTEST_PATH_LENGTH = 3.4028235E+38f;

    [Token(Token = "0x4006D0C")]
    private const int INVALID_RAY_INDEX = -1;

    [Token(Token = "0x4006D0D")]
    private const byte STATUS_LISTENER_CLEAR = 1;

    [Token(Token = "0x4006D0E")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<float> rayMinPathLengths;

    [Token(Token = "0x4006D0F")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public NativeArray<float> rayEnergies;

    [Token(Token = "0x4006D10")]
    [FieldOffset(Offset = "0x20")]
    [ReadOnly]
    public NativeList<PathPointInfo> rayPathPointInfos;

    [Token(Token = "0x4006D11")]
    [FieldOffset(Offset = "0x28")]
    [ReadOnly]
    public NativeArray<byte> rayEndStatuses;

    [Token(Token = "0x4006D12")]
    [FieldOffset(Offset = "0x38")]
    [WriteOnly]
    public NativeArray<ShortestPathResultData> outputResult;

    [Token(Token = "0x6007584")]
    [Address(RVA = "0x221C260", Offset = "0x221AC60", VA = "0x18221C260", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007584 token=0x6007584 RVA=0x221C260");
    }
}

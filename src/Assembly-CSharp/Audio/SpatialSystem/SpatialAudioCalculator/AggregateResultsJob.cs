// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem.SpatialAudioCalculator.Data;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Audio.SpatialSystem.SpatialAudioCalculator;

[Token(Token = "0x20011D2")]
[BurstCompile]
internal struct AggregateResultsJob : IJob
{
    [Token(Token = "0x4006D73")]
    private const float ZERO_ENERGY = 0f;

    [Token(Token = "0x4006D74")]
    private const float FULL_ENERGY = 1f;

    [Token(Token = "0x4006D75")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<TransmissionPathResult> rayResults;

    [Token(Token = "0x4006D76")]
    [FieldOffset(Offset = "0x10")]
    [WriteOnly]
    public NativeArray<TransmissionPathResult> aggregatedResultBuffer;

    [Token(Token = "0x600759E")]
    [Address(RVA = "0x2220470", Offset = "0x221EE70", VA = "0x182220470", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600759E token=0x600759E RVA=0x2220470");
    }
}

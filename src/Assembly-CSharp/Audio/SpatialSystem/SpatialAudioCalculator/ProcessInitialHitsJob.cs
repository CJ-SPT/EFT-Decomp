// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Audio.SpatialSystem.SpatialAudioCalculator;

[Token(Token = "0x20011BF")]
[BurstCompile]
public struct ProcessInitialHitsJob : IJob
{
    [Token(Token = "0x4006CC7")]
    private const int HIT_INDEX_SOURCE_TO_LISTENER = 0;

    [Token(Token = "0x4006CC8")]
    private const int HIT_INDEX_LISTENER_TO_SOURCE = 1;

    [Token(Token = "0x4006CC9")]
    private const int RESULT_INDEX = 0;

    [Token(Token = "0x4006CCA")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<RaycastHit> hits;

    [Token(Token = "0x4006CCB")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public float3 sourceToListenerDirection;

    [Token(Token = "0x4006CCC")]
    [FieldOffset(Offset = "0x1C")]
    [ReadOnly]
    public float3 listenerToSourceDirection;

    [Token(Token = "0x4006CCD")]
    [FieldOffset(Offset = "0x28")]
    [ReadOnly]
    public float directDistance;

    [Token(Token = "0x4006CCE")]
    [FieldOffset(Offset = "0x30")]
    [WriteOnly]
    public NativeArray<EdgeCheckResult> checkResult;

    [Token(Token = "0x6007575")]
    [Address(RVA = "0x221A300", Offset = "0x2218D00", VA = "0x18221A300", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007575 token=0x6007575 RVA=0x221A300");
    }
}

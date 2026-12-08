// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Unity.Jobs;
using UnityEngine;

namespace Audio.SpatialSystem.SpatialAudioCalculator;

[Token(Token = "0x20011C3")]
public interface IAudioOcclusionCalculator : IDisposable
{
    [Token(Token = "0x170011E8")]
    bool IsCalculationInProgress
    {
        [Token(Token = "0x6007580")]
        get;
    }

    [Token(Token = "0x170011E9")]
    JobHandle LastJobHandle
    {
        [Token(Token = "0x6007581")]
        get;
    }

    [Token(Token = "0x600757C")]
    JobHandle StartCalculation(
        Vector3 listenerPosition,
        Vector3 sourcePosition,
        float maxDistance,
        [Optional] [DefaultParameterValue(1f)] float qualityFactor,
        [Optional] JobHandle inputDeps
    );

    [Token(Token = "0x600757D")]
    JobHandle UpdateCalculationStep([Optional] JobHandle inputDeps);

    [Token(Token = "0x600757E")]
    void CompleteCalculation();

    [Token(Token = "0x600757F")]
    float GetNormalizedPathScore();
}

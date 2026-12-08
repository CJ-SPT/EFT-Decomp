// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Audio.SpatialSystem.Data;
using Il2CppDummyDll;
using Unity.Jobs;
using UnityEngine;

namespace Audio.SpatialSystem.SpatialAudioCalculator.CombinedOcclusionCalculator;

[Token(Token = "0x20011DA")]
public class FakeAudioOcclusionCalculator : IAudioOcclusionCalculator, IDisposable
{
    [Token(Token = "0x170011F5")]
    public bool IsCalculationInProgress
    {
        [Token(Token = "0x60075BC")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
        get
        {
            // Reimplemented token=0x060075BC nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170011F6")]
    public JobHandle LastJobHandle
    {
        [Token(Token = "0x60075BD")]
        [Address(RVA = "0x113D180", Offset = "0x113BB80", VA = "0x18113D180", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075BD token=0x60075BD RVA=0x113D180"); }
    }

    [Token(Token = "0x60075BB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public FakeAudioOcclusionCalculator(TransmissionSettings settings, QueryParameters queryParams, float maxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075BB token=0x60075BB RVA=0x6C2000");
    }

    [Token(Token = "0x60075BE")]
    [Address(RVA = "0x113D180", Offset = "0x113BB80", VA = "0x18113D180", Slot = "4")]
    public JobHandle StartCalculation(
        Vector3 listenerPosition,
        Vector3 sourcePosition,
        float maxDistance,
        [Optional] [DefaultParameterValue(1f)] float qualityFactor,
        [Optional] JobHandle inputDeps
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075BE token=0x60075BE RVA=0x113D180");
    }

    [Token(Token = "0x60075BF")]
    [Address(RVA = "0x113D180", Offset = "0x113BB80", VA = "0x18113D180", Slot = "5")]
    public JobHandle UpdateCalculationStep([Optional] JobHandle inputDeps)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075BF token=0x60075BF RVA=0x113D180");
    }

    [Token(Token = "0x60075C0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void CompleteCalculation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075C0 token=0x60075C0 RVA=0x6C2000");
    }

    [Token(Token = "0x60075C1")]
    [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "7")]
    public float GetNormalizedPathScore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075C1 token=0x60075C1 RVA=0x7D5FC0");
    }

    [Token(Token = "0x60075C2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075C2 token=0x60075C2 RVA=0x6C2000");
    }
}

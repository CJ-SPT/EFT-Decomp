// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.Data;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem.Data;

[Serializable]
[Token(Token = "0x20011DE")]
public class ReflectionSettings
{
    [Token(Token = "0x4006DCB")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Number of initial rays cast for reflection sampling")]
    public QualityIntValue[] initialRaysCount;

    [Token(Token = "0x4006DCC")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Maximum number of reflections per ray")]
    public int maxReflections;

    [Token(Token = "0x4006DCD")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("Energy loss factor applied per reflection")]
    public float energyLossFactorPerReflection;

    [Token(Token = "0x4006DCE")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Minimum energy at maximum distance for reflections")]
    public float minEnergyAtMaxDistance;

    [Token(Token = "0x4006DCF")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<EAudioQuality, int> _initialRaysCountMap;

    [Token(Token = "0x60075C7")]
    [Address(RVA = "0x2223490", Offset = "0x2221E90", VA = "0x182223490")]
    public int GetRaysCountByQuality()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075C7 token=0x60075C7 RVA=0x2223490");
    }

    [Token(Token = "0x60075C8")]
    [Address(RVA = "0x2223630", Offset = "0x2222030", VA = "0x182223630")]
    public void Apply(ReflectionSettings newSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075C8 token=0x60075C8 RVA=0x2223630");
    }

    [Token(Token = "0x60075C9")]
    [Address(RVA = "0x22236C0", Offset = "0x22220C0", VA = "0x1822236C0")]
    public ReflectionSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075C9 token=0x60075C9 RVA=0x22236C0");
    }
}

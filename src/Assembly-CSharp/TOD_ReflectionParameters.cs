// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Serializable]
[Token(Token = "0x20000C1")]
public class TOD_ReflectionParameters
{
    [Token(Token = "0x40003DF")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Reflection probe mode.")]
    public TOD_ReflectionType Mode;

    [Token(Token = "0x40003E0")]
    [FieldOffset(Offset = "0x14")]
    [Tooltip("Clear flags to use for the reflection.")]
    public ReflectionProbeClearFlags ClearFlags;

    [Token(Token = "0x40003E1")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Layers to include in the reflection.")]
    public LayerMask CullingMask;

    [Token(Token = "0x40003E2")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("Time slicing behaviour to spread out rendering cost over multiple frames.")]
    public ReflectionProbeTimeSlicingMode TimeSlicing;

    [Token(Token = "0x40003E3")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Refresh interval of the reflection cubemap in seconds.")]
    [TOD_Min(0f)]
    public float UpdateInterval;

    [Token(Token = "0x6000445")]
    [Address(RVA = "0x7285C0", Offset = "0x726FC0", VA = "0x1807285C0")]
    public TOD_ReflectionParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000445 token=0x6000445 RVA=0x7285C0");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000BE")]
public class TOD_LightParameters
{
    [Token(Token = "0x40003D9")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Refresh interval of the light source position in seconds.")]
    [TOD_Min(0f)]
    public float UpdateInterval;

    [Token(Token = "0x40003DA")]
    [FieldOffset(Offset = "0x14")]
    [Tooltip(
        "Controls how low the light source is allowed to go.\n = -1 light source can go as low as it wants.\n = 0 light source will never go below the horizon.\n = +1 light source will never leave zenith."
    )]
    [TOD_Range(-1f, 1f)]
    public float MinimumHeight;

    [Token(Token = "0x6000442")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TOD_LightParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000442 token=0x6000442 RVA=0x6C2000");
    }
}

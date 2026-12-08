// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000BF")]
public class TOD_FogParameters
{
    [Token(Token = "0x40003DB")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Fog color mode.")]
    public TOD_FogType Mode;

    [Token(Token = "0x40003DC")]
    [FieldOffset(Offset = "0x14")]
    [Tooltip("Fog color sampling height.\n = 0 fog is atmosphere color at horizon.\n = 1 fog is atmosphere color at zenith.")]
    [TOD_Range(0f, 1f)]
    public float HeightBias;

    [Token(Token = "0x6000443")]
    [Address(RVA = "0x7285A0", Offset = "0x726FA0", VA = "0x1807285A0")]
    public TOD_FogParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000443 token=0x6000443 RVA=0x7285A0");
    }
}

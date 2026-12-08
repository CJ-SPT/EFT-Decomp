// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000C0")]
public class TOD_AmbientParameters
{
    [Token(Token = "0x40003DD")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Ambient light mode.")]
    public TOD_AmbientType Mode;

    [Token(Token = "0x40003DE")]
    [FieldOffset(Offset = "0x14")]
    [Tooltip("Refresh interval of the ambient light probe in seconds.")]
    [TOD_Min(0f)]
    public float UpdateInterval;

    [Token(Token = "0x6000444")]
    [Address(RVA = "0x7285B0", Offset = "0x726FB0", VA = "0x1807285B0")]
    public TOD_AmbientParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000444 token=0x6000444 RVA=0x7285B0");
    }
}

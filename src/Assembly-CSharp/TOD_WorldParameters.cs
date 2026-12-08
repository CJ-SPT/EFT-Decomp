// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000B7")]
public class TOD_WorldParameters
{
    [Token(Token = "0x40003AD")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Latitude of the current location in degrees.")]
    [Range(-90f, 90f)]
    public float Latitude;

    [Token(Token = "0x40003AE")]
    [FieldOffset(Offset = "0x14")]
    [Tooltip("Longitude of the current location in degrees.")]
    [Range(-180f, 180f)]
    public float Longitude;

    [Token(Token = "0x40003AF")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("UTC/GMT time zone of the current location in hours.")]
    [Range(-14f, 14f)]
    public float UTC;

    [Token(Token = "0x600043B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TOD_WorldParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600043B token=0x600043B RVA=0x6C2000");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem.Data;

[Serializable]
[Token(Token = "0x20011E5")]
public struct PortalData
{
    [Token(Token = "0x4006E01")]
    [FieldOffset(Offset = "0x0")]
    public int id;

    [Token(Token = "0x4006E02")]
    [FieldOffset(Offset = "0x4")]
    public Vector3 position;

    [Token(Token = "0x4006E03")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 normal;

    [Token(Token = "0x4006E04")]
    [FieldOffset(Offset = "0x1C")]
    public float cost;

    [Token(Token = "0x4006E05")]
    [FieldOffset(Offset = "0x20")]
    public float depth;

    [Token(Token = "0x4006E06")]
    [FieldOffset(Offset = "0x24")]
    public byte state;

    [Token(Token = "0x4006E07")]
    [FieldOffset(Offset = "0x26")]
    public short startIndex;

    [Token(Token = "0x4006E08")]
    [FieldOffset(Offset = "0x28")]
    public short indoorRoomsCount;

    [Token(Token = "0x60075D9")]
    [Address(RVA = "0x2224B90", Offset = "0x2223590", VA = "0x182224B90")]
    public PortalData(
        int id,
        Vector3 position,
        Vector3 normal,
        float cost,
        byte state,
        float depth,
        short startIndex,
        short indoorRoomsCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075D9 token=0x60075D9 RVA=0x2224B90");
    }

    [Token(Token = "0x60075DA")]
    [Address(RVA = "0x2224BF0", Offset = "0x22235F0", VA = "0x182224BF0")]
    public static PortalData Default()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075DA token=0x60075DA RVA=0x2224BF0");
    }
}

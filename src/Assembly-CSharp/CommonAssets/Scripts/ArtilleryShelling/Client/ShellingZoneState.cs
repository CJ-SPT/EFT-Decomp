// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.ArtilleryShelling.Client;

[Token(Token = "0x200162D")]
public class ShellingZoneState
{
    [Token(Token = "0x4008524")]
    [FieldOffset(Offset = "0x10")]
    public string zoneId;

    [Token(Token = "0x4008525")]
    [FieldOffset(Offset = "0x18")]
    public int volleyFinished;

    [Token(Token = "0x4008526")]
    [FieldOffset(Offset = "0x1C")]
    public int shotsComplete;

    [Token(Token = "0x4008527")]
    [FieldOffset(Offset = "0x20")]
    public int volleyPause;

    [Token(Token = "0x4008528")]
    [FieldOffset(Offset = "0x24")]
    public bool inShelling;

    [Token(Token = "0x4008529")]
    [FieldOffset(Offset = "0x28")]
    public Vector3 center;

    [Token(Token = "0x400852A")]
    [FieldOffset(Offset = "0x38")]
    public Vector3[] shellingPoints;

    [Token(Token = "0x6008E83")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ShellingZoneState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E83 token=0x6008E83 RVA=0x6C2000");
    }
}

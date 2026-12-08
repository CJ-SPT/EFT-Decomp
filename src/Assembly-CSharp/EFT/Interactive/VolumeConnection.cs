// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Serializable]
[Token(Token = "0x20035DF")]
public class VolumeConnection
{
    [Token(Token = "0x40113F4")]
    [FieldOffset(Offset = "0x10")]
    public BetterPropagationVolume Volume;

    [Token(Token = "0x40113F5")]
    [FieldOffset(Offset = "0x18")]
    public EVolumeRelations Relations;

    [Token(Token = "0x40113F6")]
    [FieldOffset(Offset = "0x1C")]
    [Range(0f, 1f)]
    public float ConnectionAudibility;

    [Token(Token = "0x40113F7")]
    [FieldOffset(Offset = "0x20")]
    public bool UseManualAudibilitySettings;

    [Token(Token = "0x40113F8")]
    [FieldOffset(Offset = "0x24")]
    [HideInInspector]
    public EVolumeRelationsMask RelationsMask;

    [Token(Token = "0x6014ADF")]
    [Address(RVA = "0x13C3180", Offset = "0x13C1B80", VA = "0x1813C3180")]
    public VolumeConnection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ADF token=0x6014ADF RVA=0x13C3180");
    }
}

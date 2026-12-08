// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000A1E")]
[GenerateBinarySerialization]
public sealed class WeightedLootPointSpawnPosition
{
    [Token(Token = "0x4003C72")]
    [FieldOffset(Offset = "0x10")]
    public string Name;

    [Token(Token = "0x4003C73")]
    [FieldOffset(Offset = "0x18")]
    public float Weight;

    [Token(Token = "0x4003C74")]
    [FieldOffset(Offset = "0x20")]
    public ClassVector3 Position;

    [Token(Token = "0x4003C75")]
    [FieldOffset(Offset = "0x28")]
    public ClassVector3 Rotation;

    [Token(Token = "0x600482B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public WeightedLootPointSpawnPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600482B token=0x600482B RVA=0x6C2000");
    }

    [Token(Token = "0x600482C")]
    [Address(RVA = "0x1DCCB80", Offset = "0x1DCB580", VA = "0x181DCCB80")]
    public WeightedLootPointSpawnPosition(Vector3 position, Vector3 rotationEuler, float weight, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600482C token=0x600482C RVA=0x1DCCB80");
    }
}

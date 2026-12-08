// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer;

[Token(Token = "0x2000369")]
internal readonly struct CloudSunState
{
    [Token(Token = "0x40016D4")]
    [FieldOffset(Offset = "0x0")]
    public readonly Light Light;

    [Token(Token = "0x40016D5")]
    [FieldOffset(Offset = "0x8")]
    public readonly bool HasSun;

    [Token(Token = "0x40016D6")]
    [FieldOffset(Offset = "0xC")]
    public readonly Vector3 Direction;

    [Token(Token = "0x40016D7")]
    [FieldOffset(Offset = "0x18")]
    public readonly Vector3 Right;

    [Token(Token = "0x40016D8")]
    [FieldOffset(Offset = "0x24")]
    public readonly Vector3 Up;

    [Token(Token = "0x40016D9")]
    [FieldOffset(Offset = "0x30")]
    public readonly Color Color;

    [Token(Token = "0x40016DA")]
    [FieldOffset(Offset = "0x40")]
    public readonly Vector3Int RotationKey;

    [Token(Token = "0x6001705")]
    [Address(RVA = "0x4A58ED0", Offset = "0x4A578D0", VA = "0x184A58ED0")]
    private CloudSunState(Light light, Vector3 direction, Vector3 right, Vector3 up, Color color, Vector3Int rotationKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001705 token=0x6001705 RVA=0x4A58ED0");
    }

    [Token(Token = "0x6001706")]
    [Address(RVA = "0x4A59060", Offset = "0x4A57A60", VA = "0x184A59060")]
    public static CloudSunState Create(Light sun)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001706 token=0x6001706 RVA=0x4A59060");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.AutoexposureStructure;

[Token(Token = "0x20000D4")]
public struct AutoexposureSettings : IEquatable<AutoexposureSettings>
{
    [Token(Token = "0x40006BB")]
    public const float MinTargetGrey = 0.001f;

    [Token(Token = "0x40006BC")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x40006BD")]
    [FieldOffset(Offset = "0x4")]
    public float TargetGrey;

    [Token(Token = "0x40006BE")]
    [FieldOffset(Offset = "0x8")]
    public Vector2 Range;

    [Token(Token = "0x40006BF")]
    [FieldOffset(Offset = "0x10")]
    public float Speed;

    [Token(Token = "0x60005D6")]
    [Address(RVA = "0x4AB0F60", Offset = "0x4AAF960", VA = "0x184AB0F60", Slot = "4")]
    public bool Equals(AutoexposureSettings other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005D6 token=0x60005D6 RVA=0x4AB0F60");
    }

    [Token(Token = "0x60005D7")]
    [Address(RVA = "0x4AB1000", Offset = "0x4AAFA00", VA = "0x184AB1000")]
    public static void Normalize(ref AutoexposureSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005D7 token=0x60005D7 RVA=0x4AB1000");
    }
}

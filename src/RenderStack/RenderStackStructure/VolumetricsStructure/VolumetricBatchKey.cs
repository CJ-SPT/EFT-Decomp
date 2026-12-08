// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.VolumetricsStructure;

[Token(Token = "0x2000121")]
public readonly struct VolumetricBatchKey : IEquatable<VolumetricBatchKey>
{
    [Token(Token = "0x40008F2")]
    [FieldOffset(Offset = "0x0")]
    public readonly VolumetricLightKind Kind;

    [Token(Token = "0x40008F3")]
    [FieldOffset(Offset = "0x8")]
    public readonly Texture Cookie;

    [Token(Token = "0x60007AA")]
    [Address(RVA = "0xBD8BE0", Offset = "0xBD75E0", VA = "0x180BD8BE0")]
    public VolumetricBatchKey(VolumetricLightKind kind, Texture cookie)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007AA token=0x60007AA RVA=0xBD8BE0");
    }

    [Token(Token = "0x60007AB")]
    [Address(RVA = "0x4AD1940", Offset = "0x4AD0340", VA = "0x184AD1940", Slot = "4")]
    public bool Equals(VolumetricBatchKey other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007AB token=0x60007AB RVA=0x4AD1940");
    }

    [Token(Token = "0x60007AC")]
    [Address(RVA = "0x4AD1960", Offset = "0x4AD0360", VA = "0x184AD1960", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007AC token=0x60007AC RVA=0x4AD1960");
    }

    [Token(Token = "0x60007AD")]
    [Address(RVA = "0x4AD19F0", Offset = "0x4AD03F0", VA = "0x184AD19F0", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007AD token=0x60007AD RVA=0x4AD19F0");
    }
}

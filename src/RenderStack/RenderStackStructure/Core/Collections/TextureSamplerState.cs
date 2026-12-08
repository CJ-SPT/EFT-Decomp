// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003F7")]
internal readonly struct TextureSamplerState
{
    [Token(Token = "0x40019D9")]
    [FieldOffset(Offset = "0x0")]
    public readonly FilterMode Filter;

    [Token(Token = "0x40019DA")]
    [FieldOffset(Offset = "0x4")]
    public readonly TextureWrapMode WrapU;

    [Token(Token = "0x40019DB")]
    [FieldOffset(Offset = "0x8")]
    public readonly TextureWrapMode WrapV;

    [Token(Token = "0x40019DC")]
    [FieldOffset(Offset = "0xC")]
    public readonly TextureWrapMode WrapW;

    [Token(Token = "0x40019DD")]
    [FieldOffset(Offset = "0x10")]
    public readonly int AnisoLevel;

    [Token(Token = "0x40019DE")]
    [FieldOffset(Offset = "0x14")]
    public readonly float MipMapBias;

    [Token(Token = "0x6001AEC")]
    [Address(RVA = "0x4A96BB0", Offset = "0x4A955B0", VA = "0x184A96BB0")]
    public TextureSamplerState(
        FilterMode filter,
        TextureWrapMode wrapU,
        TextureWrapMode wrapV,
        TextureWrapMode wrapW,
        int anisoLevel,
        float mipMapBias
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AEC token=0x6001AEC RVA=0x4A96BB0");
    }

    [Token(Token = "0x6001AED")]
    [Address(RVA = "0x4A96BE0", Offset = "0x4A955E0", VA = "0x184A96BE0")]
    public void Apply(Texture texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AED token=0x6001AED RVA=0x4A96BE0");
    }
}

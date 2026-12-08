// REVIEWED GAME SOURCE. Native-backed texture list storage, descriptors and sampling.
// Evidence: evidence/renderstack-texture-lists-recovery.json and renderstack-leaf-accessors-recovery.json.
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
        // Reimplemented token=0x06001AEC nativeRVA=0x4A96BB0.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        Filter = filter;
        WrapU = wrapU;
        WrapV = wrapV;
        WrapW = wrapW;
        AnisoLevel = anisoLevel;
        MipMapBias = mipMapBias;
    }

    [Token(Token = "0x6001AED")]
    [Address(RVA = "0x4A96BE0", Offset = "0x4A955E0", VA = "0x184A96BE0")]
    public void Apply(Texture texture)
    {
        // Reimplemented token=0x06001AED nativeRVA=0x4A96BE0.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        texture.filterMode = Filter;
        texture.wrapModeU = WrapU;
        texture.wrapModeV = WrapV;
        texture.wrapModeW = WrapW;
        texture.anisoLevel = AnisoLevel;
        texture.mipMapBias = MipMapBias;
    }
}

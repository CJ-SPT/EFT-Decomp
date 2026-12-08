// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002E9")]
internal static class DetailPrototypeDrawUtility
{
    [Token(Token = "0x4001341")]
    private const string FoliageContract = "Foliage";

    [Token(Token = "0x4001342")]
    private const string SolidContract = "Solid";

    [Token(Token = "0x4001343")]
    private const string BillboardContract = "Billboard";

    [Token(Token = "0x4001344")]
    [FieldOffset(Offset = "0x0")]
    private static readonly ShaderTagId ContractTag;

    [Token(Token = "0x6001395")]
    [Address(RVA = "0x4B870B0", Offset = "0x4B85AB0", VA = "0x184B870B0")]
    public static bool IsSupported(DetailPrototypeAsset prototype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001395 token=0x6001395 RVA=0x4B870B0");
    }

    [Token(Token = "0x6001396")]
    [Address(RVA = "0x4B87150", Offset = "0x4B85B50", VA = "0x184B87150")]
    public static string ExpectedShaders(DetailPrototypeAsset prototype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001396 token=0x6001396 RVA=0x4B87150");
    }

    [Token(Token = "0x6001397")]
    [Address(RVA = "0x4B87310", Offset = "0x4B85D10", VA = "0x184B87310")]
    public static bool HasContract(DetailPrototypeAsset prototype, Shader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001397 token=0x6001397 RVA=0x4B87310");
    }

    [Token(Token = "0x6001398")]
    [Address(RVA = "0x4B875D0", Offset = "0x4B85FD0", VA = "0x184B875D0")]
    public static DetailDrawBinding CreateBinding(
        DetailPrototypeAsset prototype,
        Shader shader,
        Texture2DListStorage textures,
        DetailTextureDescriptors descriptors
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001398 token=0x6001398 RVA=0x4B875D0");
    }

    [Token(Token = "0x6001399")]
    [Address(RVA = "0x4B87950", Offset = "0x4B86350", VA = "0x184B87950")]
    public static bool TryGetKey(DetailPrototypeAsset prototype, int lod, out DetailDrawKey key, out DetailPrototypeAsset.Lod entry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001399 token=0x6001399 RVA=0x4B87950");
    }

    [Token(Token = "0x600139A")]
    [Address(RVA = "0x4B88150", Offset = "0x4B86B50", VA = "0x184B88150")]
    public static bool TryGetTexture(DetailPrototypeAsset prototype, out Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600139A token=0x600139A RVA=0x4B88150");
    }

    [Token(Token = "0x600139B")]
    [Address(RVA = "0x4B88320", Offset = "0x4B86D20", VA = "0x184B88320")]
    public static bool TryGetTexture(DetailPrototypeAsset prototype, Shader shader, out Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600139B token=0x600139B RVA=0x4B88320");
    }

    [Token(Token = "0x600139C")]
    [Address(RVA = "0x4B883B0", Offset = "0x4B86DB0", VA = "0x184B883B0")]
    public static bool TryGetTextures(DetailPrototypeAsset prototype, Shader shader, out Texture2D main, out Texture2D normal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600139C token=0x600139C RVA=0x4B883B0");
    }

    [Token(Token = "0x600139D")]
    [Address(RVA = "0x4B88740", Offset = "0x4B87140", VA = "0x184B88740")]
    public static Bounds MeshBounds(DetailPrototypeAsset prototype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600139D token=0x600139D RVA=0x4B88740");
    }

    [Token(Token = "0x600139E")]
    [Address(RVA = "0x4B889A0", Offset = "0x4B873A0", VA = "0x184B889A0")]
    private static Type Contract(DetailPrototypeAsset prototype, Shader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600139E token=0x600139E RVA=0x4B889A0");
    }

    [Token(Token = "0x600139F")]
    [Address(RVA = "0x4B88A90", Offset = "0x4B87490", VA = "0x184B88A90")]
    public static bool IsBillboard(Shader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600139F token=0x600139F RVA=0x4B88A90");
    }

    [Token(Token = "0x60013A0")]
    [Address(RVA = "0x4B88C00", Offset = "0x4B87600", VA = "0x184B88C00")]
    static DetailPrototypeDrawUtility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A0 token=0x60013A0 RVA=0x4B88C00");
    }
}

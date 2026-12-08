// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000D80")]
public static class GraphicsHelper
{
    [Token(Token = "0x40051BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static Material _blurMaterial;

    [Token(Token = "0x40051BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static Material _lerpMaterial;

    [Token(Token = "0x40051BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static Material _transformMaterial;

    [Token(Token = "0x40051BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static Material _colorBlendMaterial;

    [Token(Token = "0x40051BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private static Material _outlineMaterial;

    [Token(Token = "0x40051C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private static Material _getChannelMaterial;

    [Token(Token = "0x40051C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private static int _colorFieldID;

    [Token(Token = "0x40051C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    private static int _srcfactorFieldID;

    [Token(Token = "0x40051C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private static int _dstfactorFieldID;

    [Token(Token = "0x40051C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    private static int _operationFieldID;

    [Token(Token = "0x40051C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private static int _intensityFieldID;

    [Token(Token = "0x40051C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private static int _blurOffsets0FieldID;

    [Token(Token = "0x40051C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private static int _texAFieldID;

    [Token(Token = "0x40051C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private static int _texBFieldID;

    [Token(Token = "0x40051C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private static int _tFieldID;

    [Token(Token = "0x40051CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private static int _maskColorFieldID;

    [Token(Token = "0x40051CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private static int _addColorFieldID;

    [Token(Token = "0x40051CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    private static int _multColorFieldID;

    [Token(Token = "0x40051CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private static int _maskFieldID;

    [Token(Token = "0x40051CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    private static int _offsetsFieldID;

    [Token(Token = "0x40051CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private static bool _isFiledIdsInitialized;

    [Token(Token = "0x17000DF2")]
    private static Material BlurMaterial
    {
        [Token(Token = "0x6005CAE")]
        [Address(RVA = "0x1F9DC80", Offset = "0x1F9C680", VA = "0x181F9DC80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CAE token=0x6005CAE RVA=0x1F9DC80"); }
    }

    [Token(Token = "0x17000DF3")]
    private static Material LerpMaterial
    {
        [Token(Token = "0x6005CAF")]
        [Address(RVA = "0x1F9DE60", Offset = "0x1F9C860", VA = "0x181F9DE60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CAF token=0x6005CAF RVA=0x1F9DE60"); }
    }

    [Token(Token = "0x17000DF4")]
    private static Material TransformMaterial
    {
        [Token(Token = "0x6005CB0")]
        [Address(RVA = "0x1F9E040", Offset = "0x1F9CA40", VA = "0x181F9E040")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CB0 token=0x6005CB0 RVA=0x1F9E040"); }
    }

    [Token(Token = "0x17000DF5")]
    private static Material ColorBlendMaterial
    {
        [Token(Token = "0x6005CB1")]
        [Address(RVA = "0x1F9E220", Offset = "0x1F9CC20", VA = "0x181F9E220")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CB1 token=0x6005CB1 RVA=0x1F9E220"); }
    }

    [Token(Token = "0x17000DF6")]
    private static Material OutlineMaterial
    {
        [Token(Token = "0x6005CB2")]
        [Address(RVA = "0x1F9E400", Offset = "0x1F9CE00", VA = "0x181F9E400")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CB2 token=0x6005CB2 RVA=0x1F9E400"); }
    }

    [Token(Token = "0x17000DF7")]
    private static Material GetChannelMaterial
    {
        [Token(Token = "0x6005CB3")]
        [Address(RVA = "0x1F9E5E0", Offset = "0x1F9CFE0", VA = "0x181F9E5E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CB3 token=0x6005CB3 RVA=0x1F9E5E0"); }
    }

    [Token(Token = "0x6005CB4")]
    [Address(RVA = "0x1F9E7C0", Offset = "0x1F9D1C0", VA = "0x181F9E7C0")]
    private static void InitFieldIds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CB4 token=0x6005CB4 RVA=0x1F9E7C0");
    }

    [Token(Token = "0x6005CB5")]
    [Address(RVA = "0x1F9EAC0", Offset = "0x1F9D4C0", VA = "0x181F9EAC0")]
    public static void MakeBlur(RenderTexture source, RenderTexture temp, float blurInPixels, float intensity = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CB5 token=0x6005CB5 RVA=0x1F9EAC0");
    }

    [Token(Token = "0x6005CB6")]
    [Address(RVA = "0x1F9EB80", Offset = "0x1F9D580", VA = "0x181F9EB80")]
    public static void MakeBlur(RenderTexture source, RenderTexture temp, Vector2 blur, float intensity = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CB6 token=0x6005CB6 RVA=0x1F9EB80");
    }

    [Token(Token = "0x6005CB7")]
    [Address(RVA = "0x1F9EEB0", Offset = "0x1F9D8B0", VA = "0x181F9EEB0")]
    public static void LerpTextures(Texture textureA, Texture textureB, float t, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CB7 token=0x6005CB7 RVA=0x1F9EEB0");
    }

    [Token(Token = "0x6005CB8")]
    [Address(RVA = "0x1F9F150", Offset = "0x1F9DB50", VA = "0x181F9F150")]
    public static void GetChannel(Texture texture, int channel, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CB8 token=0x6005CB8 RVA=0x1F9F150");
    }

    [Token(Token = "0x6005CB9")]
    [Address(RVA = "0x1F9F200", Offset = "0x1F9DC00", VA = "0x181F9F200")]
    public static void GetChannel(Texture texture, Color mask, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CB9 token=0x6005CB9 RVA=0x1F9F200");
    }

    [Token(Token = "0x6005CBA")]
    [Address(RVA = "0x1F9F520", Offset = "0x1F9DF20", VA = "0x181F9F520")]
    public static void TransformTexture(Texture texture, Color add, Color multiply, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CBA token=0x6005CBA RVA=0x1F9F520");
    }

    [Token(Token = "0x6005CBB")]
    [Address(RVA = "0x1F9F900", Offset = "0x1F9E300", VA = "0x181F9F900")]
    public static void Treshold(Texture texture, float min, float max, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CBB token=0x6005CBB RVA=0x1F9F900");
    }

    [Token(Token = "0x6005CBC")]
    [Address(RVA = "0x1F9F950", Offset = "0x1F9E350", VA = "0x181F9F950")]
    public static void ColorBlend(
        Color color,
        RenderTexture destination,
        [Optional] [MetadataOffset(Offset = "0x1065A9")] BlendMode srcFactor,
        [Optional] [MetadataOffset(Offset = "0x1065AA")] BlendMode dstFactor,
        [Optional] [MetadataOffset(Offset = "0x1065AB")] BlendOp operation
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CBC token=0x6005CBC RVA=0x1F9F950");
    }

    [Token(Token = "0x6005CBD")]
    [Address(RVA = "0x1F9FB10", Offset = "0x1F9E510", VA = "0x181F9FB10")]
    public static void ColorBlend(
        CommandBuffer commandBuffer,
        Color color,
        RenderTexture destination,
        [Optional] [MetadataOffset(Offset = "0x1065AC")] BlendMode srcFactor,
        [Optional] [MetadataOffset(Offset = "0x1065AD")] BlendMode dstFactor,
        [Optional] [MetadataOffset(Offset = "0x1065AE")] BlendOp operation
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CBD token=0x6005CBD RVA=0x1F9FB10");
    }

    [Token(Token = "0x6005CBE")]
    [Address(RVA = "0x1F9FEB0", Offset = "0x1F9E8B0", VA = "0x181F9FEB0")]
    public static void TextureBlend(
        Texture texture,
        Color multiply,
        RenderTexture destination,
        [Optional] [MetadataOffset(Offset = "0x1065AF")] BlendMode srcFactor,
        [Optional] [MetadataOffset(Offset = "0x1065B0")] BlendMode dstFactor,
        [Optional] [MetadataOffset(Offset = "0x1065B1")] BlendOp operation
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CBE token=0x6005CBE RVA=0x1F9FEB0");
    }

    [Token(Token = "0x6005CBF")]
    [Address(RVA = "0x1FA0090", Offset = "0x1F9EA90", VA = "0x181FA0090")]
    public static void Outline(Texture texture, Color mask, Color color, float outlineWidthInPixels, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CBF token=0x6005CBF RVA=0x1FA0090");
    }

    [Token(Token = "0x6005CC0")]
    [Address(RVA = "0x1FA0510", Offset = "0x1F9EF10", VA = "0x181FA0510")]
    public static void DrawQuad(Material material, RenderTexture destination, int pass = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CC0 token=0x6005CC0 RVA=0x1FA0510");
    }

    [Token(Token = "0x6005CC1")]
    [Address(RVA = "0x1FA0850", Offset = "0x1F9F250", VA = "0x181FA0850")]
    public static void DrawFullscreenTriangle(CommandBuffer commandBuffer, Material material, RenderTexture destination, int pass = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CC1 token=0x6005CC1 RVA=0x1FA0850");
    }

    [Token(Token = "0x6005CC2")]
    [Address(RVA = "0x1FA0A70", Offset = "0x1F9F470", VA = "0x181FA0A70")]
    public static void SafeDestroy(UnityEngine.Object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CC2 token=0x6005CC2 RVA=0x1FA0A70");
    }
}

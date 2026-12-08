// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000033")]
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Color Adjustments/Color Correction (3D Lookup Texture)")]
public class ColorCorrectionLookup : PostEffectsBase
{
    [Token(Token = "0x4000164")]
    [FieldOffset(Offset = "0x30")]
    public Shader shader;

    [Token(Token = "0x4000165")]
    [FieldOffset(Offset = "0x38")]
    private Material material;

    [Token(Token = "0x4000166")]
    [FieldOffset(Offset = "0x40")]
    public Texture3D converted3DLut;

    [Token(Token = "0x4000167")]
    [FieldOffset(Offset = "0x48")]
    public string basedOnTempTex;

    [Token(Token = "0x4000168")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _scale;

    [Token(Token = "0x4000169")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _offset;

    [Token(Token = "0x400016A")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _clutTex;

    [Token(Token = "0x60000C3")]
    [Address(RVA = "0x6DB9E0", Offset = "0x6DA3E0", VA = "0x1806DB9E0", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C3 token=0x60000C3 RVA=0x6DB9E0");
    }

    [Token(Token = "0x60000C4")]
    [Address(RVA = "0x6DBAB0", Offset = "0x6DA4B0", VA = "0x1806DBAB0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C4 token=0x60000C4 RVA=0x6DBAB0");
    }

    [Token(Token = "0x60000C5")]
    [Address(RVA = "0x6DBC30", Offset = "0x6DA630", VA = "0x1806DBC30")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C5 token=0x60000C5 RVA=0x6DBC30");
    }

    [Token(Token = "0x60000C6")]
    [Address(RVA = "0x6DBDB0", Offset = "0x6DA7B0", VA = "0x1806DBDB0")]
    public void SetIdentityLut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C6 token=0x60000C6 RVA=0x6DBDB0");
    }

    [Token(Token = "0x60000C7")]
    [Address(RVA = "0x6DC180", Offset = "0x6DAB80", VA = "0x1806DC180")]
    public bool ValidDimensions(Texture2D tex2d)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C7 token=0x60000C7 RVA=0x6DC180");
    }

    [Token(Token = "0x60000C8")]
    [Address(RVA = "0x6DC2B0", Offset = "0x6DACB0", VA = "0x1806DC2B0")]
    public void Convert(Texture2D temp2DTex, string path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C8 token=0x60000C8 RVA=0x6DC2B0");
    }

    [Token(Token = "0x60000C9")]
    [Address(RVA = "0x6DC830", Offset = "0x6DB230", VA = "0x1806DC830")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C9 token=0x60000C9 RVA=0x6DC830");
    }

    [Token(Token = "0x60000CA")]
    [Address(RVA = "0x6DCB50", Offset = "0x6DB550", VA = "0x1806DCB50")]
    public ColorCorrectionLookup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CA token=0x60000CA RVA=0x6DCB50");
    }

    [Token(Token = "0x60000CB")]
    [Address(RVA = "0x6DCC20", Offset = "0x6DB620", VA = "0x1806DCC20")]
    static ColorCorrectionLookup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CB token=0x60000CB RVA=0x6DCC20");
    }
}

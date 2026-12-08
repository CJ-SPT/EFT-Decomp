// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000037")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Edge Detection/Crease Shading")]
internal class CreaseShading : PostEffectsBase
{
    [Token(Token = "0x4000183")]
    [FieldOffset(Offset = "0x30")]
    public float intensity;

    [Token(Token = "0x4000184")]
    [FieldOffset(Offset = "0x34")]
    public int softness;

    [Token(Token = "0x4000185")]
    [FieldOffset(Offset = "0x38")]
    public float spread;

    [Token(Token = "0x4000186")]
    [FieldOffset(Offset = "0x40")]
    public Shader blurShader;

    [Token(Token = "0x4000187")]
    [FieldOffset(Offset = "0x48")]
    private Material blurMaterial;

    [Token(Token = "0x4000188")]
    [FieldOffset(Offset = "0x50")]
    public Shader depthFetchShader;

    [Token(Token = "0x4000189")]
    [FieldOffset(Offset = "0x58")]
    private Material depthFetchMaterial;

    [Token(Token = "0x400018A")]
    [FieldOffset(Offset = "0x60")]
    public Shader creaseApplyShader;

    [Token(Token = "0x400018B")]
    [FieldOffset(Offset = "0x68")]
    private Material creaseApplyMaterial;

    [Token(Token = "0x60000DC")]
    [Address(RVA = "0x6DEC10", Offset = "0x6DD610", VA = "0x1806DEC10", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DC token=0x60000DC RVA=0x6DEC10");
    }

    [Token(Token = "0x60000DD")]
    [Address(RVA = "0x6DED80", Offset = "0x6DD780", VA = "0x1806DED80")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DD token=0x60000DD RVA=0x6DED80");
    }

    [Token(Token = "0x60000DE")]
    [Address(RVA = "0x6DF5B0", Offset = "0x6DDFB0", VA = "0x1806DF5B0")]
    public CreaseShading()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DE token=0x60000DE RVA=0x6DF5B0");
    }
}

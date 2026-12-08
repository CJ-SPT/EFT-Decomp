// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000040")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Rendering/Global Fog")]
internal class GlobalFog : PostEffectsBase
{
    [Token(Token = "0x40001DB")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("Apply distance-based fog?")]
    public bool distanceFog;

    [Token(Token = "0x40001DC")]
    [FieldOffset(Offset = "0x31")]
    [Tooltip("Distance fog is based on radial distance from camera when checked")]
    public bool useRadialDistance;

    [Token(Token = "0x40001DD")]
    [FieldOffset(Offset = "0x32")]
    [Tooltip("Apply height-based fog?")]
    public bool heightFog;

    [Token(Token = "0x40001DE")]
    [FieldOffset(Offset = "0x34")]
    [Tooltip("Fog top Y coordinate")]
    public float height;

    [Token(Token = "0x40001DF")]
    [FieldOffset(Offset = "0x38")]
    [Range(0.001f, 10f)]
    public float heightDensity;

    [Token(Token = "0x40001E0")]
    [FieldOffset(Offset = "0x3C")]
    [Tooltip("Push fog away from the camera by this amount")]
    public float startDistance;

    [Token(Token = "0x40001E1")]
    [FieldOffset(Offset = "0x40")]
    public Shader fogShader;

    [Token(Token = "0x40001E2")]
    [FieldOffset(Offset = "0x48")]
    private Material fogMaterial;

    [Token(Token = "0x60000F9")]
    [Address(RVA = "0x6E4890", Offset = "0x6E3290", VA = "0x1806E4890", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F9 token=0x60000F9 RVA=0x6E4890");
    }

    [Token(Token = "0x60000FA")]
    [Address(RVA = "0x6E4920", Offset = "0x6E3320", VA = "0x1806E4920")]
    [ImageEffectOpaque]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FA token=0x60000FA RVA=0x6E4920");
    }

    [Token(Token = "0x60000FB")]
    [Address(RVA = "0x6E54F0", Offset = "0x6E3EF0", VA = "0x1806E54F0")]
    private static void CustomGraphicsBlit(RenderTexture source, RenderTexture dest, Material fxMaterial, int passNr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FB token=0x60000FB RVA=0x6E54F0");
    }

    [Token(Token = "0x60000FC")]
    [Address(RVA = "0x6E5900", Offset = "0x6E4300", VA = "0x1806E5900")]
    public GlobalFog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FC token=0x60000FC RVA=0x6E5900");
    }
}

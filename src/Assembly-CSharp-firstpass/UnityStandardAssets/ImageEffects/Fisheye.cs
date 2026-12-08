// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x200003F")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Displacement/Fisheye")]
public class Fisheye : PostEffectsBase
{
    [Token(Token = "0x40001D7")]
    [FieldOffset(Offset = "0x30")]
    public float strengthX;

    [Token(Token = "0x40001D8")]
    [FieldOffset(Offset = "0x34")]
    public float strengthY;

    [Token(Token = "0x40001D9")]
    [FieldOffset(Offset = "0x38")]
    public Shader fishEyeShader;

    [Token(Token = "0x40001DA")]
    [FieldOffset(Offset = "0x40")]
    private Material fisheyeMaterial;

    [Token(Token = "0x60000F6")]
    [Address(RVA = "0x6E4600", Offset = "0x6E3000", VA = "0x1806E4600", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F6 token=0x60000F6 RVA=0x6E4600");
    }

    [Token(Token = "0x60000F7")]
    [Address(RVA = "0x6E4690", Offset = "0x6E3090", VA = "0x1806E4690")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F7 token=0x60000F7 RVA=0x6E4690");
    }

    [Token(Token = "0x60000F8")]
    [Address(RVA = "0x6E4830", Offset = "0x6E3230", VA = "0x1806E4830")]
    public Fisheye()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F8 token=0x60000F8 RVA=0x6E4830");
    }
}

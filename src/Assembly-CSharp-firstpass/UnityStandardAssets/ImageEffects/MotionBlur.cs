// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000044")]
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Blur/Motion Blur (Color Accumulation)")]
[RequireComponent(typeof(Camera))]
public class MotionBlur : ImageEffectBase
{
    [Token(Token = "0x40001EC")]
    [FieldOffset(Offset = "0x30")]
    public float blurAmount;

    [Token(Token = "0x40001ED")]
    [FieldOffset(Offset = "0x34")]
    public bool extraBlur;

    [Token(Token = "0x40001EE")]
    [FieldOffset(Offset = "0x38")]
    private RenderTexture accumTexture;

    [Token(Token = "0x40001EF")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _mainTex;

    [Token(Token = "0x40001F0")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _accumOrig;

    [Token(Token = "0x40001F1")]
    [FieldOffset(Offset = "0x40")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x6000109")]
    [Address(RVA = "0x6E63B0", Offset = "0x6E4DB0", VA = "0x1806E63B0", Slot = "5")]
    protected override void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000109 token=0x6000109 RVA=0x6E63B0");
    }

    [Token(Token = "0x600010A")]
    [Address(RVA = "0x6E6560", Offset = "0x6E4F60", VA = "0x1806E6560")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010A token=0x600010A RVA=0x6E6560");
    }

    [Token(Token = "0x600010B")]
    [Address(RVA = "0x6E65F0", Offset = "0x6E4FF0", VA = "0x1806E65F0")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010B token=0x600010B RVA=0x6E65F0");
    }

    [Token(Token = "0x600010C")]
    [Address(RVA = "0x6E6D60", Offset = "0x6E5760", VA = "0x1806E6D60")]
    public MotionBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010C token=0x600010C RVA=0x6E6D60");
    }

    [Token(Token = "0x600010D")]
    [Address(RVA = "0x6E6DB0", Offset = "0x6E57B0", VA = "0x1806E6DB0")]
    static MotionBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010D token=0x600010D RVA=0x6E6DB0");
    }
}

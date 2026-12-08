// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000053")]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Camera/Tilt Shift (Lens Blur)")]
internal class TiltShift : PostEffectsBase
{
    [Token(Token = "0x2000054")]
    public enum TiltShiftMode
    {
        [Token(Token = "0x400027E")]
        TiltShiftMode,

        [Token(Token = "0x400027F")]
        IrisMode,
    }

    [Token(Token = "0x2000055")]
    public enum TiltShiftQuality
    {
        [Token(Token = "0x4000281")]
        Preview,

        [Token(Token = "0x4000282")]
        Normal,

        [Token(Token = "0x4000283")]
        High,
    }

    [Token(Token = "0x4000273")]
    [FieldOffset(Offset = "0x30")]
    public TiltShiftMode mode;

    [Token(Token = "0x4000274")]
    [FieldOffset(Offset = "0x34")]
    public TiltShiftQuality quality;

    [Token(Token = "0x4000275")]
    [FieldOffset(Offset = "0x38")]
    [Range(0f, 15f)]
    public float blurArea;

    [Token(Token = "0x4000276")]
    [FieldOffset(Offset = "0x3C")]
    [Range(0f, 25f)]
    public float maxBlurSize;

    [Token(Token = "0x4000277")]
    [FieldOffset(Offset = "0x40")]
    [Range(0f, 1f)]
    public int downsample;

    [Token(Token = "0x4000278")]
    [FieldOffset(Offset = "0x48")]
    public Shader tiltShiftShader;

    [Token(Token = "0x4000279")]
    [FieldOffset(Offset = "0x50")]
    private Material tiltShiftMaterial;

    [Token(Token = "0x400027A")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _blurSize;

    [Token(Token = "0x400027B")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _blurArea;

    [Token(Token = "0x400027C")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _blurred;

    [Token(Token = "0x6000147")]
    [Address(RVA = "0x6EF5B0", Offset = "0x6EDFB0", VA = "0x1806EF5B0", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000147 token=0x6000147 RVA=0x6EF5B0");
    }

    [Token(Token = "0x6000148")]
    [Address(RVA = "0x6EF640", Offset = "0x6EE040", VA = "0x1806EF640")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000148 token=0x6000148 RVA=0x6EF640");
    }

    [Token(Token = "0x6000149")]
    [Address(RVA = "0x6EFA10", Offset = "0x6EE410", VA = "0x1806EFA10")]
    public TiltShift()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000149 token=0x6000149 RVA=0x6EFA10");
    }

    [Token(Token = "0x600014A")]
    [Address(RVA = "0x6EFA80", Offset = "0x6EE480", VA = "0x1806EFA80")]
    static TiltShift()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014A token=0x600014A RVA=0x6EFA80");
    }
}

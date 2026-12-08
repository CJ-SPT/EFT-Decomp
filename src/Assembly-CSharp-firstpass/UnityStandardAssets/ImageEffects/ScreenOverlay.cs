// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x200004A")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Other/Screen Overlay")]
public class ScreenOverlay : PostEffectsBase
{
    [Token(Token = "0x200004B")]
    public enum OverlayBlendMode
    {
        [Token(Token = "0x4000233")]
        Additive,

        [Token(Token = "0x4000234")]
        ScreenBlend,

        [Token(Token = "0x4000235")]
        Multiply,

        [Token(Token = "0x4000236")]
        Overlay,

        [Token(Token = "0x4000237")]
        AlphaBlend,
    }

    [Token(Token = "0x400022A")]
    [FieldOffset(Offset = "0x30")]
    public OverlayBlendMode blendMode;

    [Token(Token = "0x400022B")]
    [FieldOffset(Offset = "0x34")]
    public float intensity;

    [Token(Token = "0x400022C")]
    [FieldOffset(Offset = "0x38")]
    public Texture2D texture;

    [Token(Token = "0x400022D")]
    [FieldOffset(Offset = "0x40")]
    public Shader overlayShader;

    [Token(Token = "0x400022E")]
    [FieldOffset(Offset = "0x48")]
    private Material overlayMaterial;

    [Token(Token = "0x400022F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _uvTransform;

    [Token(Token = "0x4000230")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _intensity;

    [Token(Token = "0x4000231")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _overlay;

    [Token(Token = "0x6000130")]
    [Address(RVA = "0x6D4CC0", Offset = "0x6D36C0", VA = "0x1806D4CC0", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000130 token=0x6000130 RVA=0x6D4CC0");
    }

    [Token(Token = "0x6000131")]
    [Address(RVA = "0x6EC230", Offset = "0x6EAC30", VA = "0x1806EC230")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000131 token=0x6000131 RVA=0x6EC230");
    }

    [Token(Token = "0x6000132")]
    [Address(RVA = "0x6EC3B0", Offset = "0x6EADB0", VA = "0x1806EC3B0")]
    public ScreenOverlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000132 token=0x6000132 RVA=0x6EC3B0");
    }

    [Token(Token = "0x6000133")]
    [Address(RVA = "0x6EC410", Offset = "0x6EAE10", VA = "0x1806EC410")]
    static ScreenOverlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000133 token=0x6000133 RVA=0x6EC410");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x200004C")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Rendering/Screen Space Ambient Obscurance")]
internal class ScreenSpaceAmbientObscurance : PostEffectsBase
{
    [Token(Token = "0x4000238")]
    [FieldOffset(Offset = "0x30")]
    [Range(0f, 3f)]
    public float intensity;

    [Token(Token = "0x4000239")]
    [FieldOffset(Offset = "0x34")]
    [Range(0.1f, 3f)]
    public float radius;

    [Token(Token = "0x400023A")]
    [FieldOffset(Offset = "0x38")]
    [Range(0f, 3f)]
    public int blurIterations;

    [Token(Token = "0x400023B")]
    [FieldOffset(Offset = "0x3C")]
    [Range(0f, 5f)]
    public float blurFilterDistance;

    [Token(Token = "0x400023C")]
    [FieldOffset(Offset = "0x40")]
    [Range(0f, 1f)]
    public int downsample;

    [Token(Token = "0x400023D")]
    [FieldOffset(Offset = "0x48")]
    public Texture2D rand;

    [Token(Token = "0x400023E")]
    [FieldOffset(Offset = "0x50")]
    public Shader aoShader;

    [Token(Token = "0x400023F")]
    [FieldOffset(Offset = "0x58")]
    private Material aoMaterial;

    [Token(Token = "0x4000240")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _axis;

    [Token(Token = "0x4000241")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _aoTex;

    [Token(Token = "0x4000242")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _projInfo;

    [Token(Token = "0x4000243")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _projectionInv;

    [Token(Token = "0x4000244")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _rand;

    [Token(Token = "0x4000245")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _radius;

    [Token(Token = "0x4000246")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _radius2;

    [Token(Token = "0x4000247")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _intensity;

    [Token(Token = "0x4000248")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _blurFilterDistance;

    [Token(Token = "0x6000134")]
    [Address(RVA = "0x6EC4D0", Offset = "0x6EAED0", VA = "0x1806EC4D0", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000134 token=0x6000134 RVA=0x6EC4D0");
    }

    [Token(Token = "0x6000135")]
    [Address(RVA = "0x6EC560", Offset = "0x6EAF60", VA = "0x1806EC560")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000135 token=0x6000135 RVA=0x6EC560");
    }

    [Token(Token = "0x6000136")]
    [Address(RVA = "0x6EC6E0", Offset = "0x6EB0E0", VA = "0x1806EC6E0")]
    [ImageEffectOpaque]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000136 token=0x6000136 RVA=0x6EC6E0");
    }

    [Token(Token = "0x6000137")]
    [Address(RVA = "0x6ED0D0", Offset = "0x6EBAD0", VA = "0x1806ED0D0")]
    public ScreenSpaceAmbientObscurance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000137 token=0x6000137 RVA=0x6ED0D0");
    }

    [Token(Token = "0x6000138")]
    [Address(RVA = "0x6ED140", Offset = "0x6EBB40", VA = "0x1806ED140")]
    static ScreenSpaceAmbientObscurance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000138 token=0x6000138 RVA=0x6ED140");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Systems.Effects;

[Token(Token = "0x2000F8E")]
[RequireComponent(typeof(Camera))]
public class ScreenColorBlender : MonoBehaviour
{
    [Token(Token = "0x400611D")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x400611E")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Color _color1;

    [Token(Token = "0x400611F")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Color _color2;

    [Token(Token = "0x4006120")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private AnimationCurve _curve;

    [Token(Token = "0x4006121")]
    [FieldOffset(Offset = "0x50")]
    [Range(0f, 12f)]
    [SerializeField]
    private int _downsamplingValue;

    [Token(Token = "0x4006122")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private bool _useExistingTexture;

    [Token(Token = "0x4006123")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Texture2D _blendTexture;

    [Token(Token = "0x4006124")]
    [FieldOffset(Offset = "0x60")]
    [Range(0f, 1f)]
    [SerializeField]
    private float _blendValue;

    [Token(Token = "0x4006125")]
    [FieldOffset(Offset = "0x68")]
    private Material _material;

    [Token(Token = "0x4006126")]
    [FieldOffset(Offset = "0x70")]
    private Texture _texture;

    [Token(Token = "0x4006127")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _value;

    [Token(Token = "0x4006128")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _blendTex;

    [Token(Token = "0x6006957")]
    [Address(RVA = "0x211DEB0", Offset = "0x211C8B0", VA = "0x18211DEB0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006957 token=0x6006957 RVA=0x211DEB0");
    }

    [Token(Token = "0x6006958")]
    [Address(RVA = "0x211E090", Offset = "0x211CA90", VA = "0x18211E090")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006958 token=0x6006958 RVA=0x211E090");
    }

    [Token(Token = "0x6006959")]
    [Address(RVA = "0x211E210", Offset = "0x211CC10", VA = "0x18211E210")]
    private void OnRenderImage(RenderTexture source, RenderTexture destanation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006959 token=0x6006959 RVA=0x211E210");
    }

    [Token(Token = "0x600695A")]
    [Address(RVA = "0x211E300", Offset = "0x211CD00", VA = "0x18211E300")]
    private void GenerateTextureAndReassignMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600695A token=0x600695A RVA=0x211E300");
    }

    [Token(Token = "0x600695B")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ScreenColorBlender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600695B token=0x600695B RVA=0x6C3700");
    }

    [Token(Token = "0x600695C")]
    [Address(RVA = "0x211E670", Offset = "0x211D070", VA = "0x18211E670")]
    static ScreenColorBlender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600695C token=0x600695C RVA=0x211E670");
    }
}

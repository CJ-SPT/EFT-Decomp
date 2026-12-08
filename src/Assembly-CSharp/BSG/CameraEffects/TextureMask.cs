// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace BSG.CameraEffects;

[Token(Token = "0x20012F7")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/TextureMask")]
public class TextureMask : MonoBehaviour
{
    [Token(Token = "0x400730F")]
    private const string STRETCH_KEY = "_STRETCH";

    [Token(Token = "0x4007310")]
    [FieldOffset(Offset = "0x20")]
    public Shader Shader;

    [Token(Token = "0x4007311")]
    [FieldOffset(Offset = "0x28")]
    public Color Color;

    [Token(Token = "0x4007312")]
    [FieldOffset(Offset = "0x38")]
    public Texture Mask;

    [Token(Token = "0x4007313")]
    [FieldOffset(Offset = "0x40")]
    public bool Stretch;

    [Token(Token = "0x4007314")]
    [FieldOffset(Offset = "0x44")]
    public float Size;

    [Token(Token = "0x4007315")]
    [FieldOffset(Offset = "0x48")]
    private readonly HashSet<ITextureMaskHolder> _textureMaskHolders;

    [Token(Token = "0x4007316")]
    [FieldOffset(Offset = "0x50")]
    private Material _material;

    [Token(Token = "0x4007317")]
    [FieldOffset(Offset = "0x58")]
    private Camera _camera;

    [Token(Token = "0x4007318")]
    [FieldOffset(Offset = "0x60")]
    private SSAA _ssaa;

    [Token(Token = "0x4007319")]
    [FieldOffset(Offset = "0x68")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x400731A")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _color;

    [Token(Token = "0x400731B")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _mask;

    [Token(Token = "0x400731C")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _invMaskSize;

    [Token(Token = "0x400731D")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _invAspect;

    [Token(Token = "0x400731E")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _cameraAspect;

    [Token(Token = "0x6007B15")]
    [Address(RVA = "0x2271C10", Offset = "0x2270610", VA = "0x182271C10")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B15 token=0x6007B15 RVA=0x2271C10");
    }

    [Token(Token = "0x6007B16")]
    [Address(RVA = "0x2271CF0", Offset = "0x22706F0", VA = "0x182271CF0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B16 token=0x6007B16 RVA=0x2271CF0");
    }

    [Token(Token = "0x6007B17")]
    [Address(RVA = "0x2271D00", Offset = "0x2270700", VA = "0x182271D00")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B17 token=0x6007B17 RVA=0x2271D00");
    }

    [Token(Token = "0x6007B18")]
    [Address(RVA = "0x2271EB0", Offset = "0x22708B0", VA = "0x182271EB0")]
    private Material GetMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B18 token=0x6007B18 RVA=0x2271EB0");
    }

    [Token(Token = "0x6007B19")]
    [Address(RVA = "0x2272020", Offset = "0x2270A20", VA = "0x182272020")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B19 token=0x6007B19 RVA=0x2272020");
    }

    [Token(Token = "0x6007B1A")]
    [Address(RVA = "0x2272230", Offset = "0x2270C30", VA = "0x182272230")]
    public void ApplySettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B1A token=0x6007B1A RVA=0x2272230");
    }

    [Token(Token = "0x6007B1B")]
    [Address(RVA = "0x2272750", Offset = "0x2271150", VA = "0x182272750")]
    public void TryToEnable(ITextureMaskHolder textureMaskHolder, bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B1B token=0x6007B1B RVA=0x2272750");
    }

    [Token(Token = "0x6007B1C")]
    [Address(RVA = "0x2272820", Offset = "0x2271220", VA = "0x182272820")]
    public TextureMask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B1C token=0x6007B1C RVA=0x2272820");
    }

    [Token(Token = "0x6007B1D")]
    [Address(RVA = "0x2272920", Offset = "0x2271320", VA = "0x182272920")]
    static TextureMask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B1D token=0x6007B1D RVA=0x2272920");
    }
}

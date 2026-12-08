// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000DC3")]
public class MaskAndShadow : MonoBehaviour
{
    [Token(Token = "0x4005405")]
    [FieldOffset(Offset = "0x20")]
    public Shader Shader;

    [Token(Token = "0x4005406")]
    [FieldOffset(Offset = "0x28")]
    public Texture2D Mask;

    [Token(Token = "0x4005407")]
    [FieldOffset(Offset = "0x30")]
    [Header("Shadow")]
    public Vector2 ShadowShift;

    [Token(Token = "0x4005408")]
    [FieldOffset(Offset = "0x38")]
    public int ShadowBlurIterations;

    [Token(Token = "0x4005409")]
    [FieldOffset(Offset = "0x3C")]
    public float ShadowBlurStrength;

    [Token(Token = "0x400540A")]
    [FieldOffset(Offset = "0x40")]
    [Range(0f, 1f)]
    public float ShadowStrength;

    [Token(Token = "0x400540B")]
    [FieldOffset(Offset = "0x48")]
    private Camera _camera;

    [Token(Token = "0x400540C")]
    [FieldOffset(Offset = "0x50")]
    private Material _material;

    [Token(Token = "0x400540D")]
    [FieldOffset(Offset = "0x58")]
    private CommandBuffer _grabAlphaBuffer;

    [Token(Token = "0x400540E")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _mnSMaskTexture;

    [Token(Token = "0x6005E01")]
    [Address(RVA = "0x1FCEF40", Offset = "0x1FCD940", VA = "0x181FCEF40")]
    private Material GetMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E01 token=0x6005E01 RVA=0x1FCEF40");
    }

    [Token(Token = "0x6005E02")]
    [Address(RVA = "0x1FCF0B0", Offset = "0x1FCDAB0", VA = "0x181FCF0B0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E02 token=0x6005E02 RVA=0x1FCF0B0");
    }

    [Token(Token = "0x6005E03")]
    [Address(RVA = "0x1FCF350", Offset = "0x1FCDD50", VA = "0x181FCF350")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E03 token=0x6005E03 RVA=0x1FCF350");
    }

    [Token(Token = "0x6005E04")]
    [Address(RVA = "0x1FCF950", Offset = "0x1FCE350", VA = "0x181FCF950")]
    private void SetGrabAlphaBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E04 token=0x6005E04 RVA=0x1FCF950");
    }

    [Token(Token = "0x6005E05")]
    [Address(RVA = "0x1FD00D0", Offset = "0x1FCEAD0", VA = "0x181FD00D0")]
    private int BlurTex(CommandBuffer buffer, Material mat, int blurTex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E05 token=0x6005E05 RVA=0x1FD00D0");
    }

    [Token(Token = "0x6005E06")]
    [Address(RVA = "0x1FD0CC0", Offset = "0x1FCF6C0", VA = "0x181FD0CC0")]
    public MaskAndShadow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E06 token=0x6005E06 RVA=0x1FD0CC0");
    }

    [Token(Token = "0x6005E07")]
    [Address(RVA = "0x1FD0D20", Offset = "0x1FCF720", VA = "0x181FD0D20")]
    static MaskAndShadow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E07 token=0x6005E07 RVA=0x1FD0D20");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E35")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class Pixelation : MonoBehaviour
{
    [Token(Token = "0x2000E36")]
    public enum PixelationMode
    {
        [Token(Token = "0x40056B0")]
        Point = 0,

        [Token(Token = "0x40056B1")]
        CRT = 1,

        [Token(Token = "0x40056B2")]
        None = 10,
    }

    [Token(Token = "0x40056A3")]
    [FieldOffset(Offset = "0x20")]
    public bool On;

    [Token(Token = "0x40056A4")]
    [FieldOffset(Offset = "0x24")]
    public PixelationMode Mode;

    [Token(Token = "0x40056A5")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _pixelationShader;

    [Token(Token = "0x40056A6")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(2f, 2048f)]
    private float _blockCount;

    [Token(Token = "0x40056A7")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _alpha;

    [Token(Token = "0x40056A8")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Texture _pixelationMask;

    [Token(Token = "0x40056A9")]
    [FieldOffset(Offset = "0x40")]
    private Camera _camera;

    [Token(Token = "0x40056AA")]
    [FieldOffset(Offset = "0x48")]
    private Material _material;

    [Token(Token = "0x40056AB")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _pixelBlockCount;

    [Token(Token = "0x40056AC")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _pixelBlockSize;

    [Token(Token = "0x40056AD")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _mask;

    [Token(Token = "0x40056AE")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _alpha1;

    [Token(Token = "0x60060B0")]
    [Address(RVA = "0x201C750", Offset = "0x201B150", VA = "0x18201C750")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060B0 token=0x60060B0 RVA=0x201C750");
    }

    [Token(Token = "0x60060B1")]
    [Address(RVA = "0x201C7E0", Offset = "0x201B1E0", VA = "0x18201C7E0")]
    private void OnRenderImage(RenderTexture source, RenderTexture destanation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060B1 token=0x60060B1 RVA=0x201C7E0");
    }

    [Token(Token = "0x60060B2")]
    [Address(RVA = "0x201C8A0", Offset = "0x201B2A0", VA = "0x18201C8A0")]
    private Material GetMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060B2 token=0x60060B2 RVA=0x201C8A0");
    }

    [Token(Token = "0x60060B3")]
    [Address(RVA = "0x201CA10", Offset = "0x201B410", VA = "0x18201CA10")]
    private void SetMaterialProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060B3 token=0x60060B3 RVA=0x201CA10");
    }

    [Token(Token = "0x60060B4")]
    [Address(RVA = "0x201CC40", Offset = "0x201B640", VA = "0x18201CC40")]
    public Pixelation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060B4 token=0x60060B4 RVA=0x201CC40");
    }

    [Token(Token = "0x60060B5")]
    [Address(RVA = "0x201CCA0", Offset = "0x201B6A0", VA = "0x18201CCA0")]
    static Pixelation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060B5 token=0x60060B5 RVA=0x201CCA0");
    }
}

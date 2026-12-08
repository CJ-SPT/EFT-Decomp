// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace PostEffects;

[Token(Token = "0x2000F74")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public sealed class ContactShadows : MonoBehaviour
{
    [Token(Token = "0x400603E")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Light _light;

    [Token(Token = "0x400603F")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Range(0f, 5f)]
    private float _rejectionDepth;

    [Token(Token = "0x4006040")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    [Range(0f, 32f)]
    private int _sampleCount;

    [Token(Token = "0x4006041")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _temporalFilter;

    [Token(Token = "0x4006042")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _contrast;

    [Token(Token = "0x4006043")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private bool _downsample;

    [Token(Token = "0x4006044")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private NoiseTextureSet _noiseTextures;

    [Token(Token = "0x4006045")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [HideInInspector]
    private Shader _shader;

    [Token(Token = "0x4006046")]
    [FieldOffset(Offset = "0x50")]
    private Material _material;

    [Token(Token = "0x4006047")]
    [FieldOffset(Offset = "0x58")]
    private RenderTexture _prevMaskRT1;

    [Token(Token = "0x4006048")]
    [FieldOffset(Offset = "0x60")]
    private RenderTexture _prevMaskRT2;

    [Token(Token = "0x4006049")]
    [FieldOffset(Offset = "0x68")]
    private CommandBuffer _command1;

    [Token(Token = "0x400604A")]
    [FieldOffset(Offset = "0x70")]
    private CommandBuffer _command2;

    [Token(Token = "0x400604B")]
    [FieldOffset(Offset = "0x78")]
    private Matrix4x4 _previousVP;

    [Token(Token = "0x400604C")]
    [FieldOffset(Offset = "0xB8")]
    private Camera _camera;

    [Token(Token = "0x400604D")]
    [FieldOffset(Offset = "0xC0")]
    private SSAA _ssaa;

    [Token(Token = "0x400604E")]
    [FieldOffset(Offset = "0xC8")]
    private int _shadowMaskId;

    [Token(Token = "0x400604F")]
    [FieldOffset(Offset = "0xCC")]
    private int _prevMaskId;

    [Token(Token = "0x4006050")]
    [FieldOffset(Offset = "0xD0")]
    private int _tempMaskId;

    [Token(Token = "0x4006051")]
    [FieldOffset(Offset = "0xD4")]
    private int _unfilteredMaskID;

    [Token(Token = "0x4006052")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _depth;

    [Token(Token = "0x4006053")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _contrast1;

    [Token(Token = "0x4006054")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _count;

    [Token(Token = "0x4006055")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _convergence;

    [Token(Token = "0x4006056")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _lightVector;

    [Token(Token = "0x4006057")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _noiseScale;

    [Token(Token = "0x4006058")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _noiseTex;

    [Token(Token = "0x4006059")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _reprojection;

    [Token(Token = "0x6006891")]
    [Address(RVA = "0x21072B0", Offset = "0x2105CB0", VA = "0x1821072B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006891 token=0x6006891 RVA=0x21072B0");
    }

    [Token(Token = "0x6006892")]
    [Address(RVA = "0x21072D0", Offset = "0x2105CD0", VA = "0x1821072D0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006892 token=0x6006892 RVA=0x21072D0");
    }

    [Token(Token = "0x6006893")]
    [Address(RVA = "0x21072E0", Offset = "0x2105CE0", VA = "0x1821072E0")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006893 token=0x6006893 RVA=0x21072E0");
    }

    [Token(Token = "0x6006894")]
    [Address(RVA = "0x2107740", Offset = "0x2106140", VA = "0x182107740")]
    private void SetMaterialValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006894 token=0x6006894 RVA=0x2107740");
    }

    [Token(Token = "0x6006895")]
    [Address(RVA = "0x2107910", Offset = "0x2106310", VA = "0x182107910")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006895 token=0x6006895 RVA=0x2107910");
    }

    [Token(Token = "0x6006896")]
    [Address(RVA = "0x2107D60", Offset = "0x2106760", VA = "0x182107D60")]
    private void OnPreCull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006896 token=0x6006896 RVA=0x2107D60");
    }

    [Token(Token = "0x6006897")]
    [Address(RVA = "0x2107E80", Offset = "0x2106880", VA = "0x182107E80")]
    private void OnPreRender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006897 token=0x6006897 RVA=0x2107E80");
    }

    [Token(Token = "0x6006898")]
    [Address(RVA = "0x2108050", Offset = "0x2106A50", VA = "0x182108050")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006898 token=0x6006898 RVA=0x2108050");
    }

    [Token(Token = "0x6006899")]
    [Address(RVA = "0x2108280", Offset = "0x2106C80", VA = "0x182108280")]
    private static Matrix4x4 CalculateVPMatrix()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006899 token=0x6006899 RVA=0x2108280");
    }

    [Token(Token = "0x600689A")]
    [Address(RVA = "0x2108500", Offset = "0x2106F00", VA = "0x182108500")]
    private Vector2 GetScreenSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600689A token=0x600689A RVA=0x2108500");
    }

    [Token(Token = "0x600689B")]
    [Address(RVA = "0x2108780", Offset = "0x2107180", VA = "0x182108780")]
    private void UpdateTempObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600689B token=0x600689B RVA=0x2108780");
    }

    [Token(Token = "0x600689C")]
    [Address(RVA = "0x21092C0", Offset = "0x2107CC0", VA = "0x1821092C0")]
    private void BuildCommandBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600689C token=0x600689C RVA=0x21092C0");
    }

    [Token(Token = "0x600689D")]
    [Address(RVA = "0x2109BA0", Offset = "0x21085A0", VA = "0x182109BA0")]
    public ContactShadows()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600689D token=0x600689D RVA=0x2109BA0");
    }

    [Token(Token = "0x600689E")]
    [Address(RVA = "0x2109C60", Offset = "0x2108660", VA = "0x182109C60")]
    static ContactShadows()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600689E token=0x600689E RVA=0x2109C60");
    }
}

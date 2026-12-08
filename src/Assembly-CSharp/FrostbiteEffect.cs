// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D76")]
public class FrostbiteEffect : MonoBehaviour
{
    [Token(Token = "0x40050A6")]
    private const string SHADER_NAME = "Hidden/FrostbiteEffect";

    [Token(Token = "0x40050A7")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _baseColorId;

    [Token(Token = "0x40050A8")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _baseColorMapId;

    [Token(Token = "0x40050A9")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _normalMapId;

    [Token(Token = "0x40050AA")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _tilingId;

    [Token(Token = "0x40050AB")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _ODRFId;

    [Token(Token = "0x40050AC")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _shapeRadiusId;

    [Token(Token = "0x40050AD")]
    [FieldOffset(Offset = "0x20")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x40050AE")]
    [FieldOffset(Offset = "0x28")]
    private Material _material;

    [Token(Token = "0x40050AF")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x40050B0")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Color _baseColor;

    [Token(Token = "0x40050B1")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Texture2D _baseColorMap;

    [Token(Token = "0x40050B2")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Texture2D _normalMap;

    [Token(Token = "0x40050B3")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Vector2 _tiling;

    [Token(Token = "0x40050B4")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _speed;

    [Token(Token = "0x40050B5")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _opacity;

    [Token(Token = "0x40050B6")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _distortion;

    [Token(Token = "0x40050B7")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _radius;

    [Token(Token = "0x40050B8")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Vector2 _shapeRadius;

    [Token(Token = "0x40050B9")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    [Range(0f, 5f)]
    private float _falloff;

    [Token(Token = "0x17000DEB")]
    private Material Material
    {
        [Token(Token = "0x6005C5D")]
        [Address(RVA = "0x1F8CF90", Offset = "0x1F8B990", VA = "0x181F8CF90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C5D token=0x6005C5D RVA=0x1F8CF90"); }
    }

    [Token(Token = "0x17000DEC")]
    public float Radius
    {
        [Token(Token = "0x6005C5E")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        get
        {
            // Reimplemented token=0x06005C5E nativeRVA=0xBE6AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._radius;
        }
        [Token(Token = "0x6005C5F")]
        [Address(RVA = "0xFBB800", Offset = "0xFBA200", VA = "0x180FBB800")]
        set
        {
            // Reimplemented token=0x06005C5F nativeRVA=0xFBB800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._radius = value;
        }
    }

    [Token(Token = "0x17000DED")]
    public float Speed
    {
        [Token(Token = "0x6005C60")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get
        {
            // Reimplemented token=0x06005C60 nativeRVA=0xBE6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._speed;
        }
    }

    [Token(Token = "0x6005C61")]
    [Address(RVA = "0x1F8D230", Offset = "0x1F8BC30", VA = "0x181F8D230")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C61 token=0x6005C61 RVA=0x1F8D230");
    }

    [Token(Token = "0x6005C62")]
    [Address(RVA = "0x1F8D2C0", Offset = "0x1F8BCC0", VA = "0x181F8D2C0")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C62 token=0x6005C62 RVA=0x1F8D2C0");
    }

    [Token(Token = "0x6005C63")]
    [Address(RVA = "0x1F8D720", Offset = "0x1F8C120", VA = "0x181F8D720")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C63 token=0x6005C63 RVA=0x1F8D720");
    }

    [Token(Token = "0x6005C64")]
    [Address(RVA = "0x1F8D8A0", Offset = "0x1F8C2A0", VA = "0x181F8D8A0")]
    public FrostbiteEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C64 token=0x6005C64 RVA=0x1F8D8A0");
    }

    [Token(Token = "0x6005C65")]
    [Address(RVA = "0x1F8D970", Offset = "0x1F8C370", VA = "0x181F8D970")]
    static FrostbiteEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C65 token=0x6005C65 RVA=0x1F8D970");
    }
}

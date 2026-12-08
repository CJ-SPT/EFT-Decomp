// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000C6")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Time of Day/Camera Scattering")]
public class TOD_Scattering : TOD_ImageEffect
{
    [Token(Token = "0x400043A")]
    [FieldOffset(Offset = "0x38")]
    public bool Lighten;

    [Token(Token = "0x400043B")]
    [FieldOffset(Offset = "0x39")]
    public bool FromLevelSettings;

    [Token(Token = "0x400043C")]
    [FieldOffset(Offset = "0x40")]
    public Shader ScatteringShader;

    [Token(Token = "0x400043D")]
    [FieldOffset(Offset = "0x48")]
    public Texture2D DitheringTexture;

    [Token(Token = "0x400043E")]
    [FieldOffset(Offset = "0x50")]
    [Range(0.001f, 0.2f)]
    public float GlobalDensity;

    [Token(Token = "0x400043F")]
    [FieldOffset(Offset = "0x54")]
    [Range(0f, 1f)]
    public float HeightFalloff;

    [Token(Token = "0x4000440")]
    [FieldOffset(Offset = "0x58")]
    [Range(0.95f, 1f)]
    public float SunrizeGlow;

    [Token(Token = "0x4000441")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    private bool _mboit;

    [Token(Token = "0x4000442")]
    [FieldOffset(Offset = "0x60")]
    public float ZeroLevel;

    [Token(Token = "0x4000443")]
    [FieldOffset(Offset = "0x68")]
    private Material scatteringMaterial;

    [Token(Token = "0x4000444")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _frustumCornersWs;

    [Token(Token = "0x4000445")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _ditheringTexture;

    [Token(Token = "0x4000446")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _density;

    [Token(Token = "0x4000447")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _sunrizeGlow;

    [Token(Token = "0x4000448")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _scatteringTex;

    [Token(Token = "0x4000449")]
    [FieldOffset(Offset = "0x70")]
    private Mesh _mesh;

    [Token(Token = "0x400044A")]
    [FieldOffset(Offset = "0x78")]
    private MBOIT_Scattering _mboitScattering;

    [Token(Token = "0x400044B")]
    [FieldOffset(Offset = "0x80")]
    private bool _isInitialized;

    [Token(Token = "0x1700018E")]
    public bool MBOIT
    {
        [Token(Token = "0x60004A4")]
        [Address(RVA = "0x72A890", Offset = "0x729290", VA = "0x18072A890")]
        get
        {
            // Reimplemented token=0x060004A4 nativeRVA=0x72A890.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._mboit;
        }
        [Token(Token = "0x60004A5")]
        [Address(RVA = "0x72A8A0", Offset = "0x7292A0", VA = "0x18072A8A0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004A5 token=0x60004A5 RVA=0x72A8A0"); }
    }

    [Token(Token = "0x60004A6")]
    [Address(RVA = "0x72A9F0", Offset = "0x7293F0", VA = "0x18072A9F0")]
    protected void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004A6 token=0x60004A6 RVA=0x72A9F0");
    }

    [Token(Token = "0x60004A7")]
    [Address(RVA = "0x72AA10", Offset = "0x729410", VA = "0x18072AA10")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004A7 token=0x60004A7 RVA=0x72AA10");
    }

    [Token(Token = "0x60004A8")]
    [Address(RVA = "0x72AF50", Offset = "0x729950", VA = "0x18072AF50")]
    private void DestroyMaterial(ref Material mat)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004A8 token=0x60004A8 RVA=0x72AF50");
    }

    [Token(Token = "0x60004A9")]
    [Address(RVA = "0x72B0F0", Offset = "0x729AF0", VA = "0x18072B0F0")]
    protected void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004A9 token=0x60004A9 RVA=0x72B0F0");
    }

    [Token(Token = "0x60004AA")]
    [Address(RVA = "0x72B350", Offset = "0x729D50", VA = "0x18072B350")]
    [ImageEffectOpaque]
    protected void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004AA token=0x60004AA RVA=0x72B350");
    }

    [Token(Token = "0x60004AB")]
    [Address(RVA = "0x72B360", Offset = "0x729D60", VA = "0x18072B360")]
    protected void OnRenderImageNormalMode(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004AB token=0x60004AB RVA=0x72B360");
    }

    [Token(Token = "0x60004AC")]
    [Address(RVA = "0x72A8A0", Offset = "0x7292A0", VA = "0x18072A8A0")]
    private void EnableMBOITMode(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004AC token=0x60004AC RVA=0x72A8A0");
    }

    [Token(Token = "0x60004AD")]
    [Address(RVA = "0x72BF90", Offset = "0x72A990", VA = "0x18072BF90")]
    public TOD_Scattering()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004AD token=0x60004AD RVA=0x72BF90");
    }

    [Token(Token = "0x60004AE")]
    [Address(RVA = "0x72C030", Offset = "0x72AA30", VA = "0x18072C030")]
    static TOD_Scattering()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004AE token=0x60004AE RVA=0x72C030");
    }
}

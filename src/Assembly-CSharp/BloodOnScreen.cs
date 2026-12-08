// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D36")]
[DisallowMultipleComponent]
public class BloodOnScreen : MonoBehaviour
{
    [Token(Token = "0x4004E0B")]
    [FieldOffset(Offset = "0x20")]
    public bool DebugMode;

    [Token(Token = "0x4004E0C")]
    [FieldOffset(Offset = "0x24")]
    public float BloodColorValue;

    [Token(Token = "0x4004E0D")]
    [FieldOffset(Offset = "0x28")]
    public float Refraction;

    [Token(Token = "0x4004E0E")]
    [FieldOffset(Offset = "0x2C")]
    public int DownsamplingCount;

    [Token(Token = "0x4004E0F")]
    [FieldOffset(Offset = "0x30")]
    public float MaxBloodTime;

    [Token(Token = "0x4004E10")]
    [FieldOffset(Offset = "0x34")]
    public int InitialBloodDrops;

    [Token(Token = "0x4004E11")]
    [FieldOffset(Offset = "0x38")]
    public Color BloodColor;

    [Token(Token = "0x4004E12")]
    [FieldOffset(Offset = "0x48")]
    public bool GenerateUniqueMaterials;

    [Token(Token = "0x4004E13")]
    [FieldOffset(Offset = "0x50")]
    public Shader BloodShader;

    [Token(Token = "0x4004E14")]
    [FieldOffset(Offset = "0x58")]
    public Material BlitMaterial;

    [Token(Token = "0x4004E15")]
    [FieldOffset(Offset = "0x60")]
    public Material FadeoutMat;

    [Token(Token = "0x4004E16")]
    [FieldOffset(Offset = "0x68")]
    public Material BloodDropMaterial;

    [Token(Token = "0x4004E17")]
    [FieldOffset(Offset = "0x70")]
    private Material _bloodMaterial;

    [Token(Token = "0x4004E18")]
    [FieldOffset(Offset = "0x78")]
    public int RenderTextureDimension;

    [Token(Token = "0x4004E19")]
    [FieldOffset(Offset = "0x80")]
    private BloodDropsController _bloodDropsController;

    [Token(Token = "0x4004E1A")]
    [FieldOffset(Offset = "0x88")]
    private RenderTexture _duDvMap;

    [Token(Token = "0x4004E1B")]
    [FieldOffset(Offset = "0x90")]
    public Vector2 StartScaleDimension;

    [Token(Token = "0x4004E1C")]
    [FieldOffset(Offset = "0x98")]
    public Vector2 EndScaleDimension;

    [Token(Token = "0x4004E1D")]
    [FieldOffset(Offset = "0xA0")]
    public Vector2 DropCountRange;

    [Token(Token = "0x4004E1E")]
    [FieldOffset(Offset = "0xA8")]
    public Vector2 MaxRayLength;

    [Token(Token = "0x4004E1F")]
    [FieldOffset(Offset = "0xB0")]
    public Vector2 StartXdistribution;

    [Token(Token = "0x4004E20")]
    [FieldOffset(Offset = "0xB8")]
    public Vector2 StartYdistribution;

    [Token(Token = "0x4004E21")]
    [FieldOffset(Offset = "0xC0")]
    public Vector2 EndXdistribution;

    [Token(Token = "0x4004E22")]
    [FieldOffset(Offset = "0xC8")]
    public Vector2 EndYdistribution;

    [Token(Token = "0x4004E23")]
    [FieldOffset(Offset = "0xD0")]
    public Vector2 DropLifetimeDistribution;

    [Token(Token = "0x4004E24")]
    [FieldOffset(Offset = "0xD8")]
    public float OffGlassScaleMultiplier;

    [Token(Token = "0x4004E25")]
    [FieldOffset(Offset = "0xDC")]
    public float OffGlassLifetimeMultiplier;

    [Token(Token = "0x4004E26")]
    [FieldOffset(Offset = "0xE0")]
    private BloodDropPlacer _bloodDropPlacer;

    [Token(Token = "0x4004E27")]
    [FieldOffset(Offset = "0xE8")]
    public int Mode;

    [Token(Token = "0x4004E28")]
    [FieldOffset(Offset = "0xEC")]
    [HideInInspector]
    [SerializeField]
    public float InputMinL;

    [Token(Token = "0x4004E29")]
    [FieldOffset(Offset = "0xF0")]
    [HideInInspector]
    [SerializeField]
    public float InputMaxL;

    [Token(Token = "0x4004E2A")]
    [FieldOffset(Offset = "0xF4")]
    [HideInInspector]
    [SerializeField]
    public float InputGammaL;

    [Token(Token = "0x4004E2B")]
    [FieldOffset(Offset = "0xF8")]
    [HideInInspector]
    [SerializeField]
    public float InputMinR;

    [Token(Token = "0x4004E2C")]
    [FieldOffset(Offset = "0xFC")]
    [HideInInspector]
    [SerializeField]
    public float InputMaxR;

    [Token(Token = "0x4004E2D")]
    [FieldOffset(Offset = "0x100")]
    [HideInInspector]
    [SerializeField]
    public float InputGammaR;

    [Token(Token = "0x4004E2E")]
    [FieldOffset(Offset = "0x104")]
    [HideInInspector]
    [SerializeField]
    public float InputMinG;

    [Token(Token = "0x4004E2F")]
    [FieldOffset(Offset = "0x108")]
    [HideInInspector]
    [SerializeField]
    public float InputMaxG;

    [Token(Token = "0x4004E30")]
    [FieldOffset(Offset = "0x10C")]
    [HideInInspector]
    [SerializeField]
    public float InputGammaG;

    [Token(Token = "0x4004E31")]
    [FieldOffset(Offset = "0x110")]
    [HideInInspector]
    [SerializeField]
    public float InputMinB;

    [Token(Token = "0x4004E32")]
    [FieldOffset(Offset = "0x114")]
    [HideInInspector]
    [SerializeField]
    public float InputMaxB;

    [Token(Token = "0x4004E33")]
    [FieldOffset(Offset = "0x118")]
    [HideInInspector]
    [SerializeField]
    public float InputGammaB;

    [Token(Token = "0x4004E34")]
    [FieldOffset(Offset = "0x11C")]
    [HideInInspector]
    [SerializeField]
    public float OutputMinL;

    [Token(Token = "0x4004E35")]
    [FieldOffset(Offset = "0x120")]
    [HideInInspector]
    [SerializeField]
    public float OutputMaxL;

    [Token(Token = "0x4004E36")]
    [FieldOffset(Offset = "0x124")]
    [HideInInspector]
    [SerializeField]
    public float OutputMinR;

    [Token(Token = "0x4004E37")]
    [FieldOffset(Offset = "0x128")]
    [HideInInspector]
    [SerializeField]
    public float OutputMaxR;

    [Token(Token = "0x4004E38")]
    [FieldOffset(Offset = "0x12C")]
    [HideInInspector]
    [SerializeField]
    public float OutputMinG;

    [Token(Token = "0x4004E39")]
    [FieldOffset(Offset = "0x130")]
    [HideInInspector]
    [SerializeField]
    public float OutputMaxG;

    [Token(Token = "0x4004E3A")]
    [FieldOffset(Offset = "0x134")]
    [HideInInspector]
    [SerializeField]
    public float OutputMinB;

    [Token(Token = "0x4004E3B")]
    [FieldOffset(Offset = "0x138")]
    [HideInInspector]
    [SerializeField]
    public float OutputMaxB;

    [Token(Token = "0x4004E3C")]
    [FieldOffset(Offset = "0x13C")]
    public Vector2 center;

    [Token(Token = "0x4004E3D")]
    [FieldOffset(Offset = "0x144")]
    [Range(-100f, 100f)]
    public float sharpness;

    [Token(Token = "0x4004E3E")]
    [FieldOffset(Offset = "0x148")]
    [Range(0f, 100f)]
    public float darkness;

    [Token(Token = "0x4004E3F")]
    [FieldOffset(Offset = "0x14C")]
    private float _lastHeavyBleedingHitTime;

    [Token(Token = "0x4004E40")]
    [FieldOffset(Offset = "0x150")]
    protected Material _vignetteMaterial;

    [Token(Token = "0x4004E41")]
    [FieldOffset(Offset = "0x158")]
    private float _lastHitTime;

    [Token(Token = "0x4004E42")]
    [FieldOffset(Offset = "0x160")]
    private RenderTexture _tempRt;

    [Token(Token = "0x4004E43")]
    [FieldOffset(Offset = "0x168")]
    private RenderTexture _onBloodImageRenderedTmpRT;

    [Token(Token = "0x4004E44")]
    [FieldOffset(Offset = "0x170")]
    private RenderTexture _tmpHalfRT;

    [Token(Token = "0x4004E45")]
    [FieldOffset(Offset = "0x178")]
    private RenderTexture _tmpQuarterRT;

    [Token(Token = "0x4004E46")]
    [FieldOffset(Offset = "0x180")]
    private bool _locked;

    [Token(Token = "0x4004E47")]
    [FieldOffset(Offset = "0x181")]
    private bool _hasGlasses;

    [Token(Token = "0x4004E48")]
    [FieldOffset(Offset = "0x188")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x4004E49")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int DudvPropertyName;

    [Token(Token = "0x4004E4A")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int BloodAmountPropertyName;

    [Token(Token = "0x4004E4B")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int RefractionPropertyName;

    [Token(Token = "0x4004E4C")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int FadeTimeProperty;

    [Token(Token = "0x4004E4D")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int BloodColorPropertyName;

    [Token(Token = "0x4004E4E")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _inputMin;

    [Token(Token = "0x4004E4F")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _inputMax;

    [Token(Token = "0x4004E50")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _inputGamma;

    [Token(Token = "0x4004E51")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _outputMin;

    [Token(Token = "0x4004E52")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _outputMax;

    [Token(Token = "0x4004E53")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _blured;

    [Token(Token = "0x4004E54")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int _addTex;

    [Token(Token = "0x4004E55")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int _dataId;

    [Token(Token = "0x4004E56")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int _ColorId;

    [Token(Token = "0x17000D98")]
    protected Material VignetteMaterial
    {
        [Token(Token = "0x6005A41")]
        [Address(RVA = "0x1F53550", Offset = "0x1F51F50", VA = "0x181F53550")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A41 token=0x6005A41 RVA=0x1F53550"); }
    }

    [Token(Token = "0x6005A42")]
    [Address(RVA = "0x1F536F0", Offset = "0x1F520F0", VA = "0x181F536F0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A42 token=0x6005A42 RVA=0x1F536F0");
    }

    [Token(Token = "0x6005A43")]
    [Address(RVA = "0x1F53EA0", Offset = "0x1F528A0", VA = "0x181F53EA0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A43 token=0x6005A43 RVA=0x1F53EA0");
    }

    [Token(Token = "0x6005A44")]
    [Address(RVA = "0x1F53F40", Offset = "0x1F52940", VA = "0x181F53F40")]
    private void PreWarm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A44 token=0x6005A44 RVA=0x1F53F40");
    }

    [Token(Token = "0x6005A45")]
    [Address(RVA = "0x1F54010", Offset = "0x1F52A10", VA = "0x181F54010")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A45 token=0x6005A45 RVA=0x1F54010");
    }

    [Token(Token = "0x6005A46")]
    [Address(RVA = "0x1F54290", Offset = "0x1F52C90", VA = "0x181F54290")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A46 token=0x6005A46 RVA=0x1F54290");
    }

    [Token(Token = "0x6005A47")]
    [Address(RVA = "0x1F54440", Offset = "0x1F52E40", VA = "0x181F54440")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A47 token=0x6005A47 RVA=0x1F54440");
    }

    [Token(Token = "0x6005A48")]
    [Address(RVA = "0x1F54620", Offset = "0x1F53020", VA = "0x181F54620")]
    private void OnRenderImageInternal(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A48 token=0x6005A48 RVA=0x1F54620");
    }

    [Token(Token = "0x6005A49")]
    [Address(RVA = "0x1F54860", Offset = "0x1F53260", VA = "0x181F54860")]
    private void ApplyVignette(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A49 token=0x6005A49 RVA=0x1F54860");
    }

    [Token(Token = "0x6005A4A")]
    [Address(RVA = "0x1F54A70", Offset = "0x1F53470", VA = "0x181F54A70")]
    public void Hit(Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A4A token=0x6005A4A RVA=0x1F54A70");
    }

    [Token(Token = "0x6005A4B")]
    [Address(RVA = "0x1F54B30", Offset = "0x1F53530", VA = "0x181F54B30")]
    public void HitBleeding(Vector3 direction, bool isArterial = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A4B token=0x6005A4B RVA=0x1F54B30");
    }

    [Token(Token = "0x6005A4C")]
    [Address(RVA = "0x1F54C10", Offset = "0x1F53610", VA = "0x181F54C10")]
    public void ChangeGlassesState(bool hasGlasses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A4C token=0x6005A4C RVA=0x1F54C10");
    }

    [Token(Token = "0x6005A4D")]
    [Address(RVA = "0x1F54C60", Offset = "0x1F53660", VA = "0x181F54C60")]
    private void FadeDrops()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A4D token=0x6005A4D RVA=0x1F54C60");
    }

    [Token(Token = "0x6005A4E")]
    [Address(RVA = "0x1F54DA0", Offset = "0x1F537A0", VA = "0x181F54DA0")]
    private void CreateRenderTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A4E token=0x6005A4E RVA=0x1F54DA0");
    }

    [Token(Token = "0x6005A4F")]
    [Address(RVA = "0x1F551B0", Offset = "0x1F53BB0", VA = "0x181F551B0")]
    private void DestroyAssets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A4F token=0x6005A4F RVA=0x1F551B0");
    }

    [Token(Token = "0x6005A50")]
    [Address(RVA = "0x1F557A0", Offset = "0x1F541A0", VA = "0x181F557A0")]
    private void OnBloodImageRendered(RenderTexture texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A50 token=0x6005A50 RVA=0x1F557A0");
    }

    [Token(Token = "0x6005A51")]
    [Address(RVA = "0x1F55940", Offset = "0x1F54340", VA = "0x181F55940")]
    private void SetValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A51 token=0x6005A51 RVA=0x1F55940");
    }

    [Token(Token = "0x6005A52")]
    [Address(RVA = "0x1F55FC0", Offset = "0x1F549C0", VA = "0x181F55FC0")]
    public BloodOnScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A52 token=0x6005A52 RVA=0x1F55FC0");
    }

    [Token(Token = "0x6005A53")]
    [Address(RVA = "0x1F56190", Offset = "0x1F54B90", VA = "0x181F56190")]
    static BloodOnScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A53 token=0x6005A53 RVA=0x1F56190");
    }
}

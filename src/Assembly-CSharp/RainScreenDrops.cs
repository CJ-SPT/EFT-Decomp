// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E95")]
[DisallowMultipleComponent]
public class RainScreenDrops : MonoBehaviour, IRainScreenDrops
{
    [Token(Token = "0x4005A30")]
    [FieldOffset(Offset = "0x20")]
    [Header("Appearance settings")]
    [SerializeField]
    private Shader _blitShader;

    [Token(Token = "0x4005A31")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _intensity;

    [Token(Token = "0x4005A32")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float _refraction;

    [Token(Token = "0x4005A33")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _refractionWithoutGlass;

    [Token(Token = "0x4005A34")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private int _downsamplingCount;

    [Token(Token = "0x4005A35")]
    [FieldOffset(Offset = "0x38")]
    [Header("Drops settings")]
    [SerializeField]
    private AnimationCurve _dropScaleCurve;

    [Token(Token = "0x4005A36")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private int _dropsAmount;

    [Token(Token = "0x4005A37")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private float _rainDropsDelay;

    [Token(Token = "0x4005A38")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Vector2 _dropScale;

    [Token(Token = "0x4005A39")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float _dropLifetime;

    [Token(Token = "0x4005A3A")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private float _dropLifetimeWithoutGlass;

    [Token(Token = "0x4005A3B")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private bool _isDropsShouldMove;

    [Token(Token = "0x4005A3C")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    private int _maxDropsAtOnce;

    [Token(Token = "0x4005A3D")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Material _dropMaterial;

    [Token(Token = "0x4005A3E")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private float _scaleMultiplierWithoutGlass;

    [Token(Token = "0x4005A3F")]
    [FieldOffset(Offset = "0x70")]
    private Material _blitMaterial;

    [Token(Token = "0x4005A40")]
    [FieldOffset(Offset = "0x78")]
    public RenderTexture DuDvMap;

    [Token(Token = "0x4005A41")]
    [FieldOffset(Offset = "0x80")]
    [Space(10f)]
    private RenderTexture _duDvMap;

    [Token(Token = "0x4005A42")]
    [FieldOffset(Offset = "0x88")]
    private GameObject _rainCameraObject;

    [Token(Token = "0x4005A43")]
    [FieldOffset(Offset = "0x90")]
    private RainScreenDropsPlacer _dropsPlacer;

    [Token(Token = "0x4005A44")]
    [FieldOffset(Offset = "0x98")]
    private float _lastDropFadeTime;

    [Token(Token = "0x4005A45")]
    [FieldOffset(Offset = "0x9C")]
    private float _zeroIntensityTimer;

    [Token(Token = "0x4005A46")]
    [FieldOffset(Offset = "0xA0")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x4005A47")]
    [FieldOffset(Offset = "0xA8")]
    private bool _hasGlasses;

    [Token(Token = "0x4005A48")]
    [FieldOffset(Offset = "0xAC")]
    [HideInInspector]
    public int Mode;

    [Token(Token = "0x4005A49")]
    [FieldOffset(Offset = "0xB0")]
    [HideInInspector]
    [SerializeField]
    public float InputMinL;

    [Token(Token = "0x4005A4A")]
    [FieldOffset(Offset = "0xB4")]
    [HideInInspector]
    [SerializeField]
    public float InputMaxL;

    [Token(Token = "0x4005A4B")]
    [FieldOffset(Offset = "0xB8")]
    [HideInInspector]
    [SerializeField]
    public float InputGammaL;

    [Token(Token = "0x4005A4C")]
    [FieldOffset(Offset = "0xBC")]
    [HideInInspector]
    [SerializeField]
    public float InputMinR;

    [Token(Token = "0x4005A4D")]
    [FieldOffset(Offset = "0xC0")]
    [HideInInspector]
    [SerializeField]
    public float InputMaxR;

    [Token(Token = "0x4005A4E")]
    [FieldOffset(Offset = "0xC4")]
    [HideInInspector]
    [SerializeField]
    public float InputGammaR;

    [Token(Token = "0x4005A4F")]
    [FieldOffset(Offset = "0xC8")]
    [HideInInspector]
    [SerializeField]
    public float InputMinG;

    [Token(Token = "0x4005A50")]
    [FieldOffset(Offset = "0xCC")]
    [HideInInspector]
    [SerializeField]
    public float InputMaxG;

    [Token(Token = "0x4005A51")]
    [FieldOffset(Offset = "0xD0")]
    [HideInInspector]
    [SerializeField]
    public float InputGammaG;

    [Token(Token = "0x4005A52")]
    [FieldOffset(Offset = "0xD4")]
    [HideInInspector]
    [SerializeField]
    public float InputMinB;

    [Token(Token = "0x4005A53")]
    [FieldOffset(Offset = "0xD8")]
    [HideInInspector]
    [SerializeField]
    public float InputMaxB;

    [Token(Token = "0x4005A54")]
    [FieldOffset(Offset = "0xDC")]
    [HideInInspector]
    [SerializeField]
    public float InputGammaB;

    [Token(Token = "0x4005A55")]
    [FieldOffset(Offset = "0xE0")]
    [HideInInspector]
    [SerializeField]
    public float OutputMinL;

    [Token(Token = "0x4005A56")]
    [FieldOffset(Offset = "0xE4")]
    [HideInInspector]
    [SerializeField]
    public float OutputMaxL;

    [Token(Token = "0x4005A57")]
    [FieldOffset(Offset = "0xE8")]
    [HideInInspector]
    [SerializeField]
    public float OutputMinR;

    [Token(Token = "0x4005A58")]
    [FieldOffset(Offset = "0xEC")]
    [HideInInspector]
    [SerializeField]
    public float OutputMaxR;

    [Token(Token = "0x4005A59")]
    [FieldOffset(Offset = "0xF0")]
    [HideInInspector]
    [SerializeField]
    public float OutputMinG;

    [Token(Token = "0x4005A5A")]
    [FieldOffset(Offset = "0xF4")]
    [HideInInspector]
    [SerializeField]
    public float OutputMaxG;

    [Token(Token = "0x4005A5B")]
    [FieldOffset(Offset = "0xF8")]
    [HideInInspector]
    [SerializeField]
    public float OutputMinB;

    [Token(Token = "0x4005A5C")]
    [FieldOffset(Offset = "0xFC")]
    [HideInInspector]
    [SerializeField]
    public float OutputMaxB;

    [Token(Token = "0x4005A5D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _inputMin;

    [Token(Token = "0x4005A5E")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _inputMax;

    [Token(Token = "0x4005A5F")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _inputGamma;

    [Token(Token = "0x4005A60")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _outputMin;

    [Token(Token = "0x4005A61")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _outputMax;

    [Token(Token = "0x4005A62")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _blured;

    [Token(Token = "0x4005A63")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _dudvMap;

    [Token(Token = "0x4005A64")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _refraction1;

    [Token(Token = "0x4005A65")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _intensity1;

    [Token(Token = "0x17000F53")]
    public bool IsEnabled
    {
        [Token(Token = "0x600632A")]
        [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600632A token=0x600632A RVA=0x8209B0"); }
        [Token(Token = "0x600632B")]
        [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600632B token=0x600632B RVA=0x820A50"); }
    }

    [Token(Token = "0x17000F54")]
    public float Intensity
    {
        [Token(Token = "0x600632C")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x0600632C nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._intensity;
        }
        [Token(Token = "0x600632D")]
        [Address(RVA = "0x205FE60", Offset = "0x205E860", VA = "0x18205FE60")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600632D token=0x600632D RVA=0x205FE60"); }
    }

    [Token(Token = "0x600632E")]
    [Address(RVA = "0x205FE90", Offset = "0x205E890", VA = "0x18205FE90", Slot = "7")]
    public void ChangeGlassesState(bool hasGlasses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600632E token=0x600632E RVA=0x205FE90");
    }

    [Token(Token = "0x600632F")]
    [Address(RVA = "0x205FEF0", Offset = "0x205E8F0", VA = "0x18205FEF0")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600632F token=0x600632F RVA=0x205FEF0");
    }

    [Token(Token = "0x6006330")]
    [Address(RVA = "0x205FF90", Offset = "0x205E990", VA = "0x18205FF90", Slot = "6")]
    public void Configure()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006330 token=0x6006330 RVA=0x205FF90");
    }

    [Token(Token = "0x6006331")]
    [Address(RVA = "0x2060310", Offset = "0x205ED10", VA = "0x182060310")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006331 token=0x6006331 RVA=0x2060310");
    }

    [Token(Token = "0x6006332")]
    [Address(RVA = "0x20604E0", Offset = "0x205EEE0", VA = "0x1820604E0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006332 token=0x6006332 RVA=0x20604E0");
    }

    [Token(Token = "0x6006333")]
    [Address(RVA = "0x20605E0", Offset = "0x205EFE0", VA = "0x1820605E0")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006333 token=0x6006333 RVA=0x20605E0");
    }

    [Token(Token = "0x6006334")]
    [Address(RVA = "0x20607C0", Offset = "0x205F1C0", VA = "0x1820607C0")]
    private void OnRenderImageInternal(RenderTexture source, RenderTexture destanation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006334 token=0x6006334 RVA=0x20607C0");
    }

    [Token(Token = "0x6006335")]
    [Address(RVA = "0x2061010", Offset = "0x205FA10", VA = "0x182061010")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006335 token=0x6006335 RVA=0x2061010");
    }

    [Token(Token = "0x6006336")]
    [Address(RVA = "0x2061030", Offset = "0x205FA30", VA = "0x182061030", Slot = "8")]
    public void SetIntensity(float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006336 token=0x6006336 RVA=0x2061030");
    }

    [Token(Token = "0x6006337")]
    [Address(RVA = "0x2061080", Offset = "0x205FA80", VA = "0x182061080")]
    public RainScreenDrops()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006337 token=0x6006337 RVA=0x2061080");
    }

    [Token(Token = "0x6006338")]
    [Address(RVA = "0x20611A0", Offset = "0x205FBA0", VA = "0x1820611A0")]
    static RainScreenDrops()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006338 token=0x6006338 RVA=0x20611A0");
    }
}

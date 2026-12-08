// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E8E")]
public sealed class RainFallDrops : MonoBehaviour
{
    [Token(Token = "0x40059D3")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _alphaMult;

    [Token(Token = "0x40059D4")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _fallingVector;

    [Token(Token = "0x40059D5")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _intensity1;

    [Token(Token = "0x40059D6")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _sideSpeed;

    [Token(Token = "0x40059D7")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _rainDensity;

    [Token(Token = "0x40059D8")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _size;

    [Token(Token = "0x40059D9")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _minAmbient;

    [Token(Token = "0x40059DA")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _intensity;

    [Token(Token = "0x40059DB")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _intensityThreshold;

    [Token(Token = "0x40059DC")]
    [FieldOffset(Offset = "0x28")]
    [Range(128f, 16383f)]
    public int Count;

    [Token(Token = "0x40059DD")]
    [FieldOffset(Offset = "0x2C")]
    public Vector2 MinSize;

    [Token(Token = "0x40059DE")]
    [FieldOffset(Offset = "0x34")]
    public Vector2 MaxSize;

    [Token(Token = "0x40059DF")]
    [FieldOffset(Offset = "0x3C")]
    [MinMaxVec2(0f, 1f, -1f)]
    public Vector2 MinMaxSideSpeed;

    [Token(Token = "0x40059E0")]
    [FieldOffset(Offset = "0x44")]
    [MinMaxVec2(0f, 2f, -1f)]
    public Vector2 MinMaxDensity;

    [Token(Token = "0x40059E1")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Material _close;

    [Token(Token = "0x40059E2")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [Range(0f, 1f)]
    public float DropsAlphaClose;

    [Token(Token = "0x40059E3")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    [Range(0f, 1f)]
    public float MinAmbient;

    [Token(Token = "0x40059E4")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [Range(0f, 1f)]
    public float MinAmbientAddition;

    [Token(Token = "0x40059E5")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    [Range(0f, 1f)]
    public float MinAmbientAdditionCoef;

    [Token(Token = "0x40059E6")]
    [FieldOffset(Offset = "0x68")]
    public float SideSpeed;

    [Token(Token = "0x40059E7")]
    private const int MaxCount = 16383;

    [Token(Token = "0x40059E8")]
    [FieldOffset(Offset = "0x70")]
    private MeshRenderer _rainRenderer;

    [Token(Token = "0x40059E9")]
    [FieldOffset(Offset = "0x78")]
    private GameObject _rainfallObject;

    [Token(Token = "0x40059EA")]
    [FieldOffset(Offset = "0x80")]
    private Material _closeCopy;

    [Token(Token = "0x17000F4C")]
    public GameObject RainfallObject
    {
        [Token(Token = "0x60062F5")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x060062F5 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rainfallObject;
        }
    }

    [Token(Token = "0x17000F4D")]
    public float Intensity
    {
        [Token(Token = "0x60062F6")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        get
        {
            // Reimplemented token=0x060062F6 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._intensity;
        }
        [Token(Token = "0x60062F7")]
        [Address(RVA = "0x205BE50", Offset = "0x205A850", VA = "0x18205BE50")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062F7 token=0x60062F7 RVA=0x205BE50"); }
    }

    [Token(Token = "0x60062F8")]
    [Address(RVA = "0x205BE70", Offset = "0x205A870", VA = "0x18205BE70")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062F8 token=0x60062F8 RVA=0x205BE70");
    }

    [Token(Token = "0x60062F9")]
    [Address(RVA = "0x205C180", Offset = "0x205AB80", VA = "0x18205C180")]
    private void OnScreenChange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062F9 token=0x60062F9 RVA=0x205C180");
    }

    [Token(Token = "0x60062FA")]
    [Address(RVA = "0x205C210", Offset = "0x205AC10", VA = "0x18205C210")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062FA token=0x60062FA RVA=0x205C210");
    }

    [Token(Token = "0x60062FB")]
    [Address(RVA = "0x205C310", Offset = "0x205AD10", VA = "0x18205C310")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062FB token=0x60062FB RVA=0x205C310");
    }

    [Token(Token = "0x60062FC")]
    [Address(RVA = "0x205C410", Offset = "0x205AE10", VA = "0x18205C410")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062FC token=0x60062FC RVA=0x205C410");
    }

    [Token(Token = "0x60062FD")]
    [Address(RVA = "0x205C540", Offset = "0x205AF40", VA = "0x18205C540")]
    private MeshRenderer AddObject(int particlesCount, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062FD token=0x60062FD RVA=0x205C540");
    }

    [Token(Token = "0x60062FE")]
    [Address(RVA = "0x205C7C0", Offset = "0x205B1C0", VA = "0x18205C7C0")]
    private void SetShaderValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062FE token=0x60062FE RVA=0x205C7C0");
    }

    [Token(Token = "0x60062FF")]
    [Address(RVA = "0x205CAB0", Offset = "0x205B4B0", VA = "0x18205CAB0")]
    private static Mesh GetMesh(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062FF token=0x60062FF RVA=0x205CAB0");
    }

    [Token(Token = "0x6006300")]
    [Address(RVA = "0x205D6C0", Offset = "0x205C0C0", VA = "0x18205D6C0")]
    public RainFallDrops()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006300 token=0x6006300 RVA=0x205D6C0");
    }

    [Token(Token = "0x6006301")]
    [Address(RVA = "0x205D760", Offset = "0x205C160", VA = "0x18205D760")]
    static RainFallDrops()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006301 token=0x6006301 RVA=0x205D760");
    }
}

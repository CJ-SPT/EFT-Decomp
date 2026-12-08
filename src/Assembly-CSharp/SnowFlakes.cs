// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000EB9")]
public sealed class SnowFlakes : MonoBehaviour
{
    [Token(Token = "0x2000EBA")]
    private struct LightProperties
    {
        [Token(Token = "0x4005B4B")]
        [FieldOffset(Offset = "0x0")]
        public Vector4 pos;

        [Token(Token = "0x4005B4C")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 dir;

        [Token(Token = "0x4005B4D")]
        [FieldOffset(Offset = "0x1C")]
        public Vector3 color;

        [Token(Token = "0x4005B4E")]
        [FieldOffset(Offset = "0x28")]
        public Matrix4x4 worldToLight;
    }

    [Token(Token = "0x4005B2E")]
    private const int MIN_MEMORY_SIZE = 2000;

    [Token(Token = "0x4005B2F")]
    private const float INTENSITY_THRESHOLD = 0.001f;

    [Token(Token = "0x4005B30")]
    private const int MAX_COUNT = 16383;

    [Token(Token = "0x4005B31")]
    private const int MID_COUNT = 8191;

    [Token(Token = "0x4005B32")]
    private const int MIN_COUNT = 4095;

    [Token(Token = "0x4005B33")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _flakesSize;

    [Token(Token = "0x4005B34")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _sideSpeed;

    [Token(Token = "0x4005B35")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _lightsParameters;

    [Token(Token = "0x4005B36")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Color DefaultColor;

    [Token(Token = "0x4005B37")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    public Vector2 FlakesSizeMin;

    [Token(Token = "0x4005B38")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    public Vector2 FlakesSizeMax;

    [Token(Token = "0x4005B39")]
    [FieldOffset(Offset = "0x40")]
    [Range(0f, 1f)]
    public float FlakesFarSizeFactor;

    [Token(Token = "0x4005B3A")]
    [FieldOffset(Offset = "0x44")]
    [Range(0f, 1f)]
    public float StormSideSpeed;

    [Token(Token = "0x4005B3B")]
    [FieldOffset(Offset = "0x48")]
    [MinMaxVec2(0f, 1f, -1f)]
    public Vector2 MinMaxSideSpeed;

    [Token(Token = "0x4005B3C")]
    [FieldOffset(Offset = "0x50")]
    [Range(0f, 1f)]
    public float DropsAlphaClose;

    [Token(Token = "0x4005B3D")]
    [FieldOffset(Offset = "0x54")]
    [Range(0f, 1f)]
    public float MinAmbient;

    [Token(Token = "0x4005B3E")]
    [FieldOffset(Offset = "0x58")]
    [Range(0f, 1f)]
    public float MinAmbientAddition;

    [Token(Token = "0x4005B3F")]
    [FieldOffset(Offset = "0x5C")]
    [Range(0f, 1f)]
    public float MinAmbientAdditionCoef;

    [Token(Token = "0x4005B40")]
    [FieldOffset(Offset = "0x60")]
    public Material Close;

    [Token(Token = "0x4005B41")]
    [FieldOffset(Offset = "0x68")]
    public Material Far;

    [Token(Token = "0x4005B42")]
    [FieldOffset(Offset = "0x70")]
    public float Intensity;

    [Token(Token = "0x4005B43")]
    [FieldOffset(Offset = "0x74")]
    [Range(0f, 1f)]
    public float MinIntensity;

    [Token(Token = "0x4005B44")]
    [FieldOffset(Offset = "0x78")]
    [Range(1f, 2f)]
    public int Layers;

    [Token(Token = "0x4005B45")]
    [FieldOffset(Offset = "0x80")]
    private MeshRenderer[] _flakes;

    [Token(Token = "0x4005B46")]
    [FieldOffset(Offset = "0x88")]
    private Mesh[] _meshes;

    [Token(Token = "0x4005B47")]
    [FieldOffset(Offset = "0x90")]
    private Material[] _materials;

    [Token(Token = "0x4005B48")]
    [FieldOffset(Offset = "0x98")]
    private ComputeBuffer _lightsPropertiesComputeBuffer;

    [Token(Token = "0x4005B49")]
    [FieldOffset(Offset = "0xA0")]
    private readonly LightProperties[] _lightsProperties;

    [Token(Token = "0x4005B4A")]
    [FieldOffset(Offset = "0xA8")]
    private float _lastIntensity;

    [Token(Token = "0x6006416")]
    [Address(RVA = "0x2073BF0", Offset = "0x20725F0", VA = "0x182073BF0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006416 token=0x6006416 RVA=0x2073BF0");
    }

    [Token(Token = "0x6006417")]
    [Address(RVA = "0x20741D0", Offset = "0x2072BD0", VA = "0x1820741D0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006417 token=0x6006417 RVA=0x20741D0");
    }

    [Token(Token = "0x6006418")]
    [Address(RVA = "0x2074200", Offset = "0x2072C00", VA = "0x182074200")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006418 token=0x6006418 RVA=0x2074200");
    }

    [Token(Token = "0x6006419")]
    [Address(RVA = "0x2074330", Offset = "0x2072D30", VA = "0x182074330")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006419 token=0x6006419 RVA=0x2074330");
    }

    [Token(Token = "0x600641A")]
    [Address(RVA = "0x2074390", Offset = "0x2072D90", VA = "0x182074390")]
    private void ApplyIntensity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600641A token=0x600641A RVA=0x2074390");
    }

    [Token(Token = "0x600641B")]
    [Address(RVA = "0x2074600", Offset = "0x2073000", VA = "0x182074600")]
    private void UpdateVisibility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600641B token=0x600641B RVA=0x2074600");
    }

    [Token(Token = "0x600641C")]
    [Address(RVA = "0x2074720", Offset = "0x2073120", VA = "0x182074720")]
    private void UpdateLightProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600641C token=0x600641C RVA=0x2074720");
    }

    [Token(Token = "0x600641D")]
    [Address(RVA = "0x2074E30", Offset = "0x2073830", VA = "0x182074E30")]
    private void AddObject(int index, int particlesCount, Material source, string caption)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600641D token=0x600641D RVA=0x2074E30");
    }

    [Token(Token = "0x600641E")]
    [Address(RVA = "0x2075250", Offset = "0x2073C50", VA = "0x182075250")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600641E token=0x600641E RVA=0x2075250");
    }

    [Token(Token = "0x600641F")]
    [Address(RVA = "0x20755A0", Offset = "0x2073FA0", VA = "0x1820755A0")]
    public SnowFlakes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600641F token=0x600641F RVA=0x20755A0");
    }

    [Token(Token = "0x6006420")]
    [Address(RVA = "0x20756D0", Offset = "0x20740D0", VA = "0x1820756D0")]
    static SnowFlakes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006420 token=0x6006420 RVA=0x20756D0");
    }
}

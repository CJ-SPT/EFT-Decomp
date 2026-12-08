// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using RenderStackStructure.LaserBeamStructure;
using UnityEngine;

[Token(Token = "0x2000DBB")]
public class LaserBeam : MonoBehaviour
{
    [Token(Token = "0x40053C8")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ColorId;

    [Token(Token = "0x40053C9")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int FactorId;

    [Token(Token = "0x40053CA")]
    [FieldOffset(Offset = "0x20")]
    public float RayStart;

    [Token(Token = "0x40053CB")]
    [FieldOffset(Offset = "0x24")]
    public float MaxDistance;

    [Token(Token = "0x40053CC")]
    [FieldOffset(Offset = "0x28")]
    public bool UsePointLight;

    [Token(Token = "0x40053CD")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Material BeamMaterial;

    [Token(Token = "0x40053CE")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Material PointMaterial;

    [Token(Token = "0x40053CF")]
    [FieldOffset(Offset = "0x40")]
    public LayerMask Mask;

    [Token(Token = "0x40053D0")]
    [FieldOffset(Offset = "0x44")]
    public float PointSizeClose;

    [Token(Token = "0x40053D1")]
    [FieldOffset(Offset = "0x48")]
    public float PointSizeFar;

    [Token(Token = "0x40053D2")]
    [FieldOffset(Offset = "0x4C")]
    public float SurfaceOffsetForLight;

    [Token(Token = "0x40053D3")]
    [FieldOffset(Offset = "0x50")]
    public float LightRange;

    [Token(Token = "0x40053D4")]
    [FieldOffset(Offset = "0x54")]
    public float LightIntensity;

    [Token(Token = "0x40053D5")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private float IntensityFactor;

    [Token(Token = "0x40053D6")]
    [FieldOffset(Offset = "0x60")]
    public Texture Cookie;

    [Token(Token = "0x40053D7")]
    [FieldOffset(Offset = "0x68")]
    public Vector2 AngleCloseFar;

    [Token(Token = "0x40053D8")]
    [FieldOffset(Offset = "0x70")]
    private Player _ownerPlayer;

    [Token(Token = "0x40053D9")]
    [FieldOffset(Offset = "0x78")]
    private Light _light;

    [Token(Token = "0x40053DA")]
    [FieldOffset(Offset = "0x80")]
    private BeamInfo _beamInfo;

    [Token(Token = "0x40053DB")]
    [FieldOffset(Offset = "0x88")]
    private RenderStackStructure.LaserBeamStructure.LaserBeam _laserBeamEffect;

    [Token(Token = "0x40053DC")]
    [FieldOffset(Offset = "0x90")]
    private bool _isYourPlayer;

    [Token(Token = "0x6005DD3")]
    [Address(RVA = "0x1FC8E30", Offset = "0x1FC7830", VA = "0x181FC8E30")]
    public void SetOwner(bool isYourPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DD3 token=0x6005DD3 RVA=0x1FC8E30");
    }

    [Token(Token = "0x6005DD4")]
    [Address(RVA = "0x1FC8E90", Offset = "0x1FC7890", VA = "0x181FC8E90")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DD4 token=0x6005DD4 RVA=0x1FC8E90");
    }

    [Token(Token = "0x6005DD5")]
    [Address(RVA = "0x1FC9220", Offset = "0x1FC7C20", VA = "0x181FC9220")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DD5 token=0x6005DD5 RVA=0x1FC9220");
    }

    [Token(Token = "0x6005DD6")]
    [Address(RVA = "0x1FC9320", Offset = "0x1FC7D20", VA = "0x181FC9320")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DD6 token=0x6005DD6 RVA=0x1FC9320");
    }

    [Token(Token = "0x6005DD7")]
    [Address(RVA = "0x1FC9390", Offset = "0x1FC7D90", VA = "0x181FC9390")]
    private void CreateLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DD7 token=0x6005DD7 RVA=0x1FC9390");
    }

    [Token(Token = "0x6005DD8")]
    [Address(RVA = "0x1FC98F0", Offset = "0x1FC82F0", VA = "0x181FC98F0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DD8 token=0x6005DD8 RVA=0x1FC98F0");
    }

    [Token(Token = "0x6005DD9")]
    [Address(RVA = "0x1FCA900", Offset = "0x1FC9300", VA = "0x181FCA900")]
    private bool TryGetFovCompensation(out Transform handsHierarchy, out float scale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DD9 token=0x6005DD9 RVA=0x1FCA900");
    }

    [Token(Token = "0x6005DDA")]
    [Address(RVA = "0x1FCAD40", Offset = "0x1FC9740", VA = "0x181FCAD40")]
    private Player ResolveOwnerPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DDA token=0x6005DDA RVA=0x1FCAD40");
    }

    [Token(Token = "0x6005DDB")]
    [Address(RVA = "0x1FCAF40", Offset = "0x1FC9940", VA = "0x181FCAF40")]
    public LaserBeam()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DDB token=0x6005DDB RVA=0x1FCAF40");
    }

    [Token(Token = "0x6005DDC")]
    [Address(RVA = "0x1FCAFB0", Offset = "0x1FC99B0", VA = "0x181FCAFB0")]
    static LaserBeam()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DDC token=0x6005DDC RVA=0x1FCAFB0");
    }
}

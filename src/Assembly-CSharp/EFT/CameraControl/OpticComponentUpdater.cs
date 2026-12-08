// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BSG.CameraEffects;
using EFT.PostEffects;
using Il2CppDummyDll;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

namespace EFT.CameraControl;

[Token(Token = "0x20034C2")]
[ExecuteAlways]
public class OpticComponentUpdater : MonoBehaviour
{
    [Token(Token = "0x4010DEA")]
    [FieldOffset(Offset = "0x20")]
    private Transform cameraPivot;

    [Token(Token = "0x4010DEB")]
    [FieldOffset(Offset = "0x28")]
    private Camera opticCamera;

    [Token(Token = "0x4010DEC")]
    [FieldOffset(Offset = "0x30")]
    private ChromaticAberration chromaticAberration;

    [Token(Token = "0x4010DED")]
    [FieldOffset(Offset = "0x38")]
    private BloomOptimized bloomOptimized;

    [Token(Token = "0x4010DEE")]
    [FieldOffset(Offset = "0x40")]
    private ThermalVision thermalVision;

    [Token(Token = "0x4010DEF")]
    [FieldOffset(Offset = "0x48")]
    private CC_FastVignette fastVignette;

    [Token(Token = "0x4010DF0")]
    [FieldOffset(Offset = "0x50")]
    private UltimateBloom ultimateBloom;

    [Token(Token = "0x4010DF1")]
    [FieldOffset(Offset = "0x58")]
    private Tonemapping tonemapping;

    [Token(Token = "0x4010DF2")]
    [FieldOffset(Offset = "0x60")]
    private NightVision nightVision;

    [Token(Token = "0x4010DF3")]
    [FieldOffset(Offset = "0x68")]
    private Fisheye fisheye;

    [Token(Token = "0x4010DF4")]
    [FieldOffset(Offset = "0x70")]
    private OpticCullingMask opticCullingMask;

    [Token(Token = "0x4010DF5")]
    [FieldOffset(Offset = "0x78")]
    private TOD_Scattering mainScattering;

    [Token(Token = "0x4010DF6")]
    [FieldOffset(Offset = "0x80")]
    private MBOIT_Scattering mainMBOITScattering;

    [Token(Token = "0x4010DF7")]
    [FieldOffset(Offset = "0x88")]
    private Undithering mainUndithering;

    [Token(Token = "0x4010DF8")]
    [FieldOffset(Offset = "0x90")]
    private VolumetricLightRenderer mainVolumetricLightRenderer;

    [Token(Token = "0x4010DF9")]
    [FieldOffset(Offset = "0x98")]
    private TOD_Scattering scattering;

    [Token(Token = "0x4010DFA")]
    [FieldOffset(Offset = "0xA0")]
    private MBOIT_Scattering mboitScattering;

    [Token(Token = "0x4010DFB")]
    [FieldOffset(Offset = "0xA8")]
    private Undithering undithering;

    [Token(Token = "0x4010DFC")]
    [FieldOffset(Offset = "0xB0")]
    private VolumetricLightRenderer volumetricLightRenderer;

    [Token(Token = "0x4010DFD")]
    [FieldOffset(Offset = "0xB8")]
    private CameraLodBiasController cameraLodBiasController;

    [Token(Token = "0x4010DFE")]
    [FieldOffset(Offset = "0xC0")]
    private EntityId cachedOpticId;

    [Token(Token = "0x4010DFF")]
    [FieldOffset(Offset = "0xC8")]
    private int _cachedOpticId;

    [Token(Token = "0x4010E00")]
    [FieldOffset(Offset = "0xCC")]
    private float _opticSightFov;

    [Token(Token = "0x4010E01")]
    [FieldOffset(Offset = "0xD0")]
    private OpticSight _opticSight;

    [Token(Token = "0x4010E02")]
    [FieldOffset(Offset = "0xD8")]
    private ScopeZoomHandler _scopeZoomHandler;

    [Token(Token = "0x4010E03")]
    [FieldOffset(Offset = "0xE0")]
    public float OpticScatterReductionStrength;

    [Token(Token = "0x170034B7")]
    public Camera MainCamera
    {
        [Token(Token = "0x60140FC")]
        [Address(RVA = "0x12E6DA0", Offset = "0x12E57A0", VA = "0x1812E6DA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140FC token=0x60140FC RVA=0x12E6DA0"); }
    }

    [Token(Token = "0x60140FD")]
    [Address(RVA = "0x12E6DF0", Offset = "0x12E57F0", VA = "0x1812E6DF0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140FD token=0x60140FD RVA=0x12E6DF0");
    }

    [Token(Token = "0x60140FE")]
    [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
    public void SetPivot(Transform pivot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140FE token=0x60140FE RVA=0x710A20");
    }

    [Token(Token = "0x60140FF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void CopyComponentFromOptic(OpticSight opticSight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060140FF token=0x60140FF RVA=0x6C2000");
    }

    [Token(Token = "0x6014100")]
    [Address(RVA = "0x12E75D0", Offset = "0x12E5FD0", VA = "0x1812E75D0")]
    private void GetMainCameraComponents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014100 token=0x6014100 RVA=0x12E75D0");
    }

    [Token(Token = "0x6014101")]
    [Address(RVA = "0x12E79F0", Offset = "0x12E63F0", VA = "0x1812E79F0")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014101 token=0x6014101 RVA=0x12E79F0");
    }

    [Token(Token = "0x6014102")]
    [Address(RVA = "0x1227C40", Offset = "0x1226640", VA = "0x181227C40")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014102 token=0x6014102 RVA=0x1227C40");
    }

    [Token(Token = "0x6014103")]
    [Address(RVA = "0x12E8A30", Offset = "0x12E7430", VA = "0x1812E8A30")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014103 token=0x6014103 RVA=0x12E8A30");
    }

    [Token(Token = "0x6014104")]
    [Address(RVA = "0x12E8AF0", Offset = "0x12E74F0", VA = "0x1812E8AF0")]
    public OpticComponentUpdater()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014104 token=0x6014104 RVA=0x12E8AF0");
    }
}

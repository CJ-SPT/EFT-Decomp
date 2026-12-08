// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace GPUInstancer;

[Token(Token = "0x2001301")]
public class DetailDemoSceneController : MonoBehaviour
{
    [Token(Token = "0x2001302")]
    private enum CameraModes
    {
        [Token(Token = "0x40073A7")]
        FPMode,

        [Token(Token = "0x40073A8")]
        SpaceshipMode,

        [Token(Token = "0x40073A9")]
        MowerMode,
    }

    [Token(Token = "0x2001303")]
    private enum QualityMode
    {
        [Token(Token = "0x40073AB")]
        Low,

        [Token(Token = "0x40073AC")]
        Mid,

        [Token(Token = "0x40073AD")]
        High,
    }

    [Token(Token = "0x4007395")]
    [FieldOffset(Offset = "0x20")]
    public GameObject fpController;

    [Token(Token = "0x4007396")]
    [FieldOffset(Offset = "0x28")]
    public GameObject spaceshipCamera;

    [Token(Token = "0x4007397")]
    [FieldOffset(Offset = "0x30")]
    public GameObject grassMowerCamera;

    [Token(Token = "0x4007398")]
    [FieldOffset(Offset = "0x38")]
    public GPUInstancerDetailManager detailManager;

    [Token(Token = "0x4007399")]
    [FieldOffset(Offset = "0x40")]
    public bool persistRemoval;

    [Token(Token = "0x400739A")]
    [FieldOffset(Offset = "0x48")]
    private GameObject _uiCanvas;

    [Token(Token = "0x400739B")]
    [FieldOffset(Offset = "0x50")]
    private GameObject _spaceShipControlsText;

    [Token(Token = "0x400739C")]
    [FieldOffset(Offset = "0x58")]
    private GameObject _grassMowerControlsText;

    [Token(Token = "0x400739D")]
    [FieldOffset(Offset = "0x60")]
    private GameObject _loadingTerrainDetailsText;

    [Token(Token = "0x400739E")]
    [FieldOffset(Offset = "0x68")]
    private Text _currentQualityModeText;

    [Token(Token = "0x400739F")]
    [FieldOffset(Offset = "0x70")]
    private Transform _spaceShip;

    [Token(Token = "0x40073A0")]
    [FieldOffset(Offset = "0x78")]
    private Transform _grassMower;

    [Token(Token = "0x40073A1")]
    [FieldOffset(Offset = "0x80")]
    private GameObject _activeCameraGO;

    [Token(Token = "0x40073A2")]
    [FieldOffset(Offset = "0x88")]
    private CameraModes _currentCameraMode;

    [Token(Token = "0x40073A3")]
    [FieldOffset(Offset = "0x90")]
    private ParticleSystem _spaceShipThrusterGlow;

    [Token(Token = "0x40073A4")]
    [FieldOffset(Offset = "0x98")]
    private QualityMode _currentQualityMode;

    [Token(Token = "0x40073A5")]
    [FieldOffset(Offset = "0xA0")]
    private List<int[,]> detailMapData;

    [Token(Token = "0x6007B66")]
    [Address(RVA = "0x227C110", Offset = "0x227AB10", VA = "0x18227C110")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B66 token=0x6007B66 RVA=0x227C110");
    }

    [Token(Token = "0x6007B67")]
    [Address(RVA = "0x227C6E0", Offset = "0x227B0E0", VA = "0x18227C6E0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B67 token=0x6007B67 RVA=0x227C6E0");
    }

    [Token(Token = "0x6007B68")]
    [Address(RVA = "0x227CB80", Offset = "0x227B580", VA = "0x18227CB80")]
    private void SwitchCameraMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B68 token=0x6007B68 RVA=0x227CB80");
    }

    [Token(Token = "0x6007B69")]
    [Address(RVA = "0x227CBB0", Offset = "0x227B5B0", VA = "0x18227CBB0")]
    private void SetCameraMode(CameraModes cameraMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B69 token=0x6007B69 RVA=0x227CBB0");
    }

    [Token(Token = "0x6007B6A")]
    [Address(RVA = "0x227D0B0", Offset = "0x227BAB0", VA = "0x18227D0B0")]
    private void DisableLoadingTerrainDetailsText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B6A token=0x6007B6A RVA=0x227D0B0");
    }

    [Token(Token = "0x6007B6B")]
    [Address(RVA = "0x227D280", Offset = "0x227BC80", VA = "0x18227D280")]
    private void SetQualityMode(QualityMode qualityMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B6B token=0x6007B6B RVA=0x227D280");
    }

    [Token(Token = "0x6007B6C")]
    [Address(RVA = "0x227D460", Offset = "0x227BE60", VA = "0x18227D460")]
    private void SetPrototypesByQuality(QualityMode qualityMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B6C token=0x6007B6C RVA=0x227D460");
    }

    [Token(Token = "0x6007B6D")]
    [Address(RVA = "0x227D670", Offset = "0x227C070", VA = "0x18227D670")]
    public DetailDemoSceneController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B6D token=0x6007B6D RVA=0x227D670");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.CameraControl;
using EFT.PostEffects;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A63")]
public class OpticCameraUpdaterRs : MonoBehaviour
{
    [Token(Token = "0x4003D4F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly EntityId INVALID_OPTIC_ID;

    [Token(Token = "0x4003D50")]
    private const int VISION_NONE = 0;

    [Token(Token = "0x4003D51")]
    private const int VISION_NIGHT = 1;

    [Token(Token = "0x4003D52")]
    private const int VISION_THERMAL = 2;

    [Token(Token = "0x4003D53")]
    [FieldOffset(Offset = "0x20")]
    private OpticCameraManagerRs _opticCameraManagerRs;

    [Token(Token = "0x4003D54")]
    [FieldOffset(Offset = "0x28")]
    private Transform _cameraPivot;

    [Token(Token = "0x4003D55")]
    [FieldOffset(Offset = "0x30")]
    private Camera _opticCamera;

    [Token(Token = "0x4003D56")]
    [FieldOffset(Offset = "0x38")]
    private OpticCullingMask _opticCullingMask;

    [Token(Token = "0x4003D57")]
    [FieldOffset(Offset = "0x40")]
    private CameraLodBiasController _cameraLodBiasController;

    [Token(Token = "0x4003D58")]
    [FieldOffset(Offset = "0x48")]
    private EntityId _configuredOpticId;

    [Token(Token = "0x4003D59")]
    [FieldOffset(Offset = "0x50")]
    private int _configuredVisionMode;

    [Token(Token = "0x4003D5A")]
    [FieldOffset(Offset = "0x54")]
    private float _opticSightFov;

    [Token(Token = "0x4003D5B")]
    [FieldOffset(Offset = "0x58")]
    private OpticSight _opticSight;

    [Token(Token = "0x4003D5C")]
    [FieldOffset(Offset = "0x60")]
    private ScopeZoomHandler _scopeZoomHandler;

    [Token(Token = "0x4003D5D")]
    [FieldOffset(Offset = "0x68")]
    public float OpticScatterReductionStrength;

    [Token(Token = "0x6004996")]
    [Address(RVA = "0x1DD9BD0", Offset = "0x1DD85D0", VA = "0x181DD9BD0")]
    public void Initialize(OpticCameraManagerRs opticCameraManagerRs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004996 token=0x6004996 RVA=0x1DD9BD0");
    }

    [Token(Token = "0x6004997")]
    [Address(RVA = "0x1DD9E00", Offset = "0x1DD8800", VA = "0x181DD9E00")]
    public void InvalidateConfiguration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004997 token=0x6004997 RVA=0x1DD9E00");
    }

    [Token(Token = "0x6004998")]
    [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
    public void SetPivot(Transform pivot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004998 token=0x6004998 RVA=0x7246B0");
    }

    [Token(Token = "0x6004999")]
    [Address(RVA = "0x1DD9E70", Offset = "0x1DD8870", VA = "0x181DD9E70")]
    public void CopyComponentFromOptic(OpticSight opticSight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004999 token=0x6004999 RVA=0x1DD9E70");
    }

    [Token(Token = "0x600499A")]
    [Address(RVA = "0x1DDA140", Offset = "0x1DD8B40", VA = "0x181DDA140")]
    private bool ApplyOpticConfiguration(OpticSight opticSight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600499A token=0x600499A RVA=0x1DDA140");
    }

    [Token(Token = "0x600499B")]
    [Address(RVA = "0x1DDA450", Offset = "0x1DD8E50", VA = "0x181DDA450")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600499B token=0x600499B RVA=0x1DDA450");
    }

    [Token(Token = "0x600499C")]
    [Address(RVA = "0x8BC700", Offset = "0x8BB100", VA = "0x1808BC700")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600499C token=0x600499C RVA=0x8BC700");
    }

    [Token(Token = "0x600499D")]
    [Address(RVA = "0x1DDA850", Offset = "0x1DD9250", VA = "0x181DDA850")]
    private void SyncTransform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600499D token=0x600499D RVA=0x1DDA850");
    }

    [Token(Token = "0x600499E")]
    [Address(RVA = "0x1DDAB30", Offset = "0x1DD9530", VA = "0x181DDAB30")]
    public OpticCameraUpdaterRs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600499E token=0x600499E RVA=0x1DDAB30");
    }

    [Token(Token = "0x600499F")]
    [Address(RVA = "0x1DDABE0", Offset = "0x1DD95E0", VA = "0x181DDABE0")]
    static OpticCameraUpdaterRs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600499F token=0x600499F RVA=0x1DDABE0");
    }
}

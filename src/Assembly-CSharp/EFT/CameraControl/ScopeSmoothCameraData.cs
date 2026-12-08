// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x20034D1")]
[RequireComponent(typeof(ScopeZoomHandler))]
public class ScopeSmoothCameraData : MonoBehaviour, IScopeCameraData, IAdjustableOpticData
{
    [Token(Token = "0x4010E43")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private ScopeZoomHandler ScopeZoomHandler__BackingField;

    [Token(Token = "0x4010E44")]
    [FieldOffset(Offset = "0x28")]
    [Space]
    public Vector3 MinMaxFieldOfView;

    [Token(Token = "0x4010E45")]
    [FieldOffset(Offset = "0x38")]
    public AnimationCurve FieldOfViewCurve;

    [Token(Token = "0x4010E46")]
    [FieldOffset(Offset = "0x40")]
    public AnimationCurve ReticleBlendCurve;

    [Token(Token = "0x4010E47")]
    [FieldOffset(Offset = "0x48")]
    public float ZoomSensitivity;

    [Token(Token = "0x4010E48")]
    [FieldOffset(Offset = "0x4C")]
    public float AdjustableOpticSensitivity;

    [Token(Token = "0x4010E49")]
    [FieldOffset(Offset = "0x50")]
    [Space]
    public float NearClipPlane;

    [Token(Token = "0x4010E4A")]
    [FieldOffset(Offset = "0x54")]
    public float FarClipPlane;

    [Token(Token = "0x4010E4B")]
    [FieldOffset(Offset = "0x58")]
    [Space]
    public bool OpticCullingMask;

    [Token(Token = "0x4010E4C")]
    [FieldOffset(Offset = "0x5C")]
    public float OpticCullingMaskScale;

    [Token(Token = "0x4010E4D")]
    [FieldOffset(Offset = "0x60")]
    public bool CameraLodBiasController;

    [Token(Token = "0x4010E4E")]
    [FieldOffset(Offset = "0x64")]
    public float LodBiasFactor;

    [Token(Token = "0x4010E4F")]
    [FieldOffset(Offset = "0x68")]
    private bool _isAdjustableOptic;

    [Token(Token = "0x4010E50")]
    [FieldOffset(Offset = "0x6C")]
    private Vector3 _minMaxFov;

    [Token(Token = "0x4010E51")]
    [FieldOffset(Offset = "0x78")]
    private float _zoomSensitivity;

    [Token(Token = "0x4010E52")]
    [FieldOffset(Offset = "0x7C")]
    private float _adjustableOpticSensitivity;

    [Token(Token = "0x4010E53")]
    [FieldOffset(Offset = "0x80")]
    private float _adjustableOpticSensitivityMax;

    [Token(Token = "0x4010E54")]
    [FieldOffset(Offset = "0x84")]
    [CompilerGenerated]
    private readonly float DepthBias__BackingField;

    [Token(Token = "0x170034D2")]
    public ScopeZoomHandler ScopeZoomHandler
    {
        [Token(Token = "0x6014173")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014173 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ScopeZoomHandler__BackingField;
        }
        [Token(Token = "0x6014174")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014174 token=0x6014174 RVA=0x710A20"); }
    }

    [Token(Token = "0x170034D3")]
    private Vector3 EFT_002EInventoryLogic_002EIAdjustableOpticData_002EMinMaxFov
    {
        [Token(Token = "0x6014175")]
        [Address(RVA = "0x12EF890", Offset = "0x12EE290", VA = "0x1812EF890", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014175 token=0x6014175 RVA=0x12EF890"); }
    }

    [Token(Token = "0x170034D4")]
    private float EFT_002EInventoryLogic_002EIAdjustableOpticData_002EZoomSensitivity
    {
        [Token(Token = "0x6014176")]
        [Address(RVA = "0xBE6AE0", Offset = "0xBE54E0", VA = "0x180BE6AE0", Slot = "14")]
        get
        {
            // Reimplemented token=0x06014176 nativeRVA=0xBE6AE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._zoomSensitivity;
        }
    }

    [Token(Token = "0x170034D5")]
    private float EFT_002EInventoryLogic_002EIAdjustableOpticData_002EAdjustableOpticSensitivity
    {
        [Token(Token = "0x6014177")]
        [Address(RVA = "0xBE6AF0", Offset = "0xBE54F0", VA = "0x180BE6AF0", Slot = "15")]
        get
        {
            // Reimplemented token=0x06014177 nativeRVA=0xBE6AF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._adjustableOpticSensitivity;
        }
    }

    [Token(Token = "0x170034D6")]
    private float EFT_002EInventoryLogic_002EIAdjustableOpticData_002EAdjustableOpticSensitivityMax
    {
        [Token(Token = "0x6014178")]
        [Address(RVA = "0xBE6B00", Offset = "0xBE5500", VA = "0x180BE6B00", Slot = "16")]
        get
        {
            // Reimplemented token=0x06014178 nativeRVA=0xBE6B00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._adjustableOpticSensitivityMax;
        }
    }

    [Token(Token = "0x170034D7")]
    private bool EFT_002EInventoryLogic_002EIAdjustableOpticData_002EIsAdjustableOptic
    {
        [Token(Token = "0x6014179")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "12")]
        get
        {
            // Reimplemented token=0x06014179 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170034D8")]
    private bool EFT_002ECameraControl_002EIScopeCameraData_002EIsAdjustableOptic
    {
        [Token(Token = "0x601417A")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x0601417A nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170034D9")]
    private float EFT_002ECameraControl_002EIScopeCameraData_002ENearClipPlane
    {
        [Token(Token = "0x601417B")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0", Slot = "5")]
        get
        {
            // Reimplemented token=0x0601417B nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NearClipPlane;
        }
    }

    [Token(Token = "0x170034DA")]
    private float EFT_002ECameraControl_002EIScopeCameraData_002EFarClipPlane
    {
        [Token(Token = "0x601417C")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30", Slot = "6")]
        get
        {
            // Reimplemented token=0x0601417C nativeRVA=0x927B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FarClipPlane;
        }
    }

    [Token(Token = "0x170034DB")]
    private bool EFT_002ECameraControl_002EIScopeCameraData_002EOpticCullingMask
    {
        [Token(Token = "0x601417D")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910", Slot = "7")]
        get
        {
            // Reimplemented token=0x0601417D nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OpticCullingMask;
        }
    }

    [Token(Token = "0x170034DC")]
    private float EFT_002ECameraControl_002EIScopeCameraData_002EOpticCullingMaskScale
    {
        [Token(Token = "0x601417E")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20", Slot = "8")]
        get
        {
            // Reimplemented token=0x0601417E nativeRVA=0xBE6B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OpticCullingMaskScale;
        }
    }

    [Token(Token = "0x170034DD")]
    private bool EFT_002ECameraControl_002EIScopeCameraData_002ECameraLodBiasController
    {
        [Token(Token = "0x601417F")]
        [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230", Slot = "9")]
        get
        {
            // Reimplemented token=0x0601417F nativeRVA=0x8C8230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CameraLodBiasController;
        }
    }

    [Token(Token = "0x170034DE")]
    private float EFT_002ECameraControl_002EIScopeCameraData_002ELodBiasFactor
    {
        [Token(Token = "0x6014180")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420", Slot = "10")]
        get
        {
            // Reimplemented token=0x06014180 nativeRVA=0x78D420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LodBiasFactor;
        }
    }

    [Token(Token = "0x170034DF")]
    public float DepthBias
    {
        [Token(Token = "0x6014181")]
        [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014181 nativeRVA=0x8612B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DepthBias__BackingField;
        }
    }

    [Token(Token = "0x6014182")]
    [Address(RVA = "0x12EF8B0", Offset = "0x12EE2B0", VA = "0x1812EF8B0")]
    public ScopeSmoothCameraData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014182 token=0x6014182 RVA=0x12EF8B0");
    }
}

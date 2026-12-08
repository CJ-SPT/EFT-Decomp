// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x20034D0")]
public class ScopeCameraData : MonoBehaviour, IScopeCameraData
{
    [Token(Token = "0x4010E3B")]
    [FieldOffset(Offset = "0x20")]
    [Space]
    public float FieldOfView;

    [Token(Token = "0x4010E3C")]
    [FieldOffset(Offset = "0x24")]
    [Space]
    public float NearClipPlane;

    [Token(Token = "0x4010E3D")]
    [FieldOffset(Offset = "0x28")]
    public float FarClipPlane;

    [Token(Token = "0x4010E3E")]
    [FieldOffset(Offset = "0x2C")]
    [Space]
    public bool OpticCullingMask;

    [Token(Token = "0x4010E3F")]
    [FieldOffset(Offset = "0x30")]
    public float OpticCullingMaskScale;

    [Token(Token = "0x4010E40")]
    [FieldOffset(Offset = "0x34")]
    public bool CameraLodBiasController;

    [Token(Token = "0x4010E41")]
    [FieldOffset(Offset = "0x38")]
    public float LodBiasFactor;

    [Token(Token = "0x4010E42")]
    [FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private readonly float DepthBias__BackingField;

    [Token(Token = "0x170034CA")]
    private bool EFT_002ECameraControl_002EIScopeCameraData_002EIsAdjustableOptic
    {
        [Token(Token = "0x601416A")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x0601416A nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170034CB")]
    private float EFT_002ECameraControl_002EIScopeCameraData_002ENearClipPlane
    {
        [Token(Token = "0x601416B")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "5")]
        get
        {
            // Reimplemented token=0x0601416B nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NearClipPlane;
        }
    }

    [Token(Token = "0x170034CC")]
    private float EFT_002ECameraControl_002EIScopeCameraData_002EFarClipPlane
    {
        [Token(Token = "0x601416C")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50", Slot = "6")]
        get
        {
            // Reimplemented token=0x0601416C nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FarClipPlane;
        }
    }

    [Token(Token = "0x170034CD")]
    private bool EFT_002ECameraControl_002EIScopeCameraData_002EOpticCullingMask
    {
        [Token(Token = "0x601416D")]
        [Address(RVA = "0xDACED0", Offset = "0xDAB8D0", VA = "0x180DACED0", Slot = "7")]
        get
        {
            // Reimplemented token=0x0601416D nativeRVA=0xDACED0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OpticCullingMask;
        }
    }

    [Token(Token = "0x170034CE")]
    private float EFT_002ECameraControl_002EIScopeCameraData_002EOpticCullingMaskScale
    {
        [Token(Token = "0x601416E")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510", Slot = "8")]
        get
        {
            // Reimplemented token=0x0601416E nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OpticCullingMaskScale;
        }
    }

    [Token(Token = "0x170034CF")]
    private bool EFT_002ECameraControl_002EIScopeCameraData_002ECameraLodBiasController
    {
        [Token(Token = "0x601416F")]
        [Address(RVA = "0xA1E640", Offset = "0xA1D040", VA = "0x180A1E640", Slot = "9")]
        get
        {
            // Reimplemented token=0x0601416F nativeRVA=0xA1E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CameraLodBiasController;
        }
    }

    [Token(Token = "0x170034D0")]
    private float EFT_002ECameraControl_002EIScopeCameraData_002ELodBiasFactor
    {
        [Token(Token = "0x6014170")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00", Slot = "10")]
        get
        {
            // Reimplemented token=0x06014170 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LodBiasFactor;
        }
    }

    [Token(Token = "0x170034D1")]
    public float DepthBias
    {
        [Token(Token = "0x6014171")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014171 nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DepthBias__BackingField;
        }
    }

    [Token(Token = "0x6014172")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ScopeCameraData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014172 token=0x6014172 RVA=0x6C3700");
    }
}

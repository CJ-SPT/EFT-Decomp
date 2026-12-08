// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x200349C")]
public class CommonGraphicsSettings : ScriptableObject
{
    [Token(Token = "0x4010CF2")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private NightVisionController.Settings _nightVision;

    [Token(Token = "0x4010CF3")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private DepthOfFieldController.Settings _nightVisionZBlur;

    [Token(Token = "0x4010CF4")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private ThermalVisionController.Settings _thermalVision;

    [Token(Token = "0x4010CF5")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private FaceCoverMaskController.Settings _faceCoverMask;

    [Token(Token = "0x4010CF6")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Camera _opticCameraPrefab;

    [Token(Token = "0x4010CF7")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Camera _fpsCameraPrefab;

    [Token(Token = "0x1700344A")]
    public NightVisionController.Settings NightVision
    {
        [Token(Token = "0x6013F3D")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06013F3D nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._nightVision;
        }
    }

    [Token(Token = "0x1700344B")]
    public DepthOfFieldController.Settings NightVisionZBlur
    {
        [Token(Token = "0x6013F3E")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06013F3E nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._nightVisionZBlur;
        }
    }

    [Token(Token = "0x1700344C")]
    public ThermalVisionController.Settings ThermalVision
    {
        [Token(Token = "0x6013F3F")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06013F3F nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._thermalVision;
        }
    }

    [Token(Token = "0x1700344D")]
    public FaceCoverMaskController.Settings FaceCoverMask
    {
        [Token(Token = "0x6013F40")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06013F40 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._faceCoverMask;
        }
    }

    [Token(Token = "0x1700344E")]
    public Camera OpticCameraPrefab
    {
        [Token(Token = "0x6013F41")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06013F41 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._opticCameraPrefab;
        }
    }

    [Token(Token = "0x1700344F")]
    public Camera CameraPrefab
    {
        [Token(Token = "0x6013F42")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06013F42 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fpsCameraPrefab;
        }
    }

    [Token(Token = "0x6013F43")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public CommonGraphicsSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F43 token=0x6013F43 RVA=0x9624C0");
    }
}

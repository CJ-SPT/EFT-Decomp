// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.CameraControl;

[Serializable]
[Token(Token = "0x200349B")]
public class CameraVisualSettings
{
    [Token(Token = "0x4010CEE")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private NightVisionController.Settings _nightVision;

    [Token(Token = "0x4010CEF")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private ThermalVisionController.Settings _thermalVision;

    [Token(Token = "0x4010CF0")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private FaceCoverMaskController.Settings _faceCoverMask;

    [Token(Token = "0x4010CF1")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private HysteresisFilter _hysteresisFilter;

    [Token(Token = "0x17003446")]
    public NightVisionController.Settings NightVision
    {
        [Token(Token = "0x6013F38")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06013F38 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._nightVision;
        }
    }

    [Token(Token = "0x17003447")]
    public ThermalVisionController.Settings ThermalVision
    {
        [Token(Token = "0x6013F39")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06013F39 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._thermalVision;
        }
    }

    [Token(Token = "0x17003448")]
    public FaceCoverMaskController.Settings FaceCoverMask
    {
        [Token(Token = "0x6013F3A")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06013F3A nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._faceCoverMask;
        }
    }

    [Token(Token = "0x17003449")]
    public HysteresisFilter HysteresisFilter
    {
        [Token(Token = "0x6013F3B")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06013F3B nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._hysteresisFilter;
        }
    }

    [Token(Token = "0x6013F3C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CameraVisualSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013F3C token=0x6013F3C RVA=0x6C2000");
    }
}

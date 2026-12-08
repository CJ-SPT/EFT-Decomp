// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FA0")]
public class SightModTemplate : FunctionalModTemplate, ISightComponentTemplate, IAdjustableOpticData
{
    [Token(Token = "0x400FA8A")]
    [FieldOffset(Offset = "0x1A0")]
    public int ScopesCount;

    [Token(Token = "0x400FA8B")]
    [FieldOffset(Offset = "0x1A8")]
    public float[][] AimSensitivity;

    [Token(Token = "0x400FA8C")]
    [FieldOffset(Offset = "0x1B0")]
    public int[] ModesCount;

    [Token(Token = "0x400FA8D")]
    [FieldOffset(Offset = "0x1B8")]
    public float[][] Zooms;

    [Token(Token = "0x400FA8E")]
    [FieldOffset(Offset = "0x1C0")]
    public int[][] CalibrationDistances;

    [Token(Token = "0x400FA8F")]
    [FieldOffset(Offset = "0x1C8")]
    public string CustomAimPlane;

    [Token(Token = "0x400FA90")]
    [FieldOffset(Offset = "0x1D0")]
    public bool IsAdjustableOptic;

    [Token(Token = "0x400FA91")]
    [FieldOffset(Offset = "0x1D4")]
    public Vector3 MinMaxFov;

    [Token(Token = "0x400FA92")]
    [FieldOffset(Offset = "0x1E0")]
    public float ZoomSensitivity;

    [Token(Token = "0x400FA93")]
    [FieldOffset(Offset = "0x1E4")]
    public float AdjustableOpticSensitivity;

    [Token(Token = "0x400FA94")]
    [FieldOffset(Offset = "0x1E8")]
    public float AdjustableOpticSensitivityMax;

    [Token(Token = "0x17002EB1")]
    private int EFT_002EInventoryLogic_002EISightComponentTemplate_002EScopesCount
    {
        [Token(Token = "0x601232A")]
        [Address(RVA = "0xEE6280", Offset = "0xEE4C80", VA = "0x180EE6280", Slot = "12")]
        get
        {
            // Reimplemented token=0x0601232A nativeRVA=0xEE6280.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ScopesCount;
        }
    }

    [Token(Token = "0x17002EB2")]
    private int[] EFT_002EInventoryLogic_002EISightComponentTemplate_002EModesCount
    {
        [Token(Token = "0x601232B")]
        [Address(RVA = "0x7E2DB0", Offset = "0x7E17B0", VA = "0x1807E2DB0", Slot = "13")]
        get
        {
            // Reimplemented token=0x0601232B nativeRVA=0x7E2DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ModesCount;
        }
    }

    [Token(Token = "0x17002EB3")]
    private float[][] EFT_002EInventoryLogic_002EISightComponentTemplate_002EZooms
    {
        [Token(Token = "0x601232C")]
        [Address(RVA = "0x809B30", Offset = "0x808530", VA = "0x180809B30", Slot = "14")]
        get
        {
            // Reimplemented token=0x0601232C nativeRVA=0x809B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Zooms;
        }
    }

    [Token(Token = "0x17002EB4")]
    private float[][] EFT_002EInventoryLogic_002EISightComponentTemplate_002EAimSensitivity
    {
        [Token(Token = "0x601232D")]
        [Address(RVA = "0x760E80", Offset = "0x75F880", VA = "0x180760E80", Slot = "15")]
        get
        {
            // Reimplemented token=0x0601232D nativeRVA=0x760E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AimSensitivity;
        }
    }

    [Token(Token = "0x17002EB5")]
    private int[][] EFT_002EInventoryLogic_002EISightComponentTemplate_002ECalibrationDistances
    {
        [Token(Token = "0x601232E")]
        [Address(RVA = "0x809BA0", Offset = "0x8085A0", VA = "0x180809BA0", Slot = "16")]
        get
        {
            // Reimplemented token=0x0601232E nativeRVA=0x809BA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CalibrationDistances;
        }
    }

    [Token(Token = "0x17002EB6")]
    private string EFT_002EInventoryLogic_002EISightComponentTemplate_002ECustomAimPlane
    {
        [Token(Token = "0x601232F")]
        [Address(RVA = "0x809C10", Offset = "0x808610", VA = "0x180809C10", Slot = "17")]
        get
        {
            // Reimplemented token=0x0601232F nativeRVA=0x809C10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CustomAimPlane;
        }
    }

    [Token(Token = "0x17002EB7")]
    private bool EFT_002EInventoryLogic_002EIAdjustableOpticData_002EIsAdjustableOptic
    {
        [Token(Token = "0x6012330")]
        [Address(RVA = "0xA9D0C0", Offset = "0xA9BAC0", VA = "0x180A9D0C0", Slot = "18")]
        get
        {
            // Reimplemented token=0x06012330 nativeRVA=0xA9D0C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsAdjustableOptic;
        }
    }

    [Token(Token = "0x17002EB8")]
    private Vector3 EFT_002EInventoryLogic_002EIAdjustableOpticData_002EMinMaxFov
    {
        [Token(Token = "0x6012331")]
        [Address(RVA = "0x1102830", Offset = "0x1101230", VA = "0x181102830", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012331 token=0x6012331 RVA=0x1102830"); }
    }

    [Token(Token = "0x17002EB9")]
    private float EFT_002EInventoryLogic_002EIAdjustableOpticData_002EZoomSensitivity
    {
        [Token(Token = "0x6012332")]
        [Address(RVA = "0x1096180", Offset = "0x1094B80", VA = "0x181096180", Slot = "20")]
        get
        {
            // Reimplemented token=0x06012332 nativeRVA=0x1096180.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ZoomSensitivity;
        }
    }

    [Token(Token = "0x17002EBA")]
    private float EFT_002EInventoryLogic_002EIAdjustableOpticData_002EAdjustableOpticSensitivity
    {
        [Token(Token = "0x6012333")]
        [Address(RVA = "0x1096190", Offset = "0x1094B90", VA = "0x181096190", Slot = "21")]
        get
        {
            // Reimplemented token=0x06012333 nativeRVA=0x1096190.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AdjustableOpticSensitivity;
        }
    }

    [Token(Token = "0x17002EBB")]
    private float EFT_002EInventoryLogic_002EIAdjustableOpticData_002EAdjustableOpticSensitivityMax
    {
        [Token(Token = "0x6012334")]
        [Address(RVA = "0x10961A0", Offset = "0x1094BA0", VA = "0x1810961A0", Slot = "22")]
        get
        {
            // Reimplemented token=0x06012334 nativeRVA=0x10961A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AdjustableOpticSensitivityMax;
        }
    }

    [Token(Token = "0x6012335")]
    [Address(RVA = "0x1099E60", Offset = "0x1098860", VA = "0x181099E60")]
    public SightModTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012335 token=0x6012335 RVA=0x1099E60");
    }
}

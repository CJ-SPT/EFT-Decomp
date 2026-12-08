// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.WeaponMounting;

[Serializable]
[Token(Token = "0x200282C")]
public class MountingPointDetectionSettings : IMountingPointDetectionSettings
{
    [Token(Token = "0x400E079")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float EdgeDetectionDistance__BackingField;

    [Token(Token = "0x400E07A")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private float RaycastDistance__BackingField;

    [Token(Token = "0x400E07B")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float MaxHorizontalMountAngleDotDelta__BackingField;

    [Token(Token = "0x400E07C")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private float MaxProneMountAngleDotDelta__BackingField;

    [Token(Token = "0x400E07D")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float MaxVerticalMountAngleDotDelta__BackingField;

    [Token(Token = "0x400E07E")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float GridMaxHeight__BackingField;

    [Token(Token = "0x400E07F")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float GridMinHeight__BackingField;

    [Token(Token = "0x400E080")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float HorizontalGridFromTopOffset__BackingField;

    [Token(Token = "0x400E081")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private float VerticalGridSize__BackingField;

    [Token(Token = "0x400E082")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private float HorizontalGridSize__BackingField;

    [Token(Token = "0x400E083")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private int VerticalGridStepsAmount__BackingField;

    [Token(Token = "0x400E084")]
    [FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private int HorizontalGridStepsAmount__BackingField;

    [Token(Token = "0x400E085")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private float SecondCheckVerticalDistance__BackingField;

    [Token(Token = "0x400E086")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private float SecondCheckVerticalGridSize__BackingField;

    [Token(Token = "0x400E087")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private int SecondCheckVerticalGridSizeStepsAmount__BackingField;

    [Token(Token = "0x400E088")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private float SecondCheckVerticalGridOffset__BackingField;

    [Token(Token = "0x400E089")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private float CheckWallOffset__BackingField;

    [Token(Token = "0x400E08A")]
    [FieldOffset(Offset = "0x54")]
    [CompilerGenerated]
    private float CheckHorizontalSecondaryOffset__BackingField;

    [Token(Token = "0x400E08B")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private int MaxFramesForRaycast__BackingField;

    [Token(Token = "0x400E08C")]
    [FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private float PointVerticalMountOffset__BackingField;

    [Token(Token = "0x400E08D")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private float PointHorizontalMountOffset__BackingField;

    [Token(Token = "0x170024DE")]
    [JsonProperty("EdgeDetectionDistance")]
    public float EdgeDetectionDistance
    {
        [Token(Token = "0x600FAE8")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAE8 nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EdgeDetectionDistance__BackingField;
        }
        [Token(Token = "0x600FAE9")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAE9 nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EdgeDetectionDistance__BackingField = value;
        }
    }

    [Token(Token = "0x170024DF")]
    [JsonProperty("RaycastDistance")]
    public float RaycastDistance
    {
        [Token(Token = "0x600FAEA")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAEA nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RaycastDistance__BackingField;
        }
        [Token(Token = "0x600FAEB")]
        [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50", Slot = "7")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAEB nativeRVA=0xA52A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.RaycastDistance__BackingField = value;
        }
    }

    [Token(Token = "0x170024E0")]
    [JsonProperty("MaxHorizontalMountAngleDotDelta")]
    public float MaxHorizontalMountAngleDotDelta
    {
        [Token(Token = "0x600FAEC")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "14")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAEC nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxHorizontalMountAngleDotDelta__BackingField;
        }
        [Token(Token = "0x600FAED")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0", Slot = "15")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAED nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxHorizontalMountAngleDotDelta__BackingField = value;
        }
    }

    [Token(Token = "0x170024E1")]
    [JsonProperty("MaxProneMountAngleDotDelta")]
    public float MaxProneMountAngleDotDelta
    {
        [Token(Token = "0x600FAEE")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAEE nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxProneMountAngleDotDelta__BackingField;
        }
        [Token(Token = "0x600FAEF")]
        [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00", Slot = "17")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAEF nativeRVA=0xE16D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxProneMountAngleDotDelta__BackingField = value;
        }
    }

    [Token(Token = "0x170024E2")]
    [JsonProperty("MaxVerticalMountAngleDotDelta")]
    public float MaxVerticalMountAngleDotDelta
    {
        [Token(Token = "0x600FAF0")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "18")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAF0 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxVerticalMountAngleDotDelta__BackingField;
        }
        [Token(Token = "0x600FAF1")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0", Slot = "19")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAF1 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxVerticalMountAngleDotDelta__BackingField = value;
        }
    }

    [Token(Token = "0x170024E3")]
    [JsonProperty("GridMaxHeight")]
    public float GridMaxHeight
    {
        [Token(Token = "0x600FAF2")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAF2 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridMaxHeight__BackingField;
        }
        [Token(Token = "0x600FAF3")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380", Slot = "9")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAF3 nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GridMaxHeight__BackingField = value;
        }
    }

    [Token(Token = "0x170024E4")]
    [JsonProperty("GridMinHeight")]
    public float GridMinHeight
    {
        [Token(Token = "0x600FAF4")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAF4 nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridMinHeight__BackingField;
        }
        [Token(Token = "0x600FAF5")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60", Slot = "11")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAF5 nativeRVA=0x8BCB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GridMinHeight__BackingField = value;
        }
    }

    [Token(Token = "0x170024E5")]
    [JsonProperty("HorizontalGridFromTopOffset")]
    public float HorizontalGridFromTopOffset
    {
        [Token(Token = "0x600FAF6")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAF6 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HorizontalGridFromTopOffset__BackingField;
        }
        [Token(Token = "0x600FAF7")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210", Slot = "13")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAF7 nativeRVA=0x8E9210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HorizontalGridFromTopOffset__BackingField = value;
        }
    }

    [Token(Token = "0x170024E6")]
    [JsonProperty("VerticalGridSize")]
    public float VerticalGridSize
    {
        [Token(Token = "0x600FAF8")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510", Slot = "20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAF8 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VerticalGridSize__BackingField;
        }
        [Token(Token = "0x600FAF9")]
        [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520", Slot = "21")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAF9 nativeRVA=0x8AF520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VerticalGridSize__BackingField = value;
        }
    }

    [Token(Token = "0x170024E7")]
    [JsonProperty("HorizontalGridSize")]
    public float HorizontalGridSize
    {
        [Token(Token = "0x600FAFA")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970", Slot = "22")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAFA nativeRVA=0xCE5970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HorizontalGridSize__BackingField;
        }
        [Token(Token = "0x600FAFB")]
        [Address(RVA = "0xE7E640", Offset = "0xE7D040", VA = "0x180E7E640", Slot = "23")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAFB nativeRVA=0xE7E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HorizontalGridSize__BackingField = value;
        }
    }

    [Token(Token = "0x170024E8")]
    [JsonProperty("VerticalGridStepsAmount")]
    public int VerticalGridStepsAmount
    {
        [Token(Token = "0x600FAFC")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70", Slot = "24")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAFC nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VerticalGridStepsAmount__BackingField;
        }
        [Token(Token = "0x600FAFD")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0", Slot = "25")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAFD nativeRVA=0x7C4DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VerticalGridStepsAmount__BackingField = value;
        }
    }

    [Token(Token = "0x170024E9")]
    [JsonProperty("HorizontalGridStepsAmount")]
    public int HorizontalGridStepsAmount
    {
        [Token(Token = "0x600FAFE")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80", Slot = "26")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAFE nativeRVA=0x871A80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HorizontalGridStepsAmount__BackingField;
        }
        [Token(Token = "0x600FAFF")]
        [Address(RVA = "0x871A90", Offset = "0x870490", VA = "0x180871A90", Slot = "27")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAFF nativeRVA=0x871A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HorizontalGridStepsAmount__BackingField = value;
        }
    }

    [Token(Token = "0x170024EA")]
    [JsonProperty("SecondCheckVerticalDistance")]
    public float SecondCheckVerticalDistance
    {
        [Token(Token = "0x600FB00")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40", Slot = "28")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB00 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SecondCheckVerticalDistance__BackingField;
        }
        [Token(Token = "0x600FB01")]
        [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50", Slot = "29")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FB01 nativeRVA=0x715F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SecondCheckVerticalDistance__BackingField = value;
        }
    }

    [Token(Token = "0x170024EB")]
    [JsonProperty("SecondCheckVerticalGridSize")]
    public float SecondCheckVerticalGridSize
    {
        [Token(Token = "0x600FB02")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0", Slot = "30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB02 nativeRVA=0xE16DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SecondCheckVerticalGridSize__BackingField;
        }
        [Token(Token = "0x600FB03")]
        [Address(RVA = "0xE16DB0", Offset = "0xE157B0", VA = "0x180E16DB0", Slot = "31")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FB03 nativeRVA=0xE16DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SecondCheckVerticalGridSize__BackingField = value;
        }
    }

    [Token(Token = "0x170024EC")]
    [JsonProperty("SecondCheckVerticalGridSizeStepsAmount")]
    public int SecondCheckVerticalGridSizeStepsAmount
    {
        [Token(Token = "0x600FB04")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50", Slot = "32")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB04 nativeRVA=0xBE6A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SecondCheckVerticalGridSizeStepsAmount__BackingField;
        }
        [Token(Token = "0x600FB05")]
        [Address(RVA = "0xE486C0", Offset = "0xE470C0", VA = "0x180E486C0", Slot = "33")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FB05 nativeRVA=0xE486C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SecondCheckVerticalGridSizeStepsAmount__BackingField = value;
        }
    }

    [Token(Token = "0x170024ED")]
    [JsonProperty("SecondCheckVerticalGridOffset")]
    public float SecondCheckVerticalGridOffset
    {
        [Token(Token = "0x600FB06")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0", Slot = "34")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB06 nativeRVA=0xE486D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SecondCheckVerticalGridOffset__BackingField;
        }
        [Token(Token = "0x600FB07")]
        [Address(RVA = "0xE486E0", Offset = "0xE470E0", VA = "0x180E486E0", Slot = "35")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FB07 nativeRVA=0xE486E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SecondCheckVerticalGridOffset__BackingField = value;
        }
    }

    [Token(Token = "0x170024EE")]
    [JsonProperty("CheckWallOffset")]
    public float CheckWallOffset
    {
        [Token(Token = "0x600FB08")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0", Slot = "36")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB08 nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CheckWallOffset__BackingField;
        }
        [Token(Token = "0x600FB09")]
        [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140", Slot = "37")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FB09 nativeRVA=0x8A9140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CheckWallOffset__BackingField = value;
        }
    }

    [Token(Token = "0x170024EF")]
    [JsonProperty("CheckHorizontalSecondaryOffset")]
    public float CheckHorizontalSecondaryOffset
    {
        [Token(Token = "0x600FB0A")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30", Slot = "38")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB0A nativeRVA=0x927B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CheckHorizontalSecondaryOffset__BackingField;
        }
        [Token(Token = "0x600FB0B")]
        [Address(RVA = "0xE7E6E0", Offset = "0xE7D0E0", VA = "0x180E7E6E0", Slot = "39")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FB0B nativeRVA=0xE7E6E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CheckHorizontalSecondaryOffset__BackingField = value;
        }
    }

    [Token(Token = "0x170024F0")]
    [JsonProperty("MaxFramesForRaycast")]
    public int MaxFramesForRaycast
    {
        [Token(Token = "0x600FB0C")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470", Slot = "40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB0C nativeRVA=0xCB3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxFramesForRaycast__BackingField;
        }
        [Token(Token = "0x600FB0D")]
        [Address(RVA = "0xCC40B0", Offset = "0xCC2AB0", VA = "0x180CC40B0", Slot = "41")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FB0D nativeRVA=0xCC40B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxFramesForRaycast__BackingField = value;
        }
    }

    [Token(Token = "0x170024F1")]
    [JsonProperty("PointVerticalMountOffset")]
    public float PointVerticalMountOffset
    {
        [Token(Token = "0x600FB0E")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20", Slot = "42")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB0E nativeRVA=0xBE6B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PointVerticalMountOffset__BackingField;
        }
        [Token(Token = "0x600FB0F")]
        [Address(RVA = "0xD99320", Offset = "0xD97D20", VA = "0x180D99320", Slot = "43")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FB0F nativeRVA=0xD99320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PointVerticalMountOffset__BackingField = value;
        }
    }

    [Token(Token = "0x170024F2")]
    [JsonProperty("PointHorizontalMountOffset")]
    public float PointHorizontalMountOffset
    {
        [Token(Token = "0x600FB10")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0", Slot = "44")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB10 nativeRVA=0xBE6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PointHorizontalMountOffset__BackingField;
        }
        [Token(Token = "0x600FB11")]
        [Address(RVA = "0xE7E6F0", Offset = "0xE7D0F0", VA = "0x180E7E6F0", Slot = "45")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FB11 nativeRVA=0xE7E6F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PointHorizontalMountOffset__BackingField = value;
        }
    }

    [Token(Token = "0x600FB12")]
    [Address(RVA = "0xE7E700", Offset = "0xE7D100", VA = "0x180E7E700")]
    public MountingPointDetectionSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB12 token=0x600FB12 RVA=0xE7E700");
    }
}

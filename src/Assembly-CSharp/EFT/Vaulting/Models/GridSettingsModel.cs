// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Vaulting.Models;

[Token(Token = "0x200288E")]
public class GridSettingsModel : IGridSettingsModel, IGridSettingsModelDebug
{
    [Token(Token = "0x400E248")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float GridSizeX__BackingField;

    [Token(Token = "0x400E249")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private float GridSizeY__BackingField;

    [Token(Token = "0x400E24A")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float GridSizeZ__BackingField;

    [Token(Token = "0x400E24B")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private float SteppingLengthX__BackingField;

    [Token(Token = "0x400E24C")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float SteppingLengthY__BackingField;

    [Token(Token = "0x400E24D")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float SteppingLengthZ__BackingField;

    [Token(Token = "0x400E24E")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float GridOffsetX__BackingField;

    [Token(Token = "0x400E24F")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float GridOffsetY__BackingField;

    [Token(Token = "0x400E250")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private float GridOffsetZ__BackingField;

    [Token(Token = "0x400E251")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private float OffsetFactor__BackingField;

    [Token(Token = "0x170025C0")]
    public float GridSizeX
    {
        [Token(Token = "0x600FE67")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0", Slot = "14")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE67 nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridSizeX__BackingField;
        }
        [Token(Token = "0x600FE68")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0", Slot = "15")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE68 nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GridSizeX__BackingField = value;
        }
    }

    [Token(Token = "0x170025C1")]
    public float GridSizeY
    {
        [Token(Token = "0x600FE69")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE69 nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridSizeY__BackingField;
        }
        [Token(Token = "0x600FE6A")]
        [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50", Slot = "17")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE6A nativeRVA=0xA52A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GridSizeY__BackingField = value;
        }
    }

    [Token(Token = "0x170025C2")]
    public float GridSizeZ
    {
        [Token(Token = "0x600FE6B")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "18")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE6B nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridSizeZ__BackingField;
        }
        [Token(Token = "0x600FE6C")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0", Slot = "19")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE6C nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GridSizeZ__BackingField = value;
        }
    }

    [Token(Token = "0x170025C3")]
    public float SteppingLengthX
    {
        [Token(Token = "0x600FE6D")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE6D nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SteppingLengthX__BackingField;
        }
        [Token(Token = "0x600FE6E")]
        [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00", Slot = "21")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE6E nativeRVA=0xE16D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SteppingLengthX__BackingField = value;
        }
    }

    [Token(Token = "0x170025C4")]
    public float SteppingLengthY
    {
        [Token(Token = "0x600FE6F")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "22")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE6F nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SteppingLengthY__BackingField;
        }
        [Token(Token = "0x600FE70")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0", Slot = "23")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE70 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SteppingLengthY__BackingField = value;
        }
    }

    [Token(Token = "0x170025C5")]
    public float SteppingLengthZ
    {
        [Token(Token = "0x600FE71")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "24")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE71 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SteppingLengthZ__BackingField;
        }
        [Token(Token = "0x600FE72")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380", Slot = "25")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE72 nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SteppingLengthZ__BackingField = value;
        }
    }

    [Token(Token = "0x170025C6")]
    public float GridOffsetX
    {
        [Token(Token = "0x600FE73")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50", Slot = "26")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE73 nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridOffsetX__BackingField;
        }
        [Token(Token = "0x600FE74")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60", Slot = "27")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE74 nativeRVA=0x8BCB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GridOffsetX__BackingField = value;
        }
    }

    [Token(Token = "0x170025C7")]
    public float GridOffsetY
    {
        [Token(Token = "0x600FE75")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "28")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE75 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridOffsetY__BackingField;
        }
        [Token(Token = "0x600FE76")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210", Slot = "29")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE76 nativeRVA=0x8E9210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GridOffsetY__BackingField = value;
        }
    }

    [Token(Token = "0x170025C8")]
    public float GridOffsetZ
    {
        [Token(Token = "0x600FE77")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510", Slot = "30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE77 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridOffsetZ__BackingField;
        }
        [Token(Token = "0x600FE78")]
        [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520", Slot = "31")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE78 nativeRVA=0x8AF520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GridOffsetZ__BackingField = value;
        }
    }

    [Token(Token = "0x170025C9")]
    public float OffsetFactor
    {
        [Token(Token = "0x600FE79")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970", Slot = "32")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE79 nativeRVA=0xCE5970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OffsetFactor__BackingField;
        }
        [Token(Token = "0x600FE7A")]
        [Address(RVA = "0xE7E640", Offset = "0xE7D040", VA = "0x180E7E640", Slot = "33")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE7A nativeRVA=0xE7E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.OffsetFactor__BackingField = value;
        }
    }

    [Token(Token = "0x600FE66")]
    [Address(RVA = "0xEB8B50", Offset = "0xEB7550", VA = "0x180EB8B50")]
    public GridSettingsModel(IVaultingSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FE66 token=0x600FE66 RVA=0xEB8B50");
    }
}

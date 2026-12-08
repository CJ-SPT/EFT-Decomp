// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Vaulting;
using Il2CppDummyDll;

namespace EFT;

[Serializable]
[Token(Token = "0x200176C")]
public sealed class GridSettings : IGridSettings
{
    [Token(Token = "0x4008C1C")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float GridSizeX__BackingField;

    [Token(Token = "0x4008C1D")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private float GridSizeY__BackingField;

    [Token(Token = "0x4008C1E")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float GridSizeZ__BackingField;

    [Token(Token = "0x4008C1F")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private float SteppingLengthX__BackingField;

    [Token(Token = "0x4008C20")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float SteppingLengthY__BackingField;

    [Token(Token = "0x4008C21")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float SteppingLengthZ__BackingField;

    [Token(Token = "0x4008C22")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float GridOffsetX__BackingField;

    [Token(Token = "0x4008C23")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float GridOffsetY__BackingField;

    [Token(Token = "0x4008C24")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private float GridOffsetZ__BackingField;

    [Token(Token = "0x4008C25")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private float OffsetFactor__BackingField;

    [Token(Token = "0x17001709")]
    public float GridSizeX
    {
        [Token(Token = "0x600984A")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600984A nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridSizeX__BackingField;
        }
        [Token(Token = "0x600984B")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600984B nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GridSizeX__BackingField = value;
        }
    }

    [Token(Token = "0x1700170A")]
    public float GridSizeY
    {
        [Token(Token = "0x600984C")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600984C nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridSizeY__BackingField;
        }
        [Token(Token = "0x600984D")]
        [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600984D nativeRVA=0xA52A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GridSizeY__BackingField = value;
        }
    }

    [Token(Token = "0x1700170B")]
    public float GridSizeZ
    {
        [Token(Token = "0x600984E")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600984E nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridSizeZ__BackingField;
        }
        [Token(Token = "0x600984F")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600984F nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GridSizeZ__BackingField = value;
        }
    }

    [Token(Token = "0x1700170C")]
    public float SteppingLengthX
    {
        [Token(Token = "0x6009850")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009850 nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SteppingLengthX__BackingField;
        }
        [Token(Token = "0x6009851")]
        [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009851 nativeRVA=0xE16D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SteppingLengthX__BackingField = value;
        }
    }

    [Token(Token = "0x1700170D")]
    public float SteppingLengthY
    {
        [Token(Token = "0x6009852")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009852 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SteppingLengthY__BackingField;
        }
        [Token(Token = "0x6009853")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009853 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SteppingLengthY__BackingField = value;
        }
    }

    [Token(Token = "0x1700170E")]
    public float SteppingLengthZ
    {
        [Token(Token = "0x6009854")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009854 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SteppingLengthZ__BackingField;
        }
        [Token(Token = "0x6009855")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009855 nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SteppingLengthZ__BackingField = value;
        }
    }

    [Token(Token = "0x1700170F")]
    public float GridOffsetX
    {
        [Token(Token = "0x6009856")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009856 nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridOffsetX__BackingField;
        }
        [Token(Token = "0x6009857")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009857 nativeRVA=0x8BCB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GridOffsetX__BackingField = value;
        }
    }

    [Token(Token = "0x17001710")]
    public float GridOffsetY
    {
        [Token(Token = "0x6009858")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009858 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridOffsetY__BackingField;
        }
        [Token(Token = "0x6009859")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009859 nativeRVA=0x8E9210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GridOffsetY__BackingField = value;
        }
    }

    [Token(Token = "0x17001711")]
    public float GridOffsetZ
    {
        [Token(Token = "0x600985A")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600985A nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridOffsetZ__BackingField;
        }
        [Token(Token = "0x600985B")]
        [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600985B nativeRVA=0x8AF520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GridOffsetZ__BackingField = value;
        }
    }

    [Token(Token = "0x17001712")]
    public float OffsetFactor
    {
        [Token(Token = "0x600985C")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970", Slot = "13")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600985C nativeRVA=0xCE5970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OffsetFactor__BackingField;
        }
        [Token(Token = "0x600985D")]
        [Address(RVA = "0xE7E640", Offset = "0xE7D040", VA = "0x180E7E640")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600985D nativeRVA=0xE7E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.OffsetFactor__BackingField = value;
        }
    }

    [Token(Token = "0x600985E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public GridSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600985E token=0x600985E RVA=0x6C2000");
    }
}

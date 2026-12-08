// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace RenderStackStructure.Volumes;

[Token(Token = "0x200022B")]
[AttributeUsage(AttributeTargets.Field)]
public sealed class RenderStackVolumeParameterAttribute : Attribute
{
    [Token(Token = "0x4000F50")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly bool HasMinimum__BackingField;

    [Token(Token = "0x4000F51")]
    [FieldOffset(Offset = "0x11")]
    [CompilerGenerated]
    private readonly bool HasMaximum__BackingField;

    [Token(Token = "0x4000F52")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private readonly float Min__BackingField;

    [Token(Token = "0x4000F53")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly float Max__BackingField;

    [Token(Token = "0x4000F54")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private bool Hdr__BackingField;

    [Token(Token = "0x4000F55")]
    [FieldOffset(Offset = "0x1D")]
    [CompilerGenerated]
    private bool ShowAlpha__BackingField;

    [Token(Token = "0x4000F56")]
    [FieldOffset(Offset = "0x1E")]
    [CompilerGenerated]
    private bool ColorWheel__BackingField;

    [Token(Token = "0x17000652")]
    public bool HasMinimum
    {
        [Token(Token = "0x6000F3E")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F3E nativeRVA=0x805030.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.HasMinimum__BackingField;
        }
    }

    [Token(Token = "0x17000653")]
    public bool HasMaximum
    {
        [Token(Token = "0x6000F3F")]
        [Address(RVA = "0xDBB600", Offset = "0xDBA000", VA = "0x180DBB600")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F3F nativeRVA=0xDBB600.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.HasMaximum__BackingField;
        }
    }

    [Token(Token = "0x17000654")]
    public float Min
    {
        [Token(Token = "0x6000F40")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F40 nativeRVA=0xA52A40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Min__BackingField;
        }
    }

    [Token(Token = "0x17000655")]
    public float Max
    {
        [Token(Token = "0x6000F41")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F41 nativeRVA=0x8B9A90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Max__BackingField;
        }
    }

    [Token(Token = "0x17000656")]
    public bool Hdr
    {
        [Token(Token = "0x6000F42")]
        [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F42 nativeRVA=0x804E80.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Hdr__BackingField;
        }
        [Token(Token = "0x6000F43")]
        [Address(RVA = "0x804E90", Offset = "0x803890", VA = "0x180804E90")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000F43 nativeRVA=0x804E90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Hdr__BackingField = value;
        }
    }

    [Token(Token = "0x17000657")]
    public bool ShowAlpha
    {
        [Token(Token = "0x6000F44")]
        [Address(RVA = "0xC1C430", Offset = "0xC1AE30", VA = "0x180C1C430")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F44 nativeRVA=0xC1C430.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.ShowAlpha__BackingField;
        }
        [Token(Token = "0x6000F45")]
        [Address(RVA = "0xC1C440", Offset = "0xC1AE40", VA = "0x180C1C440")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000F45 nativeRVA=0xC1C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.ShowAlpha__BackingField = value;
        }
    }

    [Token(Token = "0x17000658")]
    public bool ColorWheel
    {
        [Token(Token = "0x6000F46")]
        [Address(RVA = "0x18CD230", Offset = "0x18CBC30", VA = "0x1818CD230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F46 nativeRVA=0x18CD230.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.ColorWheel__BackingField;
        }
        [Token(Token = "0x6000F47")]
        [Address(RVA = "0x1AEC750", Offset = "0x1AEB150", VA = "0x181AEC750")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000F47 nativeRVA=0x1AEC750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.ColorWheel__BackingField = value;
        }
    }

    [Token(Token = "0x6000F48")]
    [Address(RVA = "0x4B46200", Offset = "0x4B44C00", VA = "0x184B46200")]
    public RenderStackVolumeParameterAttribute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F48 token=0x6000F48 RVA=0x4B46200");
    }

    [Token(Token = "0x6000F49")]
    [Address(RVA = "0x4B46210", Offset = "0x4B44C10", VA = "0x184B46210")]
    public RenderStackVolumeParameterAttribute(float min)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F49 token=0x6000F49 RVA=0x4B46210");
    }

    [Token(Token = "0x6000F4A")]
    [Address(RVA = "0x4B46220", Offset = "0x4B44C20", VA = "0x184B46220")]
    public RenderStackVolumeParameterAttribute(float min, float max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F4A token=0x6000F4A RVA=0x4B46220");
    }
}

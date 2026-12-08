// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.VolumePropagation;

[Token(Token = "0x2002776")]
public class VolumePropagationSettings : IVolumePropagationSettings
{
    [Token(Token = "0x400DD4D")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float MaxRadius__BackingField;

    [Token(Token = "0x400DD4E")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private float UnitSize__BackingField;

    [Token(Token = "0x400DD4F")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float Lifetime__BackingField;

    [Token(Token = "0x400DD50")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private float GrowTime__BackingField;

    [Token(Token = "0x400DD51")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float CollisionEventInterval__BackingField;

    [Token(Token = "0x400DD52")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private bool HorizontalSpreadEnabled__BackingField;

    [Token(Token = "0x400DD53")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float HorizontalSpreadWeightThreshold__BackingField;

    [Token(Token = "0x400DD54")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private bool DownPriority__BackingField;

    [Token(Token = "0x400DD55")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private int VoxelRenderPercentage__BackingField;

    [Token(Token = "0x170023E3")]
    public float MaxRadius
    {
        [Token(Token = "0x600F6BF")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F6BF nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxRadius__BackingField;
        }
        [Token(Token = "0x600F6C0")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F6C0 nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxRadius__BackingField = value;
        }
    }

    [Token(Token = "0x170023E4")]
    public float UnitSize
    {
        [Token(Token = "0x600F6C1")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F6C1 nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UnitSize__BackingField;
        }
        [Token(Token = "0x600F6C2")]
        [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F6C2 nativeRVA=0xA52A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UnitSize__BackingField = value;
        }
    }

    [Token(Token = "0x170023E5")]
    public float Lifetime
    {
        [Token(Token = "0x600F6C3")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F6C3 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Lifetime__BackingField;
        }
        [Token(Token = "0x600F6C4")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F6C4 nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Lifetime__BackingField = value;
        }
    }

    [Token(Token = "0x170023E6")]
    public float GrowTime
    {
        [Token(Token = "0x600F6C5")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F6C5 nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GrowTime__BackingField;
        }
        [Token(Token = "0x600F6C6")]
        [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F6C6 nativeRVA=0xE16D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GrowTime__BackingField = value;
        }
    }

    [Token(Token = "0x170023E7")]
    public float CollisionEventInterval
    {
        [Token(Token = "0x600F6C7")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F6C7 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CollisionEventInterval__BackingField;
        }
        [Token(Token = "0x600F6C8")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F6C8 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CollisionEventInterval__BackingField = value;
        }
    }

    [Token(Token = "0x170023E8")]
    public bool HorizontalSpreadEnabled
    {
        [Token(Token = "0x600F6C9")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F6C9 nativeRVA=0x6C3560.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HorizontalSpreadEnabled__BackingField;
        }
        [Token(Token = "0x600F6CA")]
        [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F6CA nativeRVA=0x6C3570.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HorizontalSpreadEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x170023E9")]
    public float HorizontalSpreadWeightThreshold
    {
        [Token(Token = "0x600F6CB")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F6CB nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HorizontalSpreadWeightThreshold__BackingField;
        }
        [Token(Token = "0x600F6CC")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F6CC nativeRVA=0x8BCB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HorizontalSpreadWeightThreshold__BackingField = value;
        }
    }

    [Token(Token = "0x170023EA")]
    public bool DownPriority
    {
        [Token(Token = "0x600F6CD")]
        [Address(RVA = "0xDACED0", Offset = "0xDAB8D0", VA = "0x180DACED0", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F6CD nativeRVA=0xDACED0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DownPriority__BackingField;
        }
        [Token(Token = "0x600F6CE")]
        [Address(RVA = "0xE2FEF0", Offset = "0xE2E8F0", VA = "0x180E2FEF0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F6CE nativeRVA=0xE2FEF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DownPriority__BackingField = value;
        }
    }

    [Token(Token = "0x170023EB")]
    public int VoxelRenderPercentage
    {
        [Token(Token = "0x600F6CF")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F6CF nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VoxelRenderPercentage__BackingField;
        }
        [Token(Token = "0x600F6D0")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F6D0 nativeRVA=0x7C6400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VoxelRenderPercentage__BackingField = value;
        }
    }

    [Token(Token = "0x600F6D1")]
    [Address(RVA = "0xE2FF00", Offset = "0xE2E900", VA = "0x180E2FF00")]
    public VolumePropagationSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6D1 token=0x600F6D1 RVA=0xE2FF00");
    }
}

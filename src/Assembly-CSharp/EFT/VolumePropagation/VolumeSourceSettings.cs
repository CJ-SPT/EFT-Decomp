// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.VolumePropagation;

[Token(Token = "0x2002777")]
public class VolumeSourceSettings : IVolumeSourceSettings
{
    [Token(Token = "0x400DD56")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private byte PresetId__BackingField;

    [Token(Token = "0x400DD57")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private IVolumePropagationSettings Propagation__BackingField;

    [Token(Token = "0x170023EC")]
    public byte PresetId
    {
        [Token(Token = "0x600F6D2")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F6D2 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PresetId__BackingField;
        }
        [Token(Token = "0x600F6D3")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F6D3 nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PresetId__BackingField = value;
        }
    }

    [Token(Token = "0x170023ED")]
    public IVolumePropagationSettings Propagation
    {
        [Token(Token = "0x600F6D4")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F6D4 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Propagation__BackingField;
        }
        [Token(Token = "0x600F6D5")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6D5 token=0x600F6D5 RVA=0x759C30"); }
    }

    [Token(Token = "0x600F6D6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public VolumeSourceSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6D6 token=0x600F6D6 RVA=0x6C2000");
    }
}

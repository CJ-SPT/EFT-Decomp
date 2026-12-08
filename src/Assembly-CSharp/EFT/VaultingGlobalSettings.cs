// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Vaulting;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x200176B")]
public sealed class VaultingGlobalSettings : IVaultingSettings
{
    [Token(Token = "0x4008C18")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool IsActive__BackingField;

    [Token(Token = "0x4008C19")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private float VaultingInputTime__BackingField;

    [Token(Token = "0x4008C1A")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("GridSettings")]
    public readonly GridSettings GridSettings;

    [Token(Token = "0x4008C1B")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("MovesSettings")]
    public readonly MovesSettings MovesSettings;

    [Token(Token = "0x17001703")]
    [JsonProperty("IsActive")]
    public bool IsActive
    {
        [Token(Token = "0x6009841")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009841 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive__BackingField;
        }
        [Token(Token = "0x6009842")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009842 nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsActive__BackingField = value;
        }
    }

    [Token(Token = "0x17001704")]
    [JsonProperty("VaultingInputTime")]
    public float VaultingInputTime
    {
        [Token(Token = "0x6009843")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009843 nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VaultingInputTime__BackingField;
        }
        [Token(Token = "0x6009844")]
        [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009844 nativeRVA=0xA52A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VaultingInputTime__BackingField = value;
        }
    }

    [Token(Token = "0x17001705")]
    private bool EFT_002EVaulting_002EIVaultingSettings_002EIsActive
    {
        [Token(Token = "0x6009845")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
        get
        {
            // Reimplemented token=0x06009845 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive__BackingField;
        }
    }

    [Token(Token = "0x17001706")]
    private float EFT_002EVaulting_002EIVaultingSettings_002EVaultingInputTime
    {
        [Token(Token = "0x6009846")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "5")]
        get
        {
            // Reimplemented token=0x06009846 nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VaultingInputTime__BackingField;
        }
    }

    [Token(Token = "0x17001707")]
    private IGridSettings EFT_002EVaulting_002EIVaultingSettings_002EGridSettings
    {
        [Token(Token = "0x6009847")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009847 token=0x6009847 RVA=0x765DD0"); }
    }

    [Token(Token = "0x17001708")]
    private IMovesSettings EFT_002EVaulting_002EIVaultingSettings_002EMovesSettings
    {
        [Token(Token = "0x6009848")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009848 token=0x6009848 RVA=0x710A10"); }
    }

    [Token(Token = "0x6009849")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public VaultingGlobalSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009849 token=0x6009849 RVA=0x6C2000");
    }
}

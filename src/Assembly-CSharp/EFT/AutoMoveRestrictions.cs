// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vaulting;
using Il2CppDummyDll;

namespace EFT;

[Serializable]
[Token(Token = "0x2001771")]
public sealed class AutoMoveRestrictions : IAutoMoveRestrictions, IVaultingRestrictions
{
    [Token(Token = "0x4008C39")]
    [FieldOffset(Offset = "0x10")]
    public bool IsActive;

    [Token(Token = "0x4008C3A")]
    [FieldOffset(Offset = "0x14")]
    public float MinDistantToInteract;

    [Token(Token = "0x4008C3B")]
    [FieldOffset(Offset = "0x18")]
    public float MinHeight;

    [Token(Token = "0x4008C3C")]
    [FieldOffset(Offset = "0x1C")]
    public float MaxHeight;

    [Token(Token = "0x4008C3D")]
    [FieldOffset(Offset = "0x20")]
    public float MinLength;

    [Token(Token = "0x4008C3E")]
    [FieldOffset(Offset = "0x24")]
    public float MaxLength;

    [Token(Token = "0x17001724")]
    private bool EFT_002EVaulting_002EIVaultingRestrictions_002EIsActive
    {
        [Token(Token = "0x6009874")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
        get
        {
            // Reimplemented token=0x06009874 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive;
        }
    }

    [Token(Token = "0x17001725")]
    private float EFT_002EVaulting_002EIVaultingRestrictions_002EMinDistantToInteract
    {
        [Token(Token = "0x6009875")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "5")]
        get
        {
            // Reimplemented token=0x06009875 nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinDistantToInteract;
        }
    }

    [Token(Token = "0x17001726")]
    private float EFT_002EVaulting_002EIVaultingRestrictions_002EMinHeight
    {
        [Token(Token = "0x6009876")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "6")]
        get
        {
            // Reimplemented token=0x06009876 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinHeight;
        }
    }

    [Token(Token = "0x17001727")]
    private float EFT_002EVaulting_002EIVaultingRestrictions_002EMaxHeight
    {
        [Token(Token = "0x6009877")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "7")]
        get
        {
            // Reimplemented token=0x06009877 nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxHeight;
        }
    }

    [Token(Token = "0x17001728")]
    private float EFT_002EVaulting_002EIVaultingRestrictions_002EMinLength
    {
        [Token(Token = "0x6009878")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "8")]
        get
        {
            // Reimplemented token=0x06009878 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinLength;
        }
    }

    [Token(Token = "0x17001729")]
    private float EFT_002EVaulting_002EIVaultingRestrictions_002EMaxLength
    {
        [Token(Token = "0x6009879")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "9")]
        get
        {
            // Reimplemented token=0x06009879 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxLength;
        }
    }

    [Token(Token = "0x600987A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AutoMoveRestrictions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600987A token=0x600987A RVA=0x6C2000");
    }
}

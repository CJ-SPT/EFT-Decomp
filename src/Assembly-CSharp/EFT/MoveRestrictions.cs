// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vaulting;
using Il2CppDummyDll;

namespace EFT;

[Serializable]
[Token(Token = "0x2001770")]
public sealed class MoveRestrictions : IMoveRestrictions, IVaultingRestrictions
{
    [Token(Token = "0x4008C33")]
    [FieldOffset(Offset = "0x10")]
    public bool IsActive;

    [Token(Token = "0x4008C34")]
    [FieldOffset(Offset = "0x14")]
    public float MinDistantToInteract;

    [Token(Token = "0x4008C35")]
    [FieldOffset(Offset = "0x18")]
    public float MinHeight;

    [Token(Token = "0x4008C36")]
    [FieldOffset(Offset = "0x1C")]
    public float MaxHeight;

    [Token(Token = "0x4008C37")]
    [FieldOffset(Offset = "0x20")]
    public float MinLength;

    [Token(Token = "0x4008C38")]
    [FieldOffset(Offset = "0x24")]
    public float MaxLength;

    [Token(Token = "0x1700171E")]
    private bool EFT_002EVaulting_002EIVaultingRestrictions_002EIsActive
    {
        [Token(Token = "0x600986D")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600986D nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive;
        }
    }

    [Token(Token = "0x1700171F")]
    private float EFT_002EVaulting_002EIVaultingRestrictions_002EMinDistantToInteract
    {
        [Token(Token = "0x600986E")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "5")]
        get
        {
            // Reimplemented token=0x0600986E nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinDistantToInteract;
        }
    }

    [Token(Token = "0x17001720")]
    private float EFT_002EVaulting_002EIVaultingRestrictions_002EMinHeight
    {
        [Token(Token = "0x600986F")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600986F nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinHeight;
        }
    }

    [Token(Token = "0x17001721")]
    private float EFT_002EVaulting_002EIVaultingRestrictions_002EMaxHeight
    {
        [Token(Token = "0x6009870")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "7")]
        get
        {
            // Reimplemented token=0x06009870 nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxHeight;
        }
    }

    [Token(Token = "0x17001722")]
    private float EFT_002EVaulting_002EIVaultingRestrictions_002EMinLength
    {
        [Token(Token = "0x6009871")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "8")]
        get
        {
            // Reimplemented token=0x06009871 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinLength;
        }
    }

    [Token(Token = "0x17001723")]
    private float EFT_002EVaulting_002EIVaultingRestrictions_002EMaxLength
    {
        [Token(Token = "0x6009872")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "9")]
        get
        {
            // Reimplemented token=0x06009872 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxLength;
        }
    }

    [Token(Token = "0x6009873")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MoveRestrictions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009873 token=0x6009873 RVA=0x6C2000");
    }
}

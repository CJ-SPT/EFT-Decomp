// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x2002404")]
public sealed class SkillLevelUpNotification : Notification
{
    [Token(Token = "0x400CCAE")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x170020B3")]
    public override string Description
    {
        [Token(Token = "0x600E3C6")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E3C6 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x170020B4")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E3C7")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3C7 token=0x600E3C7 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x600E3C8")]
    [Address(RVA = "0xC9FFE0", Offset = "0xC9E9E0", VA = "0x180C9FFE0")]
    public SkillLevelUpNotification(BaseSkill skill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3C8 token=0x600E3C8 RVA=0xC9FFE0");
    }
}

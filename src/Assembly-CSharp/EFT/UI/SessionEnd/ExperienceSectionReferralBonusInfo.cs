// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.UI.SessionEnd;

[Token(Token = "0x2003DA1")]
public class ExperienceSectionReferralBonusInfo : ExperienceSection
{
    [Token(Token = "0x4013E67")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly int Bonus__BackingField;

    [Token(Token = "0x17003B2F")]
    public int Bonus
    {
        [Token(Token = "0x60176B4")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060176B4 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Bonus__BackingField;
        }
    }

    [Token(Token = "0x60176B5")]
    [Address(RVA = "0x17C6A90", Offset = "0x17C5490", VA = "0x1817C6A90")]
    public ExperienceSectionReferralBonusInfo(string name, EStatGroupId groupId, int bonus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176B5 token=0x60176B5 RVA=0x17C6A90");
    }

    [Token(Token = "0x60176B6")]
    [Address(RVA = "0x17C6AC0", Offset = "0x17C54C0", VA = "0x1817C6AC0", Slot = "6")]
    public override string SumText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176B6 token=0x60176B6 RVA=0x17C6AC0");
    }

    [Token(Token = "0x60176B7")]
    [Address(RVA = "0x17C6B60", Offset = "0x17C5560", VA = "0x1817C6B60", Slot = "7")]
    public override void ValidateExpIcon(PlayerExperienceIcon expIcon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176B7 token=0x60176B7 RVA=0x17C6B60");
    }
}

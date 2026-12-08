// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.UI.SessionEnd;

[Token(Token = "0x2003DA0")]
public class ExperienceSectionVersionBonusInfo : ExperienceSection
{
    [Token(Token = "0x4013E64")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly bool HasBonus__BackingField;

    [Token(Token = "0x4013E65")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly string GameVersion__BackingField;

    [Token(Token = "0x4013E66")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly int Bonus__BackingField;

    [Token(Token = "0x17003B2C")]
    public bool HasBonus
    {
        [Token(Token = "0x60176AE")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060176AE nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HasBonus__BackingField;
        }
    }

    [Token(Token = "0x17003B2D")]
    public string GameVersion
    {
        [Token(Token = "0x60176AF")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060176AF nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameVersion__BackingField;
        }
    }

    [Token(Token = "0x17003B2E")]
    public int Bonus
    {
        [Token(Token = "0x60176B0")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060176B0 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Bonus__BackingField;
        }
    }

    [Token(Token = "0x60176B1")]
    [Address(RVA = "0x17C6920", Offset = "0x17C5320", VA = "0x1817C6920")]
    public ExperienceSectionVersionBonusInfo(string name, EStatGroupId groupId, bool hasBonus, string gameVersion, int bonus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176B1 token=0x60176B1 RVA=0x17C6920");
    }

    [Token(Token = "0x60176B2")]
    [Address(RVA = "0x17C69B0", Offset = "0x17C53B0", VA = "0x1817C69B0", Slot = "6")]
    public override string SumText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176B2 token=0x60176B2 RVA=0x17C69B0");
    }

    [Token(Token = "0x60176B3")]
    [Address(RVA = "0x17C6A50", Offset = "0x17C5450", VA = "0x1817C6A50", Slot = "7")]
    public override void ValidateExpIcon(PlayerExperienceIcon expIcon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176B3 token=0x60176B3 RVA=0x17C6A50");
    }
}

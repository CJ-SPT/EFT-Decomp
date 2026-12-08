// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002921")]
public sealed class PersonalPerk : SeasonalPerk<PersonalPerkData>
{
    [Token(Token = "0x400E43A")]
    [FieldOffset(Offset = "0x38")]
    public readonly int Points;

    [Token(Token = "0x400E43B")]
    [FieldOffset(Offset = "0x40")]
    private readonly HashSet<PersonalPerkData> _conflictingPerks;

    [Token(Token = "0x170026F5")]
    public override bool IsCommon
    {
        [Token(Token = "0x601016E")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "10")]
        get
        {
            // Reimplemented token=0x0601016E nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170026F6")]
    public IEnumerable<PersonalPerkData> ConflictingPerks
    {
        [Token(Token = "0x601016F")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601016F token=0x601016F RVA=0x7397A0"); }
    }

    [Token(Token = "0x170026F7")]
    public bool Positive
    {
        [Token(Token = "0x6010170")]
        [Address(RVA = "0xED5470", Offset = "0xED3E70", VA = "0x180ED5470")]
        get
        {
            // Reimplemented token=0x06010170 nativeRVA=0xED5470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Points <= 0;
        }
    }

    [Token(Token = "0x6010171")]
    [Address(RVA = "0xED5480", Offset = "0xED3E80", VA = "0x180ED5480")]
    public PersonalPerk(
        PersonalPerkData template,
        IEnumerable<PersonalPerkData> allPerks,
        SeasonalPerkEffectParametersData effectParameters
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010171 token=0x6010171 RVA=0xED5480");
    }
}

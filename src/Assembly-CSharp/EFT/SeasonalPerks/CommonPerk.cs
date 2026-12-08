// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002920")]
public sealed class CommonPerk : SeasonalPerk<CommonPerkData>
{
    [Token(Token = "0x170026F4")]
    public override bool IsCommon
    {
        [Token(Token = "0x601016C")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "10")]
        get
        {
            // Reimplemented token=0x0601016C nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x601016D")]
    [Address(RVA = "0xED5410", Offset = "0xED3E10", VA = "0x180ED5410")]
    public CommonPerk(CommonPerkData template, SeasonalPerkEffectParametersData effectParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601016D token=0x601016D RVA=0xED5410");
    }
}

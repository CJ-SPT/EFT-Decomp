// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT;

[Serializable]
[Token(Token = "0x2001767")]
public sealed class TradingGlobalSettings
{
    [Serializable]
    [Token(Token = "0x2001768")]
    public sealed class BuyRestrictionMaxBonusConfig
    {
        [Token(Token = "0x4008C12")]
        [FieldOffset(Offset = "0x10")]
        public float multiplier;

        [Token(Token = "0x600983E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public BuyRestrictionMaxBonusConfig()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600983E token=0x600983E RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4008C10")]
    [FieldOffset(Offset = "0x10")]
    public BuyoutRestrictions BuyoutRestrictions;

    [Token(Token = "0x4008C11")]
    [FieldOffset(Offset = "0x18")]
    public Dictionary<string, BuyRestrictionMaxBonusConfig> BuyRestrictionMaxBonus;

    [Token(Token = "0x600983D")]
    [Address(RVA = "0x2525670", Offset = "0x2524070", VA = "0x182525670")]
    public TradingGlobalSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600983D token=0x600983D RVA=0x2525670");
    }
}

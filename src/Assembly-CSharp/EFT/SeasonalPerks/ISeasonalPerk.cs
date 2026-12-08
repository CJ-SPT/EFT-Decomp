// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.SeasonalPerks;

[Token(Token = "0x200291E")]
public interface ISeasonalPerk
{
    [Token(Token = "0x170026E7")]
    MongoID Id
    {
        [Token(Token = "0x601015E")]
        get;
    }

    [Token(Token = "0x170026E8")]
    SeasonalPerkData Template
    {
        [Token(Token = "0x601015F")]
        get;
    }

    [Token(Token = "0x170026E9")]
    string NameLocalizationKey
    {
        [Token(Token = "0x6010160")]
        get;
    }

    [Token(Token = "0x170026EA")]
    string DescriptionLocalizationKey
    {
        [Token(Token = "0x6010161")]
        get;
    }

    [Token(Token = "0x170026EB")]
    bool IsCommon
    {
        [Token(Token = "0x6010162")]
        get;
    }

    [Token(Token = "0x170026EC")]
    IEnumerable<ISeasonalPerkEffect> Effects
    {
        [Token(Token = "0x6010163")]
        get;
    }
}

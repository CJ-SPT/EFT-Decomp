// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.Prestige;
using Il2CppDummyDll;

namespace EFT.SeasonalRewards;

[Token(Token = "0x2002805")]
public interface ISeasonalReward
{
    [Token(Token = "0x17002484")]
    MongoID Id
    {
        [Token(Token = "0x600FA04")]
        get;
    }

    [Token(Token = "0x17002485")]
    RewardLocation Location
    {
        [Token(Token = "0x600FA05")]
        get;
    }

    [Token(Token = "0x17002486")]
    bool Claimed
    {
        [Token(Token = "0x600FA06")]
        get;
    }

    [Token(Token = "0x17002487")]
    string NameLocalizationKey
    {
        [Token(Token = "0x600FA07")]
        get;
    }

    [Token(Token = "0x17002488")]
    ImageData Icon
    {
        [Token(Token = "0x600FA08")]
        get;
    }

    [Token(Token = "0x17002489")]
    ImageData Image
    {
        [Token(Token = "0x600FA09")]
        get;
    }

    [Token(Token = "0x1700248A")]
    PrestigeReward PrestigeReward
    {
        [Token(Token = "0x600FA0A")]
        get;
    }
}

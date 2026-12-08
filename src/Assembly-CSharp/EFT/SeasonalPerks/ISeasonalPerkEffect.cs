// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.SeasonalPerks;

[Token(Token = "0x2002922")]
public interface ISeasonalPerkEffect
{
    [Token(Token = "0x170026F8")]
    ISeasonalPerk Parent
    {
        [Token(Token = "0x6010172")]
        get;
    }

    [Token(Token = "0x6010173")]
    bool TryApply(PerkRuntimeState runtimeState);
}

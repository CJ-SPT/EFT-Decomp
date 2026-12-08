// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Interactive;

[Token(Token = "0x200351E")]
public interface ITransitRequirement
{
    [Token(Token = "0x17003519")]
    bool IsEntryStage
    {
        [Token(Token = "0x6014589")]
        get;
    }

    [Token(Token = "0x6014587")]
    bool Met(Player player);

    [Token(Token = "0x6014588")]
    string GetLocalizedTip();
}

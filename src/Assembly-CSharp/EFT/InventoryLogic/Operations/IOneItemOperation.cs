// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200312B")]
public interface IOneItemOperation : IInventoryOperation
{
    [Token(Token = "0x17003031")]
    Item Item1
    {
        [Token(Token = "0x6012BE0")]
        get;
    }

    [Token(Token = "0x17003032")]
    [CanBeNull]
    ItemAddress From1
    {
        [Token(Token = "0x6012BE1")]
        get;
    }

    [Token(Token = "0x17003033")]
    [CanBeNull]
    ItemAddress To1
    {
        [Token(Token = "0x6012BE2")]
        get;
    }
}

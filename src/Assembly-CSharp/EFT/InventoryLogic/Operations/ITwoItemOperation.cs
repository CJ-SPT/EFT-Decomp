// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200312C")]
public interface ITwoItemOperation : IOneItemOperation, IInventoryOperation
{
    [Token(Token = "0x17003034")]
    Item Item2
    {
        [Token(Token = "0x6012BE3")]
        get;
    }

    [Token(Token = "0x17003035")]
    [CanBeNull]
    ItemAddress From2
    {
        [Token(Token = "0x6012BE4")]
        get;
    }

    [Token(Token = "0x17003036")]
    [CanBeNull]
    ItemAddress To2
    {
        [Token(Token = "0x6012BE5")]
        get;
    }
}

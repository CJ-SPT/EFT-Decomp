// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x200308B")]
public interface IPossibleDestroyResult : IOperationResult, IRollable
{
    [Token(Token = "0x17002F86")]
    [CanBeNull]
    ItemAddress From
    {
        [Token(Token = "0x60128AC")]
        get;
    }

    [Token(Token = "0x17002F87")]
    [CanBeNull]
    ItemAddress To
    {
        [Token(Token = "0x60128AD")]
        get;
    }

    [Token(Token = "0x17002F88")]
    bool ItemsDestroyRequired
    {
        [Token(Token = "0x60128AE")]
        get;
    }

    [Token(Token = "0x17002F89")]
    bool DestroysMainItem
    {
        [Token(Token = "0x60128AF")]
        get;
    }

    [Token(Token = "0x17002F8A")]
    IEnumerable<ItemsCount> ItemsToDestroy
    {
        [Token(Token = "0x60128B0")]
        get;
    }
}

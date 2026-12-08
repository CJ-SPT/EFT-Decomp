// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x200308A")]
public interface IDestroyResult : IOperationResult, IRollable
{
    [Token(Token = "0x17002F83")]
    bool ItemsDestroyRequired
    {
        [Token(Token = "0x60128A8")]
        get;
    }

    [Token(Token = "0x17002F84")]
    bool DestroysMainItem
    {
        [Token(Token = "0x60128A9")]
        get;
    }

    [Token(Token = "0x17002F85")]
    IEnumerable<ItemsCount> ItemsToDestroy
    {
        [Token(Token = "0x60128AA")]
        get;
    }

    [Token(Token = "0x60128AB")]
    bool Contains(Item item, out ItemsCount numberToDestroy);
}

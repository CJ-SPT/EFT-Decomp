// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003088")]
public interface IItemOperationResult : IOperationResult, IRollable
{
    [Token(Token = "0x17002F7F")]
    Item Item
    {
        [Token(Token = "0x60128A4")]
        get;
    }

    [Token(Token = "0x17002F80")]
    Item ResultItem
    {
        [Token(Token = "0x60128A5")]
        get;
    }

    [Token(Token = "0x17002F81")]
    ItemAddress From
    {
        [Token(Token = "0x60128A6")]
        get;
    }
}

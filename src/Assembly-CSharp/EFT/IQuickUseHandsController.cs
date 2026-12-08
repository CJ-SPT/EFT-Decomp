// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Comfort.Common;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B10")]
public interface IQuickUseHandsController : IHandsController { }

[Token(Token = "0x2001B11")]
public interface IQuickUseHandsController<TItem> : IQuickUseHandsController, IHandsController
    where TItem : Item
{
    [Token(Token = "0x17001AB8")]
    new TItem Item
    {
        [Token(Token = "0x600B1CE")]
        get;
    }

    [Token(Token = "0x600B1CF")]
    void SetOnUsedCallback(Callback<IQuickUseHandsController<TItem>> callback);
}

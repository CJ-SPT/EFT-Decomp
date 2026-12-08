// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003087")]
public interface IOperationResult : IRollable
{
	[Token(Token = "0x60128A2")]
	void RaiseEvents(IItemOwner controller, CommandStatus status);

	[Token(Token = "0x60128A3")]
	bool CanExecute(ItemController itemController);
}

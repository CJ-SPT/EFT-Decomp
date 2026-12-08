// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Threading.Tasks;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030A9")]
public interface IDialogLineActionResult : ISyncOperation, IRollable, IOperationResult
{
	[Token(Token = "0x601295D")]
	InventoryOperationDescriptor ToDescriptor(IOperationInfo operation);

	[Token(Token = "0x601295E")]
	Task LoadBundles();

	[Token(Token = "0x601295F")]
	BaseInventoryCommand GetBaseInventoryCommand();
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030CE")]
internal interface IMagazineLoadingProcess
{
	[Token(Token = "0x6012A0E")]
	Task<IResult> Start();

	[Token(Token = "0x6012A0F")]
	void Proceed(bool success = true);

	[Token(Token = "0x6012A10")]
	void TryProceedForItem(Item magazine);
}

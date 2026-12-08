// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Comfort.Common;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B14")]
public interface IQuickUseItem : IHandsController
{
	[Token(Token = "0x600B1D0")]
	void SetOnUsedCallback(Callback<IQuickUseItem> callback);

	[Token(Token = "0x600B1D1")]
	Callback<IQuickUseItem> GetOnUsedCallback();
}

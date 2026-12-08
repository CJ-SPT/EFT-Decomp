// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.UI.Map;

[Token(Token = "0x20040E6")]
public interface IPocketMapBundleLoader
{
	[Token(Token = "0x14000503")]
	event Action<PocketMapConfig> BundleReceived;

	[Token(Token = "0x6018C23")]
	void RequestBundle(int scaleVariant);
}

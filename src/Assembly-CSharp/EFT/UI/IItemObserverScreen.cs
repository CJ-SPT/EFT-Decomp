// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20039B8")]
public interface IItemObserverScreen
{
	[Token(Token = "0x601613B")]
	void HideModHighlight(bool overriding = false);

	[Token(Token = "0x601613C")]
	void HighlightMod(Transform modTransform, Color color, bool overriding = false);

	[Token(Token = "0x601613D")]
	Vector3 ScreenToWorldPoint(Vector3 position);
}

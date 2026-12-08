// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.OutlineStructure;

[Token(Token = "0x20001AC")]
public interface IOutline : IFeature
{
	[Token(Token = "0x6000BFB")]
	bool Register(OutlineRequest request);

	[Token(Token = "0x6000BFC")]
	bool Unregister(OutlineRequest request);
}

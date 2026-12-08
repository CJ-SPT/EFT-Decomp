// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.InputSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2002138")]
public interface IHandsInputTranslator
{
	[Token(Token = "0x600D736")]
	InputNode.ETranslateResult TranslateCommand(ECommand command);

	[Token(Token = "0x600D737")]
	void TranslateAxes(ref float[] axes);
}

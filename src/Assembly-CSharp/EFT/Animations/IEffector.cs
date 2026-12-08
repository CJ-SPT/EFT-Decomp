// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Animations;

[Token(Token = "0x200298F")]
public interface IEffector
{
	[Token(Token = "0x6010286")]
	void Initialize(PlayerSpring playerSpring);

	[Token(Token = "0x6010287")]
	void Process(float deltaTime);

	[Token(Token = "0x6010288")]
	string DebugOutput();
}

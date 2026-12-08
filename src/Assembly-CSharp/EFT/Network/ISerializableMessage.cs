// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Mirror;

namespace EFT.Network;

[Token(Token = "0x2002D06")]
public interface ISerializableMessage
{
	[Token(Token = "0x6011698")]
	void Serialize(NetworkWriter writer);

	[Token(Token = "0x6011699")]
	void Deserialize(NetworkReader reader);
}

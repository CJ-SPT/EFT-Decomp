// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace BattlEye;

[Token(Token = "0x2000085")]
public interface IBattlEyeClientRequestHandler
{
	[Token(Token = "0x6000224")]
	void OnRequestRestart(BEClient.ERestartReason reason);

	[Token(Token = "0x6000225")]
	void OnSendPacket(byte[] bePacket, int packetOffset, int packetLength);
}

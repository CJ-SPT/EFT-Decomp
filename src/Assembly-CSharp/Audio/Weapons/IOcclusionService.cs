// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Audio.Weapons;

[Token(Token = "0x20010CE")]
public interface IOcclusionService
{
	[Token(Token = "0x6006EE3")]
	void RegisterPlayer(BaseSoundPlayer.IObserverToPlayerBridge playerBridge);

	[Token(Token = "0x6006EE4")]
	void Process(BetterSource source);
}

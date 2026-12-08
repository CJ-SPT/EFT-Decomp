// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using CommonAssets.Scripts.Audio.RadioSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.RadioSystem;

[Token(Token = "0x200110C")]
public interface IBroadcastDataProvider
{
	[Token(Token = "0x6007071")]
	bool TryGetClipAndBroadcastTime(ERadioStation station, out AudioClip clip, out double broadcastTime);
}

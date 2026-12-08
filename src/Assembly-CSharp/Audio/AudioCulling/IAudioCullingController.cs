// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Audio.AudioCulling;

[Token(Token = "0x200122D")]
public interface IAudioCullingController : IDisposable
{
	[Token(Token = "0x60076FC")]
	void Register(IAudioCullingObject cullingObject);

	[Token(Token = "0x60076FD")]
	void Unregister(IAudioCullingObject cullingObject);
}

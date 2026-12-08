// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001175")]
public interface ISpatialAudioOccluder
{
	[Token(Token = "0x6007326")]
	void SetAudioSourceContainer(AudioSourceContainer sourceContainer);

	[Token(Token = "0x6007327")]
	void UpdateOcclusionEffects(AudioSourceContainer sourceContainer, EOcclusionApply apply);

	[Token(Token = "0x6007328")]
	void Dispose();
}

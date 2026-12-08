// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.FlaresStructure.Data;

namespace RenderStackStructure.FlaresStructure;

[Token(Token = "0x2000290")]
public interface IFlares : IRenderStackObjectHost<FlareLight>, IRenderStackObjectHost, IFeature
{
	[Token(Token = "0x600114A")]
	void ToggleNightVisionMode(bool value);

	[Token(Token = "0x600114B")]
	void SetBlindnessProtectionFactor(float value);

	[Token(Token = "0x600114C")]
	bool Contains(FlareLight flareLight);

	[Token(Token = "0x600114D")]
	ref FlareLightData AccessLightData(FlareLight flareLight);
}

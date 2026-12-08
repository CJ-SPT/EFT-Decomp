// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.WaterStructure;

[Token(Token = "0x20000FA")]
public interface IWater : IRenderStackObjectHost<WaterObject>, IRenderStackObjectHost, IFeature
{
	[Token(Token = "0x60006E5")]
	void Synchronize(bool value);

	[Token(Token = "0x60006E6")]
	void OnGraphicsSettingsChanged();
}

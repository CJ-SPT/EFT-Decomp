// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.ScopeMaskRenderingStructure;

[Token(Token = "0x2000A4C")]
public interface IScopeOverlayController
{
	[Token(Token = "0x6004906")]
	void SetOpticSight(IOpticSight opticSight);

	[Token(Token = "0x6004907")]
	void AddCollimator(ICollimatorSight collimatorSight);

	[Token(Token = "0x6004908")]
	void RemoveCollimator(ICollimatorSight collimatorSight);
}

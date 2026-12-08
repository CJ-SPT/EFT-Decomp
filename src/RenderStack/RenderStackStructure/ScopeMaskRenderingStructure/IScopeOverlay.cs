// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.ScopeMaskRenderingStructure;

[Token(Token = "0x2000169")]
public interface IScopeOverlay : IFeature
{
	[Token(Token = "0x60009C5")]
	void AddCollimator(ICollimatorSight collimatorSight);

	[Token(Token = "0x60009C6")]
	void RemoveCollimator(ICollimatorSight collimatorSight);

	[Token(Token = "0x60009C7")]
	void SetOpticSight(IOpticSight opticSight);
}

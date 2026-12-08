// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;

namespace RenderStackStructure.HiZGpuCullingStructure;

[Token(Token = "0x20001F1")]
public interface IHiZGpuCulling : IFeature
{
	[Token(Token = "0x6000DDB")]
	bool TryGetForCamera(CameraType cameraType, out IHiZCameraCulling culling);
}

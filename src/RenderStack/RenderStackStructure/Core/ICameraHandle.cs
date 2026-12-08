// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003A8")]
public interface ICameraHandle
{
	[Token(Token = "0x60018A7")]
	void RemoveCommandBuffer(CameraEvent cameraEvent, CommandBuffer buffer);

	[Token(Token = "0x60018A8")]
	void AddCommandBuffer(CameraEvent cameraEvent, CommandBuffer containerBuffer);
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;

namespace RenderStackStructure.ThermalVisionStructure;

[Token(Token = "0x200012D")]
public interface IThermalVision : IFeature
{
    [Token(Token = "0x14000009")]
    event Action<CameraType> Activated;

    [Token(Token = "0x1400000A")]
    event Action<CameraType> Deactivated;

    [Token(Token = "0x600082B")]
    void Activate(CameraType cameraType);

    [Token(Token = "0x600082C")]
    void Deactivate(CameraType cameraType);

    [Token(Token = "0x600082D")]
    void ApplyState(CameraType cameraType, ThermalVisionState state);
}

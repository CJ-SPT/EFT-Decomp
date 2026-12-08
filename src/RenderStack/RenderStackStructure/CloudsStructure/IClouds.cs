// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer;
using RenderStackStructure.Core;

namespace RenderStackStructure.CloudsStructure;

[Token(Token = "0x2000350")]
public interface IClouds : IFeature
{
    [Token(Token = "0x1700083F")]
    CloudLayer CloudLayerSettings
    {
        [Token(Token = "0x6001663")]
        get;
    }

    [Token(Token = "0x6001664")]
    void ApplySettings(CloudLayer cloudLayer);
}

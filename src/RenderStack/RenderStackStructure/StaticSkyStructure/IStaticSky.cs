// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.PbrSkyStructure;
using UnityEngine;

namespace RenderStackStructure.StaticSkyStructure;

[Token(Token = "0x2000152")]
public interface IStaticSky : ISky, IFeature
{
    [Token(Token = "0x170003C9")]
    VolumeValue<StaticSkyOverrides> Lighting
    {
        [Token(Token = "0x6000916")]
        get;
    }

    [Token(Token = "0x6000917")]
    void ProvideGlobalReflection(Cubemap atmosphereCubemap);

    [Token(Token = "0x6000918")]
    void ProvideSkyMaterial(Material material);
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.PbrSkyStructure;

[Token(Token = "0x2000193")]
public interface IPbrSky : ISky, IFeature
{
    [Token(Token = "0x17000491")]
    VolumeValue<PbrSkySettings> Lighting
    {
        [Token(Token = "0x6000B00")]
        get;
    }

    [Token(Token = "0x17000492")]
    Color AmbientColor
    {
        [Token(Token = "0x6000B01")]
        get;
    }
}

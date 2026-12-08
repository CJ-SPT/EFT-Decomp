// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.PbrSkyStructure;

[Token(Token = "0x2000195")]
internal interface ISunLight : IFeature
{
    [Token(Token = "0x1700049D")]
    VolumeValue<Color> SunColor
    {
        [Token(Token = "0x6000B0F")]
        get;
    }

    [Token(Token = "0x1700049E")]
    VolumeValue<Color> LightColor
    {
        [Token(Token = "0x6000B10")]
        get;
    }

    [Token(Token = "0x1700049F")]
    VolumeValue<float> SunIntensity
    {
        [Token(Token = "0x6000B11")]
        get;
    }

    [Token(Token = "0x170004A0")]
    VolumeValue<float> SunShadowStrength
    {
        [Token(Token = "0x6000B12")]
        get;
    }
}

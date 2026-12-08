// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.AmbientLightStructure;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.PbrSkyStructure;

[Token(Token = "0x2000194")]
public interface ISky : IFeature
{
    [Token(Token = "0x17000493")]
    VolumeValue<SkySettings> VolumeValue
    {
        [Token(Token = "0x6000B02")]
        get;
    }

    [Token(Token = "0x17000494")]
    SphericalHarmonicsContainer HarmonicsContainer
    {
        [Token(Token = "0x6000B03")]
        get;
    }

    [Token(Token = "0x17000495")]
    Light Sun
    {
        [Token(Token = "0x6000B04")]
        get;
    }

    [Token(Token = "0x17000496")]
    Vector3 SunDirection
    {
        [Token(Token = "0x6000B05")]
        get;
    }

    [Token(Token = "0x17000497")]
    float SunVisibility
    {
        [Token(Token = "0x6000B06")]
        get;
    }

    [Token(Token = "0x17000498")]
    float Cloudiness
    {
        [Token(Token = "0x6000B07")]
        get;
    }

    [Token(Token = "0x17000499")]
    float Fogginess
    {
        [Token(Token = "0x6000B08")]
        get;
        [Token(Token = "0x6000B09")]
        set;
    }

    [Token(Token = "0x1700049A")]
    float ClearSky
    {
        [Token(Token = "0x6000B0A")]
        get;
    }

    [Token(Token = "0x1700049B")]
    bool IsDay
    {
        [Token(Token = "0x6000B0B")]
        get;
    }

    [Token(Token = "0x1700049C")]
    float LevelRotation
    {
        [Token(Token = "0x6000B0C")]
        get;
        [Token(Token = "0x6000B0D")]
        set;
    }

    [Token(Token = "0x6000B0E")]
    void ProvideSun(Light sun);
}

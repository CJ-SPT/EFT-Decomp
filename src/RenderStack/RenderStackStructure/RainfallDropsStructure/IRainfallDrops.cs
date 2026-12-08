// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.RainfallDropsStructure;

[Token(Token = "0x200017A")]
public interface IRainfallDrops : IFeature
{
    [Token(Token = "0x17000441")]
    VolumeValue<RainfallSettings> VolumeValue
    {
        [Token(Token = "0x6000A43")]
        get;
    }

    [Token(Token = "0x17000442")]
    float MinAmbientAdditionCoef
    {
        [Token(Token = "0x6000A44")]
        get;
        [Token(Token = "0x6000A45")]
        set;
    }

    [Token(Token = "0x17000443")]
    Vector3 Direction
    {
        [Token(Token = "0x6000A46")]
        get;
        [Token(Token = "0x6000A47")]
        set;
    }

    [Token(Token = "0x6000A48")]
    void SetRainfallDirection(Vector3 direction);
}

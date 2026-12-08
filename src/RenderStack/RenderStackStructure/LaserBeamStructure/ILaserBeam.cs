// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.LaserBeamStructure;

[Token(Token = "0x20001BF")]
public interface ILaserBeam : IFeature
{
    [Token(Token = "0x17000550")]
    Color BeamColor
    {
        [Token(Token = "0x6000C90")]
        get;
    }

    [Token(Token = "0x17000551")]
    float LightFactor
    {
        [Token(Token = "0x6000C91")]
        get;
    }

    [Token(Token = "0x6000C92")]
    void Add(BeamInfo beamInfo);

    [Token(Token = "0x6000C93")]
    void Remove(BeamInfo beamInfo);
}

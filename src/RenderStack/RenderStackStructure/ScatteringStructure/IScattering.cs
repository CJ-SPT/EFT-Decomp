// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.ScatteringStructure;

[Token(Token = "0x200016E")]
public interface IScattering : IFeature
{
    [Token(Token = "0x1700041E")]
    VolumeValue<FogSettings> VolumeValue
    {
        [Token(Token = "0x60009F2")]
        get;
    }

    [Token(Token = "0x1700041F")]
    float HeightFalloff
    {
        [Token(Token = "0x60009F3")]
        get;
    }

    [Token(Token = "0x17000420")]
    float GlobalDensity
    {
        [Token(Token = "0x60009F4")]
        get;
    }
}

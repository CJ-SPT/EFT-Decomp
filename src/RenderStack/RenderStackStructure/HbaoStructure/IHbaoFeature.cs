// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.HbaoStructure;

[Token(Token = "0x2000278")]
public interface IHbaoFeature : IFeature
{
    [Token(Token = "0x1700069C")]
    VolumeValue<HbaoSettings> VolumeValue
    {
        [Token(Token = "0x60010B1")]
        get;
    }

    [Token(Token = "0x1700069D")]
    QualityPreset QualityPreset
    {
        [Token(Token = "0x60010B2")]
        get;
        [Token(Token = "0x60010B3")]
        set;
    }
}

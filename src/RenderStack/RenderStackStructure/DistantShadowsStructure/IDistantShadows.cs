// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.DistantShadowsStructure;

[Token(Token = "0x20002B4")]
public interface IDistantShadows : IFeature
{
    [Token(Token = "0x1700073C")]
    bool IsEnabled
    {
        [Token(Token = "0x6001256")]
        get;
        [Token(Token = "0x6001257")]
        set;
    }

    [Token(Token = "0x1700073D")]
    DistantShadowsStatus Status
    {
        [Token(Token = "0x6001258")]
        get;
    }

    [Token(Token = "0x6001259")]
    void Add(IDistantShadowCasters casters);

    [Token(Token = "0x600125A")]
    void Remove(IDistantShadowCasters casters);

    [Token(Token = "0x600125B")]
    void SetLightVolume(float lightOffset, float depth);

    [Token(Token = "0x600125C")]
    void Rescan();
}

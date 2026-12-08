// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.AmbientHighlightStructure;

[Token(Token = "0x2000378")]
public interface IAmbientHighlight : IFeature
{
    [Token(Token = "0x17000894")]
    bool UseFullHarmonics
    {
        [Token(Token = "0x6001763")]
        get;
        [Token(Token = "0x6001764")]
        set;
    }

    [Token(Token = "0x6001765")]
    void SetAdditionalLights(IEnumerable<AmbientDirectionalLight> lights);
}

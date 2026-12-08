// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.HighlightStructure;

[Token(Token = "0x20001DC")]
public interface IHighlight : IFeature
{
    [Token(Token = "0x170005A1")]
    Color Color
    {
        [Token(Token = "0x6000D64")]
        get;
        [Token(Token = "0x6000D65")]
        set;
    }

    [Token(Token = "0x170005A2")]
    Transform Target
    {
        [Token(Token = "0x6000D66")]
        get;
        [Token(Token = "0x6000D67")]
        set;
    }

    [Token(Token = "0x170005A3")]
    bool Enabled
    {
        [Token(Token = "0x6000D68")]
        get;
        [Token(Token = "0x6000D69")]
        set;
    }

    [Token(Token = "0x6000D6A")]
    void SetRenderers(IReadOnlyList<Renderer> renderers);
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure;

[Token(Token = "0x200001D")]
public interface IAntialiasing
{
    [Token(Token = "0x17000025")]
    DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6000077")]
        get;
    }

    [Token(Token = "0x6000078")]
    void Dispose();

    [Token(Token = "0x6000079")]
    void PrepareRender(FeatureContext context);

    [Token(Token = "0x600007A")]
    void Render(FeatureContext context);

    [Token(Token = "0x600007B")]
    void NotifySizeChanged();
}

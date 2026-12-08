// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.NoiseGlitchStructure;

[Token(Token = "0x2000062")]
public interface INoiseGlitch : IImageEffect
{
    [Token(Token = "0x1700010F")]
    RenderTexture RenderTexture
    {
        [Token(Token = "0x6000274")]
        get;
    }

    [Token(Token = "0x14000001")]
    event Action OnRenderTextureCreated;
}

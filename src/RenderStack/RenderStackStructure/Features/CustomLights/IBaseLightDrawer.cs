// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Features.CustomLights;

[Token(Token = "0x200033D")]
internal interface IBaseLightDrawer<TLight> : IDisposable
    where TLight : class
{
    [Token(Token = "0x17000814")]
    int Count
    {
        [Token(Token = "0x60015BC")]
        get;
    }

    [Token(Token = "0x17000815")]
    int CommandVersion
    {
        [Token(Token = "0x60015BD")]
        get;
    }

    [Token(Token = "0x60015BE")]
    void Add(TLight light);

    [Token(Token = "0x60015BF")]
    void Remove(TLight light);

    [Token(Token = "0x60015C0")]
    void Changed(TLight light);

    [Token(Token = "0x60015C1")]
    void Update(Vector3 cameraPosition);

    [Token(Token = "0x60015C2")]
    void Render(CommandBuffer buffer);
}

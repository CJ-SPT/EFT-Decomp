// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003BD")]
public interface IPresenter
{
    [Token(Token = "0x17000929")]
    Vector2Int ScreenSize
    {
        [Token(Token = "0x6001900")]
        get;
    }

    [Token(Token = "0x6001901")]
    void Dispose();

    [Token(Token = "0x6001902")]
    void SetUpscaler(IUpscaler upscaler);

    [Token(Token = "0x6001903")]
    void Render();

    [Token(Token = "0x6001904")]
    void PostRender();
}

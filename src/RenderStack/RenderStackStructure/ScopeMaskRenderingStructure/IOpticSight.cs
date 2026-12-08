// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ScopeMaskRenderingStructure;

[Token(Token = "0x2000168")]
public interface IOpticSight
{
    [Token(Token = "0x1700040E")]
    bool IsEnabled
    {
        [Token(Token = "0x60009BB")]
        get;
    }

    [Token(Token = "0x1700040F")]
    EScopeType ScopeType
    {
        [Token(Token = "0x60009BC")]
        get;
    }

    [Token(Token = "0x17000410")]
    bool IsAdjustable
    {
        [Token(Token = "0x60009BD")]
        get;
    }

    [Token(Token = "0x17000411")]
    Renderer Renderer
    {
        [Token(Token = "0x60009BE")]
        get;
        [Token(Token = "0x60009BF")]
        set;
    }

    [Token(Token = "0x17000412")]
    Mesh Mesh
    {
        [Token(Token = "0x60009C0")]
        get;
        [Token(Token = "0x60009C1")]
        set;
    }

    [Token(Token = "0x17000413")]
    Material Material
    {
        [Token(Token = "0x60009C2")]
        get;
        [Token(Token = "0x60009C3")]
        set;
    }

    [Token(Token = "0x17000414")]
    float DepthBias
    {
        [Token(Token = "0x60009C4")]
        get;
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003D7")]
public interface IBindGraphicsBuffer
{
    [Token(Token = "0x60019FE")]
    void BindTo(CommandBuffer buffer);

    [Token(Token = "0x60019FF")]
    void BindTo(Material material);

    [Token(Token = "0x6001A00")]
    void BindTo(CommandBuffer buffer, ComputeShader shader);

    [Token(Token = "0x6001A01")]
    void BindTo(MaterialPropertyBlock block);

    [Token(Token = "0x6001A02")]
    bool UnbindFrom(Material material);

    [Token(Token = "0x6001A03")]
    bool UnbindFrom(CommandBuffer buffer);

    [Token(Token = "0x6001A04")]
    bool UnbindFrom(ComputeShader shader);

    [Token(Token = "0x6001A05")]
    bool UnbindFrom(MaterialPropertyBlock block);
}

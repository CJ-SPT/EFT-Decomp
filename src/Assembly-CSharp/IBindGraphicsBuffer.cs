// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000E5E")]
public interface IBindGraphicsBuffer
{
    [Token(Token = "0x6006193")]
    void BindTo(CommandBuffer buffer);

    [Token(Token = "0x6006194")]
    void BindTo(Material material);

    [Token(Token = "0x6006195")]
    void BindTo(CommandBuffer buffer, ComputeShader shader);

    [Token(Token = "0x6006196")]
    bool UnbindFrom(Material material);

    [Token(Token = "0x6006197")]
    bool UnbindFrom(CommandBuffer buffer);

    [Token(Token = "0x6006198")]
    bool UnbindFrom(ComputeShader shader);

    [Token(Token = "0x6006199")]
    bool UnbindFrom(MaterialPropertyBlock block);
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Water;

[Token(Token = "0x200222E")]
public interface IWaterRenderer
{
    [Token(Token = "0x17001F81")]
    bool Enabled
    {
        [Token(Token = "0x600DC0C")]
        get;
    }

    [Token(Token = "0x600DC0D")]
    void Render(Camera camera, CommandBuffer cmd);

    [Token(Token = "0x600DC0E")]
    void Cleanup(CommandBuffer cmd);
}

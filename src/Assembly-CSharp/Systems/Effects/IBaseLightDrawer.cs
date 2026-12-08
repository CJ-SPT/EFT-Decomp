// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace Systems.Effects;

[Token(Token = "0x2000F7B")]
public interface IBaseLightDrawer<T>
    where T : class
{
    [Token(Token = "0x1700102E")]
    int Count
    {
        [Token(Token = "0x60068DE")]
        get;
    }

    [Token(Token = "0x60068DA")]
    void Start(Mesh mesh, Material material);

    [Token(Token = "0x60068DB")]
    void Destroy();

    [Token(Token = "0x60068DC")]
    bool Update();

    [Token(Token = "0x60068DD")]
    void Render(CommandBuffer buffer);
}

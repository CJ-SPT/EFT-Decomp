// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine.Rendering;

namespace RenderStackStructure.DistantShadowsStructure;

[Token(Token = "0x20002B2")]
public interface IDistantShadowCasters
{
    [Token(Token = "0x17000739")]
    int Count
    {
        [Token(Token = "0x6001252")]
        get;
    }

    [Token(Token = "0x1700073A")]
    int Version
    {
        [Token(Token = "0x6001253")]
        get;
    }

    [Token(Token = "0x6001254")]
    void Record(CommandBuffer commands, int start, int count);
}

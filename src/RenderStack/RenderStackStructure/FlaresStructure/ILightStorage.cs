// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace RenderStackStructure.FlaresStructure;

[Token(Token = "0x2000297")]
public interface ILightStorage
{
    [Token(Token = "0x170006F0")]
    int Count
    {
        [Token(Token = "0x6001181")]
        get;
    }

    [Token(Token = "0x170006F1")]
    int Capacity
    {
        [Token(Token = "0x6001182")]
        get;
    }

    [Token(Token = "0x6001183")]
    bool Contains(FlareLight light);
}

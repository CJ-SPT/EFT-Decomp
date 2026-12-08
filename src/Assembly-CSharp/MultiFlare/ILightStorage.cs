// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace MultiFlare;

[Token(Token = "0x2000F57")]
public interface ILightStorage
{
    [Token(Token = "0x1700100C")]
    int Count
    {
        [Token(Token = "0x60067B1")]
        get;
    }

    [Token(Token = "0x1700100D")]
    int Capacity
    {
        [Token(Token = "0x60067B2")]
        get;
    }

    [Token(Token = "0x60067B3")]
    bool Contains(FlareLight light);
}

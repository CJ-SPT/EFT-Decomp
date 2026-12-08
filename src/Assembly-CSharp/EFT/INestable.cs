// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C9E")]
public interface INestable<T>
    where T : INestable<T>
{
    [Token(Token = "0x17001C60")]
    INestable<T> Nested
    {
        [Token(Token = "0x600BD7C")]
        get;
        [Token(Token = "0x600BD7D")]
        set;
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000A40")]
public interface IFastBloom
{
    [Token(Token = "0x17000B5A")]
    bool IsEnabled
    {
        [Token(Token = "0x60048D6")]
        get;
    }

    [Token(Token = "0x60048D7")]
    void Initialize();

    [Token(Token = "0x60048D8")]
    void Configure(IFastBloomSettings settings);
}

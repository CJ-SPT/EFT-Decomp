// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000A41")]
public interface IFastVignette
{
    [Token(Token = "0x17000B5B")]
    bool IsEnabled
    {
        [Token(Token = "0x60048D9")]
        get;
    }

    [Token(Token = "0x60048DA")]
    void Initialize();

    [Token(Token = "0x60048DB")]
    void Configure(IFastVignetteSettings settings);
}

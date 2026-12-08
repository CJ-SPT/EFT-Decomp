// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000A46")]
public interface IPhotographicTonemapper
{
    [Token(Token = "0x17000B61")]
    bool IsEnabled
    {
        [Token(Token = "0x60048F4")]
        get;
    }

    [Token(Token = "0x60048F5")]
    void Initialize();

    [Token(Token = "0x60048F6")]
    void Configure(ITonemappingSettings settings);
}

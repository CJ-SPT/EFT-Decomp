// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000A39")]
public interface IChromaticAberration
{
    [Token(Token = "0x17000B3B")]
    bool IsEnabled
    {
        [Token(Token = "0x60048A1")]
        get;
    }

    [Token(Token = "0x60048A2")]
    void Initialize();

    [Token(Token = "0x60048A3")]
    void Enable(bool value);

    [Token(Token = "0x60048A4")]
    void Configure(IChromaticAberrationSettings settings);
}

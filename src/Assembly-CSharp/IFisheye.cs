// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000A42")]
public interface IFisheye
{
    [Token(Token = "0x17000B5C")]
    bool IsEnabled
    {
        [Token(Token = "0x60048DC")]
        get;
    }

    [Token(Token = "0x60048DD")]
    void Initialize();

    [Token(Token = "0x60048DE")]
    void Configure(IFisheyeSettings settings);
}

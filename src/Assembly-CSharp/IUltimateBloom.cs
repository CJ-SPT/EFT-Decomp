// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000A4F")]
public interface IUltimateBloom
{
    [Token(Token = "0x17000B68")]
    bool IsEnabled
    {
        [Token(Token = "0x6004916")]
        get;
    }

    [Token(Token = "0x6004917")]
    void Initialize();

    [Token(Token = "0x6004918")]
    void Configure(IUltimateBloomSettings settings);
}

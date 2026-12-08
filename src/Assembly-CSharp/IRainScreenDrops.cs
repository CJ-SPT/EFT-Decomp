// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000A4A")]
public interface IRainScreenDrops
{
    [Token(Token = "0x17000B63")]
    bool IsEnabled
    {
        [Token(Token = "0x60048FE")]
        get;
        [Token(Token = "0x60048FF")]
        set;
    }

    [Token(Token = "0x6004900")]
    void Configure();

    [Token(Token = "0x6004901")]
    void ChangeGlassesState(bool isActive);

    [Token(Token = "0x6004902")]
    void SetIntensity(float value);
}

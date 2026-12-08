// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Interactive;

[Token(Token = "0x200354C")]
public interface ILightSwitcher
{
    [Token(Token = "0x1700355C")]
    bool Enabled
    {
        [Token(Token = "0x60146F2")]
        get;
        [Token(Token = "0x60146F3")]
        set;
    }

    [Token(Token = "0x60146F4")]
    void TurnOn();

    [Token(Token = "0x60146F5")]
    void TurnOff();

    [Token(Token = "0x60146F6")]
    void Switch(Turnable.EState switchTo);
}

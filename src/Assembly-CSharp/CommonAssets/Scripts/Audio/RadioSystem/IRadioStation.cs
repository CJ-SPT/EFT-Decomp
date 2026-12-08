// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace CommonAssets.Scripts.Audio.RadioSystem;

[Token(Token = "0x2001618")]
public interface IRadioStation
{
    [Token(Token = "0x170014AB")]
    ERadioStation Station
    {
        [Token(Token = "0x6008E10")]
        get;
    }

    [Token(Token = "0x170014AC")]
    BroadcastItemData CurrentBroadcastItem
    {
        [Token(Token = "0x6008E11")]
        get;
    }

    [Token(Token = "0x170014AD")]
    float CurrentBroadcastTime
    {
        [Token(Token = "0x6008E12")]
        get;
    }

    [Token(Token = "0x6008E13")]
    void StartBroadcast();

    [Token(Token = "0x6008E14")]
    void Pause();

    [Token(Token = "0x6008E15")]
    void StopBroadcast();
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000A4D")]
public interface IScreenWater
{
    [Token(Token = "0x17000B64")]
    bool IsEnabled
    {
        [Token(Token = "0x6004909")]
        get;
        [Token(Token = "0x600490A")]
        set;
    }

    [Token(Token = "0x600490B")]
    void ChangeGlassesState(bool value);

    [Token(Token = "0x600490C")]
    void SetInitialIntensity(float value);

    [Token(Token = "0x600490D")]
    void SetSpeed(float speed);

    [Token(Token = "0x600490E")]
    void SetIntensity(float value);

    [Token(Token = "0x600490F")]
    void ChangeUnderRainState(bool value);
}

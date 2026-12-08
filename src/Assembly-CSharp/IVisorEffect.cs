// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000A50")]
public interface IVisorEffect
{
    [Token(Token = "0x17000B69")]
    bool IsEnabled
    {
        [Token(Token = "0x6004919")]
        get;
        [Token(Token = "0x600491A")]
        set;
    }

    [Token(Token = "0x17000B6A")]
    bool Visible
    {
        [Token(Token = "0x600491B")]
        get;
        [Token(Token = "0x600491C")]
        set;
    }

    [Token(Token = "0x17000B6B")]
    float StepFrequency
    {
        [Token(Token = "0x600491D")]
        get;
        [Token(Token = "0x600491E")]
        set;
    }

    [Token(Token = "0x17000B6C")]
    float Velocity
    {
        [Token(Token = "0x600491F")]
        get;
        [Token(Token = "0x6004920")]
        set;
    }

    [Token(Token = "0x6004921")]
    void BreakCompletely(byte faceShieldHitSeed, bool b);

    [Token(Token = "0x6004922")]
    void SetMask(VisorEffect.EMask faceShieldMask);

    [Token(Token = "0x6004923")]
    void DrawScratches(byte faceShieldHitSeed, int min);

    [Token(Token = "0x6004924")]
    void SetIntensity(float value);
}

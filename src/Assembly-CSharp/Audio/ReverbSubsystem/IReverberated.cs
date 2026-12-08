// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Audio.ReverbSubsystem;

[Token(Token = "0x2001106")]
public interface IReverberated
{
    [Token(Token = "0x17001101")]
    bool EnableReverb
    {
        [Token(Token = "0x6007012")]
        get;
    }

    [Token(Token = "0x17001102")]
    bool EnableDirectSound
    {
        [Token(Token = "0x6007013")]
        get;
    }

    [Token(Token = "0x17001103")]
    float ReverbSendDB
    {
        [Token(Token = "0x6007014")]
        get;
    }

    [Token(Token = "0x17001104")]
    float EarlyReflectionsSendDB
    {
        [Token(Token = "0x6007015")]
        get;
    }

    [Token(Token = "0x17001105")]
    float ReverbReach
    {
        [Token(Token = "0x6007016")]
        get;
    }
}

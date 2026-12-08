// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Audio.Effects;

[Token(Token = "0x2001129")]
public interface IAudioEQFilter : IManualUpdated
{
    [Token(Token = "0x60070FD")]
    void Init();

    [Token(Token = "0x60070FE")]
    void SetTargetLowPassSettings(float targetFrequency, float targetQ, bool applyImmediately = false);

    [Token(Token = "0x60070FF")]
    void SetTargetHighPassSettings(float targetFrequency, float targetQ, bool applyImmediately = false);

    [Token(Token = "0x6007100")]
    void ResetValues();

    [Token(Token = "0x6007101")]
    void SetActiveHighPass(bool active);

    [Token(Token = "0x6007102")]
    void SetActiveLowPass(bool active);
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Audio.Weapons;

[Token(Token = "0x20010E6")]
public interface IAudioScheduleService
{
    [Token(Token = "0x170010F1")]
    double BufferLatency
    {
        [Token(Token = "0x6006F5A")]
        get;
    }

    [Token(Token = "0x6006F5B")]
    double GetScheduledTime(double timeToHear, double previousIdeal, double beatDuration);

    [Token(Token = "0x6006F5C")]
    bool TryGetAlignedDspNow(out double alignedDspNow);

    [Token(Token = "0x6006F5D")]
    void RegisterServerTimeProvider(IServerTimeProvider provider);

    [Token(Token = "0x6006F5E")]
    void UnregisterServerTimeProvider();

    [Token(Token = "0x6006F5F")]
    void Reset();
}

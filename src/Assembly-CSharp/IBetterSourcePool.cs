// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Audio;
using Il2CppDummyDll;

[Token(Token = "0x2000ADD")]
public interface IBetterSourcePool<TSource> : IAudioEngineResetListener
    where TSource : BetterSource
{
    [Token(Token = "0x6004C78")]
    BetterSource Borrow(bool activate, bool needUpdate, bool useHotPool = true);

    [Token(Token = "0x6004C79")]
    void Release(TSource source);

    [Token(Token = "0x6004C7A")]
    int ExpireWarmEntries(int budget, double now);

    [Token(Token = "0x6004C7B")]
    int DeactivatePending(int budget);

    [Token(Token = "0x6004C7C")]
    void Prewarm();

    [Token(Token = "0x6004C7D")]
    int TickBudget(int perGroupBudget, double now);

    [Token(Token = "0x6004C7E")]
    int GetInUseCount();

    [Token(Token = "0x6004C7F")]
    void StopAndReleaseAllActive();

    [Token(Token = "0x6004C80")]
    void ClearAllPendingAndWarm();
}

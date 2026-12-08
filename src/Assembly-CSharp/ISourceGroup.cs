// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Audio;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine.Audio;

[Token(Token = "0x2000AD9")]
public interface ISourceGroup : IAudioEngineResetListener
{
    [Token(Token = "0x17000BE7")]
    AudioGroupPreset Preset
    {
        [Token(Token = "0x6004C56")]
        get;
    }

    [Token(Token = "0x17000BE8")]
    AudioMixerGroup MixerGroup
    {
        [Token(Token = "0x6004C58")]
        get;
        [Token(Token = "0x6004C59")]
        set;
    }

    [Token(Token = "0x6004C57")]
    [CanBeNull]
    BetterSource BorrowSource(bool activateSource = true, bool needUpdate = true, bool useHotPool = true);

    [Token(Token = "0x6004C5A")]
    float GetPoolUsagePercent();

    [Token(Token = "0x6004C5B")]
    int GetPoolInUseSourcesCount();

    [Token(Token = "0x6004C5C")]
    int CalculatePriority(float distanceToListener, float maxDistance);

    [Token(Token = "0x6004C5D")]
    int CalculatePrioritySq(float sqrDistanceToListener, float sqrMaxDistance);

    [Token(Token = "0x6004C5E")]
    int DeactivatePending(int budget);

    [Token(Token = "0x6004C5F")]
    int ExpireWarmEntries(int budget, double nowDspTime);

    [Token(Token = "0x6004C60")]
    int TickBudget(int perGroupBudget, double nowDspTime);

    [Token(Token = "0x6004C61")]
    void Release(BetterSource source);

    [Token(Token = "0x6004C62")]
    void StopAndReleaseAllActive();

    [Token(Token = "0x6004C63")]
    void ClearAllPendingAndWarm();
}

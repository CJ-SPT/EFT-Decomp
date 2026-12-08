// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x2000AC3")]
public interface IAudioGroupResourceMonitor
{
    [Token(Token = "0x140000D6")]
    event Action<BetterAudio.AudioSourceGroupType, float> OnLowResources;

    [Token(Token = "0x140000D7")]
    event Action OnCriticalResources;

    [Token(Token = "0x140000D8")]
    event Action<BetterAudio.AudioSourceGroupType, float> OnGroupCriticalResources;

    [Token(Token = "0x140000D9")]
    event Action OnResourcesRestored;

    [Token(Token = "0x6004BA7")]
    void StartMonitoring(float interval = 0.5f);

    [Token(Token = "0x6004BA8")]
    void StopMonitoring();

    [Token(Token = "0x6004BA9")]
    void SetResourceThreshold(BetterAudio.AudioSourceGroupType groupType, float lowThreshold, float highThreshold, float criticalThreshold);

    [Token(Token = "0x6004BAA")]
    void SetMonitoringInterval(float interval);
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Vehicles;

[Token(Token = "0x20010F2")]
public interface ISoundSuspensionController
{
    [Token(Token = "0x170010F3")]
    float PlayingTimeThresholdSeconds
    {
        [Token(Token = "0x6006F86")]
        get;
    }

    [Token(Token = "0x6006F87")]
    void SetEnvironment(EnvironmentType environment);

    [Token(Token = "0x6006F88")]
    AudioClip GetImpactClip();

    [Token(Token = "0x6006F89")]
    float CalculateVolume(float forceMagnitude);

    [Token(Token = "0x6006F8A")]
    float GetRandomPitch();

    [Token(Token = "0x6006F8B")]
    bool IsOutOfRange(Vector3 position, int sqrRolloff);
}

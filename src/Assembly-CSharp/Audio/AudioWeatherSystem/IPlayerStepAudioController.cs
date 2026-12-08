// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using CommonAssets.Scripts.Audio;
using Il2CppDummyDll;

namespace Audio.AudioWeatherSystem;

[Token(Token = "0x2001233")]
public interface IPlayerStepAudioController : IDisposable
{
    [Token(Token = "0x600771B")]
    void Play(
        EAudioMovementState movementState,
        EnvironmentType environment,
        float distance = 0f,
        float baseStepVolume = 1f,
        float blendParameter = 0f,
        bool stereo = false
    );

    [Token(Token = "0x600771C")]
    void UpdateSoundRolloff(float rolloff);

    [Token(Token = "0x600771D")]
    void UpdateSurface(BaseBallistic.ESurfaceSound surface);

    [Token(Token = "0x600771E")]
    void UpdateUnderRoofStatus(bool isUnderRoof);
}

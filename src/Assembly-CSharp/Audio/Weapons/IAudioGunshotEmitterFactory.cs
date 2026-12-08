// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Audio.BackendSettings;
using EFT;
using Il2CppDummyDll;

namespace Audio.Weapons;

[Token(Token = "0x20010DD")]
public interface IAudioGunshotEmitterFactory
{
    [Token(Token = "0x6006F30")]
    IAudioGunshotEmitter Create(
        BifacialTransform weaponHierarchy,
        ClientAudioWeaponSettings.WeaponPlaybackSettings playbackSettings,
        ClientAudioWeaponSettings.WeaponPoolSettings poolSettings,
        IServerTimeProvider serverTimeProvider,
        IAudioFireModeSelector fireModeSelector,
        bool isAutoWeapon,
        bool isFirstPerson
    );
}

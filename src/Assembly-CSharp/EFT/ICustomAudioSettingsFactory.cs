// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Audio.BackendSettings;
using Audio.SpatialSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200218C")]
public interface ICustomAudioSettingsFactory
{
    [Token(Token = "0x600D8BA")]
    IPlayerCustomAudioSettings CreateClientPlayerSettings(BetterAudio betterAudio, IPlayer player);

    [Token(Token = "0x600D8BB")]
    IPlayerCustomAudioSettings CreateObservedAiPlayerSettings(
        WildSpawnType wildSpawnType,
        BetterAudio betterAudio,
        SpatialAudioSystem spatialSystem,
        IPlayer player,
        ClientAudioWeaponSettings.WeaponPlaybackSettings weaponSettings
    );

    [Token(Token = "0x600D8BC")]
    IPlayerCustomAudioSettings CreateObservedPlayerSettings(
        BetterAudio betterAudio,
        SpatialAudioSystem spatialSystem,
        IPlayer player,
        ClientAudioWeaponSettings.WeaponPlaybackSettings weaponSettings
    );
}

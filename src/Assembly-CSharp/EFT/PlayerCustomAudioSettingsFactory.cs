// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.BackendSettings;
using Audio.SpatialSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200218B")]
public class PlayerCustomAudioSettingsFactory : ICustomAudioSettingsFactory
{
    [Token(Token = "0x600D8B6")]
    [Address(RVA = "0xBAEB80", Offset = "0xBAD580", VA = "0x180BAEB80", Slot = "4")]
    public IPlayerCustomAudioSettings CreateClientPlayerSettings(BetterAudio betterAudio, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8B6 token=0x600D8B6 RVA=0xBAEB80");
    }

    [Token(Token = "0x600D8B7")]
    [Address(RVA = "0xBAEC80", Offset = "0xBAD680", VA = "0x180BAEC80", Slot = "5")]
    public IPlayerCustomAudioSettings CreateObservedAiPlayerSettings(
        WildSpawnType wildSpawnType,
        BetterAudio betterAudio,
        SpatialAudioSystem spatialSystem,
        IPlayer player,
        ClientAudioWeaponSettings.WeaponPlaybackSettings weaponSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8B7 token=0x600D8B7 RVA=0xBAEC80");
    }

    [Token(Token = "0x600D8B8")]
    [Address(RVA = "0xBAEDE0", Offset = "0xBAD7E0", VA = "0x180BAEDE0", Slot = "6")]
    public IPlayerCustomAudioSettings CreateObservedPlayerSettings(
        BetterAudio betterAudio,
        SpatialAudioSystem spatialSystem,
        IPlayer player,
        ClientAudioWeaponSettings.WeaponPlaybackSettings weaponSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8B8 token=0x600D8B8 RVA=0xBAEDE0");
    }

    [Token(Token = "0x600D8B9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PlayerCustomAudioSettingsFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8B9 token=0x600D8B9 RVA=0x6C2000");
    }
}

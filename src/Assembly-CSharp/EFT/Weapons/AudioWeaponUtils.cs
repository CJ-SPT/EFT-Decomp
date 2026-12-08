// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.BackendSettings;
using EFT.InventoryLogic;
using EFT.Weapons.Data;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace EFT.Weapons;

[Token(Token = "0x2002466")]
public static class AudioWeaponUtils
{
    [Token(Token = "0x600E5D7")]
    [Address(RVA = "0xCCAEE0", Offset = "0xCC98E0", VA = "0x180CCAEE0")]
    public static ESoundWeaponType GetWeaponType(IWeapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5D7 token=0x600E5D7 RVA=0xCCAEE0");
    }

    [Token(Token = "0x600E5D8")]
    [Address(RVA = "0xCCB2D0", Offset = "0xCC9CD0", VA = "0x180CCB2D0")]
    public static AudioMixerGroup GetGunshotOcclusionMixerGroup(float occlusionEffect, float threshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5D8 token=0x600E5D8 RVA=0xCCB2D0");
    }

    [Token(Token = "0x600E5D9")]
    [Address(RVA = "0xCCB350", Offset = "0xCC9D50", VA = "0x180CCB350")]
    public static (float, float) GetPitchOnShot(
        Weapon weapon,
        AnimationCurve pitchByAmmo,
        ClientAudioWeaponSettings.WeaponPlaybackSettings settings,
        bool isFirstPerson
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5D9 token=0x600E5D9 RVA=0xCCB350");
    }

    [Token(Token = "0x600E5DA")]
    [Address(RVA = "0xCCB770", Offset = "0xCCA170", VA = "0x180CCB770")]
    public static float GetPitchByOverheat(Weapon shotWeapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5DA token=0x600E5DA RVA=0xCCB770");
    }

    [Token(Token = "0x600E5DB")]
    [Address(RVA = "0xCCB860", Offset = "0xCCA260", VA = "0x180CCB860")]
    public static float GetShotDuration(Weapon shotWeapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5DB token=0x600E5DB RVA=0xCCB860");
    }
}

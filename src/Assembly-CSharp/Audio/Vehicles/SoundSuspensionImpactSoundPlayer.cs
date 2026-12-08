// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vehicle.Vehicles;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.Vehicles;

[Token(Token = "0x20010F3")]
public class SoundSuspensionImpactSoundPlayer : MonoBehaviour
{
    [Token(Token = "0x40067FC")]
    private const float MIN_IMPACT_VOLUME_THRESHOLD = 0.5f;

    [Token(Token = "0x40067FD")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private VehicleSuspensionSpring _suspensionSpring;

    [Token(Token = "0x40067FE")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private int _rolloff;

    [Token(Token = "0x40067FF")]
    [FieldOffset(Offset = "0x30")]
    private ISoundSuspensionController _suspensionController;

    [Token(Token = "0x4006800")]
    [FieldOffset(Offset = "0x38")]
    private bool _initialized;

    [Token(Token = "0x4006801")]
    [FieldOffset(Offset = "0x3C")]
    private float _prevPlayingTime;

    [Token(Token = "0x4006802")]
    [FieldOffset(Offset = "0x40")]
    private int _sqrRolloff;

    [Token(Token = "0x170010F4")]
    private int SqrRolloff
    {
        [Token(Token = "0x6006F8C")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        get
        {
            // Reimplemented token=0x06006F8C nativeRVA=0x759E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sqrRolloff;
        }
        [Token(Token = "0x6006F8D")]
        [Address(RVA = "0x759E10", Offset = "0x758810", VA = "0x180759E10")]
        set
        {
            // Reimplemented token=0x06006F8D nativeRVA=0x759E10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._sqrRolloff = value;
        }
    }

    [Token(Token = "0x6006F8E")]
    [Address(RVA = "0x21B4C90", Offset = "0x21B3690", VA = "0x1821B4C90")]
    public void Init(ISoundSuspensionController suspensionController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F8E token=0x6006F8E RVA=0x21B4C90");
    }

    [Token(Token = "0x6006F8F")]
    [Address(RVA = "0x21B4FD0", Offset = "0x21B39D0", VA = "0x1821B4FD0")]
    public void TryPlayImpactSound(AudioMixerGroup mixerGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F8F token=0x6006F8F RVA=0x21B4FD0");
    }

    [Token(Token = "0x6006F90")]
    [Address(RVA = "0x21B5370", Offset = "0x21B3D70", VA = "0x1821B5370")]
    private void PlayImpactSound(float volume, float pitch, AudioMixerGroup mixerGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F90 token=0x6006F90 RVA=0x21B5370");
    }

    [Token(Token = "0x6006F91")]
    [Address(RVA = "0x21B56E0", Offset = "0x21B40E0", VA = "0x1821B56E0")]
    public SoundSuspensionImpactSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F91 token=0x6006F91 RVA=0x21B56E0");
    }
}

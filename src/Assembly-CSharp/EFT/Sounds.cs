// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.AmbientSubsystem.Data;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001F00")]
public sealed class Sounds : ScriptableObject
{
    [Token(Token = "0x400B585")]
    [FieldOffset(Offset = "0x18")]
    public SurfaceSet[] Sets;

    [Token(Token = "0x400B586")]
    [FieldOffset(Offset = "0x20")]
    public SoundBank Gear;

    [Token(Token = "0x400B587")]
    [FieldOffset(Offset = "0x28")]
    public SoundBank GearMedium;

    [Token(Token = "0x400B588")]
    [FieldOffset(Offset = "0x30")]
    public SoundBank GearFast;

    [Token(Token = "0x400B589")]
    [FieldOffset(Offset = "0x38")]
    public SoundBank GearVault;

    [Token(Token = "0x400B58A")]
    [FieldOffset(Offset = "0x40")]
    public SoundBank GearSprintVault;

    [Token(Token = "0x400B58B")]
    [FieldOffset(Offset = "0x48")]
    public SoundBank GearClimb;

    [Token(Token = "0x400B58C")]
    [FieldOffset(Offset = "0x50")]
    public SoundBank BackpackDrop;

    [Token(Token = "0x400B58D")]
    [FieldOffset(Offset = "0x58")]
    public AudioClip HeartbeatSound;

    [Token(Token = "0x400B58E")]
    [FieldOffset(Offset = "0x60")]
    public AudioClip FractureSound;

    [Token(Token = "0x400B58F")]
    [FieldOffset(Offset = "0x68")]
    public AudioClip FaceShieldOn;

    [Token(Token = "0x400B590")]
    [FieldOffset(Offset = "0x70")]
    public AudioClip FaceShieldOff;

    [Token(Token = "0x400B591")]
    [FieldOffset(Offset = "0x78")]
    public AudioClip NightVisionOn;

    [Token(Token = "0x400B592")]
    [FieldOffset(Offset = "0x80")]
    public AudioClip NightVisionOff;

    [Token(Token = "0x400B593")]
    [FieldOffset(Offset = "0x88")]
    public AudioClip ThermalVisionOn;

    [Token(Token = "0x400B594")]
    [FieldOffset(Offset = "0x90")]
    public AudioClip ThermalVisionOff;

    [Token(Token = "0x400B595")]
    [FieldOffset(Offset = "0x98")]
    public AudioClip PropIn;

    [Token(Token = "0x400B596")]
    [FieldOffset(Offset = "0xA0")]
    public AudioClip PropOut;

    [Token(Token = "0x400B597")]
    [FieldOffset(Offset = "0xA8")]
    public AudioClip SwitchHeadlights;

    [Token(Token = "0x400B598")]
    [FieldOffset(Offset = "0xB0")]
    public AudioClip StopRecorder;

    [Token(Token = "0x400B599")]
    [FieldOffset(Offset = "0xB8")]
    public SeasonSurfaceSetContainer SeasonSounds;

    [Token(Token = "0x400B59A")]
    [FieldOffset(Offset = "0xC0")]
    public TagBank FrostbiteEffects;

    [Token(Token = "0x600C809")]
    [Address(RVA = "0xA7FDC0", Offset = "0xA7E7C0", VA = "0x180A7FDC0")]
    public SurfaceSet GetSurfaceSet(BaseBallistic.ESurfaceSound surfaceSound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C809 token=0x600C809 RVA=0xA7FDC0");
    }

    [Token(Token = "0x600C80A")]
    [Address(RVA = "0xA7FE20", Offset = "0xA7E820", VA = "0x180A7FE20")]
    public bool TryGetSeasonMovementSet(ESeasonStatus season, out SurfaceSet set)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C80A token=0x600C80A RVA=0xA7FE20");
    }

    [Token(Token = "0x600C80B")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public Sounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C80B token=0x600C80B RVA=0x9624C0");
    }
}

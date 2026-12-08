// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using EFT.Vaulting;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Serializable]
[Token(Token = "0x2001F01")]
[Obfuscation(Exclude = true)]
public class SurfaceSet
{
    [Token(Token = "0x400B59B")]
    [FieldOffset(Offset = "0x10")]
    public BaseBallistic.ESurfaceSound Surface;

    [Token(Token = "0x400B59C")]
    [FieldOffset(Offset = "0x18")]
    public SoundBank RunSoundBank;

    [Token(Token = "0x400B59D")]
    [FieldOffset(Offset = "0x20")]
    public SoundBank SprintSoundBank;

    [Token(Token = "0x400B59E")]
    [FieldOffset(Offset = "0x28")]
    public SoundBank StopSoundBank;

    [Token(Token = "0x400B59F")]
    [FieldOffset(Offset = "0x30")]
    public SoundBank LandingSoundBank;

    [Token(Token = "0x400B5A0")]
    [FieldOffset(Offset = "0x38")]
    public SoundBank TurnSoundBank;

    [Token(Token = "0x400B5A1")]
    [FieldOffset(Offset = "0x40")]
    public SoundBank DuckSoundBank;

    [Token(Token = "0x400B5A2")]
    [FieldOffset(Offset = "0x48")]
    public SoundBank ProneSoundBank;

    [Token(Token = "0x400B5A3")]
    [FieldOffset(Offset = "0x50")]
    public SoundBank ProneDropSoundBank;

    [Token(Token = "0x400B5A4")]
    [FieldOffset(Offset = "0x58")]
    public SoundBank JumpSoundBank;

    [Token(Token = "0x400B5A5")]
    [FieldOffset(Offset = "0x60")]
    [Space]
    [Header("Vaulting Sounds")]
    public VaultingSoundSet VaultSoundSet;

    [Token(Token = "0x400B5A6")]
    [FieldOffset(Offset = "0x68")]
    public VaultingSoundSet SprintVaultSoundSet;

    [Token(Token = "0x400B5A7")]
    [FieldOffset(Offset = "0x70")]
    public VaultingSoundSet ClimbSoundSet;

    [Token(Token = "0x17001D2D")]
    public bool IsFull
    {
        [Token(Token = "0x600C80C")]
        [Address(RVA = "0xA7FE50", Offset = "0xA7E850", VA = "0x180A7FE50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C80C token=0x600C80C RVA=0xA7FE50"); }
    }

    [Token(Token = "0x600C80D")]
    [Address(RVA = "0xA80400", Offset = "0xA7EE00", VA = "0x180A80400")]
    public bool TryGetVaultingSoundSet(EVaultingSoundType soundType, out VaultingSoundSet vaultingSet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C80D token=0x600C80D RVA=0xA80400");
    }

    [Token(Token = "0x600C80E")]
    [Address(RVA = "0xA806A0", Offset = "0xA7F0A0", VA = "0x180A806A0")]
    public SurfaceSet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C80E token=0x600C80E RVA=0xA806A0");
    }
}

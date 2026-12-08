// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001236")]
public class AmbientSoundPlayer : BaseRandomAmbientSoundPlayer
{
    [Token(Token = "0x4006F46")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private SoundBank _ambientBank;

    [Token(Token = "0x1700121A")]
    protected override SoundBank CurrentBank
    {
        [Token(Token = "0x6007743")]
        [Address(RVA = "0x7231B0", Offset = "0x721BB0", VA = "0x1807231B0", Slot = "35")]
        get
        {
            // Reimplemented token=0x06007743 nativeRVA=0x7231B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._ambientBank;
        }
        [Token(Token = "0x6007744")]
        [Address(RVA = "0x7231C0", Offset = "0x721BC0", VA = "0x1807231C0", Slot = "36")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007744 token=0x6007744 RVA=0x7231C0"); }
    }

    [Token(Token = "0x6007745")]
    [Address(RVA = "0x2238080", Offset = "0x2236A80", VA = "0x182238080")]
    public AmbientSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007745 token=0x6007745 RVA=0x2238080");
    }
}

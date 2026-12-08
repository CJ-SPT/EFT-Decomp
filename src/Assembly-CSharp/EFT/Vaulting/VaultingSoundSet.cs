// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.Vaulting;

[Serializable]
[Token(Token = "0x200285E")]
public class VaultingSoundSet
{
    [Serializable]
    [Token(Token = "0x200285F")]
    public class VaultingSoundElement
    {
        [Token(Token = "0x400E165")]
        [FieldOffset(Offset = "0x10")]
        [FormerlySerializedAs("SoundStateType")]
        public EVaultingSoundState SoundState;

        [Token(Token = "0x400E166")]
        [FieldOffset(Offset = "0x18")]
        public SoundBank SoundBank;

        [Token(Token = "0x400E167")]
        [FieldOffset(Offset = "0x20")]
        public VolumeRange VolumeRange;

        [Token(Token = "0x600FC97")]
        [Address(RVA = "0xE98C30", Offset = "0xE97630", VA = "0x180E98C30")]
        public VaultingSoundElement()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC97 token=0x600FC97 RVA=0xE98C30");
        }
    }

    [Token(Token = "0x400E164")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private List<VaultingSoundElement> VaultingBanks;

    [Token(Token = "0x600FC95")]
    [Address(RVA = "0xE98540", Offset = "0xE96F40", VA = "0x180E98540")]
    public bool TryGetSoundElement(EVaultingSoundState soundState, out VaultingSoundElement element)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC95 token=0x600FC95 RVA=0xE98540");
    }

    [Token(Token = "0x600FC96")]
    [Address(RVA = "0xE98740", Offset = "0xE97140", VA = "0x180E98740")]
    public VaultingSoundSet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC96 token=0x600FC96 RVA=0xE98740");
    }
}

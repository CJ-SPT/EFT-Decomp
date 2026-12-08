// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000CAC")]
public class ItemSounds : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2000CAD")]
    public class ClipsByEInventorySoundType
    {
        [Token(Token = "0x4004BB5")]
        [FieldOffset(Offset = "0x10")]
        public AudioClip[] Clips;

        [Token(Token = "0x60057FB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ClipsByEInventorySoundType()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057FB token=0x60057FB RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4004BB3")]
    [FieldOffset(Offset = "0x18")]
    public ClipsByEInventorySoundType[] Clips;

    [Token(Token = "0x4004BB4")]
    [FieldOffset(Offset = "0x20")]
    public AudioClip[] LootingClips;

    [Token(Token = "0x60057F9")]
    [Address(RVA = "0x1F21C00", Offset = "0x1F20600", VA = "0x181F21C00")]
    public AudioClip GetClip(string partName, EInventorySoundType soundType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057F9 token=0x60057F9 RVA=0x1F21C00");
    }

    [Token(Token = "0x60057FA")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public ItemSounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060057FA token=0x60057FA RVA=0x9624C0");
    }
}

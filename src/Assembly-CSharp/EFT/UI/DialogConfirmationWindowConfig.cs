// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003CFA")]
public sealed class DialogConfirmationWindowConfig : ScriptableObject, ISerializationCallbackReceiver
{
    [Serializable]
    [Token(Token = "0x2003CFB")]
    public sealed class Entry
    {
        [Token(Token = "0x4013B09")]
        [FieldOffset(Offset = "0x10")]
        public Sprite LeftImage;

        [Token(Token = "0x4013B0A")]
        [FieldOffset(Offset = "0x18")]
        public Sprite RightImage;

        [Token(Token = "0x4013B0B")]
        [FieldOffset(Offset = "0x20")]
        public string TextKey;

        [Token(Token = "0x60172E5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Entry()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172E5 token=0x60172E5 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4013B05")]
    public const string PATH = "DialogConfirmationWindowConfig";

    [Token(Token = "0x4013B06")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    [HideInInspector]
    private List<string> _entriesKeys;

    [Token(Token = "0x4013B07")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [HideInInspector]
    private List<Entry> _entriesValues;

    [Token(Token = "0x4013B08")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<string, Entry> _entries;

    [Token(Token = "0x60172E1")]
    [Address(RVA = "0x177F890", Offset = "0x177E290", VA = "0x18177F890")]
    public bool TryGetEntry(string key, out Entry entry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172E1 token=0x60172E1 RVA=0x177F890");
    }

    [Token(Token = "0x60172E2")]
    [Address(RVA = "0x177F910", Offset = "0x177E310", VA = "0x18177F910", Slot = "5")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172E2 token=0x60172E2 RVA=0x177F910");
    }

    [Token(Token = "0x60172E3")]
    [Address(RVA = "0x177FAC0", Offset = "0x177E4C0", VA = "0x18177FAC0", Slot = "4")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172E3 token=0x60172E3 RVA=0x177FAC0");
    }

    [Token(Token = "0x60172E4")]
    [Address(RVA = "0x177FD80", Offset = "0x177E780", VA = "0x18177FD80")]
    public DialogConfirmationWindowConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172E4 token=0x60172E4 RVA=0x177FD80");
    }
}

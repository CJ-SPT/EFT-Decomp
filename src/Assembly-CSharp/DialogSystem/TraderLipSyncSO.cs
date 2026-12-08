// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.AnimationSequencePlayer;
using Il2CppDummyDll;
using UnityEngine;

namespace DialogSystem;

[Token(Token = "0x2001039")]
[CreateAssetMenu(fileName = "TraderLipSyncSO", menuName = "ScriptableObjects/Dialog/TraderLipSyncSO")]
public class TraderLipSyncSO : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x200103A")]
    public class LipSyncEntry
    {
        [Token(Token = "0x40064D7")]
        [FieldOffset(Offset = "0x10")]
        public Profile.ETraderType TraderType;

        [Token(Token = "0x40064D8")]
        [FieldOffset(Offset = "0x18")]
        public LipSyncDictionary LipSyncDict;

        [Token(Token = "0x6006C52")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LipSyncEntry()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C52 token=0x6006C52 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40064D5")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private List<LipSyncEntry> _entries;

    [Token(Token = "0x40064D6")]
    [FieldOffset(Offset = "0x20")]
    private Dictionary<Profile.ETraderType, LipSyncDictionary> _cache;

    [Token(Token = "0x17001080")]
    private Dictionary<Profile.ETraderType, LipSyncDictionary> Dictionary
    {
        [Token(Token = "0x6006C4F")]
        [Address(RVA = "0x2181C80", Offset = "0x2180680", VA = "0x182181C80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C4F token=0x6006C4F RVA=0x2181C80"); }
    }

    [Token(Token = "0x6006C50")]
    [Address(RVA = "0x2181F50", Offset = "0x2180950", VA = "0x182181F50")]
    public bool TryGetValue(Profile.ETraderType key, out LipSyncDictionary lypSync)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C50 token=0x6006C50 RVA=0x2181F50");
    }

    [Token(Token = "0x6006C51")]
    [Address(RVA = "0x2181FC0", Offset = "0x21809C0", VA = "0x182181FC0")]
    public TraderLipSyncSO()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C51 token=0x6006C51 RVA=0x2181FC0");
    }
}

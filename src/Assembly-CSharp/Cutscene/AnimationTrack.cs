// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using uLipSync;

namespace Cutscene;

[Serializable]
[Token(Token = "0x200103F")]
public class AnimationTrack
{
    [Token(Token = "0x40064EB")]
    [FieldOffset(Offset = "0x10")]
    public BakedData lipSyncBackedData;

    [Token(Token = "0x40064EC")]
    [FieldOffset(Offset = "0x18")]
    public LipSyncBackedDataRandomVariants lipSyncBackedDataRandomRange;

    [Token(Token = "0x40064ED")]
    [FieldOffset(Offset = "0x20")]
    private List<BakedData> randomLipSyncData;

    [Token(Token = "0x40064EE")]
    [FieldOffset(Offset = "0x28")]
    private BakedData selectedLipSyncData;

    [Token(Token = "0x17001083")]
    public bool HaveData
    {
        [Token(Token = "0x6006C6A")]
        [Address(RVA = "0x2183D40", Offset = "0x2182740", VA = "0x182183D40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C6A token=0x6006C6A RVA=0x2183D40"); }
    }

    [Token(Token = "0x17001084")]
    public float duration
    {
        [Token(Token = "0x6006C6B")]
        [Address(RVA = "0x2183EC0", Offset = "0x21828C0", VA = "0x182183EC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C6B token=0x6006C6B RVA=0x2183EC0"); }
    }

    [Token(Token = "0x17001085")]
    public string hint
    {
        [Token(Token = "0x6006C6C")]
        [Address(RVA = "0x2184130", Offset = "0x2182B30", VA = "0x182184130")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C6C token=0x6006C6C RVA=0x2184130"); }
    }

    [Token(Token = "0x6006C6D")]
    [Address(RVA = "0x2184330", Offset = "0x2182D30", VA = "0x182184330")]
    public BakedData GetBackedDataForPlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C6D token=0x6006C6D RVA=0x2184330");
    }

    [Token(Token = "0x6006C6E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AnimationTrack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C6E token=0x6006C6E RVA=0x6C2000");
    }
}

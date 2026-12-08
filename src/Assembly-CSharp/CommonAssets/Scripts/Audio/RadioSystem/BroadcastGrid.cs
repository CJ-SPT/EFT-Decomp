// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace CommonAssets.Scripts.Audio.RadioSystem;

[Serializable]
[Token(Token = "0x200160C")]
public class BroadcastGrid
{
    [Token(Token = "0x400846D")]
    [FieldOffset(Offset = "0x10")]
    private readonly Queue<BroadcastItemData> _broadcastQueue;

    [Token(Token = "0x400846E")]
    [FieldOffset(Offset = "0x18")]
    private readonly BroadcastItemsContainer _itemsContainer;

    [Token(Token = "0x400846F")]
    [FieldOffset(Offset = "0x20")]
    private readonly BroadcastRule _rule;

    [Token(Token = "0x170014A8")]
    public int Count
    {
        [Token(Token = "0x6008DEF")]
        [Address(RVA = "0x247A290", Offset = "0x2478C90", VA = "0x18247A290")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DEF token=0x6008DEF RVA=0x247A290"); }
    }

    [Token(Token = "0x6008DEE")]
    [Address(RVA = "0x247A100", Offset = "0x2478B00", VA = "0x18247A100")]
    public BroadcastGrid(BroadcastItemsContainer itemsContainer, BroadcastRule rule)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DEE token=0x6008DEE RVA=0x247A100");
    }

    [Token(Token = "0x6008DF0")]
    [Address(RVA = "0x247A2E0", Offset = "0x2478CE0", VA = "0x18247A2E0")]
    private void ApplyRules()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DF0 token=0x6008DF0 RVA=0x247A2E0");
    }

    [Token(Token = "0x6008DF1")]
    [Address(RVA = "0x247A530", Offset = "0x2478F30", VA = "0x18247A530")]
    private bool TryAddBroadcastItem(EBroadcastItemType itemType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DF1 token=0x6008DF1 RVA=0x247A530");
    }

    [Token(Token = "0x6008DF2")]
    [Address(RVA = "0x247A740", Offset = "0x2479140", VA = "0x18247A740")]
    public bool TryGetBroadcastItemData(out BroadcastItemData item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DF2 token=0x6008DF2 RVA=0x247A740");
    }

    [Token(Token = "0x6008DF3")]
    [Address(RVA = "0x247A880", Offset = "0x2479280", VA = "0x18247A880")]
    public void RebuildGrid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DF3 token=0x6008DF3 RVA=0x247A880");
    }
}

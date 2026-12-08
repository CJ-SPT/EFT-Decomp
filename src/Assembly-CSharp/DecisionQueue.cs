// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003A0")]
public class DecisionQueue : BotData
{
    [Token(Token = "0x40012F0")]
    [FieldOffset(Offset = "0x18")]
    private readonly Queue<DeferredDecision> _decisionQueue;

    [Token(Token = "0x1700054B")]
    public int Count
    {
        [Token(Token = "0x600180C")]
        [Address(RVA = "0xDB36D0", Offset = "0xDB20D0", VA = "0x180DB36D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600180C token=0x600180C RVA=0xDB36D0"); }
    }

    [Token(Token = "0x600180D")]
    [Address(RVA = "0xDB3720", Offset = "0xDB2120", VA = "0x180DB3720")]
    public DecisionQueue(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600180D token=0x600180D RVA=0xDB3720");
    }

    [Token(Token = "0x600180E")]
    [Address(RVA = "0xDB3840", Offset = "0xDB2240", VA = "0x180DB3840")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600180E token=0x600180E RVA=0xDB3840");
    }

    [Token(Token = "0x600180F")]
    [Address(RVA = "0xDB3890", Offset = "0xDB2290", VA = "0x180DB3890")]
    public void Enqueue(DeferredDecision nextDecision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600180F token=0x600180F RVA=0xDB3890");
    }

    [Token(Token = "0x6001810")]
    [Address(RVA = "0xDB38F0", Offset = "0xDB22F0", VA = "0x180DB38F0")]
    public DeferredDecision Peek()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001810 token=0x6001810 RVA=0xDB38F0");
    }

    [Token(Token = "0x6001811")]
    [Address(RVA = "0xDB3980", Offset = "0xDB2380", VA = "0x180DB3980")]
    public DeferredDecision Dequeue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001811 token=0x6001811 RVA=0xDB3980");
    }

    [Token(Token = "0x6001812")]
    [Address(RVA = "0xDB39D0", Offset = "0xDB23D0", VA = "0x180DB39D0")]
    public bool HaveDeferredDecisions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001812 token=0x6001812 RVA=0xDB39D0");
    }
}

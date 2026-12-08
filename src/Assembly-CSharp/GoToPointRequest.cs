// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005F2")]
public class GoToPointRequest : BotRequest
{
    [Token(Token = "0x400207E")]
    [FieldOffset(Offset = "0x70")]
    private readonly Action _completeCallback;

    [Token(Token = "0x400207F")]
    [FieldOffset(Offset = "0x78")]
    private readonly Action _disposeCallback;

    [Token(Token = "0x4002080")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private readonly Vector3 Position__BackingField;

    [Token(Token = "0x17000770")]
    public Vector3 Position
    {
        [Token(Token = "0x6002D35")]
        [Address(RVA = "0x1B7F930", Offset = "0x1B7E330", VA = "0x181B7F930")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D35 token=0x6002D35 RVA=0x1B7F930"); }
    }

    [Token(Token = "0x17000771")]
    public override EBotRequestMode RequestMode
    {
        [Token(Token = "0x6002D39")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D39 token=0x6002D39 RVA=0xB5B000"); }
    }

    [Token(Token = "0x6002D36")]
    [Address(RVA = "0x1B7F950", Offset = "0x1B7E350", VA = "0x181B7F950")]
    public GoToPointRequest(Player requester, Vector3 pos, Action completeCallback, Action disposeCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D36 token=0x6002D36 RVA=0x1B7F950");
    }

    [Token(Token = "0x6002D37")]
    [Address(RVA = "0x1B7FA50", Offset = "0x1B7E450", VA = "0x181B7FA50", Slot = "8")]
    public override bool CanProceed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D37 token=0x6002D37 RVA=0x1B7FA50");
    }

    [Token(Token = "0x6002D38")]
    [Address(RVA = "0x1B7FB70", Offset = "0x1B7E570", VA = "0x181B7FB70", Slot = "13")]
    public override void Complete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D38 token=0x6002D38 RVA=0x1B7FB70");
    }

    [Token(Token = "0x6002D3A")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool CanRequest(BotOwner requester)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D3A token=0x6002D3A RVA=0x746A10");
    }

    [Token(Token = "0x6002D3B")]
    [Address(RVA = "0x1B7FBC0", Offset = "0x1B7E5C0", VA = "0x181B7FBC0", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D3B token=0x6002D3B RVA=0x1B7FBC0");
    }
}

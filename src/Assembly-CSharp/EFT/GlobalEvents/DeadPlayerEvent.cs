// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x2003292")]
public class DeadPlayerEvent : BaseEvent
{
    [Token(Token = "0x4010589")]
    [FieldOffset(Offset = "0x18")]
    public string ProfileId;

    [Token(Token = "0x401058A")]
    [FieldOffset(Offset = "0x20")]
    public string AggressorProfileId;

    [Token(Token = "0x60132F0")]
    [Address(RVA = "0x121FD70", Offset = "0x121E770", VA = "0x18121FD70")]
    public void Invoke(string victimProfileId, string aggressorProfileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132F0 token=0x60132F0 RVA=0x121FD70");
    }

    [Token(Token = "0x60132F1")]
    [Address(RVA = "0x121FE30", Offset = "0x121E830", VA = "0x18121FE30", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132F1 token=0x60132F1 RVA=0x121FE30");
    }

    [Token(Token = "0x60132F2")]
    [Address(RVA = "0x121FF00", Offset = "0x121E900", VA = "0x18121FF00", Slot = "8")]
    public override void ParseParams(Dictionary<string, object> data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132F2 token=0x60132F2 RVA=0x121FF00");
    }

    [Token(Token = "0x60132F3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DeadPlayerEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132F3 token=0x60132F3 RVA=0x6C2000");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A31")]
public class ObservedPlayerListCommandsMessage : BaseObservedPlayerListMessage<ObservedPlayerCommandsMessage>
{
    [Token(Token = "0x400E8BE")]
    [FieldOffset(Offset = "0x48")]
    public float WorldTime;

    [Token(Token = "0x601075C")]
    [Address(RVA = "0xF3A230", Offset = "0xF38C30", VA = "0x180F3A230")]
    public ObservedPlayerListCommandsMessage(int capacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601075C token=0x601075C RVA=0xF3A230");
    }

    [Token(Token = "0x601075D")]
    [Address(RVA = "0xF3A290", Offset = "0xF38C90", VA = "0x180F3A290", Slot = "44")]
    public override void WriteFields(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601075D token=0x601075D RVA=0xF3A290");
    }

    [Token(Token = "0x601075E")]
    [Address(RVA = "0xF3A340", Offset = "0xF38D40", VA = "0x180F3A340", Slot = "46")]
    public override void ReadFields(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601075E token=0x601075E RVA=0xF3A340");
    }

    [Token(Token = "0x601075F")]
    [Address(RVA = "0xF3A3C0", Offset = "0xF38DC0", VA = "0x180F3A3C0", Slot = "48")]
    public override ObservedPlayerCommandsMessage CreateInstanceValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601075F token=0x601075F RVA=0xF3A3C0");
    }
}

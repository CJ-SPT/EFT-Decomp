// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A34")]
public class ObservedPlayerListSnapshotMessage : BaseObservedPlayerListMessage<ObservedPlayerSnapshotMessage>
{
    [Token(Token = "0x400E8C2")]
    [FieldOffset(Offset = "0x48")]
    public float WorldTime;

    [Token(Token = "0x6010766")]
    [Address(RVA = "0xF3AA60", Offset = "0xF39460", VA = "0x180F3AA60")]
    public ObservedPlayerListSnapshotMessage(int capacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010766 token=0x6010766 RVA=0xF3AA60");
    }

    [Token(Token = "0x6010767")]
    [Address(RVA = "0xF3AAC0", Offset = "0xF394C0", VA = "0x180F3AAC0", Slot = "44")]
    public override void WriteFields(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010767 token=0x6010767 RVA=0xF3AAC0");
    }

    [Token(Token = "0x6010768")]
    [Address(RVA = "0xF3AB70", Offset = "0xF39570", VA = "0x180F3AB70", Slot = "46")]
    public override void ReadFields(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010768 token=0x6010768 RVA=0xF3AB70");
    }

    [Token(Token = "0x6010769")]
    [Address(RVA = "0xF3ABF0", Offset = "0xF395F0", VA = "0x180F3ABF0", Slot = "48")]
    public override ObservedPlayerSnapshotMessage CreateInstanceValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010769 token=0x6010769 RVA=0xF3ABF0");
    }
}

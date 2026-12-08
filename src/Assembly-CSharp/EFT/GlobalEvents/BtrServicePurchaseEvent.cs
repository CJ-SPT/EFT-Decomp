// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x200328A")]
[Obfuscation(Exclude = true)]
public sealed class BtrServicePurchaseEvent : SyncEventFromServer
{
    [Token(Token = "0x4010577")]
    [FieldOffset(Offset = "0x18")]
    public int[] PlayerRaidIds;

    [Token(Token = "0x4010578")]
    [FieldOffset(Offset = "0x20")]
    public ETraderServiceType ServiceType;

    [Token(Token = "0x60132CB")]
    [Address(RVA = "0x121F3C0", Offset = "0x121DDC0", VA = "0x18121F3C0")]
    public void Invoke(int[] playerIds, ETraderServiceType serviceType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132CB token=0x60132CB RVA=0x121F3C0");
    }

    [Token(Token = "0x60132CC")]
    [Address(RVA = "0x121F420", Offset = "0x121DE20", VA = "0x18121F420", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132CC token=0x60132CC RVA=0x121F420");
    }

    [Token(Token = "0x60132CD")]
    [Address(RVA = "0x121F5E0", Offset = "0x121DFE0", VA = "0x18121F5E0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132CD token=0x60132CD RVA=0x121F5E0");
    }

    [Token(Token = "0x60132CE")]
    [Address(RVA = "0x121F810", Offset = "0x121E210", VA = "0x18121F810", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132CE token=0x60132CE RVA=0x121F810");
    }

    [Token(Token = "0x60132CF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BtrServicePurchaseEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132CF token=0x60132CF RVA=0x6C2000");
    }
}

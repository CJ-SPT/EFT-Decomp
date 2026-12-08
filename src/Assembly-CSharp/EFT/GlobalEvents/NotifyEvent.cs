// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x200327F")]
[Obfuscation(Exclude = true)]
public class NotifyEvent : SyncEventFromServer
{
    [Token(Token = "0x2003280")]
    public enum EMessageType : byte
    {
        [Token(Token = "0x401056B")]
        ArtilleryBusy,
    }

    [Token(Token = "0x4010568")]
    [FieldOffset(Offset = "0x18")]
    public EMessageType MessageType;

    [Token(Token = "0x4010569")]
    [FieldOffset(Offset = "0x1C")]
    public int ReceiverId;

    [Token(Token = "0x6013290")]
    [Address(RVA = "0x121E720", Offset = "0x121D120", VA = "0x18121E720", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013290 token=0x6013290 RVA=0x121E720");
    }

    [Token(Token = "0x6013291")]
    [Address(RVA = "0x121E730", Offset = "0x121D130", VA = "0x18121E730", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013291 token=0x6013291 RVA=0x121E730");
    }

    [Token(Token = "0x6013292")]
    [Address(RVA = "0x121E7C0", Offset = "0x121D1C0", VA = "0x18121E7C0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013292 token=0x6013292 RVA=0x121E7C0");
    }

    [Token(Token = "0x6013293")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public NotifyEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013293 token=0x6013293 RVA=0x6C2000");
    }
}

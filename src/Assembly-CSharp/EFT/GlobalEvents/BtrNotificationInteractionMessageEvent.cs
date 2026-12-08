// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using BitPacking;
using EFT.Vehicle;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x2003287")]
[Obfuscation(Exclude = true)]
public sealed class BtrNotificationInteractionMessageEvent : SyncEventFromServer
{
    [Token(Token = "0x4010574")]
    [FieldOffset(Offset = "0x18")]
    public int PlayerRaidId;

    [Token(Token = "0x4010575")]
    [FieldOffset(Offset = "0x1C")]
    public EBtrInteractionStatus InteractionStatus;

    [Token(Token = "0x60132BB")]
    [Address(RVA = "0x9598B0", Offset = "0x9582B0", VA = "0x1809598B0")]
    public void Invoke(int playerId, EBtrInteractionStatus interactionStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132BB token=0x60132BB RVA=0x9598B0");
    }

    [Token(Token = "0x60132BC")]
    [Address(RVA = "0x121F1E0", Offset = "0x121DBE0", VA = "0x18121F1E0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132BC token=0x60132BC RVA=0x121F1E0");
    }

    [Token(Token = "0x60132BD")]
    [Address(RVA = "0x121F270", Offset = "0x121DC70", VA = "0x18121F270", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132BD token=0x60132BD RVA=0x121F270");
    }

    [Token(Token = "0x60132BE")]
    [Address(RVA = "0x9599E0", Offset = "0x9583E0", VA = "0x1809599E0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132BE token=0x60132BE RVA=0x9599E0");
    }

    [Token(Token = "0x60132BF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BtrNotificationInteractionMessageEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132BF token=0x60132BF RVA=0x6C2000");
    }
}

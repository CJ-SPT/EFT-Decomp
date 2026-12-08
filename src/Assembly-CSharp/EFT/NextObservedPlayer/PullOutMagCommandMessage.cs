// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A19")]
public class PullOutMagCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E862")]
    [FieldOffset(Offset = "0x10")]
    public string SlotModeID;

    [Token(Token = "0x400E863")]
    [FieldOffset(Offset = "0x18")]
    public int AmmoInChamber;

    [Token(Token = "0x400E864")]
    [FieldOffset(Offset = "0x1C")]
    public int MagTypeCurrent;

    [Token(Token = "0x400E865")]
    [FieldOffset(Offset = "0x20")]
    public bool Boltcatch;

    [Token(Token = "0x400E866")]
    [FieldOffset(Offset = "0x21")]
    public bool InMisfireMalfunction;

    [Token(Token = "0x170027D5")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60106B9")]
        [Address(RVA = "0xF1BE10", Offset = "0xF1A810", VA = "0x180F1BE10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106B9 token=0x60106B9 RVA=0xF1BE10"); }
    }

    [Token(Token = "0x60106BA")]
    [Address(RVA = "0xF1BE20", Offset = "0xF1A820", VA = "0x180F1BE20")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106BA token=0x60106BA RVA=0xF1BE20");
    }

    [Token(Token = "0x60106BB")]
    [Address(RVA = "0xF1BE60", Offset = "0xF1A860", VA = "0x180F1BE60", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106BB token=0x60106BB RVA=0xF1BE60");
    }

    [Token(Token = "0x60106BC")]
    [Address(RVA = "0xF1C000", Offset = "0xF1AA00", VA = "0x180F1C000", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106BC token=0x60106BC RVA=0xF1C000");
    }

    [Token(Token = "0x60106BD")]
    [Address(RVA = "0xF1C160", Offset = "0xF1AB60", VA = "0x180F1C160", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106BD token=0x60106BD RVA=0xF1C160");
    }

    [Token(Token = "0x60106BE")]
    [Address(RVA = "0xF1C220", Offset = "0xF1AC20", VA = "0x180F1C220", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106BE token=0x60106BE RVA=0xF1C220");
    }

    [Token(Token = "0x60106BF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PullOutMagCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106BF token=0x60106BF RVA=0x6C2000");
    }
}

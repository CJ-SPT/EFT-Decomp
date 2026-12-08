// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A28")]
public sealed class SyncCylinderMagazineCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E8B2")]
    [FieldOffset(Offset = "0x10")]
    public int CurrentCamoraIndex;

    [Token(Token = "0x400E8B3")]
    [FieldOffset(Offset = "0x18")]
    public MongoID?[] AmmoInChambers;

    [Token(Token = "0x400E8B4")]
    [FieldOffset(Offset = "0x20")]
    public MongoID?[] ShellsInChambers;

    [Token(Token = "0x170027E4")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010722")]
        [Address(RVA = "0xF38F00", Offset = "0xF37900", VA = "0x180F38F00", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010722 token=0x6010722 RVA=0xF38F00"); }
    }

    [Token(Token = "0x6010723")]
    [Address(RVA = "0xF38F10", Offset = "0xF37910", VA = "0x180F38F10")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010723 token=0x6010723 RVA=0xF38F10");
    }

    [Token(Token = "0x6010724")]
    [Address(RVA = "0xF38F50", Offset = "0xF37950", VA = "0x180F38F50", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010724 token=0x6010724 RVA=0xF38F50");
    }

    [Token(Token = "0x6010725")]
    [Address(RVA = "0xF39320", Offset = "0xF37D20", VA = "0x180F39320", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010725 token=0x6010725 RVA=0xF39320");
    }

    [Token(Token = "0x6010726")]
    [Address(RVA = "0xF396A0", Offset = "0xF380A0", VA = "0x180F396A0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010726 token=0x6010726 RVA=0xF396A0");
    }

    [Token(Token = "0x6010727")]
    [Address(RVA = "0xF397B0", Offset = "0xF381B0", VA = "0x180F397B0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010727 token=0x6010727 RVA=0xF397B0");
    }

    [Token(Token = "0x6010728")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SyncCylinderMagazineCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010728 token=0x6010728 RVA=0x6C2000");
    }
}

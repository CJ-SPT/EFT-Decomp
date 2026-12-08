// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A29")]
public sealed class SyncStationaryMagazineCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E8B5")]
    [FieldOffset(Offset = "0x10")]
    public string StationaryWeaponID;

    [Token(Token = "0x400E8B6")]
    [FieldOffset(Offset = "0x18")]
    public string SlotModeID;

    [Token(Token = "0x400E8B7")]
    [FieldOffset(Offset = "0x20")]
    public ItemDescriptor Items;

    [Token(Token = "0x170027E5")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010729")]
        [Address(RVA = "0xF39870", Offset = "0xF38270", VA = "0x180F39870", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010729 token=0x6010729 RVA=0xF39870"); }
    }

    [Token(Token = "0x601072A")]
    [Address(RVA = "0xF39880", Offset = "0xF38280", VA = "0x180F39880")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601072A token=0x601072A RVA=0xF39880");
    }

    [Token(Token = "0x601072B")]
    [Address(RVA = "0xF398C0", Offset = "0xF382C0", VA = "0x180F398C0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601072B token=0x601072B RVA=0xF398C0");
    }

    [Token(Token = "0x601072C")]
    [Address(RVA = "0xF39940", Offset = "0xF38340", VA = "0x180F39940", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601072C token=0x601072C RVA=0xF39940");
    }

    [Token(Token = "0x601072D")]
    [Address(RVA = "0xF39AC0", Offset = "0xF384C0", VA = "0x180F39AC0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601072D token=0x601072D RVA=0xF39AC0");
    }

    [Token(Token = "0x601072E")]
    [Address(RVA = "0xF39C40", Offset = "0xF38640", VA = "0x180F39C40", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601072E token=0x601072E RVA=0xF39C40");
    }

    [Token(Token = "0x601072F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SyncStationaryMagazineCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601072F token=0x601072F RVA=0x6C2000");
    }
}

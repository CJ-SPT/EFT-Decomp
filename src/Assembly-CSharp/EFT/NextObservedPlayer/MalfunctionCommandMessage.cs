// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A17")]
public sealed class MalfunctionCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E858")]
    [FieldOffset(Offset = "0x10")]
    public Weapon.EMalfunctionState MalfunctionState;

    [Token(Token = "0x400E859")]
    [FieldOffset(Offset = "0x18")]
    public MongoID? AmmoToFire;

    [Token(Token = "0x400E85A")]
    [FieldOffset(Offset = "0x38")]
    public MongoID? MalfunctionedAmmo;

    [Token(Token = "0x400E85B")]
    [FieldOffset(Offset = "0x58")]
    public MongoID? AmmoWillBeLoadedToChamber;

    [Token(Token = "0x170027D3")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60106AB")]
        [Address(RVA = "0xF1B600", Offset = "0xF1A000", VA = "0x180F1B600", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106AB token=0x60106AB RVA=0xF1B600"); }
    }

    [Token(Token = "0x60106AC")]
    [Address(RVA = "0xF1B610", Offset = "0xF1A010", VA = "0x180F1B610")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106AC token=0x60106AC RVA=0xF1B610");
    }

    [Token(Token = "0x60106AD")]
    [Address(RVA = "0xF1B650", Offset = "0xF1A050", VA = "0x180F1B650", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106AD token=0x60106AD RVA=0xF1B650");
    }

    [Token(Token = "0x60106AE")]
    [Address(RVA = "0xF1B700", Offset = "0xF1A100", VA = "0x180F1B700", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106AE token=0x60106AE RVA=0xF1B700");
    }

    [Token(Token = "0x60106AF")]
    [Address(RVA = "0xF1B8C0", Offset = "0xF1A2C0", VA = "0x180F1B8C0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106AF token=0x60106AF RVA=0xF1B8C0");
    }

    [Token(Token = "0x60106B0")]
    [Address(RVA = "0xF1BA50", Offset = "0xF1A450", VA = "0x180F1BA50", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106B0 token=0x60106B0 RVA=0xF1BA50");
    }

    [Token(Token = "0x60106B1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MalfunctionCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106B1 token=0x60106B1 RVA=0x6C2000");
    }
}

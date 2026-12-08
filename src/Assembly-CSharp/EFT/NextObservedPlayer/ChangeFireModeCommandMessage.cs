// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A0A")]
public class ChangeFireModeCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E82B")]
    [FieldOffset(Offset = "0x10")]
    public Weapon.EFireMode FireMode;

    [Token(Token = "0x170027C6")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010650")]
        [Address(RVA = "0xF18BF0", Offset = "0xF175F0", VA = "0x180F18BF0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010650 token=0x6010650 RVA=0xF18BF0"); }
    }

    [Token(Token = "0x6010651")]
    [Address(RVA = "0xF18C00", Offset = "0xF17600", VA = "0x180F18C00")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010651 token=0x6010651 RVA=0xF18C00");
    }

    [Token(Token = "0x6010652")]
    [Address(RVA = "0xF0F2E0", Offset = "0xF0DCE0", VA = "0x180F0F2E0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010652 token=0x6010652 RVA=0xF0F2E0");
    }

    [Token(Token = "0x6010653")]
    [Address(RVA = "0xF0F310", Offset = "0xF0DD10", VA = "0x180F0F310", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010653 token=0x6010653 RVA=0xF0F310");
    }

    [Token(Token = "0x6010654")]
    [Address(RVA = "0xF18C40", Offset = "0xF17640", VA = "0x180F18C40", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010654 token=0x6010654 RVA=0xF18C40");
    }

    [Token(Token = "0x6010655")]
    [Address(RVA = "0xF0B7E0", Offset = "0xF0A1E0", VA = "0x180F0B7E0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010655 token=0x6010655 RVA=0xF0B7E0");
    }

    [Token(Token = "0x6010656")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ChangeFireModeCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010656 token=0x6010656 RVA=0x6C2000");
    }
}

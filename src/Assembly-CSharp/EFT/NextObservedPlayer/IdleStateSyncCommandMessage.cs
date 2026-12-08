// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A10")]
public class IdleStateSyncCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E83B")]
    [FieldOffset(Offset = "0x10")]
    public bool InInventory;

    [Token(Token = "0x400E83C")]
    [FieldOffset(Offset = "0x11")]
    public bool InLeftStance;

    [Token(Token = "0x170027CC")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601067A")]
        [Address(RVA = "0xE29160", Offset = "0xE27B60", VA = "0x180E29160", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601067A token=0x601067A RVA=0xE29160"); }
    }

    [Token(Token = "0x601067B")]
    [Address(RVA = "0xF19BC0", Offset = "0xF185C0", VA = "0x180F19BC0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601067B token=0x601067B RVA=0xF19BC0");
    }

    [Token(Token = "0x601067C")]
    [Address(RVA = "0xF0FD50", Offset = "0xF0E750", VA = "0x180F0FD50", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601067C token=0x601067C RVA=0xF0FD50");
    }

    [Token(Token = "0x601067D")]
    [Address(RVA = "0xF0FE30", Offset = "0xF0E830", VA = "0x180F0FE30", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601067D token=0x601067D RVA=0xF0FE30");
    }

    [Token(Token = "0x601067E")]
    [Address(RVA = "0xF19C00", Offset = "0xF18600", VA = "0x180F19C00", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601067E token=0x601067E RVA=0xF19C00");
    }

    [Token(Token = "0x601067F")]
    [Address(RVA = "0xF0FCF0", Offset = "0xF0E6F0", VA = "0x180F0FCF0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601067F token=0x601067F RVA=0xF0FCF0");
    }

    [Token(Token = "0x6010680")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public IdleStateSyncCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010680 token=0x6010680 RVA=0x6C2000");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Network;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A37")]
public class ObservedPlayerCommandsMessage : List<ICommandMessage>, ISerializableMessage
{
    [Token(Token = "0x400E8C6")]
    private const int CAPACITY_SIZE = 128;

    [Token(Token = "0x400E8C7")]
    [FieldOffset(Offset = "0x0")]
    public static Dictionary<CommandMessageType, Func<ICommandMessage>> CommandsCreationFuncs;

    [Token(Token = "0x6010770")]
    [Address(RVA = "0xF3B0E0", Offset = "0xF39AE0", VA = "0x180F3B0E0")]
    public static ObservedPlayerCommandsMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010770 token=0x6010770 RVA=0xF3B0E0");
    }

    [Token(Token = "0x6010771")]
    [Address(RVA = "0xF3B1E0", Offset = "0xF39BE0", VA = "0x180F3B1E0")]
    private ObservedPlayerCommandsMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010771 token=0x6010771 RVA=0xF3B1E0");
    }

    [Token(Token = "0x6010772")]
    [Address(RVA = "0xF3B250", Offset = "0xF39C50", VA = "0x180F3B250")]
    public ObservedPlayerCommandsMessage([NotNull] IEnumerable<ICommandMessage> collection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010772 token=0x6010772 RVA=0xF3B250");
    }

    [Token(Token = "0x6010773")]
    [Address(RVA = "0xF3B2D0", Offset = "0xF39CD0", VA = "0x180F3B2D0")]
    private ObservedPlayerCommandsMessage(int capacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010773 token=0x6010773 RVA=0xF3B2D0");
    }

    [Token(Token = "0x6010774")]
    [Address(RVA = "0xF3B350", Offset = "0xF39D50", VA = "0x180F3B350", Slot = "35")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010774 token=0x6010774 RVA=0xF3B350");
    }

    [Token(Token = "0x6010775")]
    [Address(RVA = "0xF3B670", Offset = "0xF3A070", VA = "0x180F3B670", Slot = "36")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010775 token=0x6010775 RVA=0xF3B670");
    }

    [Token(Token = "0x6010776")]
    [Address(RVA = "0xF3B8B0", Offset = "0xF3A2B0", VA = "0x180F3B8B0")]
    public ObservedPlayerCommandsMessage Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010776 token=0x6010776 RVA=0xF3B8B0");
    }

    [Token(Token = "0x6010777")]
    [Address(RVA = "0xF3BB70", Offset = "0xF3A570", VA = "0x180F3BB70")]
    static ObservedPlayerCommandsMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010777 token=0x6010777 RVA=0xF3BB70");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A00")]
public class UseRecorderCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E81D")]
    [FieldOffset(Offset = "0x10")]
    public MongoID RecorderId;

    [Token(Token = "0x400E81E")]
    [FieldOffset(Offset = "0x28")]
    public ERecorderHandsAction ActionType;

    [Token(Token = "0x170027BC")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601060A")]
        [Address(RVA = "0xF17E60", Offset = "0xF16860", VA = "0x180F17E60", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601060A token=0x601060A RVA=0xF17E60"); }
    }

    [Token(Token = "0x601060B")]
    [Address(RVA = "0xF17E70", Offset = "0xF16870", VA = "0x180F17E70")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601060B token=0x601060B RVA=0xF17E70");
    }

    [Token(Token = "0x601060C")]
    [Address(RVA = "0xF17EB0", Offset = "0xF168B0", VA = "0x180F17EB0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601060C token=0x601060C RVA=0xF17EB0");
    }

    [Token(Token = "0x601060D")]
    [Address(RVA = "0xF18020", Offset = "0xF16A20", VA = "0x180F18020", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601060D token=0x601060D RVA=0xF18020");
    }

    [Token(Token = "0x601060E")]
    [Address(RVA = "0xF18130", Offset = "0xF16B30", VA = "0x180F18130", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601060E token=0x601060E RVA=0xF18130");
    }

    [Token(Token = "0x601060F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601060F token=0x601060F RVA=0x6C2000");
    }

    [Token(Token = "0x6010610")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public UseRecorderCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010610 token=0x6010610 RVA=0x6C2000");
    }
}

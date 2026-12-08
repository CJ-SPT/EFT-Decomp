// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A14")]
public sealed class LoadAmmoToChamberCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E850")]
    [FieldOffset(Offset = "0x10")]
    public MongoID AmmoTemplate;

    [Token(Token = "0x400E851")]
    [FieldOffset(Offset = "0x28")]
    public int ChamberIndex;

    [Token(Token = "0x170027D0")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010696")]
        [Address(RVA = "0xF1AD60", Offset = "0xF19760", VA = "0x180F1AD60", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010696 token=0x6010696 RVA=0xF1AD60"); }
    }

    [Token(Token = "0x6010697")]
    [Address(RVA = "0xF1AD70", Offset = "0xF19770", VA = "0x180F1AD70")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010697 token=0x6010697 RVA=0xF1AD70");
    }

    [Token(Token = "0x6010698")]
    [Address(RVA = "0xF17EB0", Offset = "0xF168B0", VA = "0x180F17EB0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010698 token=0x6010698 RVA=0xF17EB0");
    }

    [Token(Token = "0x6010699")]
    [Address(RVA = "0xF18020", Offset = "0xF16A20", VA = "0x180F18020", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010699 token=0x6010699 RVA=0xF18020");
    }

    [Token(Token = "0x601069A")]
    [Address(RVA = "0xF1ADB0", Offset = "0xF197B0", VA = "0x180F1ADB0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601069A token=0x601069A RVA=0xF1ADB0");
    }

    [Token(Token = "0x601069B")]
    [Address(RVA = "0xF196B0", Offset = "0xF180B0", VA = "0x180F196B0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601069B token=0x601069B RVA=0xF196B0");
    }

    [Token(Token = "0x601069C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LoadAmmoToChamberCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601069C token=0x601069C RVA=0x6C2000");
    }
}

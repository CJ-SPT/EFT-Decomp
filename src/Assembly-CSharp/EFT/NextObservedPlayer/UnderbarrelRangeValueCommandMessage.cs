// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A2B")]
public class UnderbarrelRangeValueCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E8B9")]
    [FieldOffset(Offset = "0x10")]
    public int RangeValue;

    [Token(Token = "0x400E8BA")]
    [FieldOffset(Offset = "0x14")]
    public int LastRangeValue;

    [Token(Token = "0x170027E7")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010738")]
        [Address(RVA = "0xF39E30", Offset = "0xF38830", VA = "0x180F39E30", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010738 token=0x6010738 RVA=0xF39E30"); }
    }

    [Token(Token = "0x6010737")]
    [Address(RVA = "0xF39DF0", Offset = "0xF387F0", VA = "0x180F39DF0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010737 token=0x6010737 RVA=0xF39DF0");
    }

    [Token(Token = "0x6010739")]
    [Address(RVA = "0xF39E40", Offset = "0xF38840", VA = "0x180F39E40", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010739 token=0x6010739 RVA=0xF39E40");
    }

    [Token(Token = "0x601073A")]
    [Address(RVA = "0xF39F20", Offset = "0xF38920", VA = "0x180F39F20", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601073A token=0x601073A RVA=0xF39F20");
    }

    [Token(Token = "0x601073B")]
    [Address(RVA = "0xF39FB0", Offset = "0xF389B0", VA = "0x180F39FB0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601073B token=0x601073B RVA=0xF39FB0");
    }

    [Token(Token = "0x601073C")]
    [Address(RVA = "0xF111C0", Offset = "0xF0FBC0", VA = "0x180F111C0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601073C token=0x601073C RVA=0xF111C0");
    }

    [Token(Token = "0x601073D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public UnderbarrelRangeValueCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601073D token=0x601073D RVA=0x6C2000");
    }
}

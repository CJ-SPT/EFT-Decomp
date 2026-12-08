// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029E6")]
public class SetUnderRoofStatusMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7CD")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool? IsUnderRoof__BackingField;

    [Token(Token = "0x170027A2")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601056B")]
        [Address(RVA = "0xF133C0", Offset = "0xF11DC0", VA = "0x180F133C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601056B token=0x601056B RVA=0xF133C0"); }
    }

    [Token(Token = "0x170027A3")]
    public bool? IsUnderRoof
    {
        [Token(Token = "0x601056C")]
        [Address(RVA = "0x760300", Offset = "0x75ED00", VA = "0x180760300")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601056C token=0x601056C RVA=0x760300"); }
        [Token(Token = "0x601056D")]
        [Address(RVA = "0x760310", Offset = "0x75ED10", VA = "0x180760310")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601056D token=0x601056D RVA=0x760310"); }
    }

    [Token(Token = "0x601056E")]
    [Address(RVA = "0xF133D0", Offset = "0xF11DD0", VA = "0x180F133D0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601056E token=0x601056E RVA=0xF133D0");
    }

    [Token(Token = "0x601056F")]
    [Address(RVA = "0xF13410", Offset = "0xF11E10", VA = "0x180F13410", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601056F token=0x601056F RVA=0xF13410");
    }

    [Token(Token = "0x6010570")]
    [Address(RVA = "0xF13540", Offset = "0xF11F40", VA = "0x180F13540", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010570 token=0x6010570 RVA=0xF13540");
    }

    [Token(Token = "0x6010571")]
    [Address(RVA = "0xF13600", Offset = "0xF12000", VA = "0x180F13600", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010571 token=0x6010571 RVA=0xF13600");
    }

    [Token(Token = "0x6010572")]
    [Address(RVA = "0xF13660", Offset = "0xF12060", VA = "0x180F13660", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010572 token=0x6010572 RVA=0xF13660");
    }

    [Token(Token = "0x6010573")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SetUnderRoofStatusMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010573 token=0x6010573 RVA=0x6C2000");
    }
}

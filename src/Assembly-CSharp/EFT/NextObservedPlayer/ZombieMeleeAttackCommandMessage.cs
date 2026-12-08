// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A2D")]
public class ZombieMeleeAttackCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E8BD")]
    [FieldOffset(Offset = "0x10")]
    public byte AttackVariant;

    [Token(Token = "0x170027E9")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010745")]
        [Address(RVA = "0xF3A180", Offset = "0xF38B80", VA = "0x180F3A180", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010745 token=0x6010745 RVA=0xF3A180"); }
    }

    [Token(Token = "0x6010746")]
    [Address(RVA = "0xF3A190", Offset = "0xF38B90", VA = "0x180F3A190")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010746 token=0x6010746 RVA=0xF3A190");
    }

    [Token(Token = "0x6010747")]
    [Address(RVA = "0xF0F2E0", Offset = "0xF0DCE0", VA = "0x180F0F2E0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010747 token=0x6010747 RVA=0xF0F2E0");
    }

    [Token(Token = "0x6010748")]
    [Address(RVA = "0xF0F310", Offset = "0xF0DD10", VA = "0x180F0F310", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010748 token=0x6010748 RVA=0xF0F310");
    }

    [Token(Token = "0x6010749")]
    [Address(RVA = "0xF3A1D0", Offset = "0xF38BD0", VA = "0x180F3A1D0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010749 token=0x6010749 RVA=0xF3A1D0");
    }

    [Token(Token = "0x601074A")]
    [Address(RVA = "0xF0B7E0", Offset = "0xF0A1E0", VA = "0x180F0B7E0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601074A token=0x601074A RVA=0xF0B7E0");
    }

    [Token(Token = "0x601074B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ZombieMeleeAttackCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601074B token=0x601074B RVA=0x6C2000");
    }
}

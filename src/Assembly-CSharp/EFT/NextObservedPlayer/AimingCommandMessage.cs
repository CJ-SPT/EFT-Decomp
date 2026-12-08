// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A07")]
public class AimingCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E829")]
    [FieldOffset(Offset = "0x10")]
    public bool IsAiming;

    [Token(Token = "0x400E82A")]
    [FieldOffset(Offset = "0x14")]
    public int AimingIndex;

    [Token(Token = "0x170027C3")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601063B")]
        [Address(RVA = "0xF18A20", Offset = "0xF17420", VA = "0x180F18A20", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601063B token=0x601063B RVA=0xF18A20"); }
    }

    [Token(Token = "0x601063C")]
    [Address(RVA = "0xF18A30", Offset = "0xF17430", VA = "0x180F18A30")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601063C token=0x601063C RVA=0xF18A30");
    }

    [Token(Token = "0x601063D")]
    [Address(RVA = "0xF0F860", Offset = "0xF0E260", VA = "0x180F0F860", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601063D token=0x601063D RVA=0xF0F860");
    }

    [Token(Token = "0x601063E")]
    [Address(RVA = "0xF0F940", Offset = "0xF0E340", VA = "0x180F0F940", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601063E token=0x601063E RVA=0xF0F940");
    }

    [Token(Token = "0x601063F")]
    [Address(RVA = "0xF18A70", Offset = "0xF17470", VA = "0x180F18A70", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601063F token=0x601063F RVA=0xF18A70");
    }

    [Token(Token = "0x6010640")]
    [Address(RVA = "0xF0FA40", Offset = "0xF0E440", VA = "0x180F0FA40", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010640 token=0x6010640 RVA=0xF0FA40");
    }

    [Token(Token = "0x6010641")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AimingCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010641 token=0x6010641 RVA=0x6C2000");
    }
}

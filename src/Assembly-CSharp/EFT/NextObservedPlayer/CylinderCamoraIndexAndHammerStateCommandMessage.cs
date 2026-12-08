// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A0B")]
public class CylinderCamoraIndexAndHammerStateCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E82C")]
    [FieldOffset(Offset = "0x10")]
    public int CamoraIndex;

    [Token(Token = "0x400E82D")]
    [FieldOffset(Offset = "0x14")]
    public bool HammerClosed;

    [Token(Token = "0x170027C7")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010657")]
        [Address(RVA = "0xF18CA0", Offset = "0xF176A0", VA = "0x180F18CA0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010657 token=0x6010657 RVA=0xF18CA0"); }
    }

    [Token(Token = "0x6010658")]
    [Address(RVA = "0xF18CB0", Offset = "0xF176B0", VA = "0x180F18CB0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010658 token=0x6010658 RVA=0xF18CB0");
    }

    [Token(Token = "0x6010659")]
    [Address(RVA = "0xF18CF0", Offset = "0xF176F0", VA = "0x180F18CF0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010659 token=0x6010659 RVA=0xF18CF0");
    }

    [Token(Token = "0x601065A")]
    [Address(RVA = "0xF18DD0", Offset = "0xF177D0", VA = "0x180F18DD0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601065A token=0x601065A RVA=0xF18DD0");
    }

    [Token(Token = "0x601065B")]
    [Address(RVA = "0xF18E70", Offset = "0xF17870", VA = "0x180F18E70", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601065B token=0x601065B RVA=0xF18E70");
    }

    [Token(Token = "0x601065C")]
    [Address(RVA = "0xF0E960", Offset = "0xF0D360", VA = "0x180F0E960", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601065C token=0x601065C RVA=0xF0E960");
    }

    [Token(Token = "0x601065D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CylinderCamoraIndexAndHammerStateCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601065D token=0x601065D RVA=0x6C2000");
    }
}

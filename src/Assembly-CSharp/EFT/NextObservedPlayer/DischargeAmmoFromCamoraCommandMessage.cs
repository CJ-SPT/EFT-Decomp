// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A0C")]
public class DischargeAmmoFromCamoraCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E82E")]
    [FieldOffset(Offset = "0x10")]
    public bool DischargeAmmo;

    [Token(Token = "0x400E82F")]
    [FieldOffset(Offset = "0x14")]
    public int CamoraIndex;

    [Token(Token = "0x170027C8")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601065E")]
        [Address(RVA = "0xF18ED0", Offset = "0xF178D0", VA = "0x180F18ED0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601065E token=0x601065E RVA=0xF18ED0"); }
    }

    [Token(Token = "0x601065F")]
    [Address(RVA = "0xF18EE0", Offset = "0xF178E0", VA = "0x180F18EE0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601065F token=0x601065F RVA=0xF18EE0");
    }

    [Token(Token = "0x6010660")]
    [Address(RVA = "0xF0F860", Offset = "0xF0E260", VA = "0x180F0F860", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010660 token=0x6010660 RVA=0xF0F860");
    }

    [Token(Token = "0x6010661")]
    [Address(RVA = "0xF0F940", Offset = "0xF0E340", VA = "0x180F0F940", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010661 token=0x6010661 RVA=0xF0F940");
    }

    [Token(Token = "0x6010662")]
    [Address(RVA = "0xF18F20", Offset = "0xF17920", VA = "0x180F18F20", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010662 token=0x6010662 RVA=0xF18F20");
    }

    [Token(Token = "0x6010663")]
    [Address(RVA = "0xF0FA40", Offset = "0xF0E440", VA = "0x180F0FA40", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010663 token=0x6010663 RVA=0xF0FA40");
    }

    [Token(Token = "0x6010664")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DischargeAmmoFromCamoraCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010664 token=0x6010664 RVA=0x6C2000");
    }
}

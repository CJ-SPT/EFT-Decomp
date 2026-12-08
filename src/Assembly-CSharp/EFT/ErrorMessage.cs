// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x200170A")]
public class ErrorMessage : ISerializableMessage
{
    [Token(Token = "0x4008973")]
    [FieldOffset(Offset = "0x10")]
    public int errorCode;

    [Token(Token = "0x600965C")]
    [Address(RVA = "0x24FA830", Offset = "0x24F9230", VA = "0x1824FA830", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600965C token=0x600965C RVA=0x24FA830");
    }

    [Token(Token = "0x600965D")]
    [Address(RVA = "0x24FA890", Offset = "0x24F9290", VA = "0x1824FA890", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600965D token=0x600965D RVA=0x24FA890");
    }

    [Token(Token = "0x600965E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ErrorMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600965E token=0x600965E RVA=0x6C2000");
    }
}

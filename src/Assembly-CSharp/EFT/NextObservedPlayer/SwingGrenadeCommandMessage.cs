// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029F8")]
public sealed class SwingGrenadeCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E807")]
    [FieldOffset(Offset = "0x10")]
    public EGrenadeAttackVariation Variation;

    [Token(Token = "0x400E808")]
    [FieldOffset(Offset = "0x14")]
    public float Speed;

    [Token(Token = "0x170027B4")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60105D2")]
        [Address(RVA = "0xF16970", Offset = "0xF15370", VA = "0x180F16970", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105D2 token=0x60105D2 RVA=0xF16970"); }
    }

    [Token(Token = "0x60105D3")]
    [Address(RVA = "0xF16980", Offset = "0xF15380", VA = "0x180F16980")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105D3 token=0x60105D3 RVA=0xF16980");
    }

    [Token(Token = "0x60105D4")]
    [Address(RVA = "0xF169C0", Offset = "0xF153C0", VA = "0x180F169C0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105D4 token=0x60105D4 RVA=0xF169C0");
    }

    [Token(Token = "0x60105D5")]
    [Address(RVA = "0xF16A60", Offset = "0xF15460", VA = "0x180F16A60", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105D5 token=0x60105D5 RVA=0xF16A60");
    }

    [Token(Token = "0x60105D6")]
    [Address(RVA = "0xF16B00", Offset = "0xF15500", VA = "0x180F16B00", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105D6 token=0x60105D6 RVA=0xF16B00");
    }

    [Token(Token = "0x60105D7")]
    [Address(RVA = "0xF111C0", Offset = "0xF0FBC0", VA = "0x180F111C0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105D7 token=0x60105D7 RVA=0xF111C0");
    }

    [Token(Token = "0x60105D8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SwingGrenadeCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105D8 token=0x60105D8 RVA=0x6C2000");
    }
}

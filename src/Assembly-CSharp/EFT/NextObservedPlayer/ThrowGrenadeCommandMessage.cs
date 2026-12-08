// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029F9")]
public sealed class ThrowGrenadeCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E809")]
    [FieldOffset(Offset = "0x10")]
    public EGrenadeAttackVariation Variation;

    [Token(Token = "0x400E80A")]
    [FieldOffset(Offset = "0x18")]
    public ItemDescriptor Item;

    [Token(Token = "0x400E80B")]
    [FieldOffset(Offset = "0x20")]
    public float Speed;

    [Token(Token = "0x170027B5")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60105D9")]
        [Address(RVA = "0xF16B60", Offset = "0xF15560", VA = "0x180F16B60", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105D9 token=0x60105D9 RVA=0xF16B60"); }
    }

    [Token(Token = "0x60105DA")]
    [Address(RVA = "0xF16B70", Offset = "0xF15570", VA = "0x180F16B70")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105DA token=0x60105DA RVA=0xF16B70");
    }

    [Token(Token = "0x60105DB")]
    [Address(RVA = "0xF16BB0", Offset = "0xF155B0", VA = "0x180F16BB0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105DB token=0x60105DB RVA=0xF16BB0");
    }

    [Token(Token = "0x60105DC")]
    [Address(RVA = "0xF16CA0", Offset = "0xF156A0", VA = "0x180F16CA0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105DC token=0x60105DC RVA=0xF16CA0");
    }

    [Token(Token = "0x60105DD")]
    [Address(RVA = "0xF16DC0", Offset = "0xF157C0", VA = "0x180F16DC0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105DD token=0x60105DD RVA=0xF16DC0");
    }

    [Token(Token = "0x60105DE")]
    [Address(RVA = "0xF16E90", Offset = "0xF15890", VA = "0x180F16E90", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105DE token=0x60105DE RVA=0xF16E90");
    }

    [Token(Token = "0x60105DF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ThrowGrenadeCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105DF token=0x60105DF RVA=0x6C2000");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029F0")]
public sealed class SpectatorHealthEffectDisplayCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7EF")]
    [FieldOffset(Offset = "0x10")]
    public bool Clear;

    [Token(Token = "0x400E7F0")]
    [FieldOffset(Offset = "0x14")]
    public EffectOnPlayerStatusCommandMessage.EHealthEffectType EffectType;

    [Token(Token = "0x400E7F1")]
    [FieldOffset(Offset = "0x18")]
    public int Count;

    [Token(Token = "0x170027AD")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60105A6")]
        [Address(RVA = "0xF15C10", Offset = "0xF14610", VA = "0x180F15C10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105A6 token=0x60105A6 RVA=0xF15C10"); }
    }

    [Token(Token = "0x60105A7")]
    [Address(RVA = "0xF15C20", Offset = "0xF14620", VA = "0x180F15C20")]
    public static SpectatorHealthEffectDisplayCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105A7 token=0x60105A7 RVA=0xF15C20");
    }

    [Token(Token = "0x60105A8")]
    [Address(RVA = "0xF15C60", Offset = "0xF14660", VA = "0x180F15C60", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105A8 token=0x60105A8 RVA=0xF15C60");
    }

    [Token(Token = "0x60105A9")]
    [Address(RVA = "0xF15CC0", Offset = "0xF146C0", VA = "0x180F15CC0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105A9 token=0x60105A9 RVA=0xF15CC0");
    }

    [Token(Token = "0x60105AA")]
    [Address(RVA = "0xF15DC0", Offset = "0xF147C0", VA = "0x180F15DC0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105AA token=0x60105AA RVA=0xF15DC0");
    }

    [Token(Token = "0x60105AB")]
    [Address(RVA = "0xF15E90", Offset = "0xF14890", VA = "0x180F15E90", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105AB token=0x60105AB RVA=0xF15E90");
    }

    [Token(Token = "0x60105AC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SpectatorHealthEffectDisplayCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105AC token=0x60105AC RVA=0x6C2000");
    }
}

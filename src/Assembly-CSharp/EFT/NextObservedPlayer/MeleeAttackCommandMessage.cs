// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A18")]
public class MeleeAttackCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E85C")]
    [FieldOffset(Offset = "0x10")]
    public bool Fire;

    [Token(Token = "0x400E85D")]
    [FieldOffset(Offset = "0x11")]
    public bool AltFire;

    [Token(Token = "0x400E85E")]
    [FieldOffset(Offset = "0x12")]
    public bool QuickFire;

    [Token(Token = "0x400E85F")]
    [FieldOffset(Offset = "0x14")]
    public float MeleeAttackSpeed;

    [Token(Token = "0x400E860")]
    [FieldOffset(Offset = "0x18")]
    public Action ActionOnFireBullet;

    [Token(Token = "0x400E861")]
    [FieldOffset(Offset = "0x20")]
    public Action ActionOnFireEnd;

    [Token(Token = "0x170027D4")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60106B2")]
        [Address(RVA = "0xF1BA80", Offset = "0xF1A480", VA = "0x180F1BA80", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106B2 token=0x60106B2 RVA=0xF1BA80"); }
    }

    [Token(Token = "0x60106B3")]
    [Address(RVA = "0xF1BA90", Offset = "0xF1A490", VA = "0x180F1BA90")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106B3 token=0x60106B3 RVA=0xF1BA90");
    }

    [Token(Token = "0x60106B4")]
    [Address(RVA = "0xF1BAD0", Offset = "0xF1A4D0", VA = "0x180F1BAD0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106B4 token=0x60106B4 RVA=0xF1BAD0");
    }

    [Token(Token = "0x60106B5")]
    [Address(RVA = "0xF1BC70", Offset = "0xF1A670", VA = "0x180F1BC70", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106B5 token=0x60106B5 RVA=0xF1BC70");
    }

    [Token(Token = "0x60106B6")]
    [Address(RVA = "0xF1BD80", Offset = "0xF1A780", VA = "0x180F1BD80", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106B6 token=0x60106B6 RVA=0xF1BD80");
    }

    [Token(Token = "0x60106B7")]
    [Address(RVA = "0xF1BDF0", Offset = "0xF1A7F0", VA = "0x180F1BDF0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106B7 token=0x60106B7 RVA=0xF1BDF0");
    }

    [Token(Token = "0x60106B8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MeleeAttackCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106B8 token=0x60106B8 RVA=0x6C2000");
    }
}

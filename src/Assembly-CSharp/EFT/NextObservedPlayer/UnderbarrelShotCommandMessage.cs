// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029FF")]
public sealed class UnderbarrelShotCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E81A")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 ShotPosition;

    [Token(Token = "0x400E81B")]
    [FieldOffset(Offset = "0x1C")]
    public Vector3 ShotDirection;

    [Token(Token = "0x400E81C")]
    [FieldOffset(Offset = "0x28")]
    public MongoID AmmoTemplate;

    [Token(Token = "0x170027BB")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010603")]
        [Address(RVA = "0xF17D30", Offset = "0xF16730", VA = "0x180F17D30", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010603 token=0x6010603 RVA=0xF17D30"); }
    }

    [Token(Token = "0x6010604")]
    [Address(RVA = "0xF17D40", Offset = "0xF16740", VA = "0x180F17D40")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010604 token=0x6010604 RVA=0xF17D40");
    }

    [Token(Token = "0x6010605")]
    [Address(RVA = "0xF0E9C0", Offset = "0xF0D3C0", VA = "0x180F0E9C0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010605 token=0x6010605 RVA=0xF0E9C0");
    }

    [Token(Token = "0x6010606")]
    [Address(RVA = "0xF0EBC0", Offset = "0xF0D5C0", VA = "0x180F0EBC0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010606 token=0x6010606 RVA=0xF0EBC0");
    }

    [Token(Token = "0x6010607")]
    [Address(RVA = "0xF17D80", Offset = "0xF16780", VA = "0x180F17D80", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010607 token=0x6010607 RVA=0xF17D80");
    }

    [Token(Token = "0x6010608")]
    [Address(RVA = "0xF0EE10", Offset = "0xF0D810", VA = "0x180F0EE10", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010608 token=0x6010608 RVA=0xF0EE10");
    }

    [Token(Token = "0x6010609")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public UnderbarrelShotCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010609 token=0x6010609 RVA=0x6C2000");
    }
}

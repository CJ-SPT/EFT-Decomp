// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029E0")]
public sealed class RocketLauncherShotCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7AB")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 ShotPosition;

    [Token(Token = "0x400E7AC")]
    [FieldOffset(Offset = "0x1C")]
    public Vector3 ShotDirection;

    [Token(Token = "0x400E7AD")]
    [FieldOffset(Offset = "0x28")]
    public MongoID AmmoTemplate;

    [Token(Token = "0x1700279C")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010540")]
        [Address(RVA = "0xF117B0", Offset = "0xF101B0", VA = "0x180F117B0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010540 token=0x6010540 RVA=0xF117B0"); }
    }

    [Token(Token = "0x6010541")]
    [Address(RVA = "0xF117C0", Offset = "0xF101C0", VA = "0x180F117C0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010541 token=0x6010541 RVA=0xF117C0");
    }

    [Token(Token = "0x6010542")]
    [Address(RVA = "0xF0E9C0", Offset = "0xF0D3C0", VA = "0x180F0E9C0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010542 token=0x6010542 RVA=0xF0E9C0");
    }

    [Token(Token = "0x6010543")]
    [Address(RVA = "0xF0EBC0", Offset = "0xF0D5C0", VA = "0x180F0EBC0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010543 token=0x6010543 RVA=0xF0EBC0");
    }

    [Token(Token = "0x6010544")]
    [Address(RVA = "0xF11800", Offset = "0xF10200", VA = "0x180F11800", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010544 token=0x6010544 RVA=0xF11800");
    }

    [Token(Token = "0x6010545")]
    [Address(RVA = "0xF0EE10", Offset = "0xF0D810", VA = "0x180F0EE10", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010545 token=0x6010545 RVA=0xF0EE10");
    }

    [Token(Token = "0x6010546")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RocketLauncherShotCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010546 token=0x6010546 RVA=0x6C2000");
    }
}

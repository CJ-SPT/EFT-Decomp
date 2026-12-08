// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029FC")]
public sealed class ThrowPatronAsLootCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E811")]
    [FieldOffset(Offset = "0x10")]
    public ItemDescriptor Item;

    [Token(Token = "0x400E812")]
    [FieldOffset(Offset = "0x18")]
    public Vector3 Position;

    [Token(Token = "0x400E813")]
    [FieldOffset(Offset = "0x24")]
    public Quaternion Rotation;

    [Token(Token = "0x400E814")]
    [FieldOffset(Offset = "0x34")]
    public Vector3 Velocity;

    [Token(Token = "0x400E815")]
    [FieldOffset(Offset = "0x40")]
    public Vector3 AngularVelocity;

    [Token(Token = "0x170027B8")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60105EE")]
        [Address(RVA = "0xF17450", Offset = "0xF15E50", VA = "0x180F17450", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105EE token=0x60105EE RVA=0xF17450"); }
    }

    [Token(Token = "0x60105EF")]
    [Address(RVA = "0xF17460", Offset = "0xF15E60", VA = "0x180F17460")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105EF token=0x60105EF RVA=0xF17460");
    }

    [Token(Token = "0x60105F0")]
    [Address(RVA = "0xF174A0", Offset = "0xF15EA0", VA = "0x180F174A0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105F0 token=0x60105F0 RVA=0xF174A0");
    }

    [Token(Token = "0x60105F1")]
    [Address(RVA = "0xF176C0", Offset = "0xF160C0", VA = "0x180F176C0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105F1 token=0x60105F1 RVA=0xF176C0");
    }

    [Token(Token = "0x60105F2")]
    [Address(RVA = "0xF17890", Offset = "0xF16290", VA = "0x180F17890", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105F2 token=0x60105F2 RVA=0xF17890");
    }

    [Token(Token = "0x60105F3")]
    [Address(RVA = "0xF17990", Offset = "0xF16390", VA = "0x180F17990", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105F3 token=0x60105F3 RVA=0xF17990");
    }

    [Token(Token = "0x60105F4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ThrowPatronAsLootCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105F4 token=0x60105F4 RVA=0x6C2000");
    }
}

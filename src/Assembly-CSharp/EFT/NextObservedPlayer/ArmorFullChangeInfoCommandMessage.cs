// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029C1")]
public sealed class ArmorFullChangeInfoCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E72C")]
    [FieldOffset(Offset = "0x10")]
    public bool Added;

    [Token(Token = "0x400E72D")]
    [FieldOffset(Offset = "0x12")]
    public EArmorPlateCollider ArmorPlateColliderMask;

    [Token(Token = "0x400E72E")]
    [FieldOffset(Offset = "0x18")]
    public IEnumerable<ObservedPlayerArmorInfo> ArmorInfos;

    [Token(Token = "0x400E72F")]
    [FieldOffset(Offset = "0x20")]
    public IEnumerable<MongoID> RemoveItemIDs;

    [Token(Token = "0x17002778")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010466")]
        [Address(RVA = "0xF09150", Offset = "0xF07B50", VA = "0x180F09150", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010466 token=0x6010466 RVA=0xF09150"); }
    }

    [Token(Token = "0x6010465")]
    [Address(RVA = "0xF09110", Offset = "0xF07B10", VA = "0x180F09110")]
    public static ArmorFullChangeInfoCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010465 token=0x6010465 RVA=0xF09110");
    }

    [Token(Token = "0x6010467")]
    [Address(RVA = "0xF09160", Offset = "0xF07B60", VA = "0x180F09160", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010467 token=0x6010467 RVA=0xF09160");
    }

    [Token(Token = "0x6010468")]
    [Address(RVA = "0xF09C10", Offset = "0xF08610", VA = "0x180F09C10", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010468 token=0x6010468 RVA=0xF09C10");
    }

    [Token(Token = "0x6010469")]
    [Address(RVA = "0xF0A490", Offset = "0xF08E90", VA = "0x180F0A490", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010469 token=0x6010469 RVA=0xF0A490");
    }

    [Token(Token = "0x601046A")]
    [Address(RVA = "0xF0A5B0", Offset = "0xF08FB0", VA = "0x180F0A5B0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601046A token=0x601046A RVA=0xF0A5B0");
    }

    [Token(Token = "0x601046B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ArmorFullChangeInfoCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601046B token=0x601046B RVA=0x6C2000");
    }
}

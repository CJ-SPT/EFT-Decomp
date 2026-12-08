// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A1E")]
public sealed class ReloadInternalMagWithOpenBoltMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E887")]
    [FieldOffset(Offset = "0x10")]
    public MongoID? AmmoToLoadTemplate;

    [Token(Token = "0x400E888")]
    [FieldOffset(Offset = "0x30")]
    public bool InInventory;

    [Token(Token = "0x400E889")]
    [FieldOffset(Offset = "0x31")]
    public bool MagInWeapon;

    [Token(Token = "0x400E88A")]
    [FieldOffset(Offset = "0x32")]
    public bool IsExternalMag;

    [Token(Token = "0x400E88B")]
    [FieldOffset(Offset = "0x34")]
    public int AmmoPackCount;

    [Token(Token = "0x400E88C")]
    [FieldOffset(Offset = "0x38")]
    public int MagFreeSpace;

    [Token(Token = "0x400E88D")]
    [FieldOffset(Offset = "0x3C")]
    public bool InMisfireMalfunction;

    [Token(Token = "0x400E88E")]
    [FieldOffset(Offset = "0x3D")]
    public bool HasAmmoInChamber;

    [Token(Token = "0x170027DA")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60106DC")]
        [Address(RVA = "0xF1E490", Offset = "0xF1CE90", VA = "0x180F1E490", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106DC token=0x60106DC RVA=0xF1E490"); }
    }

    [Token(Token = "0x60106DD")]
    [Address(RVA = "0xF1E4A0", Offset = "0xF1CEA0", VA = "0x180F1E4A0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106DD token=0x60106DD RVA=0xF1E4A0");
    }

    [Token(Token = "0x60106DE")]
    [Address(RVA = "0xF1E4E0", Offset = "0xF1CEE0", VA = "0x180F1E4E0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106DE token=0x60106DE RVA=0xF1E4E0");
    }

    [Token(Token = "0x60106DF")]
    [Address(RVA = "0xF1E7A0", Offset = "0xF1D1A0", VA = "0x180F1E7A0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106DF token=0x60106DF RVA=0xF1E7A0");
    }

    [Token(Token = "0x60106E0")]
    [Address(RVA = "0xF1E9B0", Offset = "0xF1D3B0", VA = "0x180F1E9B0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106E0 token=0x60106E0 RVA=0xF1E9B0");
    }

    [Token(Token = "0x60106E1")]
    [Address(RVA = "0xF1EA90", Offset = "0xF1D490", VA = "0x180F1EA90", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106E1 token=0x60106E1 RVA=0xF1EA90");
    }

    [Token(Token = "0x60106E2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ReloadInternalMagWithOpenBoltMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106E2 token=0x60106E2 RVA=0x6C2000");
    }
}

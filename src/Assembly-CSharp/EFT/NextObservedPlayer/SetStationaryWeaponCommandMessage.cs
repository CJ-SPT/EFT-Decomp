// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029E5")]
public sealed class SetStationaryWeaponCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7C6")]
    [FieldOffset(Offset = "0x10")]
    public string StationaryWeaponId;

    [Token(Token = "0x400E7C7")]
    [FieldOffset(Offset = "0x18")]
    public StationaryWeaponPacket.EStationaryCommand StationaryCommand;

    [Token(Token = "0x400E7C8")]
    [FieldOffset(Offset = "0x1C")]
    public int AmmoInMagCount;

    [Token(Token = "0x400E7C9")]
    [FieldOffset(Offset = "0x20")]
    public string MagazineSlotModeID;

    [Token(Token = "0x400E7CA")]
    [FieldOffset(Offset = "0x28")]
    public ItemDescriptor Magazine;

    [Token(Token = "0x400E7CB")]
    [FieldOffset(Offset = "0x30")]
    public string ChamberSlotModeID;

    [Token(Token = "0x400E7CC")]
    [FieldOffset(Offset = "0x38")]
    [CanBeNull]
    public ItemDescriptor ChamberAmmo;

    [Token(Token = "0x170027A1")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010564")]
        [Address(RVA = "0xF12C70", Offset = "0xF11670", VA = "0x180F12C70", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010564 token=0x6010564 RVA=0xF12C70"); }
    }

    [Token(Token = "0x6010565")]
    [Address(RVA = "0xF12C80", Offset = "0xF11680", VA = "0x180F12C80")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010565 token=0x6010565 RVA=0xF12C80");
    }

    [Token(Token = "0x6010566")]
    [Address(RVA = "0xF12CC0", Offset = "0xF116C0", VA = "0x180F12CC0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010566 token=0x6010566 RVA=0xF12CC0");
    }

    [Token(Token = "0x6010567")]
    [Address(RVA = "0xF12E00", Offset = "0xF11800", VA = "0x180F12E00", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010567 token=0x6010567 RVA=0xF12E00");
    }

    [Token(Token = "0x6010568")]
    [Address(RVA = "0xF130C0", Offset = "0xF11AC0", VA = "0x180F130C0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010568 token=0x6010568 RVA=0xF130C0");
    }

    [Token(Token = "0x6010569")]
    [Address(RVA = "0xF13350", Offset = "0xF11D50", VA = "0x180F13350", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010569 token=0x6010569 RVA=0xF13350");
    }

    [Token(Token = "0x601056A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SetStationaryWeaponCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601056A token=0x601056A RVA=0x6C2000");
    }
}

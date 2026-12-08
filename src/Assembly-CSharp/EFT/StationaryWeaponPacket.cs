// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B2B")]
public struct StationaryWeaponPacket
{
    [Token(Token = "0x2001B2C")]
    public enum EStationaryCommand : byte
    {
        [Token(Token = "0x4009E74")]
        Occupy,

        [Token(Token = "0x4009E75")]
        Leave,

        [Token(Token = "0x4009E76")]
        Denied,
    }

    [Token(Token = "0x4009E6E")]
    [FieldOffset(Offset = "0x0")]
    public bool HasInteraction;

    [Token(Token = "0x4009E6F")]
    [FieldOffset(Offset = "0x8")]
    public string Id;

    [Token(Token = "0x4009E70")]
    [FieldOffset(Offset = "0x10")]
    public EStationaryCommand StationaryCommand;

    [Token(Token = "0x4009E71")]
    [FieldOffset(Offset = "0x11")]
    public bool FinalizeObserverCrutch;

    [Token(Token = "0x4009E72")]
    [FieldOffset(Offset = "0x12")]
    public bool IsStationaryFinal;

    [Token(Token = "0x600B227")]
    [Address(RVA = "0x82A730", Offset = "0x829130", VA = "0x18082A730")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B227 token=0x600B227 RVA=0x82A730");
    }

    [Token(Token = "0x600B228")]
    [Address(RVA = "0x82A810", Offset = "0x829210", VA = "0x18082A810")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B228 token=0x600B228 RVA=0x82A810");
    }

    [Token(Token = "0x600B229")]
    [Address(RVA = "0x82A950", Offset = "0x829350", VA = "0x18082A950")]
    public bool Equals(StationaryWeaponPacket other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B229 token=0x600B229 RVA=0x82A950");
    }

    [Token(Token = "0x600B22A")]
    [Address(RVA = "0x82A9E0", Offset = "0x8293E0", VA = "0x18082A9E0", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B22A token=0x600B22A RVA=0x82A9E0");
    }

    [Token(Token = "0x600B22B")]
    [Address(RVA = "0x82AAC0", Offset = "0x8294C0", VA = "0x18082AAC0", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B22B token=0x600B22B RVA=0x82AAC0");
    }

    [Token(Token = "0x600B22C")]
    [Address(RVA = "0x82AB30", Offset = "0x829530", VA = "0x18082AB30")]
    public static bool operator ==(StationaryWeaponPacket left, StationaryWeaponPacket right)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B22C token=0x600B22C RVA=0x82AB30");
    }

    [Token(Token = "0x600B22D")]
    [Address(RVA = "0x82ABC0", Offset = "0x8295C0", VA = "0x18082ABC0")]
    public static bool operator !=(StationaryWeaponPacket left, StationaryWeaponPacket right)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B22D token=0x600B22D RVA=0x82ABC0");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001744")]
public struct ArtilleryProjectileSyncPacket
{
    [Token(Token = "0x4008B16")]
    [FieldOffset(Offset = "0x0")]
    public int id;

    [Token(Token = "0x4008B17")]
    [FieldOffset(Offset = "0x4")]
    public Vector3 position;

    [Token(Token = "0x4008B18")]
    [FieldOffset(Offset = "0x10")]
    public bool explosion;

    [Token(Token = "0x60097E8")]
    [Address(RVA = "0x251C320", Offset = "0x251AD20", VA = "0x18251C320")]
    public void Serialize(IBitWriterStream writer, ArtilleryProjectileSyncPacket previousPacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097E8 token=0x60097E8 RVA=0x251C320");
    }

    [Token(Token = "0x60097E9")]
    [Address(RVA = "0x251C350", Offset = "0x251AD50", VA = "0x18251C350")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097E9 token=0x60097E9 RVA=0x251C350");
    }

    [Token(Token = "0x60097EA")]
    [Address(RVA = "0x251C380", Offset = "0x251AD80", VA = "0x18251C380")]
    public void Serialize(IBitWriterStream writer, bool hasPreviousPacket, ArtilleryProjectileSyncPacket previousPacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097EA token=0x60097EA RVA=0x251C380");
    }

    [Token(Token = "0x60097EB")]
    [Address(RVA = "0x251C4B0", Offset = "0x251AEB0", VA = "0x18251C4B0")]
    public void Deserialize(IBitReaderStream reader, ArtilleryProjectileSyncPacket previousPacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097EB token=0x60097EB RVA=0x251C4B0");
    }

    [Token(Token = "0x60097EC")]
    [Address(RVA = "0x251C4B0", Offset = "0x251AEB0", VA = "0x18251C4B0")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097EC token=0x60097EC RVA=0x251C4B0");
    }

    [Token(Token = "0x60097ED")]
    [Address(RVA = "0x251C4B0", Offset = "0x251AEB0", VA = "0x18251C4B0")]
    private void Deserialize(IBitReaderStream reader, bool hasPreviousPacket, ArtilleryProjectileSyncPacket previousPacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097ED token=0x60097ED RVA=0x251C4B0");
    }
}

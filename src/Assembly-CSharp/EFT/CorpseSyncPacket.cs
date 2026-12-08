// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001743")]
public struct CorpseSyncPacket
{
    [Token(Token = "0x4008B0F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly QuaternionQuantizer _rotationQuantizer;

    [Token(Token = "0x4008B10")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Vector3Quantizer _relativePositionQuantizer;

    [Token(Token = "0x4008B11")]
    [FieldOffset(Offset = "0x0")]
    public int Id;

    [Token(Token = "0x4008B12")]
    [FieldOffset(Offset = "0x4")]
    public Vector3 Position;

    [Token(Token = "0x4008B13")]
    [FieldOffset(Offset = "0x10")]
    public bool Done;

    [Token(Token = "0x4008B14")]
    [FieldOffset(Offset = "0x14")]
    public CorpseTransformSyncs TransformSyncs;

    [Token(Token = "0x4008B15")]
    [FieldOffset(Offset = "0x164")]
    public bool IsNotValidPosition;

    [Token(Token = "0x60097E5")]
    [Address(RVA = "0x251BC60", Offset = "0x251A660", VA = "0x18251BC60")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097E5 token=0x60097E5 RVA=0x251BC60");
    }

    [Token(Token = "0x60097E6")]
    [Address(RVA = "0x251BF70", Offset = "0x251A970", VA = "0x18251BF70")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097E6 token=0x60097E6 RVA=0x251BF70");
    }

    [Token(Token = "0x60097E7")]
    [Address(RVA = "0x251C160", Offset = "0x251AB60", VA = "0x18251C160")]
    static CorpseSyncPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097E7 token=0x60097E7 RVA=0x251C160");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001745")]
public struct GrenadeSyncPacket
{
    [Token(Token = "0x4008B19")]
    [FieldOffset(Offset = "0x0")]
    public int Id;

    [Token(Token = "0x4008B1A")]
    [FieldOffset(Offset = "0x4")]
    public Vector3 Position;

    [Token(Token = "0x4008B1B")]
    [FieldOffset(Offset = "0x10")]
    public Quaternion Rotation;

    [Token(Token = "0x4008B1C")]
    [FieldOffset(Offset = "0x20")]
    public Vector3 Velocity;

    [Token(Token = "0x4008B1D")]
    [FieldOffset(Offset = "0x2C")]
    public Vector3 AngularVelocity;

    [Token(Token = "0x4008B1E")]
    [FieldOffset(Offset = "0x38")]
    public byte CollisionNumber;

    [Token(Token = "0x4008B1F")]
    [FieldOffset(Offset = "0x39")]
    public bool Done;

    [Token(Token = "0x4008B20")]
    [FieldOffset(Offset = "0x3A")]
    public bool IsNew;

    [Token(Token = "0x4008B21")]
    [FieldOffset(Offset = "0x40")]
    public string ItemId;

    [Token(Token = "0x4008B22")]
    [FieldOffset(Offset = "0x48")]
    public string TemplateId;

    [Token(Token = "0x4008B23")]
    [FieldOffset(Offset = "0x50")]
    public int PlayerRaidId;

    [Token(Token = "0x4008B24")]
    [FieldOffset(Offset = "0x0")]
    private static readonly QuaternionQuantizer _rotationQuantizer;

    [Token(Token = "0x4008B25")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Vector3Quantizer _velocityQuantizer;

    [Token(Token = "0x4008B26")]
    [FieldOffset(Offset = "0x10")]
    private static readonly Vector3Quantizer _angularVelocityQuantizer;

    [Token(Token = "0x60097EE")]
    [Address(RVA = "0x251C550", Offset = "0x251AF50", VA = "0x18251C550")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097EE token=0x60097EE RVA=0x251C550");
    }

    [Token(Token = "0x60097EF")]
    [Address(RVA = "0x251C940", Offset = "0x251B340", VA = "0x18251C940")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097EF token=0x60097EF RVA=0x251C940");
    }

    [Token(Token = "0x60097F0")]
    [Address(RVA = "0x251CC50", Offset = "0x251B650", VA = "0x18251CC50")]
    static GrenadeSyncPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097F0 token=0x60097F0 RVA=0x251CC50");
    }
}

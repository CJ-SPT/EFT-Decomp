// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001741")]
public struct LootSyncPacket
{
    [Token(Token = "0x4008AF9")]
    [FieldOffset(Offset = "0x0")]
    public int Id;

    [Token(Token = "0x4008AFA")]
    [FieldOffset(Offset = "0x4")]
    public Vector3 Position;

    [Token(Token = "0x4008AFB")]
    [FieldOffset(Offset = "0x10")]
    public Quaternion Rotation;

    [Token(Token = "0x4008AFC")]
    [FieldOffset(Offset = "0x20")]
    public Vector3 Velocity;

    [Token(Token = "0x4008AFD")]
    [FieldOffset(Offset = "0x2C")]
    public Vector3 AngularVelocity;

    [Token(Token = "0x4008AFE")]
    [FieldOffset(Offset = "0x38")]
    public bool Done;

    [Token(Token = "0x4008AFF")]
    [FieldOffset(Offset = "0x0")]
    private static readonly QuaternionQuantizer _rotationQuantizer;

    [Token(Token = "0x4008B00")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Vector3Quantizer _velocityQuantizer;

    [Token(Token = "0x4008B01")]
    [FieldOffset(Offset = "0x10")]
    private static readonly Vector3Quantizer _angularVelocityQuantizer;

    [Token(Token = "0x60097DF")]
    [Address(RVA = "0x251AD80", Offset = "0x2519780", VA = "0x18251AD80")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097DF token=0x60097DF RVA=0x251AD80");
    }

    [Token(Token = "0x60097E0")]
    [Address(RVA = "0x251B0F0", Offset = "0x2519AF0", VA = "0x18251B0F0")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097E0 token=0x60097E0 RVA=0x251B0F0");
    }

    [Token(Token = "0x60097E1")]
    [Address(RVA = "0x251B280", Offset = "0x2519C80", VA = "0x18251B280")]
    static LootSyncPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097E1 token=0x60097E1 RVA=0x251B280");
    }
}

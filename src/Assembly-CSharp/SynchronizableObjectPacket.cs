// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using EFT.SynchronizableObjects;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000997")]
public struct SynchronizableObjectPacket
{
    [Token(Token = "0x2000998")]
    public struct Data
    {
        [Token(Token = "0x4003832")]
        [FieldOffset(Offset = "0x0")]
        public AirplaneDataPacket AirplaneDataPacket;

        [Token(Token = "0x4003833")]
        [FieldOffset(Offset = "0x4")]
        public AirdropDataPacket AirdropDataPacket;

        [Token(Token = "0x4003834")]
        [FieldOffset(Offset = "0x14")]
        public DevelopDataPacket DevelopDataPacket;

        [Token(Token = "0x4003835")]
        [FieldOffset(Offset = "0x20")]
        public TripwireDataPacket TripwireDataPacket;
    }

    [Token(Token = "0x4003828")]
    [FieldOffset(Offset = "0x0")]
    public bool Develop;

    [Token(Token = "0x4003829")]
    [FieldOffset(Offset = "0x4")]
    public int ObjectId;

    [Token(Token = "0x400382A")]
    [FieldOffset(Offset = "0x8")]
    public Vector3 Position;

    [Token(Token = "0x400382B")]
    [FieldOffset(Offset = "0x14")]
    public Vector3 Rotation;

    [Token(Token = "0x400382C")]
    [FieldOffset(Offset = "0x20")]
    public SynchronizableObjectType ObjectType;

    [Token(Token = "0x400382D")]
    [FieldOffset(Offset = "0x24")]
    public bool Outdated;

    [Token(Token = "0x400382E")]
    [FieldOffset(Offset = "0x25")]
    public bool IsStatic;

    [Token(Token = "0x400382F")]
    [FieldOffset(Offset = "0x26")]
    public bool IsActive;

    [Token(Token = "0x4003830")]
    [FieldOffset(Offset = "0x28")]
    public Data PacketData;

    [Token(Token = "0x4003831")]
    [FieldOffset(Offset = "0x0")]
    private static readonly QuaternionQuantizer RotationQuantizer;

    [Token(Token = "0x600451A")]
    [Address(RVA = "0x1D94500", Offset = "0x1D92F00", VA = "0x181D94500")]
    static SynchronizableObjectPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600451A token=0x600451A RVA=0x1D94500");
    }
}

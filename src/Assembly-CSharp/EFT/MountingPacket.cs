// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B2E")]
public struct MountingPacket
{
    [Token(Token = "0x2001B2F")]
    public enum EMountingCommand : byte
    {
        [Token(Token = "0x4009E82")]
        Enter,

        [Token(Token = "0x4009E83")]
        Exit,

        [Token(Token = "0x4009E84")]
        Update,

        [Token(Token = "0x4009E85")]
        StartLeaving,
    }

    [Token(Token = "0x4009E7A")]
    [FieldOffset(Offset = "0x0")]
    public bool HasCriticalData;

    [Token(Token = "0x4009E7B")]
    [FieldOffset(Offset = "0x1")]
    public bool IsMounted;

    [Token(Token = "0x4009E7C")]
    [FieldOffset(Offset = "0x4")]
    public Vector3 MountingPoint;

    [Token(Token = "0x4009E7D")]
    [FieldOffset(Offset = "0x10")]
    public float CurrentMountingPointVerticalOffset;

    [Token(Token = "0x4009E7E")]
    [FieldOffset(Offset = "0x14")]
    public short MountingDirection;

    [Token(Token = "0x4009E7F")]
    [FieldOffset(Offset = "0x16")]
    public EMountingCommand MountingCommand;

    [Token(Token = "0x4009E80")]
    [FieldOffset(Offset = "0x18")]
    public float TransitionTime;

    [Token(Token = "0x600B233")]
    [Address(RVA = "0x82B030", Offset = "0x829A30", VA = "0x18082B030")]
    public bool Equals(MountingPacket other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B233 token=0x600B233 RVA=0x82B030");
    }

    [Token(Token = "0x600B234")]
    [Address(RVA = "0x82B370", Offset = "0x829D70", VA = "0x18082B370", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B234 token=0x600B234 RVA=0x82B370");
    }

    [Token(Token = "0x600B235")]
    [Address(RVA = "0x82B420", Offset = "0x829E20", VA = "0x18082B420", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B235 token=0x600B235 RVA=0x82B420");
    }

    [Token(Token = "0x600B236")]
    [Address(RVA = "0x82B520", Offset = "0x829F20", VA = "0x18082B520")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B236 token=0x600B236 RVA=0x82B520");
    }

    [Token(Token = "0x600B237")]
    [Address(RVA = "0x82B6B0", Offset = "0x82A0B0", VA = "0x18082B6B0")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B237 token=0x600B237 RVA=0x82B6B0");
    }
}

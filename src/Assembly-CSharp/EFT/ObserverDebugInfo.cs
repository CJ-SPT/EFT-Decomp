// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B40")]
public struct ObserverDebugInfo
{
    [Token(Token = "0x4009EB9")]
    [FieldOffset(Offset = "0x0")]
    public bool HasData;

    [Token(Token = "0x4009EBA")]
    [FieldOffset(Offset = "0x4")]
    public int ProfileId;

    [Token(Token = "0x4009EBB")]
    [FieldOffset(Offset = "0x8")]
    public float TimeStamp;

    [Token(Token = "0x4009EBC")]
    [FieldOffset(Offset = "0xC")]
    public ObserverMovementFrameInfo PrevFrame;

    [Token(Token = "0x4009EBD")]
    [FieldOffset(Offset = "0x20")]
    public ObserverMovementFrameInfo CurrentFrame;

    [Token(Token = "0x4009EBE")]
    [FieldOffset(Offset = "0x34")]
    public Vector3 InterpolatedPosition;

    [Token(Token = "0x4009EBF")]
    [FieldOffset(Offset = "0x40")]
    public Vector3 InterpolatedStomachPosition;

    [Token(Token = "0x4009EC0")]
    [FieldOffset(Offset = "0x4C")]
    public Vector3 InterpolatedHeadPosition;

    [Token(Token = "0x4009EC1")]
    [FieldOffset(Offset = "0x58")]
    public float Layer0NT;

    [Token(Token = "0x600B273")]
    [Address(RVA = "0x82F600", Offset = "0x82E000", VA = "0x18082F600", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B273 token=0x600B273 RVA=0x82F600");
    }

    [Token(Token = "0x600B274")]
    [Address(RVA = "0x82F940", Offset = "0x82E340", VA = "0x18082F940")]
    public static void Serialize(ObserverDebugInfo info, IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B274 token=0x600B274 RVA=0x82F940");
    }

    [Token(Token = "0x600B275")]
    [Address(RVA = "0x82FCA0", Offset = "0x82E6A0", VA = "0x18082FCA0")]
    public static ObserverDebugInfo Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B275 token=0x600B275 RVA=0x82FCA0");
    }
}

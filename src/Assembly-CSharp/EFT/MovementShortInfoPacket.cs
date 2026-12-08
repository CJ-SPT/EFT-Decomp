// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B25")]
public struct MovementShortInfoPacket : Snapshot
{
    [Token(Token = "0x4009E4E")]
    [FieldOffset(Offset = "0x0")]
    public byte Iteration;

    [Token(Token = "0x4009E4F")]
    [FieldOffset(Offset = "0x4")]
    public float LastServerTime;

    [Token(Token = "0x4009E50")]
    [FieldOffset(Offset = "0x8")]
    public float ClientTime;

    [Token(Token = "0x4009E51")]
    [FieldOffset(Offset = "0xC")]
    public Vector3 TransformPosition;

    [Token(Token = "0x4009E52")]
    [FieldOffset(Offset = "0x18")]
    public Vector2 Rotation;

    [Token(Token = "0x4009E53")]
    [FieldOffset(Offset = "0x20")]
    public Vector2 MovementDirection;

    [Token(Token = "0x4009E54")]
    [FieldOffset(Offset = "0x28")]
    public EPlayerState State;

    [Token(Token = "0x4009E55")]
    private const float ROTATION_VERTICAL_MIN = -90f;

    [Token(Token = "0x4009E56")]
    private const float ROTATION_VERTICAL_MAX = 90f;

    [Token(Token = "0x4009E57")]
    private const float MOVEMENT_DIRECTION_MIN = -1f;

    [Token(Token = "0x4009E58")]
    private const float MOVEMENT_DIRECTION_MAX = 1f;

    [Token(Token = "0x4009E59")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private double remoteTime__BackingField;

    [Token(Token = "0x4009E5A")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private double localTime__BackingField;

    [Token(Token = "0x17001ABE")]
    public double remoteTime
    {
        [Token(Token = "0x600B20A")]
        [Address(RVA = "0x829800", Offset = "0x828200", VA = "0x180829800", Slot = "4")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B20A token=0x600B20A RVA=0x829800"); }
        [Token(Token = "0x600B20B")]
        [Address(RVA = "0x829810", Offset = "0x828210", VA = "0x180829810", Slot = "5")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B20B token=0x600B20B RVA=0x829810"); }
    }

    [Token(Token = "0x17001ABF")]
    public double localTime
    {
        [Token(Token = "0x600B20C")]
        [Address(RVA = "0x829820", Offset = "0x828220", VA = "0x180829820", Slot = "6")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B20C token=0x600B20C RVA=0x829820"); }
        [Token(Token = "0x600B20D")]
        [Address(RVA = "0x829830", Offset = "0x828230", VA = "0x180829830", Slot = "7")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B20D token=0x600B20D RVA=0x829830"); }
    }

    [Token(Token = "0x600B204")]
    [Address(RVA = "0x8291B0", Offset = "0x827BB0", VA = "0x1808291B0")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B204 token=0x600B204 RVA=0x8291B0");
    }

    [Token(Token = "0x600B205")]
    [Address(RVA = "0x829370", Offset = "0x827D70", VA = "0x180829370")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B205 token=0x600B205 RVA=0x829370");
    }

    [Token(Token = "0x600B206")]
    [Address(RVA = "0x8294C0", Offset = "0x827EC0", VA = "0x1808294C0")]
    private void RotationSerialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B206 token=0x600B206 RVA=0x8294C0");
    }

    [Token(Token = "0x600B207")]
    [Address(RVA = "0x829580", Offset = "0x827F80", VA = "0x180829580")]
    private void RotationDeserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B207 token=0x600B207 RVA=0x829580");
    }

    [Token(Token = "0x600B208")]
    [Address(RVA = "0x829630", Offset = "0x828030", VA = "0x180829630")]
    private void MovementDirectionSerialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B208 token=0x600B208 RVA=0x829630");
    }

    [Token(Token = "0x600B209")]
    [Address(RVA = "0x829730", Offset = "0x828130", VA = "0x180829730")]
    private void MovementDirectionDeserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B209 token=0x600B209 RVA=0x829730");
    }
}

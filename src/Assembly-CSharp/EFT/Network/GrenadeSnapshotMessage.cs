// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT.Network;

[Token(Token = "0x2002D05")]
public struct GrenadeSnapshotMessage : Snapshot
{
    [Token(Token = "0x400F331")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private double remoteTime__BackingField;

    [Token(Token = "0x400F332")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private double localTime__BackingField;

    [Token(Token = "0x400F333")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 Position;

    [Token(Token = "0x400F334")]
    [FieldOffset(Offset = "0x1C")]
    public Quaternion Rotation;

    [Token(Token = "0x400F335")]
    [FieldOffset(Offset = "0x2C")]
    public Vector3 Velocity;

    [Token(Token = "0x400F336")]
    [FieldOffset(Offset = "0x38")]
    public Vector3 AngularVelocity;

    [Token(Token = "0x400F337")]
    [FieldOffset(Offset = "0x44")]
    public byte CollisionNumber;

    [Token(Token = "0x400F338")]
    [FieldOffset(Offset = "0x45")]
    public bool Done;

    [Token(Token = "0x17002ACE")]
    public double remoteTime
    {
        [Token(Token = "0x6011692")]
        [Address(RVA = "0xF3F1D0", Offset = "0xF3DBD0", VA = "0x180F3F1D0", Slot = "4")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011692 token=0x6011692 RVA=0xF3F1D0"); }
        [Token(Token = "0x6011693")]
        [Address(RVA = "0xF3F1E0", Offset = "0xF3DBE0", VA = "0x180F3F1E0", Slot = "5")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011693 token=0x6011693 RVA=0xF3F1E0"); }
    }

    [Token(Token = "0x17002ACF")]
    public double localTime
    {
        [Token(Token = "0x6011694")]
        [Address(RVA = "0xF3F1F0", Offset = "0xF3DBF0", VA = "0x180F3F1F0", Slot = "6")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011694 token=0x6011694 RVA=0xF3F1F0"); }
        [Token(Token = "0x6011695")]
        [Address(RVA = "0xF3F200", Offset = "0xF3DC00", VA = "0x180F3F200", Slot = "7")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011695 token=0x6011695 RVA=0xF3F200"); }
    }

    [Token(Token = "0x6011696")]
    [Address(RVA = "0x1042FF0", Offset = "0x10419F0", VA = "0x181042FF0")]
    public static GrenadeSnapshotMessage FromPacket(GrenadeSyncPacket packet, float remoteTime, float localTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011696 token=0x6011696 RVA=0x1042FF0");
    }

    [Token(Token = "0x6011697")]
    [Address(RVA = "0x10430B0", Offset = "0x1041AB0", VA = "0x1810430B0")]
    public static GrenadeSnapshotMessage Interpolate(GrenadeSnapshotMessage from, GrenadeSnapshotMessage to, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011697 token=0x6011697 RVA=0x10430B0");
    }
}

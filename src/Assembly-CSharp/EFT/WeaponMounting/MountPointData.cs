// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.WeaponMounting;

[Token(Token = "0x2002829")]
public sealed class MountPointData
{
    [Token(Token = "0x400E067")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly EMountSideDirection MountSideDirection__BackingField;

    [Token(Token = "0x400E068")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private readonly Vector3 MountPoint__BackingField;

    [Token(Token = "0x400E069")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly Vector3 MountDirection__BackingField;

    [Token(Token = "0x170024BD")]
    public EMountSideDirection MountSideDirection
    {
        [Token(Token = "0x600FAA9")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAA9 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MountSideDirection__BackingField;
        }
    }

    [Token(Token = "0x170024BE")]
    public Vector3 MountPoint
    {
        [Token(Token = "0x600FAAA")]
        [Address(RVA = "0xE7E5C0", Offset = "0xE7CFC0", VA = "0x180E7E5C0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FAAA token=0x600FAAA RVA=0xE7E5C0"); }
    }

    [Token(Token = "0x170024BF")]
    public Vector3 MountDirection
    {
        [Token(Token = "0x600FAAB")]
        [Address(RVA = "0xBC81E0", Offset = "0xBC6BE0", VA = "0x180BC81E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FAAB token=0x600FAAB RVA=0xBC81E0"); }
    }

    [Token(Token = "0x600FAAC")]
    [Address(RVA = "0xE7E5E0", Offset = "0xE7CFE0", VA = "0x180E7E5E0")]
    public MountPointData(Vector3 mountPoint, Vector3 mountDirection, EMountSideDirection mountSideDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FAAC token=0x600FAAC RVA=0xE7E5E0");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting;

[Token(Token = "0x2002851")]
public class ObservedVaultingParameters : IVaultingParameters
{
    [Token(Token = "0x400E12F")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float VaultingSpeed__BackingField;

    [Token(Token = "0x400E130")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private float VaultingLength__BackingField;

    [Token(Token = "0x400E131")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float VaultingHeight__BackingField;

    [Token(Token = "0x400E132")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private float BehindObstacleRatio__BackingField;

    [Token(Token = "0x400E133")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float AbsoluteForwardVelocity__BackingField;

    [Token(Token = "0x400E134")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private Vector3 MaxWeightPointPosition__BackingField;

    [Token(Token = "0x1700254F")]
    public float VaultingSpeed
    {
        [Token(Token = "0x600FC1A")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FC1A nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VaultingSpeed__BackingField;
        }
        [Token(Token = "0x600FC1B")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FC1B nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VaultingSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x17002550")]
    public float VaultingLength
    {
        [Token(Token = "0x600FC1C")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FC1C nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VaultingLength__BackingField;
        }
        [Token(Token = "0x600FC1D")]
        [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FC1D nativeRVA=0xA52A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VaultingLength__BackingField = value;
        }
    }

    [Token(Token = "0x17002551")]
    public float VaultingHeight
    {
        [Token(Token = "0x600FC1E")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FC1E nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VaultingHeight__BackingField;
        }
        [Token(Token = "0x600FC1F")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FC1F nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VaultingHeight__BackingField = value;
        }
    }

    [Token(Token = "0x17002552")]
    public float BehindObstacleRatio
    {
        [Token(Token = "0x600FC20")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FC20 nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BehindObstacleRatio__BackingField;
        }
        [Token(Token = "0x600FC21")]
        [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FC21 nativeRVA=0xE16D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BehindObstacleRatio__BackingField = value;
        }
    }

    [Token(Token = "0x17002553")]
    public float AbsoluteForwardVelocity
    {
        [Token(Token = "0x600FC22")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FC22 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AbsoluteForwardVelocity__BackingField;
        }
        [Token(Token = "0x600FC23")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FC23 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AbsoluteForwardVelocity__BackingField = value;
        }
    }

    [Token(Token = "0x17002554")]
    public Vector3 MaxWeightPointPosition
    {
        [Token(Token = "0x600FC24")]
        [Address(RVA = "0x75CC30", Offset = "0x75B630", VA = "0x18075CC30", Slot = "8")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC24 token=0x600FC24 RVA=0x75CC30"); }
        [Token(Token = "0x600FC25")]
        [Address(RVA = "0x75CC50", Offset = "0x75B650", VA = "0x18075CC50")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC25 token=0x600FC25 RVA=0x75CC50"); }
    }

    [Token(Token = "0x600FC26")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "9")]
    public EVaultingStrategy GetVaultingStrategy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC26 token=0x600FC26 RVA=0x6C36F0");
    }

    [Token(Token = "0x600FC27")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "10")]
    public EVaultingStrategy GetAutoVaultingStrategy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC27 token=0x600FC27 RVA=0x6C36F0");
    }

    [Token(Token = "0x600FC28")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ObservedVaultingParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC28 token=0x600FC28 RVA=0x6C2000");
    }
}

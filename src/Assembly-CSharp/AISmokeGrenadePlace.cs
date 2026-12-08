// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005CE")]
public class AISmokeGrenadePlace
{
    [Token(Token = "0x4001FA1")]
    [FieldOffset(Offset = "0x10")]
    private readonly float sRad;

    [Token(Token = "0x4001FA2")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private readonly float EndTime__BackingField;

    [Token(Token = "0x4001FA3")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly Vector3 Position__BackingField;

    [Token(Token = "0x4001FA4")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private readonly float Radius__BackingField;

    [Token(Token = "0x4001FA5")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly float Duration__BackingField;

    [Token(Token = "0x4001FA6")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private readonly float StartTime__BackingField;

    [Token(Token = "0x170006C1")]
    public float EndTime
    {
        [Token(Token = "0x6002B5F")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002B5F nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EndTime__BackingField;
        }
    }

    [Token(Token = "0x170006C2")]
    public Vector3 Position
    {
        [Token(Token = "0x6002B60")]
        [Address(RVA = "0xE833D0", Offset = "0xE81DD0", VA = "0x180E833D0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B60 token=0x6002B60 RVA=0xE833D0"); }
    }

    [Token(Token = "0x170006C3")]
    public float Radius
    {
        [Token(Token = "0x6002B61")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002B61 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Radius__BackingField;
        }
    }

    [Token(Token = "0x170006C4")]
    public float Duration
    {
        [Token(Token = "0x6002B62")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002B62 nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Duration__BackingField;
        }
    }

    [Token(Token = "0x170006C5")]
    public float StartTime
    {
        [Token(Token = "0x6002B63")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002B63 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StartTime__BackingField;
        }
    }

    [Token(Token = "0x6002B64")]
    [Address(RVA = "0x1B48690", Offset = "0x1B47090", VA = "0x181B48690")]
    public AISmokeGrenadePlace(Vector3 pos, float duration, float rad)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B64 token=0x6002B64 RVA=0x1B48690");
    }

    [Token(Token = "0x6002B65")]
    [Address(RVA = "0x1B48770", Offset = "0x1B47170", VA = "0x181B48770")]
    public bool IsInRadius(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B65 token=0x6002B65 RVA=0x1B48770");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000501")]
public sealed class PartLineOfSightCheckResult : IDisposable
{
    [Token(Token = "0x4001B89")]
    [FieldOffset(Offset = "0x10")]
    public bool HasLineOfSight;

    [Token(Token = "0x4001B8A")]
    [FieldOffset(Offset = "0x18")]
    public RaycastHit TargetToBotHit;

    [Token(Token = "0x4001B8B")]
    [FieldOffset(Offset = "0x48")]
    public RaycastHit BotToTargetHit;

    [Token(Token = "0x4001B8C")]
    [FieldOffset(Offset = "0x78")]
    public ELookObstacleType BotToTargetObstacleType;

    [Token(Token = "0x4001B8D")]
    [FieldOffset(Offset = "0x7C")]
    public ELookObstacleType TargetToBotObstacleType;

    [Token(Token = "0x4001B8E")]
    [FieldOffset(Offset = "0x80")]
    public bool IsGreen;

    [Token(Token = "0x4001B8F")]
    [FieldOffset(Offset = "0x84")]
    public float GreenDistance;

    [Token(Token = "0x4001B90")]
    [FieldOffset(Offset = "0x88")]
    public float GreenK;

    [Token(Token = "0x4001B91")]
    [FieldOffset(Offset = "0x8C")]
    private bool _botToTargetLineOfSight;

    [Token(Token = "0x4001B92")]
    [FieldOffset(Offset = "0x8D")]
    private bool _targetToBotLineOfSight;

    [Token(Token = "0x170005E2")]
    public bool BotToTargetLineOfSight
    {
        [Token(Token = "0x6002511")]
        [Address(RVA = "0x8958C0", Offset = "0x8942C0", VA = "0x1808958C0")]
        get
        {
            // Reimplemented token=0x06002511 nativeRVA=0x8958C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._botToTargetLineOfSight;
        }
        [Token(Token = "0x6002510")]
        [Address(RVA = "0x1AB6600", Offset = "0x1AB5000", VA = "0x181AB6600")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002510 token=0x6002510 RVA=0x1AB6600"); }
    }

    [Token(Token = "0x170005E3")]
    public bool TargetToBotLineOfSight
    {
        [Token(Token = "0x6002513")]
        [Address(RVA = "0xBE75A0", Offset = "0xBE5FA0", VA = "0x180BE75A0")]
        get
        {
            // Reimplemented token=0x06002513 nativeRVA=0xBE75A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._targetToBotLineOfSight;
        }
        [Token(Token = "0x6002512")]
        [Address(RVA = "0x1AB6630", Offset = "0x1AB5030", VA = "0x181AB6630")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002512 token=0x6002512 RVA=0x1AB6630"); }
    }

    [Token(Token = "0x6002514")]
    [Address(RVA = "0x1AB6650", Offset = "0x1AB5050", VA = "0x181AB6650", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002514 token=0x6002514 RVA=0x1AB6650");
    }

    [Token(Token = "0x6002515")]
    [Address(RVA = "0x1AB6690", Offset = "0x1AB5090", VA = "0x181AB6690", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002515 token=0x6002515 RVA=0x1AB6690");
    }

    [Token(Token = "0x6002516")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PartLineOfSightCheckResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002516 token=0x6002516 RVA=0x6C2000");
    }
}

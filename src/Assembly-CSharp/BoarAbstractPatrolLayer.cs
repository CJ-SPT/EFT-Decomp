// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003CE")]
public abstract class BoarAbstractPatrolLayer : BoarAbstractLayer
{
    [Token(Token = "0x40013B2")]
    [FieldOffset(Offset = "0xB0")]
    protected bool CAN_USE_STATIONARY_AT_PARTOL;

    [Token(Token = "0x40013B3")]
    [FieldOffset(Offset = "0xB4")]
    protected readonly float MAX_DIST_TO_SIT_AT_STATIONARY;

    [Token(Token = "0x40013B4")]
    [FieldOffset(Offset = "0xB8")]
    protected readonly float MAX_POINT_PRECACHE;

    [Token(Token = "0x40013B5")]
    [FieldOffset(Offset = "0xBC")]
    protected readonly float DIST_OFFSET;

    [Token(Token = "0x40013B6")]
    [FieldOffset(Offset = "0xC0")]
    protected readonly float MIN_DIST_RND_BOSS;

    [Token(Token = "0x40013B7")]
    [FieldOffset(Offset = "0xC4")]
    protected readonly float MAX_DIST_RND_BOSS;

    [Token(Token = "0x40013B8")]
    [FieldOffset(Offset = "0xC8")]
    protected Vector3 _offset;

    [Token(Token = "0x40013B9")]
    [FieldOffset(Offset = "0xD8")]
    protected StationaryWeaponLink _stationaryClose;

    [Token(Token = "0x40013BA")]
    [FieldOffset(Offset = "0xE0")]
    protected bool _canStayAtStationary;

    [Token(Token = "0x40013BB")]
    [FieldOffset(Offset = "0xE1")]
    private bool _calculatedOffset;

    [Token(Token = "0x40013BC")]
    [FieldOffset(Offset = "0xE4")]
    private float _recheckStationary;

    [Token(Token = "0x40013BD")]
    [FieldOffset(Offset = "0xE8")]
    protected float _endPosiibleCanTake;

    [Token(Token = "0x6001A34")]
    [Address(RVA = "0x10A4210", Offset = "0x10A2C10", VA = "0x1810A4210")]
    protected BoarAbstractPatrolLayer(BotOwner bot, int priority, bool canUseStationary)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A34 token=0x6001A34 RVA=0x10A4210");
    }

    [Token(Token = "0x6001A35")]
    [Address(RVA = "0x10A4300", Offset = "0x10A2D00", VA = "0x1810A4300", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A35 token=0x6001A35 RVA=0x10A4300");
    }

    [Token(Token = "0x6001A36")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x06001A36 nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6001A37")]
    [Address(RVA = "0x10A47E0", Offset = "0x10A31E0", VA = "0x1810A47E0")]
    protected void CalculateOffset(float minDistToBoss, float maxDistToBoss)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A37 token=0x6001A37 RVA=0x10A47E0");
    }

    [Token(Token = "0x6001A38")]
    [Address(RVA = "0x10A4AC0", Offset = "0x10A34C0", VA = "0x1810A4AC0", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A38 token=0x6001A38 RVA=0x10A4AC0");
    }

    [Token(Token = "0x6001A39")]
    [Address(RVA = "0x10A4B00", Offset = "0x10A3500", VA = "0x1810A4B00", Slot = "56")]
    protected override AICoreActionEnd EndSuppressStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A39 token=0x6001A39 RVA=0x10A4B00");
    }

    [Token(Token = "0x6001A3A")]
    [Address(RVA = "0x10A4C00", Offset = "0x10A3600", VA = "0x1810A4C00", Slot = "55")]
    protected override AICoreActionEnd EndShootFromStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A3A token=0x6001A3A RVA=0x10A4C00");
    }

    [Token(Token = "0x6001A3B")]
    [Address(RVA = "0x10A4F90", Offset = "0x10A3990", VA = "0x1810A4F90", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A3B token=0x6001A3B RVA=0x10A4F90");
    }

    [Token(Token = "0x6001A3C")]
    [Address(RVA = "0x10A5330", Offset = "0x10A3D30", VA = "0x1810A5330")]
    protected bool CanUsestationary(StationaryWeaponLink link)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A3C token=0x6001A3C RVA=0x10A5330");
    }

    [Token(Token = "0x6001A3D")]
    [Address(RVA = "0x10A5530", Offset = "0x10A3F30", VA = "0x1810A5530")]
    private void OnActivateStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A3D token=0x6001A3D RVA=0x10A5530");
    }

    [Token(Token = "0x6001A3E")]
    [Address(RVA = "0x10A5930", Offset = "0x10A4330", VA = "0x1810A5930", Slot = "13")]
    protected override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A3E token=0x6001A3E RVA=0x10A5930");
    }
}

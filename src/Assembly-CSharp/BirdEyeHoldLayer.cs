// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003ED")]
public class BirdEyeHoldLayer : BirdEyeAbstractLayer
{
    [Token(Token = "0x4001444")]
    [FieldOffset(Offset = "0xB8")]
    private ShootToPoint _pointToControl;

    [Token(Token = "0x4001445")]
    [FieldOffset(Offset = "0xC0")]
    private bool _isInited;

    [Token(Token = "0x4001446")]
    [FieldOffset(Offset = "0xC1")]
    private bool _isSubs;

    [Token(Token = "0x4001447")]
    protected const float WAIT_ENEMY_PERIOD_TO_NOTHING = 60f;

    [Token(Token = "0x4001448")]
    protected const float INIT_END_DIST = 40f;

    [Token(Token = "0x4001449")]
    [FieldOffset(Offset = "0xC8")]
    private EnemyInfo _lastEnemy;

    [Token(Token = "0x400144A")]
    [FieldOffset(Offset = "0xD0")]
    private float _initTime;

    [Token(Token = "0x400144B")]
    [FieldOffset(Offset = "0xD8")]
    private BotFindPlaceToShoot _finderUsing;

    [Token(Token = "0x400144C")]
    [FieldOffset(Offset = "0xE0")]
    private BotFindPlaceToShoot _finderStandart;

    [Token(Token = "0x400144D")]
    [FieldOffset(Offset = "0xE8")]
    private BotFindPlaceToShoot _finderClose;

    [Token(Token = "0x6001B58")]
    [Address(RVA = "0x1244B80", Offset = "0x1243580", VA = "0x181244B80")]
    public BirdEyeHoldLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B58 token=0x6001B58 RVA=0x1244B80");
    }

    [Token(Token = "0x6001B59")]
    [Address(RVA = "0x1244F00", Offset = "0x1243900", VA = "0x181244F00", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B59 token=0x6001B59 RVA=0x1244F00");
    }

    [Token(Token = "0x6001B5A")]
    [Address(RVA = "0x1244F50", Offset = "0x1243950", VA = "0x181244F50")]
    public void Init(Vector3 pointToControl)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B5A token=0x6001B5A RVA=0x1244F50");
    }

    [Token(Token = "0x6001B5B")]
    [Address(RVA = "0x1245390", Offset = "0x1243D90", VA = "0x181245390", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B5B token=0x6001B5B RVA=0x1245390");
    }

    [Token(Token = "0x6001B5C")]
    [Address(RVA = "0x12453D0", Offset = "0x1243DD0", VA = "0x1812453D0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B5C token=0x6001B5C RVA=0x12453D0");
    }

    [Token(Token = "0x6001B5D")]
    [Address(RVA = "0x1245410", Offset = "0x1243E10", VA = "0x181245410", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B5D token=0x6001B5D RVA=0x1245410");
    }

    [Token(Token = "0x6001B5E")]
    [Address(RVA = "0x1245500", Offset = "0x1243F00", VA = "0x181245500", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B5E token=0x6001B5E RVA=0x1245500");
    }

    [Token(Token = "0x6001B5F")]
    [Address(RVA = "0x1245590", Offset = "0x1243F90", VA = "0x181245590", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B5F token=0x6001B5F RVA=0x1245590");
    }

    [Token(Token = "0x6001B60")]
    [Address(RVA = "0x1245620", Offset = "0x1244020", VA = "0x181245620")]
    private float sDistToShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B60 token=0x6001B60 RVA=0x1245620");
    }

    [Token(Token = "0x6001B61")]
    [Address(RVA = "0x12456A0", Offset = "0x12440A0", VA = "0x1812456A0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B61 token=0x6001B61 RVA=0x12456A0");
    }

    [Token(Token = "0x6001B62")]
    [Address(RVA = "0x1245C80", Offset = "0x1244680", VA = "0x181245C80", Slot = "13")]
    protected override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B62 token=0x6001B62 RVA=0x1245C80");
    }

    [Token(Token = "0x6001B63")]
    [Address(RVA = "0x10B7E40", Offset = "0x10B6840", VA = "0x1810B7E40", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B63 token=0x6001B63 RVA=0x10B7E40");
    }

    [Token(Token = "0x6001B64")]
    [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30", Slot = "117")]
    protected override ShootToPoint GetShootPoint()
    {
        // Reimplemented token=0x06001B64 nativeRVA=0x722C30.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._pointToControl;
    }

    [Token(Token = "0x6001B65")]
    [Address(RVA = "0x1245CB0", Offset = "0x12446B0", VA = "0x181245CB0")]
    private void OnGoalEnemyChanged(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B65 token=0x6001B65 RVA=0x1245CB0");
    }

    [Token(Token = "0x6001B66")]
    [Address(RVA = "0x1246030", Offset = "0x1244A30", VA = "0x181246030")]
    private void OnTargetInventoryOpened(Player player, bool obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B66 token=0x6001B66 RVA=0x1246030");
    }

    [Token(Token = "0x6001B67")]
    [Address(RVA = "0x12463A0", Offset = "0x1244DA0", VA = "0x1812463A0")]
    private void OnMemberRemove(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B67 token=0x6001B67 RVA=0x12463A0");
    }

    [Token(Token = "0x6001B68")]
    [Address(RVA = "0x1246470", Offset = "0x1244E70", VA = "0x181246470")]
    private void OnBulletNear(BotOwner bot, IPlayer source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B68 token=0x6001B68 RVA=0x1246470");
    }

    [Token(Token = "0x6001B69")]
    [Address(RVA = "0x1246480", Offset = "0x1244E80", VA = "0x181246480")]
    private void DeInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B69 token=0x6001B69 RVA=0x1246480");
    }

    [Token(Token = "0x6001B6A")]
    [Address(RVA = "0x1246560", Offset = "0x1244F60", VA = "0x181246560", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B6A token=0x6001B6A RVA=0x1246560");
    }
}

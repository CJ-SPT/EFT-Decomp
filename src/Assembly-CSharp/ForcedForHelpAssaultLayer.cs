// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003F8")]
public class ForcedForHelpAssaultLayer : BaseLogicLayer
{
    [Token(Token = "0x40014BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private float _enemyDistanceToStartFight;

    [Token(Token = "0x40014BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    private float _chanceToRun;

    [Token(Token = "0x40014BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private int _closeRuns;

    [Token(Token = "0x40014C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x40014C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private readonly List<EnemyInfo> _currentInfos;

    [Token(Token = "0x40014C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private bool _nextFindAnyway;

    [Token(Token = "0x40014C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private readonly BotDistCheck _botDistCheck;

    [Token(Token = "0x40014C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private readonly BotsConnections _connections;

    [Token(Token = "0x40014C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private Vector3 _lastRunZigZagPos;

    [Token(Token = "0x40014C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD4")]
    private Vector3 _offsetIfEnv;

    [Token(Token = "0x40014C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private bool _isHoldingAtCover;

    [Token(Token = "0x40014C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE4")]
    private float _nextCheckCoverInMiddle;

    [Token(Token = "0x40014C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private readonly float TOO_FAR_FROM_CALLER;

    [Token(Token = "0x6001C04")]
    [Address(RVA = "0x1257380", Offset = "0x1255D80", VA = "0x181257380")]
    public ForcedForHelpAssaultLayer(BotOwner bot, int priority, float enemyDistanceToStartFight = -1f, float chanceToRun = -1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C04 token=0x6001C04 RVA=0x1257380");
    }

    [Token(Token = "0x6001C05")]
    [Address(RVA = "0x12576A0", Offset = "0x12560A0", VA = "0x1812576A0")]
    private void OnGrenadeThrowStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C05 token=0x6001C05 RVA=0x12576A0");
    }

    [Token(Token = "0x6001C06")]
    [Address(RVA = "0x1257790", Offset = "0x1256190", VA = "0x181257790", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C06 token=0x6001C06 RVA=0x1257790");
    }

    [Token(Token = "0x6001C07")]
    [Address(RVA = "0x1257800", Offset = "0x1256200", VA = "0x181257800", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C07 token=0x6001C07 RVA=0x1257800");
    }

    [Token(Token = "0x6001C08")]
    [Address(RVA = "0x1257840", Offset = "0x1256240", VA = "0x181257840", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C08 token=0x6001C08 RVA=0x1257840");
    }

    [Token(Token = "0x6001C09")]
    [Address(RVA = "0x12579E0", Offset = "0x12563E0", VA = "0x1812579E0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C09 token=0x6001C09 RVA=0x12579E0");
    }

    [Token(Token = "0x6001C0A")]
    [Address(RVA = "0x1258CD0", Offset = "0x12576D0", VA = "0x181258CD0", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C0A token=0x6001C0A RVA=0x1258CD0");
    }

    [Token(Token = "0x6001C0B")]
    [Address(RVA = "0x1258D90", Offset = "0x1257790", VA = "0x181258D90", Slot = "115")]
    protected override BotLogicDecision HoldFor(float sec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C0B token=0x6001C0B RVA=0x1258D90");
    }

    [Token(Token = "0x6001C0C")]
    [Address(RVA = "0x1258DE0", Offset = "0x12577E0", VA = "0x181258DE0", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C0C token=0x6001C0C RVA=0x1258DE0");
    }

    [Token(Token = "0x6001C0D")]
    [Address(RVA = "0x1258EF0", Offset = "0x12578F0", VA = "0x181258EF0", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C0D token=0x6001C0D RVA=0x1258EF0");
    }

    [Token(Token = "0x6001C0E")]
    [Address(RVA = "0x12590E0", Offset = "0x1257AE0", VA = "0x1812590E0", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C0E token=0x6001C0E RVA=0x12590E0");
    }

    [Token(Token = "0x6001C0F")]
    [Address(RVA = "0x12592B0", Offset = "0x1257CB0", VA = "0x1812592B0", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C0F token=0x6001C0F RVA=0x12592B0");
    }

    [Token(Token = "0x6001C10")]
    [Address(RVA = "0x10AA080", Offset = "0x10A8A80", VA = "0x1810AA080", Slot = "25")]
    protected override AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C10 token=0x6001C10 RVA=0x10AA080");
    }

    [Token(Token = "0x6001C11")]
    [Address(RVA = "0x1259700", Offset = "0x1258100", VA = "0x181259700", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C11 token=0x6001C11 RVA=0x1259700");
    }

    [Token(Token = "0x6001C12")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "116")]
    protected override bool CanSearchEnemy()
    {
        // Reimplemented token=0x06001C12 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6001C13")]
    [Address(RVA = "0x1259950", Offset = "0x1258350", VA = "0x181259950")]
    protected void RecheckCoverAtMiddle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C13 token=0x6001C13 RVA=0x1259950");
    }

    [Token(Token = "0x6001C14")]
    [Address(RVA = "0x1259AB0", Offset = "0x12584B0", VA = "0x181259AB0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C14 token=0x6001C14 RVA=0x1259AB0");
    }

    [Token(Token = "0x6001C15")]
    [Address(RVA = "0x125A110", Offset = "0x1258B10", VA = "0x18125A110")]
    private CoverSearchData RecheckCoverData([Optional] CoverSearchData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C15 token=0x6001C15 RVA=0x125A110");
    }

    [Token(Token = "0x6001C16")]
    [Address(RVA = "0x125A540", Offset = "0x1258F40", VA = "0x18125A540")]
    private BotLogicDecision MoveToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C16 token=0x6001C16 RVA=0x125A540");
    }

    [Token(Token = "0x6001C17")]
    [Address(RVA = "0x125A5F0", Offset = "0x1258FF0", VA = "0x18125A5F0")]
    private bool CanGo(Vector3 testTarget, bool findPlaceNear, out Vector3 vector3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C17 token=0x6001C17 RVA=0x125A5F0");
    }

    [Token(Token = "0x6001C18")]
    [Address(RVA = "0x125AB50", Offset = "0x1259550", VA = "0x18125AB50")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> ShootFromPlaceOrGo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C18 token=0x6001C18 RVA=0x125AB50");
    }

    [Token(Token = "0x6001C19")]
    [Address(RVA = "0x125B010", Offset = "0x1259A10", VA = "0x18125B010")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> AssaultMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C19 token=0x6001C19 RVA=0x125B010");
    }

    [Token(Token = "0x6001C1A")]
    [Address(RVA = "0x125BA00", Offset = "0x125A400", VA = "0x18125BA00")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> CloseDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C1A token=0x6001C1A RVA=0x125BA00");
    }

    [Token(Token = "0x6001C1B")]
    [Address(RVA = "0x125BB40", Offset = "0x125A540", VA = "0x18125BB40")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> MidDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C1B token=0x6001C1B RVA=0x125BB40");
    }

    [Token(Token = "0x6001C1C")]
    [Address(RVA = "0x125C0B0", Offset = "0x125AAB0", VA = "0x18125C0B0")]
    private BotLogicDecision RunZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C1C token=0x6001C1C RVA=0x125C0B0");
    }

    [Token(Token = "0x6001C1D")]
    [Address(RVA = "0x125C280", Offset = "0x125AC80", VA = "0x18125C280")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> FarestDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C1D token=0x6001C1D RVA=0x125C280");
    }

    [Token(Token = "0x6001C1E")]
    [Address(RVA = "0x125C500", Offset = "0x125AF00", VA = "0x18125C500", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C1E token=0x6001C1E RVA=0x125C500");
    }
}

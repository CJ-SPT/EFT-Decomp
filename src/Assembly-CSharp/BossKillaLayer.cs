// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x20003DC")]
public class BossKillaLayer : BaseLogicLayer
{
    [Token(Token = "0x20003DD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass37_0
    {
        [Token(Token = "0x40013E0")]
        [FieldOffset(Offset = "0x10")]
        public BossKillaLayer _003C_003E4__this;

        [Token(Token = "0x40013E1")]
        [FieldOffset(Offset = "0x18")]
        public float d;

        [Token(Token = "0x40013E2")]
        [FieldOffset(Offset = "0x20")]
        public CustomNavigationPoint p;

        [Token(Token = "0x40013E3")]
        [FieldOffset(Offset = "0x28")]
        public bool v;

        [Token(Token = "0x6001ABE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass37_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ABE token=0x6001ABE RVA=0x6C2000");
        }

        [Token(Token = "0x6001ABF")]
        [Address(RVA = "0x10B4300", Offset = "0x10B2D00", VA = "0x1810B4300")]
        internal void _003CHavePointCloseForSupress_003Eb__0(CustomNavigationPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ABF token=0x6001ABF RVA=0x10B4300");
        }
    }

    [Token(Token = "0x40013D6")]
    [FieldOffset(Offset = "0x90")]
    private int _closeRuns;

    [Token(Token = "0x40013D7")]
    [FieldOffset(Offset = "0x94")]
    private float _contusionTime;

    [Token(Token = "0x40013D8")]
    [FieldOffset(Offset = "0x98")]
    protected CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x40013D9")]
    [FieldOffset(Offset = "0xA0")]
    protected readonly List<EnemyInfo> _curentInfos;

    [Token(Token = "0x40013DA")]
    [FieldOffset(Offset = "0xA8")]
    private float _runCanCalcWay;

    [Token(Token = "0x40013DB")]
    [FieldOffset(Offset = "0xAC")]
    private float _nextCheckCoverInMiddle;

    [Token(Token = "0x40013DC")]
    [FieldOffset(Offset = "0xB0")]
    protected readonly BotDistCheck _botDistCheck;

    [Token(Token = "0x40013DD")]
    [FieldOffset(Offset = "0xB8")]
    private readonly BotsConnections _connections;

    [Token(Token = "0x40013DE")]
    [FieldOffset(Offset = "0xC0")]
    protected Vector3 _lastRunZigZagPos;

    [Token(Token = "0x40013DF")]
    [FieldOffset(Offset = "0xCC")]
    private float _pointRecalcPeriod;

    [Token(Token = "0x6001A9F")]
    [Address(RVA = "0x10AE1C0", Offset = "0x10ACBC0", VA = "0x1810AE1C0")]
    public BossKillaLayer([NotNull] BotOwner owner, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A9F token=0x6001A9F RVA=0x10AE1C0");
    }

    [Token(Token = "0x6001AA0")]
    [Address(RVA = "0x10AE3D0", Offset = "0x10ACDD0", VA = "0x1810AE3D0")]
    private void OnGrenadeThrowStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AA0 token=0x6001AA0 RVA=0x10AE3D0");
    }

    [Token(Token = "0x6001AA1")]
    [Address(RVA = "0x10AE4C0", Offset = "0x10ACEC0", VA = "0x1810AE4C0", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AA1 token=0x6001AA1 RVA=0x10AE4C0");
    }

    [Token(Token = "0x6001AA2")]
    [Address(RVA = "0x10AE740", Offset = "0x10AD140", VA = "0x1810AE740", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AA2 token=0x6001AA2 RVA=0x10AE740");
    }

    [Token(Token = "0x6001AA3")]
    [Address(RVA = "0xF29F60", Offset = "0xF28960", VA = "0x180F29F60", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AA3 token=0x6001AA3 RVA=0xF29F60");
    }

    [Token(Token = "0x6001AA4")]
    [Address(RVA = "0x10AF020", Offset = "0x10ADA20", VA = "0x1810AF020", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AA4 token=0x6001AA4 RVA=0x10AF020");
    }

    [Token(Token = "0x6001AA5")]
    [Address(RVA = "0x10AF060", Offset = "0x10ADA60", VA = "0x1810AF060", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AA5 token=0x6001AA5 RVA=0x10AF060");
    }

    [Token(Token = "0x6001AA6")]
    [Address(RVA = "0x10AF130", Offset = "0x10ADB30", VA = "0x1810AF130", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AA6 token=0x6001AA6 RVA=0x10AF130");
    }

    [Token(Token = "0x6001AA7")]
    [Address(RVA = "0x10AF690", Offset = "0x10AE090", VA = "0x1810AF690", Slot = "25")]
    protected override AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AA7 token=0x6001AA7 RVA=0x10AF690");
    }

    [Token(Token = "0x6001AA8")]
    [Address(RVA = "0x10AF6F0", Offset = "0x10AE0F0", VA = "0x1810AF6F0", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AA8 token=0x6001AA8 RVA=0x10AF6F0");
    }

    [Token(Token = "0x6001AA9")]
    [Address(RVA = "0x10AF970", Offset = "0x10AE370", VA = "0x1810AF970", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AA9 token=0x6001AA9 RVA=0x10AF970");
    }

    [Token(Token = "0x6001AAA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnSuppressGrenadeComplete(BotSuppressGrenade obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AAA token=0x6001AAA RVA=0x6C2000");
    }

    [Token(Token = "0x6001AAB")]
    [Address(RVA = "0x10AFBE0", Offset = "0x10AE5E0", VA = "0x1810AFBE0")]
    private void OnGetHit(DamageInfo damageInfo, EBodyPart bodyPart, float damageReducedByArmor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AAB token=0x6001AAB RVA=0x10AFBE0");
    }

    [Token(Token = "0x6001AAC")]
    [Address(RVA = "0x10AFC40", Offset = "0x10AE640", VA = "0x1810AFC40")]
    protected bool WantSuppressEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AAC token=0x6001AAC RVA=0x10AFC40");
    }

    [Token(Token = "0x6001AAD")]
    [Address(RVA = "0x10AFD50", Offset = "0x10AE750", VA = "0x1810AFD50")]
    protected bool IsContusion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AAD token=0x6001AAD RVA=0x10AFD50");
    }

    [Token(Token = "0x6001AAE")]
    [Address(RVA = "0x10AFDE0", Offset = "0x10AE7E0", VA = "0x1810AFDE0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> DefenceMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AAE token=0x6001AAE RVA=0x10AFDE0");
    }

    [Token(Token = "0x6001AAF")]
    [Address(RVA = "0x10B0360", Offset = "0x10AED60", VA = "0x1810B0360")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> ShootFromPlaceOrGo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AAF token=0x6001AAF RVA=0x10B0360");
    }

    [Token(Token = "0x6001AB0")]
    [Address(RVA = "0x10B08E0", Offset = "0x10AF2E0", VA = "0x1810B08E0")]
    protected CoverSearchData ShootData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB0 token=0x6001AB0 RVA=0x10B08E0");
    }

    [Token(Token = "0x6001AB1")]
    [Address(RVA = "0x10B0C90", Offset = "0x10AF690", VA = "0x1810B0C90", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB1 token=0x6001AB1 RVA=0x10B0C90");
    }

    [Token(Token = "0x6001AB2")]
    [Address(RVA = "0x10B0E00", Offset = "0x10AF800", VA = "0x1810B0E00")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> AssaultMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB2 token=0x6001AB2 RVA=0x10B0E00");
    }

    [Token(Token = "0x6001AB3")]
    [Address(RVA = "0x10B1860", Offset = "0x10B0260", VA = "0x1810B1860")]
    protected void RecheckCoverAtMiddle(CoverSearchData coverData, ShootToPoint posibleTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB3 token=0x6001AB3 RVA=0x10B1860");
    }

    [Token(Token = "0x6001AB4")]
    [Address(RVA = "0x10B1C80", Offset = "0x10B0680", VA = "0x1810B1C80")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> CloseDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB4 token=0x6001AB4 RVA=0x10B1C80");
    }

    [Token(Token = "0x6001AB5")]
    [Address(RVA = "0x10B1DB0", Offset = "0x10B07B0", VA = "0x1810B1DB0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> MidDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB5 token=0x6001AB5 RVA=0x10B1DB0");
    }

    [Token(Token = "0x6001AB6")]
    [Address(RVA = "0x10B22E0", Offset = "0x10B0CE0", VA = "0x1810B22E0")]
    protected BotLogicDecision RunZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB6 token=0x6001AB6 RVA=0x10B22E0");
    }

    [Token(Token = "0x6001AB7")]
    [Address(RVA = "0x10B24A0", Offset = "0x10B0EA0", VA = "0x1810B24A0")]
    private BotLogicDecision RunIfCan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB7 token=0x6001AB7 RVA=0x10B24A0");
    }

    [Token(Token = "0x6001AB8")]
    [Address(RVA = "0x10B2520", Offset = "0x10B0F20", VA = "0x1810B2520")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> FarDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB8 token=0x6001AB8 RVA=0x10B2520");
    }

    [Token(Token = "0x6001AB9")]
    [Address(RVA = "0x10B2B40", Offset = "0x10B1540", VA = "0x1810B2B40")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> FarestDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB9 token=0x6001AB9 RVA=0x10B2B40");
    }

    [Token(Token = "0x6001ABA")]
    [Address(RVA = "0x10B2E80", Offset = "0x10B1880", VA = "0x1810B2E80")]
    private bool HavePointCloseForSupress(ShootToPoint shootPos, float dist, out CustomNavigationPoint pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ABA token=0x6001ABA RVA=0x10B2E80");
    }

    [Token(Token = "0x6001ABB")]
    [Address(RVA = "0x10B3260", Offset = "0x10B1C60", VA = "0x1810B3260")]
    protected AICoreActionResult<BotLogicDecision, CoreActionResultParams> Suppress(bool grenadePriority, BotLogicDecision doThisIfCant)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ABB token=0x6001ABB RVA=0x10B3260");
    }

    [Token(Token = "0x6001ABC")]
    [Address(RVA = "0x10B3EB0", Offset = "0x10B28B0", VA = "0x1810B3EB0")]
    private bool IsEnemiesSuppressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ABC token=0x6001ABC RVA=0x10B3EB0");
    }

    [Token(Token = "0x6001ABD")]
    [Address(RVA = "0x10B4070", Offset = "0x10B2A70", VA = "0x1810B4070", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ABD token=0x6001ABD RVA=0x10B4070");
    }
}

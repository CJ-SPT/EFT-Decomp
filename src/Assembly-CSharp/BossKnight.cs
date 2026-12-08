// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x20002DE")]
public class BossKnight : ABossLogic
{
    [Token(Token = "0x20002DF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass42_0
    {
        [Token(Token = "0x4000EFB")]
        [FieldOffset(Offset = "0x10")]
        public int shootPosKey;

        [Token(Token = "0x600118B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass42_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600118B token=0x600118B RVA=0x6C2000");
        }

        [Token(Token = "0x600118C")]
        [Address(RVA = "0x7452D0", Offset = "0x743CD0", VA = "0x1807452D0")]
        internal bool _003CForceRecalcShootPos_003Eb__0(FollowerSanitarLayersStrategy x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600118C token=0x600118C RVA=0x7452D0");
        }
    }

    [Token(Token = "0x4000EE6")]
    private const float CHANCE_TO_DROP_MEDS = 160f;

    [Token(Token = "0x4000EE7")]
    private const float DIST_TO_C = 15f;

    [Token(Token = "0x4000EE8")]
    private const string IFAK_ID_TO_DROP = "590c678286f77426c9660122";

    [Token(Token = "0x4000EE9")]
    private const float MIN_DIST_TO_ENEMY_SQRT = 100f;

    [Token(Token = "0x4000EEA")]
    private const float NO_DROP_MEDS_SEC_FROM_START = 60f;

    [Token(Token = "0x4000EEB")]
    private const float TOTAL_PERIOD_USE_STIMULATORS = 10f;

    [Token(Token = "0x4000EEC")]
    [FieldOffset(Offset = "0x20")]
    public Dictionary<IBotOwner, Vector3> FollowersPositions;

    [Token(Token = "0x4000EED")]
    [FieldOffset(Offset = "0x28")]
    public Action OnThrowRequest;

    [Token(Token = "0x4000EEE")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<Meds> medsList;

    [Token(Token = "0x4000EEF")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<FollowerSanitarLayersStrategy> _botsFightLogics;

    [Token(Token = "0x4000EF0")]
    [FieldOffset(Offset = "0x40")]
    private BossKnightLayersStrategy _knightStrategy;

    [Token(Token = "0x4000EF1")]
    [FieldOffset(Offset = "0x48")]
    private float _nextTimeCheckWannaFight;

    [Token(Token = "0x4000EF2")]
    [FieldOffset(Offset = "0x4C")]
    private Vector3 closestPosLeft;

    [Token(Token = "0x4000EF3")]
    [FieldOffset(Offset = "0x58")]
    private Vector3 closestPosRight;

    [Token(Token = "0x4000EF4")]
    [FieldOffset(Offset = "0x64")]
    private Vector3 posToTarget;

    [Token(Token = "0x4000EF5")]
    [FieldOffset(Offset = "0x70")]
    private float _activateTime;

    [Token(Token = "0x4000EF6")]
    [FieldOffset(Offset = "0x74")]
    private float _nextPosibleSimulator;

    [Token(Token = "0x4000EF7")]
    [FieldOffset(Offset = "0x78")]
    private readonly Dictionary<int, bool> _shooterPosGood;

    [Token(Token = "0x4000EF8")]
    [FieldOffset(Offset = "0x80")]
    private float _nextPosibleForceRecalc;

    [Token(Token = "0x4000EF9")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Action m_OnPositionsRecalculated;

    [Token(Token = "0x4000EFA")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private bool EnoughtHaveGoodCovers__BackingField;

    [Token(Token = "0x1700043F")]
    public bool EnoughtHaveGoodCovers
    {
        [Token(Token = "0x6001171")]
        [Address(RVA = "0xD53260", Offset = "0xD51C60", VA = "0x180D53260")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001171 nativeRVA=0xD53260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnoughtHaveGoodCovers__BackingField;
        }
        [Token(Token = "0x6001172")]
        [Address(RVA = "0xDC1FC0", Offset = "0xDC09C0", VA = "0x180DC1FC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001172 nativeRVA=0xDC1FC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EnoughtHaveGoodCovers__BackingField = value;
        }
    }

    [Token(Token = "0x17000440")]
    public Vector3? PointForBoss
    {
        [Token(Token = "0x6001173")]
        [Address(RVA = "0x2457860", Offset = "0x2456260", VA = "0x182457860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001173 token=0x6001173 RVA=0x2457860"); }
    }

    [Token(Token = "0x1400001D")]
    public event Action OnPositionsRecalculated
    {
        [Token(Token = "0x600116F")]
        [Address(RVA = "0x2457660", Offset = "0x2456060", VA = "0x182457660")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600116F token=0x600116F RVA=0x2457660"); }
        [Token(Token = "0x6001170")]
        [Address(RVA = "0x2457760", Offset = "0x2456160", VA = "0x182457760")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001170 token=0x6001170 RVA=0x2457760"); }
    }

    [Token(Token = "0x6001174")]
    [Address(RVA = "0x2457900", Offset = "0x2456300", VA = "0x182457900")]
    public BossKnight([NotNull] BotOwner owner, [NotNull] BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001174 token=0x6001174 RVA=0x2457900");
    }

    [Token(Token = "0x6001175")]
    [Address(RVA = "0x2457C80", Offset = "0x2456680", VA = "0x182457C80")]
    public bool CanStartUseStimulator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001175 token=0x6001175 RVA=0x2457C80");
    }

    [Token(Token = "0x6001176")]
    [Address(RVA = "0x2457CE0", Offset = "0x24566E0", VA = "0x182457CE0")]
    private void OnStartPeacefulMove(BotsPairData obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001176 token=0x6001176 RVA=0x2457CE0");
    }

    [Token(Token = "0x6001177")]
    [Address(RVA = "0x2457E30", Offset = "0x2456830", VA = "0x182457E30")]
    public void SomebodyUseStimulator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001177 token=0x6001177 RVA=0x2457E30");
    }

    [Token(Token = "0x6001178")]
    [Address(RVA = "0x2457E90", Offset = "0x2456890", VA = "0x182457E90", Slot = "4")]
    public override void SetPatrolMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001178 token=0x6001178 RVA=0x2457E90");
    }

    [Token(Token = "0x6001179")]
    [Address(RVA = "0x2458030", Offset = "0x2456A30", VA = "0x182458030", Slot = "5")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001179 token=0x6001179 RVA=0x2458030");
    }

    [Token(Token = "0x600117A")]
    [Address(RVA = "0x24581D0", Offset = "0x2456BD0", VA = "0x1824581D0")]
    private void OnSetStrategy(BaseBrain obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600117A token=0x600117A RVA=0x24581D0");
    }

    [Token(Token = "0x600117B")]
    [Address(RVA = "0x2458280", Offset = "0x2456C80", VA = "0x182458280")]
    private void RefreshStrategy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600117B token=0x600117B RVA=0x2458280");
    }

    [Token(Token = "0x600117C")]
    [Address(RVA = "0x24583C0", Offset = "0x2456DC0", VA = "0x1824583C0", Slot = "6")]
    public override void BossLogicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600117C token=0x600117C RVA=0x24583C0");
    }

    [Token(Token = "0x600117D")]
    [Address(RVA = "0x742B70", Offset = "0x741570", VA = "0x180742B70")]
    public void WannHeal(BotOwner healTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600117D token=0x600117D RVA=0x742B70");
    }

    [Token(Token = "0x600117E")]
    [Address(RVA = "0x2458480", Offset = "0x2456E80", VA = "0x182458480")]
    public void SetFightPosition(bool isGood, BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600117E token=0x600117E RVA=0x2458480");
    }

    [Token(Token = "0x600117F")]
    [Address(RVA = "0x2458750", Offset = "0x2457150", VA = "0x182458750", Slot = "7")]
    public override void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600117F token=0x600117F RVA=0x2458750");
    }

    [Token(Token = "0x6001180")]
    [Address(RVA = "0x24593A0", Offset = "0x2457DA0", VA = "0x1824593A0")]
    private bool IsEnoughtShootersPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001180 token=0x6001180 RVA=0x24593A0");
    }

    [Token(Token = "0x6001181")]
    [Address(RVA = "0x2459560", Offset = "0x2457F60", VA = "0x182459560")]
    private Dictionary<int, bool> Clone(Dictionary<int, bool> shooterPosGood)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001181 token=0x6001181 RVA=0x2459560");
    }

    [Token(Token = "0x6001182")]
    [Address(RVA = "0x2459780", Offset = "0x2458180", VA = "0x182459780")]
    private void ForceRecalcShootPos(int shootPosKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001182 token=0x6001182 RVA=0x2459780");
    }

    [Token(Token = "0x6001183")]
    [Address(RVA = "0x2459950", Offset = "0x2458350", VA = "0x182459950")]
    private Meds FindMedsToDropToBot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001183 token=0x6001183 RVA=0x2459950");
    }

    [Token(Token = "0x6001184")]
    [Address(RVA = "0x2459CE0", Offset = "0x24586E0", VA = "0x182459CE0")]
    private void OnGoalEnemyChanged(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001184 token=0x6001184 RVA=0x2459CE0");
    }

    [Token(Token = "0x6001185")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnFollowerStatusChange(IBotOwner botFollower, FollowerStatusChange status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001185 token=0x6001185 RVA=0x6C2000");
    }

    [Token(Token = "0x6001186")]
    [Address(RVA = "0x2459CF0", Offset = "0x24586F0", VA = "0x182459CF0")]
    [CanBeNull]
    private Dictionary<IBotOwner, Vector3> CalcOptimalPositions(List<Vector3> positions, List<IBotOwner> bots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001186 token=0x6001186 RVA=0x2459CF0");
    }

    [Token(Token = "0x6001187")]
    [Address(RVA = "0x245A130", Offset = "0x2458B30", VA = "0x18245A130")]
    private void UpdatePositions(bool anyway)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001187 token=0x6001187 RVA=0x245A130");
    }

    [Token(Token = "0x6001188")]
    [Address(RVA = "0x245A140", Offset = "0x2458B40", VA = "0x18245A140")]
    private void FindPositionsForFollowers(bool anyway)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001188 token=0x6001188 RVA=0x245A140");
    }

    [Token(Token = "0x6001189")]
    [Address(RVA = "0x245A9A0", Offset = "0x24593A0", VA = "0x18245A9A0")]
    private void CheckRecalcCore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001189 token=0x6001189 RVA=0x245A9A0");
    }

    [Token(Token = "0x600118A")]
    [Address(RVA = "0x245A9B0", Offset = "0x24593B0", VA = "0x18245A9B0", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600118A token=0x600118A RVA=0x245A9B0");
    }
}

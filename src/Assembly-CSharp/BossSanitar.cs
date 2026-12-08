// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x20002ED")]
public class BossSanitar : ABossLogic, IBossSanitar
{
    [Token(Token = "0x20002EE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass36_0
    {
        [Token(Token = "0x4000F52")]
        [FieldOffset(Offset = "0x10")]
        public int shootPosKey;

        [Token(Token = "0x6001216")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass36_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001216 token=0x6001216 RVA=0x6C2000");
        }

        [Token(Token = "0x6001217")]
        [Address(RVA = "0x7452D0", Offset = "0x743CD0", VA = "0x1807452D0")]
        internal bool _003CForceRecalcShootPos_003Eb__0(FollowerSanitarLayersStrategy x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001217 token=0x6001217 RVA=0x7452D0");
        }
    }

    [Token(Token = "0x4000F42")]
    private const float DIST_TO_C = 15f;

    [Token(Token = "0x4000F43")]
    private const float MIN_DIST_TO_ENEMY_SQRT = 100f;

    [Token(Token = "0x4000F44")]
    private const float TOTAL_PERIOD_USE_STIMULATORS = 10f;

    [Token(Token = "0x4000F45")]
    [FieldOffset(Offset = "0x20")]
    public Dictionary<IBotOwner, Vector3> FollowersPositions;

    [Token(Token = "0x4000F46")]
    [FieldOffset(Offset = "0x28")]
    public Action OnThrowRequest;

    [Token(Token = "0x4000F47")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<FollowerSanitarLayersStrategy> _botsFightLogics;

    [Token(Token = "0x4000F48")]
    [FieldOffset(Offset = "0x38")]
    private BossSanitarLayersStrategy _sanitarStrategy;

    [Token(Token = "0x4000F49")]
    [FieldOffset(Offset = "0x40")]
    private float _nextTimeCheckWannaFight;

    [Token(Token = "0x4000F4A")]
    [FieldOffset(Offset = "0x44")]
    private Vector3 closestPosLeft;

    [Token(Token = "0x4000F4B")]
    [FieldOffset(Offset = "0x50")]
    private Vector3 closestPosRight;

    [Token(Token = "0x4000F4C")]
    [FieldOffset(Offset = "0x5C")]
    private Vector3 posToTarget;

    [Token(Token = "0x4000F4D")]
    [FieldOffset(Offset = "0x68")]
    private float _nextPosibleSimulator;

    [Token(Token = "0x4000F4E")]
    [FieldOffset(Offset = "0x70")]
    private readonly Dictionary<int, bool> _shooterPosGood;

    [Token(Token = "0x4000F4F")]
    [FieldOffset(Offset = "0x78")]
    private float _nextPosibleForceRecalc;

    [Token(Token = "0x4000F50")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action m_OnPositionsRecalculated;

    [Token(Token = "0x4000F51")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private bool EnoughtHaveGoodCovers__BackingField;

    [Token(Token = "0x1700044E")]
    public bool EnoughtHaveGoodCovers
    {
        [Token(Token = "0x60011FE")]
        [Address(RVA = "0x742320", Offset = "0x740D20", VA = "0x180742320", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060011FE nativeRVA=0x742320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnoughtHaveGoodCovers__BackingField;
        }
        [Token(Token = "0x60011FF")]
        [Address(RVA = "0x742330", Offset = "0x740D30", VA = "0x180742330")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060011FF nativeRVA=0x742330.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EnoughtHaveGoodCovers__BackingField = value;
        }
    }

    [Token(Token = "0x1700044F")]
    public Vector3? PointForBoss
    {
        [Token(Token = "0x6001200")]
        [Address(RVA = "0x742340", Offset = "0x740D40", VA = "0x180742340", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001200 token=0x6001200 RVA=0x742340"); }
    }

    [Token(Token = "0x14000022")]
    public event Action OnPositionsRecalculated
    {
        [Token(Token = "0x60011FC")]
        [Address(RVA = "0x742120", Offset = "0x740B20", VA = "0x180742120")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011FC token=0x60011FC RVA=0x742120"); }
        [Token(Token = "0x60011FD")]
        [Address(RVA = "0x742220", Offset = "0x740C20", VA = "0x180742220")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011FD token=0x60011FD RVA=0x742220"); }
    }

    [Token(Token = "0x6001201")]
    [Address(RVA = "0x7423E0", Offset = "0x740DE0", VA = "0x1807423E0")]
    public BossSanitar([NotNull] BotOwner owner, [NotNull] BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001201 token=0x6001201 RVA=0x7423E0");
    }

    [Token(Token = "0x6001202")]
    [Address(RVA = "0x7426D0", Offset = "0x7410D0", VA = "0x1807426D0", Slot = "12")]
    public bool CanStartUseStimulator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001202 token=0x6001202 RVA=0x7426D0");
    }

    [Token(Token = "0x6001203")]
    [Address(RVA = "0x742730", Offset = "0x741130", VA = "0x180742730", Slot = "14")]
    public void SomebodyUseStimulator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001203 token=0x6001203 RVA=0x742730");
    }

    [Token(Token = "0x6001204")]
    [Address(RVA = "0x742790", Offset = "0x741190", VA = "0x180742790", Slot = "4")]
    public override void SetPatrolMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001204 token=0x6001204 RVA=0x742790");
    }

    [Token(Token = "0x6001205")]
    [Address(RVA = "0x7427F0", Offset = "0x7411F0", VA = "0x1807427F0", Slot = "5")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001205 token=0x6001205 RVA=0x7427F0");
    }

    [Token(Token = "0x6001206")]
    [Address(RVA = "0x7428C0", Offset = "0x7412C0", VA = "0x1807428C0")]
    private void OnSetStrategy(BaseBrain obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001206 token=0x6001206 RVA=0x7428C0");
    }

    [Token(Token = "0x6001207")]
    [Address(RVA = "0x742970", Offset = "0x741370", VA = "0x180742970")]
    private void RefreshStrategy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001207 token=0x6001207 RVA=0x742970");
    }

    [Token(Token = "0x6001208")]
    [Address(RVA = "0x742AB0", Offset = "0x7414B0", VA = "0x180742AB0", Slot = "6")]
    public override void BossLogicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001208 token=0x6001208 RVA=0x742AB0");
    }

    [Token(Token = "0x6001209")]
    [Address(RVA = "0x742B70", Offset = "0x741570", VA = "0x180742B70", Slot = "15")]
    public void WantAskHeal(BotOwner healTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001209 token=0x6001209 RVA=0x742B70");
    }

    [Token(Token = "0x600120A")]
    [Address(RVA = "0x742BA0", Offset = "0x7415A0", VA = "0x180742BA0", Slot = "13")]
    public void SetFightPosition(bool isGood, BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600120A token=0x600120A RVA=0x742BA0");
    }

    [Token(Token = "0x600120B")]
    [Address(RVA = "0x742E70", Offset = "0x741870", VA = "0x180742E70", Slot = "7")]
    public override void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600120B token=0x600120B RVA=0x742E70");
    }

    [Token(Token = "0x600120C")]
    [Address(RVA = "0x743AC0", Offset = "0x7424C0", VA = "0x180743AC0")]
    private bool IsEnoughtShootersPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600120C token=0x600120C RVA=0x743AC0");
    }

    [Token(Token = "0x600120D")]
    [Address(RVA = "0x743C80", Offset = "0x742680", VA = "0x180743C80")]
    private Dictionary<int, bool> Clone(Dictionary<int, bool> shooterPosGood)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600120D token=0x600120D RVA=0x743C80");
    }

    [Token(Token = "0x600120E")]
    [Address(RVA = "0x743EA0", Offset = "0x7428A0", VA = "0x180743EA0")]
    private void ForceRecalcShootPos(int shootPosKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600120E token=0x600120E RVA=0x743EA0");
    }

    [Token(Token = "0x600120F")]
    [Address(RVA = "0x743FB0", Offset = "0x7429B0", VA = "0x180743FB0")]
    private void OnGoalEnemyChanged(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600120F token=0x600120F RVA=0x743FB0");
    }

    [Token(Token = "0x6001210")]
    [Address(RVA = "0x743FC0", Offset = "0x7429C0", VA = "0x180743FC0")]
    private void OnFollowerStatusChange(IBotOwner botFollower, FollowerStatusChange status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001210 token=0x6001210 RVA=0x743FC0");
    }

    [Token(Token = "0x6001211")]
    [Address(RVA = "0x744430", Offset = "0x742E30", VA = "0x180744430")]
    [CanBeNull]
    private Dictionary<IBotOwner, Vector3> CalcOptimalPositions(List<Vector3> positions, List<IBotOwner> bots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001211 token=0x6001211 RVA=0x744430");
    }

    [Token(Token = "0x6001212")]
    [Address(RVA = "0x744870", Offset = "0x743270", VA = "0x180744870")]
    private void UpdatePositions(bool anyway)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001212 token=0x6001212 RVA=0x744870");
    }

    [Token(Token = "0x6001213")]
    [Address(RVA = "0x744880", Offset = "0x743280", VA = "0x180744880")]
    private void FindPositionsForFollowers(bool anyway)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001213 token=0x6001213 RVA=0x744880");
    }

    [Token(Token = "0x6001214")]
    [Address(RVA = "0x7450E0", Offset = "0x743AE0", VA = "0x1807450E0")]
    private void CheckRecalcCore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001214 token=0x6001214 RVA=0x7450E0");
    }

    [Token(Token = "0x6001215")]
    [Address(RVA = "0x7450F0", Offset = "0x743AF0", VA = "0x1807450F0", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001215 token=0x6001215 RVA=0x7450F0");
    }
}

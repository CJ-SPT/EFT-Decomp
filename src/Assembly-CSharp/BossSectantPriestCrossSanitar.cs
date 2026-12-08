// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002F0")]
public class BossSectantPriestCrossSanitar
    : BossWithStayFollowersPosition<SectantPrizrakLayersStrategy, SectantPredvestnikLayersStrategy>,
        IBossSanitar,
        IBossKojaniy
{
    [Token(Token = "0x4000F57")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private new Action m_OnPositionsRecalculated;

    [Token(Token = "0x4000F58")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action m_OnThrowRequest;

    [Token(Token = "0x4000F59")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly Vector3 LootPosition__BackingField;

    [Token(Token = "0x17000454")]
    public Vector3 LootPosition
    {
        [Token(Token = "0x6001236")]
        [Address(RVA = "0x746C50", Offset = "0x745650", VA = "0x180746C50", Slot = "40")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001236 token=0x6001236 RVA=0x746C50"); }
    }

    [Token(Token = "0x17000455")]
    public bool ShallAttack
    {
        [Token(Token = "0x6001237")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "41")]
        get
        {
            // Reimplemented token=0x06001237 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x14000023")]
    public override event Action OnPositionsRecalculated
    {
        [Token(Token = "0x6001229")]
        [Address(RVA = "0x7467D0", Offset = "0x7451D0", VA = "0x1807467D0", Slot = "16")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001229 token=0x6001229 RVA=0x7467D0"); }
        [Token(Token = "0x600122A")]
        [Address(RVA = "0x7468C0", Offset = "0x7452C0", VA = "0x1807468C0", Slot = "17")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600122A token=0x600122A RVA=0x7468C0"); }
    }

    [Token(Token = "0x14000024")]
    public event Action OnThrowRequest
    {
        [Token(Token = "0x6001234")]
        [Address(RVA = "0x746A70", Offset = "0x745470", VA = "0x180746A70", Slot = "37")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001234 token=0x6001234 RVA=0x746A70"); }
        [Token(Token = "0x6001235")]
        [Address(RVA = "0x746B60", Offset = "0x745560", VA = "0x180746B60", Slot = "38")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001235 token=0x6001235 RVA=0x746B60"); }
    }

    [Token(Token = "0x600122B")]
    [Address(RVA = "0x7469B0", Offset = "0x7453B0", VA = "0x1807469B0")]
    public BossSectantPriestCrossSanitar(BotOwner owner, BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600122B token=0x600122B RVA=0x7469B0");
    }

    [Token(Token = "0x600122C")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "27")]
    public bool CanStartUseStimulator()
    {
        // Reimplemented token=0x0600122C nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x600122D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "28")]
    public void SetFightPosition(bool b, BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600122D token=0x600122D RVA=0x6C2000");
    }

    [Token(Token = "0x600122E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "29")]
    public void SomebodyUseStimulator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600122E token=0x600122E RVA=0x6C2000");
    }

    [Token(Token = "0x600122F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "30")]
    public void WantAskHeal(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600122F token=0x600122F RVA=0x6C2000");
    }

    [Token(Token = "0x6001230")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "31")]
    public void SupressRequestTaken()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001230 token=0x6001230 RVA=0x6C2000");
    }

    [Token(Token = "0x6001231")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "32")]
    public bool CanStartSuppress()
    {
        // Reimplemented token=0x06001231 nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6001232")]
    [Address(RVA = "0x746A20", Offset = "0x745420", VA = "0x180746A20", Slot = "34")]
    public bool ISeeEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001232 token=0x6001232 RVA=0x746A20");
    }

    [Token(Token = "0x6001233")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "36")]
    public bool TooManyEnemies()
    {
        // Reimplemented token=0x06001233 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6001238")]
    [Address(RVA = "0x746C70", Offset = "0x745670", VA = "0x180746C70", Slot = "43")]
    public bool IsRunning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001238 token=0x6001238 RVA=0x746C70");
    }

    [Token(Token = "0x6001239")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "44")]
    public void SetWannaFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001239 token=0x6001239 RVA=0x6C2000");
    }

    [Token(Token = "0x600123A")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "45")]
    public bool IsNearLoot(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600123A token=0x600123A RVA=0x6C3680");
    }

    [Token(Token = "0x600123B")]
    [Address(RVA = "0x746CC0", Offset = "0x7456C0", VA = "0x180746CC0", Slot = "4")]
    public override void SetPatrolMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600123B token=0x600123B RVA=0x746CC0");
    }

    [Token(Token = "0x600123C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public override void BossLogicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600123C token=0x600123C RVA=0x6C2000");
    }

    [Token(Token = "0x600123D")]
    [Address(RVA = "0x746CE0", Offset = "0x7456E0", VA = "0x180746CE0", Slot = "20")]
    public override Vector3 GetTargetToLook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600123D token=0x600123D RVA=0x746CE0");
    }

    [Token(Token = "0x600123E")]
    [Address(RVA = "0x746D40", Offset = "0x745740", VA = "0x180746D40", Slot = "21")]
    protected override void SetLogicToFollower(SectantPrizrakLayersStrategy followerLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600123E token=0x600123E RVA=0x746D40");
    }

    [Token(Token = "0x600123F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    protected override void FindPositionsForFollowers(bool b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600123F token=0x600123F RVA=0x6C2000");
    }
}

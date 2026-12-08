// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004C9")]
public class SectantWarriorLayersStrategy : SectantCoreLayersStrategy
{
    [Serializable]
    [Token(Token = "0x20004CA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001A5A")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001A5B")]
        [FieldOffset(Offset = "0x8")]
        public static Func<bool> _003C_003E9__27_0;

        [Token(Token = "0x6002374")]
        [Address(RVA = "0x1A8B930", Offset = "0x1A8A330", VA = "0x181A8B930")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002374 token=0x6002374 RVA=0x1A8B930");
        }

        [Token(Token = "0x6002375")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002375 token=0x6002375 RVA=0x6C2000");
        }

        [Token(Token = "0x6002376")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
        internal bool _003C_002Ector_003Eb__27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002376 token=0x6002376 RVA=0x746A10");
        }
    }

    [Token(Token = "0x4001A41")]
    private const int MELEE_LOGIC = 1;

    [Token(Token = "0x4001A42")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x4001A43")]
    private const int TARGET_LOGIC = 3;

    [Token(Token = "0x4001A44")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x4001A45")]
    private const int RUN_STRIKE_LOGIC = 6;

    [Token(Token = "0x4001A46")]
    private const int LEAVE_LAYER = 7;

    [Token(Token = "0x4001A47")]
    private const int SUP_LOGIC = 8;

    [Token(Token = "0x4001A48")]
    private const int PATROL_UTILITY = 9;

    [Token(Token = "0x4001A49")]
    private const int KILLA_LOGIC = 10;

    [Token(Token = "0x4001A4A")]
    private const int WARNS_LAYER = 11;

    [Token(Token = "0x4001A4B")]
    private const int MALFUNCTION_LAYER = 12;

    [Token(Token = "0x4001A4C")]
    private const float RUN_STRIKE_PERIOD = 30f;

    [Token(Token = "0x4001A4D")]
    [FieldOffset(Offset = "0x58")]
    private readonly PatrolStayAtPositionLayerWithIndoor _patrolLogic;

    [Token(Token = "0x4001A4E")]
    [FieldOffset(Offset = "0x60")]
    private readonly SectantMeleeLayer _sectantMeleeLayer;

    [Token(Token = "0x4001A4F")]
    [FieldOffset(Offset = "0x68")]
    private readonly SectantRunAndStrikeLayer _runStrikeLogic;

    [Token(Token = "0x4001A50")]
    [FieldOffset(Offset = "0x70")]
    private readonly SectantSupSootLayer _supShoot;

    [Token(Token = "0x4001A51")]
    [FieldOffset(Offset = "0x78")]
    private float _nextCheckIsInside;

    [Token(Token = "0x4001A52")]
    [FieldOffset(Offset = "0x7C")]
    private float _returnToSupShoot;

    [Token(Token = "0x4001A53")]
    [FieldOffset(Offset = "0x80")]
    private bool _shallReturn;

    [Token(Token = "0x4001A54")]
    [FieldOffset(Offset = "0x88")]
    private BossSectantPriest _sectantBossData;

    [Token(Token = "0x4001A55")]
    [FieldOffset(Offset = "0x90")]
    private float _nextPosibleStrategyChange;

    [Token(Token = "0x4001A56")]
    [FieldOffset(Offset = "0x94")]
    private float _shootAndHideActivated;

    [Token(Token = "0x4001A57")]
    [FieldOffset(Offset = "0x98")]
    private readonly LeaveMapLayer _leave;

    [Token(Token = "0x4001A58")]
    [FieldOffset(Offset = "0xA0")]
    private bool _isInside;

    [Token(Token = "0x4001A59")]
    [FieldOffset(Offset = "0xA8")]
    private BotLighthouseKeeperFriendlySectantsLogic _lighthouseKeeperFriendlySectantsLogic;

    [Token(Token = "0x17000591")]
    public override BotOwner Bot
    {
        [Token(Token = "0x6002358")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002358 token=0x6002358 RVA=0x7397A0"); }
    }

    [Token(Token = "0x6002359")]
    [Address(RVA = "0x1A88F80", Offset = "0x1A87980", VA = "0x181A88F80")]
    public SectantWarriorLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002359 token=0x6002359 RVA=0x1A88F80");
    }

    [Token(Token = "0x600235A")]
    [Address(RVA = "0x1A89870", Offset = "0x1A88270", VA = "0x181A89870", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600235A token=0x600235A RVA=0x1A89870");
    }

    [Token(Token = "0x600235B")]
    [Address(RVA = "0x1A898D0", Offset = "0x1A882D0", VA = "0x181A898D0", Slot = "8")]
    public override void SetCorePosition(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600235B token=0x600235B RVA=0x1A898D0");
    }

    [Token(Token = "0x600235C")]
    [Address(RVA = "0x1A89960", Offset = "0x1A88360", VA = "0x181A89960", Slot = "12")]
    public override bool IsCurShootAndRun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600235C token=0x600235C RVA=0x1A89960");
    }

    [Token(Token = "0x600235D")]
    [Address(RVA = "0x1A899A0", Offset = "0x1A883A0", VA = "0x181A899A0")]
    public void ActivateMelee()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600235D token=0x600235D RVA=0x1A899A0");
    }

    [Token(Token = "0x600235E")]
    [Address(RVA = "0x1A89A20", Offset = "0x1A88420", VA = "0x181A89A20")]
    public void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600235E token=0x600235E RVA=0x1A89A20");
    }

    [Token(Token = "0x600235F")]
    [Address(RVA = "0x1A89DE0", Offset = "0x1A887E0", VA = "0x181A89DE0", Slot = "10")]
    public override void SetBoss(BossSectantPriest sectantPriest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600235F token=0x600235F RVA=0x1A89DE0");
    }

    [Token(Token = "0x6002360")]
    [Address(RVA = "0x1A8A160", Offset = "0x1A88B60", VA = "0x181A8A160", Slot = "11")]
    public override void SetAttackWithDelay(float delay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002360 token=0x6002360 RVA=0x1A8A160");
    }

    [Token(Token = "0x6002361")]
    [Address(RVA = "0x1A8A2A0", Offset = "0x1A88CA0", VA = "0x181A8A2A0", Slot = "4")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002361 token=0x6002361 RVA=0x1A8A2A0");
    }

    [Token(Token = "0x6002362")]
    [Address(RVA = "0x1A8A5A0", Offset = "0x1A88FA0", VA = "0x181A8A5A0", Slot = "13")]
    public override bool TryChangeToMelee()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002362 token=0x6002362 RVA=0x1A8A5A0");
    }

    [Token(Token = "0x6002363")]
    [Address(RVA = "0x1A8A620", Offset = "0x1A89020", VA = "0x181A8A620")]
    public bool CanRunToEnemyWithShortPath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002363 token=0x6002363 RVA=0x1A8A620");
    }

    [Token(Token = "0x6002364")]
    [Address(RVA = "0x1A8A640", Offset = "0x1A89040", VA = "0x181A8A640")]
    public void ReturnToSupportShoot(float secPeriod)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002364 token=0x6002364 RVA=0x1A8A640");
    }

    [Token(Token = "0x6002365")]
    [Address(RVA = "0x1A8A6B0", Offset = "0x1A890B0", VA = "0x181A8A6B0", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002365 token=0x6002365 RVA=0x1A8A6B0");
    }

    [Token(Token = "0x6002366")]
    [Address(RVA = "0x1A8A6F0", Offset = "0x1A890F0", VA = "0x181A8A6F0")]
    protected void CheckIsInside()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002366 token=0x6002366 RVA=0x1A8A6F0");
    }

    [Token(Token = "0x6002367")]
    [Address(RVA = "0x1A8AA60", Offset = "0x1A89460", VA = "0x181A8AA60")]
    private void BossDied(EDamageType obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002367 token=0x6002367 RVA=0x1A8AA60");
    }

    [Token(Token = "0x6002368")]
    [Address(RVA = "0x1A8AAC0", Offset = "0x1A894C0", VA = "0x181A8AAC0")]
    private void AcivateSupportShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002368 token=0x6002368 RVA=0x1A8AAC0");
    }

    [Token(Token = "0x6002369")]
    [Address(RVA = "0x1A8AB40", Offset = "0x1A89540", VA = "0x181A8AB40")]
    private void AcivateShootAndRun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002369 token=0x6002369 RVA=0x1A8AB40");
    }

    [Token(Token = "0x600236A")]
    [Address(RVA = "0x1A8ABC0", Offset = "0x1A895C0", VA = "0x181A8ABC0")]
    private void OnGoalEnemyChanged(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600236A token=0x600236A RVA=0x1A8ABC0");
    }

    [Token(Token = "0x600236B")]
    [Address(RVA = "0x1A8ABE0", Offset = "0x1A895E0", VA = "0x181A8ABE0")]
    private void OnSpottedByHit(Vector3? obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600236B token=0x600236B RVA=0x1A8ABE0");
    }

    [Token(Token = "0x600236C")]
    [Address(RVA = "0x1A8ACE0", Offset = "0x1A896E0", VA = "0x181A8ACE0")]
    private void OnTriggerPressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600236C token=0x600236C RVA=0x1A8ACE0");
    }

    [Token(Token = "0x600236D")]
    [Address(RVA = "0x1A8AD10", Offset = "0x1A89710", VA = "0x181A8AD10")]
    private void OnPeaceChange(bool isPeace)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600236D token=0x600236D RVA=0x1A8AD10");
    }

    [Token(Token = "0x600236E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnGetHit(DamageInfo arg1, EBodyPart arg2, float arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600236E token=0x600236E RVA=0x6C2000");
    }

    [Token(Token = "0x600236F")]
    [Address(RVA = "0x1A8AD30", Offset = "0x1A89730", VA = "0x181A8AD30")]
    private void TryActivateShootANdRun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600236F token=0x600236F RVA=0x1A8AD30");
    }

    [Token(Token = "0x6002370")]
    [Address(RVA = "0x1A8AE10", Offset = "0x1A89810", VA = "0x181A8AE10")]
    private void OnBulletNear(BotOwner bot, IPlayer source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002370 token=0x6002370 RVA=0x1A8AE10");
    }

    [Token(Token = "0x6002371")]
    [Address(RVA = "0x1A8AE80", Offset = "0x1A89880", VA = "0x181A8AE80")]
    private bool TryChangeStrategy(Action changeAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002371 token=0x6002371 RVA=0x1A8AE80");
    }

    [Token(Token = "0x6002372")]
    [Address(RVA = "0x1A8AF80", Offset = "0x1A89980", VA = "0x181A8AF80")]
    private void BossLeave(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002372 token=0x6002372 RVA=0x1A8AF80");
    }

    [Token(Token = "0x6002373")]
    [Address(RVA = "0x1A8AFD0", Offset = "0x1A899D0", VA = "0x181A8AFD0", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002373 token=0x6002373 RVA=0x1A8AFD0");
    }
}

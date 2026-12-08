// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000454")]
public class SectantMeleeLayer : AbstractSectantLayerFight
{
    [Token(Token = "0x4001696")]
    public const float SDIST_TREE_CLOSE = 900f;

    [Token(Token = "0x4001697")]
    public const float SDIST_TREE_CLOSE_LONG = 2025f;

    [Token(Token = "0x4001698")]
    public const float UNDER_FIRE_DELTA = 30f;

    [Token(Token = "0x4001699")]
    private const float BULLET_DIST_ATTACK = 15f;

    [Token(Token = "0x400169A")]
    private const float BULLETFEAL_PERIOD_SEC = 10f;

    [Token(Token = "0x400169B")]
    private const float CHANCE_RUN_IS_TOO_CLOSE_100 = 50f;

    [Token(Token = "0x400169C")]
    private const float CHANCE_RUN_ZIG_ZAG = 50f;

    [Token(Token = "0x400169D")]
    public const float COVER_MIN_MAX_DIST_ENEMY_OUT = 25f;

    [Token(Token = "0x400169E")]
    public const float COVER_MIN_MAX_DIST_ENEMY_IN = 10f;

    [Token(Token = "0x400169F")]
    private const float CLOSE_COVER_AFTER_ATTACK_SEC = 10f;

    [Token(Token = "0x40016A0")]
    private const float COVER_MIN_DIST_ENEMY = 4f;

    [Token(Token = "0x40016A1")]
    private const float TRULY_DIST_ATTACK_IN = 7f;

    [Token(Token = "0x40016A2")]
    private const float TRULY_DIST_ATTACK_OUT = 8f;

    [Token(Token = "0x40016A3")]
    [FieldOffset(Offset = "0x90")]
    private float _trulyDistAttack;

    [Token(Token = "0x40016A4")]
    private const float COVER_MIN_MAX_DIST_ENEMY = 25f;

    [Token(Token = "0x40016A5")]
    private const float DIST_HIT_ANYWAY = 3f;

    [Token(Token = "0x40016A6")]
    private const float KNIFE_ATTACK_PERIOD = 10f;

    [Token(Token = "0x40016A7")]
    private const float LOOK_TO_SECTANT_PERIOD = 2f;

    [Token(Token = "0x40016A8")]
    private const float MAX_KNIFE_ATTACK_DURATION = 9f;

    [Token(Token = "0x40016A9")]
    private const float REVANGE_MELEE_DIST = 40f;

    [Token(Token = "0x40016AA")]
    private const float TRULY_DIST_ATTACK = 8f;

    [Token(Token = "0x40016AB")]
    private const float TRULY_DIST_ATTACK_BACK = 15f;

    [Token(Token = "0x40016AC")]
    [FieldOffset(Offset = "0x94")]
    private float _lastBulletNear;

    [Token(Token = "0x40016AD")]
    [FieldOffset(Offset = "0x98")]
    private BossSectantPriest _bossSectant;

    [Token(Token = "0x40016AE")]
    [FieldOffset(Offset = "0xA0")]
    private float _nextTimeCheckCover;

    [Token(Token = "0x40016AF")]
    [FieldOffset(Offset = "0xA4")]
    private float _startMeleeAttack;

    [Token(Token = "0x40016B0")]
    [FieldOffset(Offset = "0xA8")]
    private Vector3 _corePoint;

    [Token(Token = "0x40016B1")]
    [FieldOffset(Offset = "0xB8")]
    private readonly SectantWarriorLayersStrategy _warrior;

    [Token(Token = "0x40016B2")]
    [FieldOffset(Offset = "0xC0")]
    private float _nextPathCheck;

    [Token(Token = "0x40016B3")]
    [FieldOffset(Offset = "0xC4")]
    private bool _lastPathCheck;

    [Token(Token = "0x40016B4")]
    [FieldOffset(Offset = "0xC8")]
    private float _nextCoverFarPeriodEnd;

    [Token(Token = "0x40016B5")]
    [FieldOffset(Offset = "0xCC")]
    private bool _endCauseMinorRndPeriod;

    [Token(Token = "0x40016B6")]
    [FieldOffset(Offset = "0xD0")]
    private float _endRavangeTime;

    [Token(Token = "0x40016B7")]
    [FieldOffset(Offset = "0xD4")]
    private bool _isIndoor;

    [Token(Token = "0x40016B8")]
    [FieldOffset(Offset = "0xD8")]
    private float _chanceRunZigZag;

    [Token(Token = "0x40016B9")]
    [FieldOffset(Offset = "0xE0")]
    private string _shortName;

    [Token(Token = "0x40016BA")]
    private const float MAX_KNIFE_ATTACK_DURATION_OUT = 9f;

    [Token(Token = "0x40016BB")]
    private const float MAX_KNIFE_ATTACK_DURATION_IN = 15f;

    [Token(Token = "0x40016BC")]
    [FieldOffset(Offset = "0xE8")]
    private float _maxKnifeProcess;

    [Token(Token = "0x40016BD")]
    [FieldOffset(Offset = "0xF0")]
    private AIPeriodAction _changeAct;

    [Token(Token = "0x17000573")]
    private float IndoorDistNotToAttack
    {
        [Token(Token = "0x6001FF5")]
        [Address(RVA = "0x1891170", Offset = "0x188FB70", VA = "0x181891170")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FF5 token=0x6001FF5 RVA=0x1891170"); }
    }

    [Token(Token = "0x6001FF6")]
    [Address(RVA = "0x18911B0", Offset = "0x188FBB0", VA = "0x1818911B0")]
    public SectantMeleeLayer(BotOwner bot, int priority, SectantWarriorLayersStrategy warrior)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FF6 token=0x6001FF6 RVA=0x18911B0");
    }

    [Token(Token = "0x6001FF7")]
    [Address(RVA = "0x1891430", Offset = "0x188FE30", VA = "0x181891430")]
    private void DoChnageToMelee()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FF7 token=0x6001FF7 RVA=0x1891430");
    }

    [Token(Token = "0x6001FF8")]
    [Address(RVA = "0x1891480", Offset = "0x188FE80", VA = "0x181891480", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FF8 token=0x6001FF8 RVA=0x1891480");
    }

    [Token(Token = "0x6001FF9")]
    [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50", Slot = "12")]
    public override string Name()
    {
        // Reimplemented token=0x06001FF9 nativeRVA=0x722E50.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._shortName;
    }

    [Token(Token = "0x6001FFA")]
    [Address(RVA = "0x1891540", Offset = "0x188FF40", VA = "0x181891540", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FFA token=0x6001FFA RVA=0x1891540");
    }

    [Token(Token = "0x6001FFB")]
    [Address(RVA = "0x1891670", Offset = "0x1890070", VA = "0x181891670")]
    public void SetInside(bool isIndoorZone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FFB token=0x6001FFB RVA=0x1891670");
    }

    [Token(Token = "0x6001FFC")]
    [Address(RVA = "0x1891790", Offset = "0x1890190", VA = "0x181891790")]
    public void SetRavangeMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FFC token=0x6001FFC RVA=0x1891790");
    }

    [Token(Token = "0x6001FFD")]
    [Address(RVA = "0x18917F0", Offset = "0x18901F0", VA = "0x1818917F0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FFD token=0x6001FFD RVA=0x18917F0");
    }

    [Token(Token = "0x6001FFE")]
    [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
    public void SetBoss(BossSectantPriest sectantPriest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FFE token=0x6001FFE RVA=0x722AA0");
    }

    [Token(Token = "0x6001FFF")]
    [Address(RVA = "0x1891E60", Offset = "0x1890860", VA = "0x181891E60")]
    public void SetCorePosition(Vector3 corePoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FFF token=0x6001FFF RVA=0x1891E60");
    }

    [Token(Token = "0x6002000")]
    [Address(RVA = "0x18921B0", Offset = "0x1890BB0", VA = "0x1818921B0", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002000 token=0x6002000 RVA=0x18921B0");
    }

    [Token(Token = "0x6002001")]
    [Address(RVA = "0x1892B30", Offset = "0x1891530", VA = "0x181892B30")]
    public bool CanRunToEnemyWithShortPath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002001 token=0x6002001 RVA=0x1892B30");
    }

    [Token(Token = "0x6002002")]
    [Address(RVA = "0x1892F00", Offset = "0x1891900", VA = "0x181892F00")]
    public bool IsCoverGoodForRun(CustomNavigationPoint targetCustomNavigPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002002 token=0x6002002 RVA=0x1892F00");
    }

    [Token(Token = "0x6002003")]
    [Address(RVA = "0x1893030", Offset = "0x1891A30", VA = "0x181893030", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002003 token=0x6002003 RVA=0x1893030");
    }

    [Token(Token = "0x6002004")]
    [Address(RVA = "0x18932D0", Offset = "0x1891CD0", VA = "0x1818932D0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002004 token=0x6002004 RVA=0x18932D0");
    }

    [Token(Token = "0x6002005")]
    [Address(RVA = "0x13E05C0", Offset = "0x13DEFC0", VA = "0x1813E05C0", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002005 token=0x6002005 RVA=0x13E05C0");
    }

    [Token(Token = "0x6002006")]
    [Address(RVA = "0x1893770", Offset = "0x1892170", VA = "0x181893770", Slot = "51")]
    protected override AICoreActionEnd EndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002006 token=0x6002006 RVA=0x1893770");
    }

    [Token(Token = "0x6002007")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnEnemyHitted(BotOwner arg1, Player trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002007 token=0x6002007 RVA=0x6C2000");
    }

    [Token(Token = "0x6002008")]
    [Address(RVA = "0x18938B0", Offset = "0x18922B0", VA = "0x1818938B0")]
    private void NextCoverFar()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002008 token=0x6002008 RVA=0x18938B0");
    }

    [Token(Token = "0x6002009")]
    [Address(RVA = "0x1893920", Offset = "0x1892320", VA = "0x181893920")]
    private void OnBulletNear(BotOwner bot, IPlayer source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002009 token=0x6002009 RVA=0x1893920");
    }

    [Token(Token = "0x600200A")]
    [Address(RVA = "0x1893980", Offset = "0x1892380", VA = "0x181893980")]
    private bool CanHitNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600200A token=0x600200A RVA=0x1893980");
    }

    [Token(Token = "0x600200B")]
    [Address(RVA = "0x1893D30", Offset = "0x1892730", VA = "0x181893D30")]
    private bool CoverIsBad()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600200B token=0x600200B RVA=0x1893D30");
    }

    [Token(Token = "0x600200C")]
    [Address(RVA = "0x1893E40", Offset = "0x1892840", VA = "0x181893E40")]
    private bool CheckIsGoodForHide(CustomNavigationPoint pointOfSearch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600200C token=0x600200C RVA=0x1893E40");
    }

    [Token(Token = "0x600200D")]
    [Address(RVA = "0x1893EF0", Offset = "0x18928F0", VA = "0x181893EF0")]
    private bool IsAtDifferentObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600200D token=0x600200D RVA=0x1893EF0");
    }

    [Token(Token = "0x600200E")]
    [Address(RVA = "0x1893FE0", Offset = "0x18929E0", VA = "0x181893FE0")]
    private BotLogicDecision TryAttackWithKnife(bool anyway = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600200E token=0x600200E RVA=0x1893FE0");
    }

    [Token(Token = "0x600200F")]
    [Address(RVA = "0x1894650", Offset = "0x1893050", VA = "0x181894650", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600200F token=0x600200F RVA=0x1894650");
    }
}

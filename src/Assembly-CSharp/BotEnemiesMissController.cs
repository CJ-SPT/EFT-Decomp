// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;

[Token(Token = "0x20004DD")]
public class BotEnemiesMissController : BotData
{
    [Token(Token = "0x4001AB9")]
    private const string MissLogSameRole = "[BotEnemiesMiss|SameRole]";

    [Token(Token = "0x4001ABA")]
    private const string MissLogSameGroup = "[BotEnemiesMiss|SameGroup]";

    [Token(Token = "0x4001ABB")]
    private const string MissLogSharedFireMiss = "[BotEnemiesMiss|SharedFireIndexMiss]";

    [Token(Token = "0x4001ABC")]
    private const string MissLogTransitionProneStand = "[BotEnemiesMiss|TransitionProneStand]";

    [Token(Token = "0x4001ABD")]
    private const string MissLogTransitionLowPose = "[BotEnemiesMiss|TransitionLowPose]";

    [Token(Token = "0x4001ABE")]
    private const string MissLogAfterSprint = "[BotEnemiesMiss|AfterSprint]";

    [Token(Token = "0x4001ABF")]
    private const string MissLogHeadRange = "[BotEnemiesMiss|HeadLongRange]";

    [Token(Token = "0x4001AC0")]
    private const string MissLogMovePath = "[BotEnemiesMiss|MovePath]";

    [Token(Token = "0x4001AC1")]
    private const string MissLogAimBudget = "[BotEnemiesMiss|AimMissBudget]";

    [Token(Token = "0x4001AC2")]
    [FieldOffset(Offset = "0x18")]
    private BotEnemiesController _botEnemies;

    [Token(Token = "0x4001AC3")]
    [FieldOffset(Offset = "0x20")]
    private float _lastEndWay;

    [Token(Token = "0x4001AC4")]
    [FieldOffset(Offset = "0x24")]
    private float PERIOD_AFTER_ENDS_SPRINT;

    [Token(Token = "0x4001AC5")]
    [FieldOffset(Offset = "0x28")]
    private int _afterSprintShootsMissRemain;

    [Token(Token = "0x4001AC6")]
    [FieldOffset(Offset = "0x2C")]
    private int _lastFireIndex;

    [Token(Token = "0x4001AC7")]
    [FieldOffset(Offset = "0x30")]
    private bool _lastGets;

    [Token(Token = "0x4001AC8")]
    [FieldOffset(Offset = "0x34")]
    private float _shouldMissOnDist;

    [Token(Token = "0x17000599")]
    private bool _shouldMissOnSameBot
    {
        [Token(Token = "0x60023DC")]
        [Address(RVA = "0x1A945F0", Offset = "0x1A92FF0", VA = "0x181A945F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023DC token=0x60023DC RVA=0x1A945F0"); }
    }

    [Token(Token = "0x1700059A")]
    private bool _shouldMissOnSameGroup
    {
        [Token(Token = "0x60023DD")]
        [Address(RVA = "0x1A94630", Offset = "0x1A93030", VA = "0x181A94630")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023DD token=0x60023DD RVA=0x1A94630"); }
    }

    [Token(Token = "0x1700059B")]
    private bool _shouldMissAfterSprint
    {
        [Token(Token = "0x60023DE")]
        [Address(RVA = "0x1A94670", Offset = "0x1A93070", VA = "0x181A94670")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023DE token=0x60023DE RVA=0x1A94670"); }
    }

    [Token(Token = "0x1700059C")]
    private bool _shouldMissToHead
    {
        [Token(Token = "0x60023DF")]
        [Address(RVA = "0x1A946B0", Offset = "0x1A930B0", VA = "0x181A946B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023DF token=0x60023DF RVA=0x1A946B0"); }
    }

    [Token(Token = "0x1700059D")]
    private bool _shouldMissOnMove
    {
        [Token(Token = "0x60023E0")]
        [Address(RVA = "0x1A946F0", Offset = "0x1A930F0", VA = "0x181A946F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023E0 token=0x60023E0 RVA=0x1A946F0"); }
    }

    [Token(Token = "0x1700059E")]
    private bool _shouldMissOnTransitions
    {
        [Token(Token = "0x60023E1")]
        [Address(RVA = "0x1A94730", Offset = "0x1A93130", VA = "0x181A94730")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023E1 token=0x60023E1 RVA=0x1A94730"); }
    }

    [Token(Token = "0x1700059F")]
    private float _allMissDist
    {
        [Token(Token = "0x60023E2")]
        [Address(RVA = "0x1A94770", Offset = "0x1A93170", VA = "0x181A94770")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023E2 token=0x60023E2 RVA=0x1A94770"); }
    }

    [Token(Token = "0x60023E3")]
    [Address(RVA = "0x1A947B0", Offset = "0x1A931B0", VA = "0x181A947B0")]
    public BotEnemiesMissController(BotEnemiesController botEnemiesController, BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023E3 token=0x60023E3 RVA=0x1A947B0");
    }

    [Token(Token = "0x60023E4")]
    [Address(RVA = "0x1A94880", Offset = "0x1A93280", VA = "0x181A94880")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023E4 token=0x60023E4 RVA=0x1A94880");
    }

    [Token(Token = "0x60023E5")]
    [Address(RVA = "0x1A94A10", Offset = "0x1A93410", VA = "0x181A94A10")]
    private void OnWayChanged(bool obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023E5 token=0x60023E5 RVA=0x1A94A10");
    }

    [Token(Token = "0x60023E6")]
    [Address(RVA = "0x1A94B40", Offset = "0x1A93540", VA = "0x181A94B40")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023E6 token=0x60023E6 RVA=0x1A94B40");
    }

    [Token(Token = "0x60023E7")]
    [Address(RVA = "0x1A94D80", Offset = "0x1A93780", VA = "0x181A94D80")]
    public bool ShouldApplyDamage(Player target, DamageInfo damage, EBodyPart bodyPartType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023E7 token=0x60023E7 RVA=0x1A94D80");
    }

    [Token(Token = "0x60023E8")]
    [Address(RVA = "0x1A98960", Offset = "0x1A97360", VA = "0x181A98960")]
    private bool ShouldMiss(EnemyInfo info, DamageInfo damage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023E8 token=0x60023E8 RVA=0x1A98960");
    }
}

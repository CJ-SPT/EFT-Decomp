// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200040E")]
public class InfectedAttackLayer : BaseLogicLayer
{
    [Token(Token = "0x200040F")]
    public enum EZombieMode
    {
        [Token(Token = "0x4001505")]
        Slow = 1,

        [Token(Token = "0x4001506")]
        Fast,

        [Token(Token = "0x4001507")]
        Shooting,
    }

    [Token(Token = "0x40014F8")]
    [FieldOffset(Offset = "0x90")]
    private float _talk;

    [Token(Token = "0x40014F9")]
    private const float MELEE_ATTACK_DIST = 4f;

    [Token(Token = "0x40014FA")]
    [FieldOffset(Offset = "0x94")]
    private EZombieMode _currentZombieMode;

    [Token(Token = "0x40014FB")]
    [FieldOffset(Offset = "0x98")]
    private float _holdAfterMeleeAttackStop;

    [Token(Token = "0x40014FC")]
    [FieldOffset(Offset = "0x9C")]
    private float _meleeAttackStop;

    [Token(Token = "0x40014FD")]
    [FieldOffset(Offset = "0xA0")]
    private float _startMelee;

    [Token(Token = "0x40014FE")]
    [FieldOffset(Offset = "0xA4")]
    private float _lastEnemyReportTime;

    [Token(Token = "0x40014FF")]
    [FieldOffset(Offset = "0xA8")]
    private float _waitFor;

    [Token(Token = "0x4001500")]
    private const float ENEMY_REPORT_PERIOD = 10f;

    [Token(Token = "0x4001501")]
    public const float MIN_TALK_DELAY = 1f;

    [Token(Token = "0x4001502")]
    public const float MAX_TALK_DELAY = 3f;

    [Token(Token = "0x4001503")]
    [FieldOffset(Offset = "0xAC")]
    private float _callTime;

    [Token(Token = "0x17000562")]
    public EZombieMode CurrentZombieMode
    {
        [Token(Token = "0x6001CB6")]
        [Address(RVA = "0x13E9B80", Offset = "0x13E8580", VA = "0x1813E9B80")]
        get
        {
            // Reimplemented token=0x06001CB6 nativeRVA=0x13E9B80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentZombieMode;
        }
    }

    [Token(Token = "0x6001CB7")]
    [Address(RVA = "0x13E9B90", Offset = "0x13E8590", VA = "0x1813E9B90")]
    public InfectedAttackLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CB7 token=0x6001CB7 RVA=0x13E9B90");
    }

    [Token(Token = "0x6001CB8")]
    [Address(RVA = "0x13E9BB0", Offset = "0x13E85B0", VA = "0x1813E9BB0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CB8 token=0x6001CB8 RVA=0x13E9BB0");
    }

    [Token(Token = "0x6001CB9")]
    [Address(RVA = "0x13EA030", Offset = "0x13E8A30", VA = "0x1813EA030")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetSlowMeleeZombieDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CB9 token=0x6001CB9 RVA=0x13EA030");
    }

    [Token(Token = "0x6001CBA")]
    [Address(RVA = "0x13EA1E0", Offset = "0x13E8BE0", VA = "0x1813EA1E0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetFastMeleeZombieDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CBA token=0x6001CBA RVA=0x13EA1E0");
    }

    [Token(Token = "0x6001CBB")]
    [Address(RVA = "0x13EA390", Offset = "0x13E8D90", VA = "0x1813EA390", Slot = "13")]
    protected override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CBB token=0x6001CBB RVA=0x13EA390");
    }

    [Token(Token = "0x6001CBC")]
    [Address(RVA = "0x13EA510", Offset = "0x13E8F10", VA = "0x1813EA510", Slot = "78")]
    protected override AICoreActionEnd EndGoToEnemyZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CBC token=0x6001CBC RVA=0x13EA510");
    }

    [Token(Token = "0x6001CBD")]
    [Address(RVA = "0x13EA6A0", Offset = "0x13E90A0", VA = "0x1813EA6A0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetSlowShootingZombieDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CBD token=0x6001CBD RVA=0x13EA6A0");
    }

    [Token(Token = "0x6001CBE")]
    [Address(RVA = "0x13EA870", Offset = "0x13E9270", VA = "0x1813EA870")]
    public void SetZombieMode(EZombieMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CBE token=0x6001CBE RVA=0x13EA870");
    }

    [Token(Token = "0x6001CBF")]
    [Address(RVA = "0x13EA880", Offset = "0x13E9280", VA = "0x1813EA880")]
    private void TryReportEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CBF token=0x6001CBF RVA=0x13EA880");
    }

    [Token(Token = "0x6001CC0")]
    [Address(RVA = "0x13EAA00", Offset = "0x13E9400", VA = "0x1813EAA00", Slot = "28")]
    protected override AICoreActionEnd EndRunToEnemyZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CC0 token=0x6001CC0 RVA=0x13EAA00");
    }

    [Token(Token = "0x6001CC1")]
    [Address(RVA = "0x13EAB90", Offset = "0x13E9590", VA = "0x1813EAB90", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CC1 token=0x6001CC1 RVA=0x13EAB90");
    }

    [Token(Token = "0x6001CC2")]
    [Address(RVA = "0x13EAD60", Offset = "0x13E9760", VA = "0x1813EAD60", Slot = "51")]
    protected override AICoreActionEnd EndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CC2 token=0x6001CC2 RVA=0x13EAD60");
    }

    [Token(Token = "0x6001CC3")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CC3 token=0x6001CC3 RVA=0xF21D40");
    }

    [Token(Token = "0x6001CC4")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CC4 token=0x6001CC4 RVA=0xF21D40");
    }

    [Token(Token = "0x6001CC5")]
    [Address(RVA = "0x13EB030", Offset = "0x13E9A30", VA = "0x1813EB030", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CC5 token=0x6001CC5 RVA=0x13EB030");
    }

    [Token(Token = "0x6001CC6")]
    [Address(RVA = "0x13EB0E0", Offset = "0x13E9AE0", VA = "0x1813EB0E0", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CC6 token=0x6001CC6 RVA=0x13EB0E0");
    }

    [Token(Token = "0x6001CC7")]
    [Address(RVA = "0x13EB160", Offset = "0x13E9B60", VA = "0x1813EB160")]
    public void Call()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CC7 token=0x6001CC7 RVA=0x13EB160");
    }

    [Token(Token = "0x6001CC8")]
    [Address(RVA = "0x13EB1C0", Offset = "0x13E9BC0", VA = "0x1813EB1C0")]
    private bool KnowAboutEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CC8 token=0x6001CC8 RVA=0x13EB1C0");
    }

    [Token(Token = "0x6001CC9")]
    [Address(RVA = "0x13EB2D0", Offset = "0x13E9CD0", VA = "0x1813EB2D0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CC9 token=0x6001CC9 RVA=0x13EB2D0");
    }

    [Token(Token = "0x6001CCA")]
    [Address(RVA = "0x13EB3F0", Offset = "0x13E9DF0", VA = "0x1813EB3F0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CCA token=0x6001CCA RVA=0x13EB3F0");
    }
}

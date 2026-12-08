// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003E1")]
public class DebugLogicLayer : BaseLogicLayer
{
    [Token(Token = "0x4001413")]
    [FieldOffset(Offset = "0x90")]
    public DebugBotDesition Desition;

    [Token(Token = "0x4001414")]
    [FieldOffset(Offset = "0x98")]
    private AIPeriodAction _checkEnemies;

    [Token(Token = "0x6001AC2")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public DebugLogicLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC2 token=0x6001AC2 RVA=0xF206C0");
    }

    [Token(Token = "0x6001AC3")]
    [Address(RVA = "0x10B4420", Offset = "0x10B2E20", VA = "0x1810B4420", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC3 token=0x6001AC3 RVA=0x10B4420");
    }

    [Token(Token = "0x6001AC4")]
    [Address(RVA = "0x10B4B00", Offset = "0x10B3500", VA = "0x1810B4B00", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC4 token=0x6001AC4 RVA=0x10B4B00");
    }

    [Token(Token = "0x6001AC5")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x06001AC5 nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6001AC6")]
    [Address(RVA = "0xF20700", Offset = "0xF1F100", VA = "0x180F20700", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC6 token=0x6001AC6 RVA=0xF20700");
    }

    [Token(Token = "0x6001AC7")]
    [Address(RVA = "0x10B4B40", Offset = "0x10B3540", VA = "0x1810B4B40", Slot = "87")]
    protected override AICoreActionEnd EndDebugMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC7 token=0x6001AC7 RVA=0x10B4B40");
    }

    [Token(Token = "0x6001AC8")]
    [Address(RVA = "0x10B4B60", Offset = "0x10B3560", VA = "0x1810B4B60", Slot = "88")]
    protected override AICoreActionEnd EndDebugRun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC8 token=0x6001AC8 RVA=0x10B4B60");
    }

    [Token(Token = "0x6001AC9")]
    [Address(RVA = "0x10B4B80", Offset = "0x10B3580", VA = "0x1810B4B80", Slot = "89")]
    protected override AICoreActionEnd EndDebugDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC9 token=0x6001AC9 RVA=0x10B4B80");
    }

    [Token(Token = "0x6001ACA")]
    [Address(RVA = "0x10B4BA0", Offset = "0x10B35A0", VA = "0x1810B4BA0", Slot = "90")]
    protected override AICoreActionEnd EndDebugTake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ACA token=0x6001ACA RVA=0x10B4BA0");
    }

    [Token(Token = "0x6001ACB")]
    [Address(RVA = "0x10B4BC0", Offset = "0x10B35C0", VA = "0x1810B4BC0", Slot = "91")]
    protected override AICoreActionEnd EndDebugGestus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ACB token=0x6001ACB RVA=0x10B4BC0");
    }

    [Token(Token = "0x6001ACC")]
    [Address(RVA = "0x10B4BE0", Offset = "0x10B35E0", VA = "0x1810B4BE0", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ACC token=0x6001ACC RVA=0x10B4BE0");
    }

    [Token(Token = "0x6001ACD")]
    [Address(RVA = "0x10B4C00", Offset = "0x10B3600", VA = "0x1810B4C00", Slot = "38")]
    protected override AICoreActionEnd EndAttackMovingFlankToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ACD token=0x6001ACD RVA=0x10B4C00");
    }

    [Token(Token = "0x6001ACE")]
    [Address(RVA = "0x10B4DB0", Offset = "0x10B37B0", VA = "0x1810B4DB0")]
    private void PeriodFindAllEnemies()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ACE token=0x6001ACE RVA=0x10B4DB0");
    }

    [Token(Token = "0x6001ACF")]
    [Address(RVA = "0x10B4F30", Offset = "0x10B3930", VA = "0x1810B4F30")]
    private void CheatGetAllEnemies()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ACF token=0x6001ACF RVA=0x10B4F30");
    }

    [Token(Token = "0x6001AD0")]
    [Address(RVA = "0x10B52B0", Offset = "0x10B3CB0", VA = "0x1810B52B0", Slot = "92")]
    protected override AICoreActionEnd EndDebugLay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD0 token=0x6001AD0 RVA=0x10B52B0");
    }

    [Token(Token = "0x6001AD1")]
    [Address(RVA = "0x10B52D0", Offset = "0x10B3CD0", VA = "0x1810B52D0", Slot = "93")]
    protected override AICoreActionEnd EndDebugGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD1 token=0x6001AD1 RVA=0x10B52D0");
    }

    [Token(Token = "0x6001AD2")]
    [Address(RVA = "0x10B52F0", Offset = "0x10B3CF0", VA = "0x1810B52F0", Slot = "94")]
    protected override AICoreActionEnd EndDebugGrenadeHoldPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD2 token=0x6001AD2 RVA=0x10B52F0");
    }

    [Token(Token = "0x6001AD3")]
    [Address(RVA = "0x10B5310", Offset = "0x10B3D10", VA = "0x1810B5310", Slot = "95")]
    protected override AICoreActionEnd EndDebugMelee()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD3 token=0x6001AD3 RVA=0x10B5310");
    }

    [Token(Token = "0x6001AD4")]
    [Address(RVA = "0x10B5330", Offset = "0x10B3D30", VA = "0x1810B5330", Slot = "97")]
    protected override AICoreActionEnd EndDebugShuttle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD4 token=0x6001AD4 RVA=0x10B5330");
    }

    [Token(Token = "0x6001AD5")]
    [Address(RVA = "0x10B5350", Offset = "0x10B3D50", VA = "0x1810B5350", Slot = "96")]
    protected override AICoreActionEnd EndDebugTaticalShuttle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD5 token=0x6001AD5 RVA=0x10B5350");
    }

    [Token(Token = "0x6001AD6")]
    [Address(RVA = "0x10B5370", Offset = "0x10B3D70", VA = "0x1810B5370", Slot = "100")]
    protected override AICoreActionEnd EndDebugMeleeChange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD6 token=0x6001AD6 RVA=0x10B5370");
    }

    [Token(Token = "0x6001AD7")]
    [Address(RVA = "0x10B5390", Offset = "0x10B3D90", VA = "0x1810B5390", Slot = "101")]
    protected override AICoreActionEnd EndDebugRotateHead()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD7 token=0x6001AD7 RVA=0x10B5390");
    }

    [Token(Token = "0x6001AD8")]
    [Address(RVA = "0x10B53B0", Offset = "0x10B3DB0", VA = "0x1810B53B0", Slot = "102")]
    protected override AICoreActionEnd EndDebugRotate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD8 token=0x6001AD8 RVA=0x10B53B0");
    }

    [Token(Token = "0x6001AD9")]
    [Address(RVA = "0x10B53D0", Offset = "0x10B3DD0", VA = "0x1810B53D0", Slot = "103")]
    protected override AICoreActionEnd EndDebugRotateLay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD9 token=0x6001AD9 RVA=0x10B53D0");
    }

    [Token(Token = "0x6001ADA")]
    [Address(RVA = "0x10B53F0", Offset = "0x10B3DF0", VA = "0x1810B53F0", Slot = "104")]
    protected override AICoreActionEnd EndDebugRunToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ADA token=0x6001ADA RVA=0x10B53F0");
    }

    [Token(Token = "0x6001ADB")]
    [Address(RVA = "0x10B5410", Offset = "0x10B3E10", VA = "0x1810B5410", Slot = "98")]
    protected override AICoreActionEnd EndDebugShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ADB token=0x6001ADB RVA=0x10B5410");
    }

    [Token(Token = "0x6001ADC")]
    [Address(RVA = "0x10B5430", Offset = "0x10B3E30", VA = "0x1810B5430", Slot = "99")]
    protected override AICoreActionEnd EndDebugSuppressFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ADC token=0x6001ADC RVA=0x10B5430");
    }

    [Token(Token = "0x6001ADD")]
    [Address(RVA = "0x10B5450", Offset = "0x10B3E50", VA = "0x1810B5450", Slot = "105")]
    protected override AICoreActionEnd EndDebugRunToCloseCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ADD token=0x6001ADD RVA=0x10B5450");
    }

    [Token(Token = "0x6001ADE")]
    [Address(RVA = "0x10B5470", Offset = "0x10B3E70", VA = "0x1810B5470", Slot = "106")]
    protected override AICoreActionEnd EndDebugZigZagRunNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ADE token=0x6001ADE RVA=0x10B5470");
    }

    [Token(Token = "0x6001ADF")]
    [Address(RVA = "0x10B5490", Offset = "0x10B3E90", VA = "0x1810B5490", Slot = "107")]
    protected override AICoreActionEnd EndMedsNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ADF token=0x6001ADF RVA=0x10B5490");
    }

    [Token(Token = "0x6001AE0")]
    [Address(RVA = "0x10B54B0", Offset = "0x10B3EB0", VA = "0x1810B54B0", Slot = "108")]
    protected override AICoreActionEnd EndDebugShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AE0 token=0x6001AE0 RVA=0x10B54B0");
    }

    [Token(Token = "0x6001AE1")]
    [Address(RVA = "0x10B54D0", Offset = "0x10B3ED0", VA = "0x1810B54D0", Slot = "109")]
    protected override AICoreActionEnd EndDebugStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AE1 token=0x6001AE1 RVA=0x10B54D0");
    }

    [Token(Token = "0x6001AE2")]
    [Address(RVA = "0x10B5500", Offset = "0x10B3F00", VA = "0x1810B5500", Slot = "110")]
    protected override AICoreActionEnd EndDebugWeaponChange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AE2 token=0x6001AE2 RVA=0x10B5500");
    }

    [Token(Token = "0x6001AE3")]
    [Address(RVA = "0x10B5350", Offset = "0x10B3D50", VA = "0x1810B5350", Slot = "111")]
    protected override AICoreActionEnd EndDebugTacticalMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AE3 token=0x6001AE3 RVA=0x10B5350");
    }
}

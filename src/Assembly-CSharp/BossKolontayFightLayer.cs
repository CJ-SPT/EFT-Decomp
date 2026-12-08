// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200041E")]
public class BossKolontayFightLayer : BossKolontayBaseFightLayer
{
    [Token(Token = "0x4001536")]
    [FieldOffset(Offset = "0xC0")]
    protected CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x4001537")]
    [FieldOffset(Offset = "0xC8")]
    private float _endPeriodAttack;

    [Token(Token = "0x4001538")]
    [FieldOffset(Offset = "0xCC")]
    private float _canStopClose;

    [Token(Token = "0x4001539")]
    [FieldOffset(Offset = "0xD0")]
    private readonly BossFinder<BossKolontay> _bossLogic;

    [Token(Token = "0x400153A")]
    [FieldOffset(Offset = "0xD8")]
    private float _lastMeleeAttackCheckTime;

    [Token(Token = "0x400153B")]
    [FieldOffset(Offset = "0xDC")]
    private bool _cachedMeleeAssaultDecision;

    [Token(Token = "0x400153C")]
    [FieldOffset(Offset = "0xE0")]
    private float _nextCheckCoverInMiddle;

    [Token(Token = "0x400153D")]
    [FieldOffset(Offset = "0xE8")]
    private string _cacheInfo;

    [Token(Token = "0x400153E")]
    private const float TIME_TO_SEE_TO_ATTACK = 5f;

    [Token(Token = "0x400153F")]
    private const float Y_DELTA = 1f;

    [Token(Token = "0x4001540")]
    [FieldOffset(Offset = "0xF0")]
    private float _lastShotFromLongDistTime;

    [Token(Token = "0x4001541")]
    private const float REACT_TO_SHOT_TIME = 1f;

    [Token(Token = "0x6001D53")]
    [Address(RVA = "0x13F5F10", Offset = "0x13F4910", VA = "0x1813F5F10")]
    public BossKolontayFightLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D53 token=0x6001D53 RVA=0x13F5F10");
    }

    [Token(Token = "0x6001D54")]
    [Address(RVA = "0x13F61B0", Offset = "0x13F4BB0", VA = "0x1813F61B0")]
    private void OnGoalEnemyChanged(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D54 token=0x6001D54 RVA=0x13F61B0");
    }

    [Token(Token = "0x6001D55")]
    [Address(RVA = "0x13F6310", Offset = "0x13F4D10", VA = "0x1813F6310", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D55 token=0x6001D55 RVA=0x13F6310");
    }

    [Token(Token = "0x6001D56")]
    [Address(RVA = "0x13F63C0", Offset = "0x13F4DC0", VA = "0x1813F63C0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D56 token=0x6001D56 RVA=0x13F63C0");
    }

    [Token(Token = "0x6001D57")]
    [Address(RVA = "0x13F6620", Offset = "0x13F5020", VA = "0x1813F6620", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D57 token=0x6001D57 RVA=0x13F6620");
    }

    [Token(Token = "0x6001D58")]
    [Address(RVA = "0x13F6A00", Offset = "0x13F5400", VA = "0x1813F6A00")]
    public void UpdateLastFarShotTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D58 token=0x6001D58 RVA=0x13F6A00");
    }

    [Token(Token = "0x6001D59")]
    [Address(RVA = "0xF29F60", Offset = "0xF28960", VA = "0x180F29F60", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D59 token=0x6001D59 RVA=0xF29F60");
    }

    [Token(Token = "0x6001D5A")]
    [Address(RVA = "0x13F6AE0", Offset = "0x13F54E0", VA = "0x1813F6AE0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D5A token=0x6001D5A RVA=0x13F6AE0");
    }

    [Token(Token = "0x6001D5B")]
    [Address(RVA = "0x13F6B20", Offset = "0x13F5520", VA = "0x1813F6B20", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D5B token=0x6001D5B RVA=0x13F6B20");
    }

    [Token(Token = "0x6001D5C")]
    [Address(RVA = "0x13F6BB0", Offset = "0x13F55B0", VA = "0x1813F6BB0")]
    private AICoreActionEnd SubEndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D5C token=0x6001D5C RVA=0x13F6BB0");
    }

    [Token(Token = "0x6001D5D")]
    [Address(RVA = "0x13F6DD0", Offset = "0x13F57D0", VA = "0x1813F6DD0")]
    protected void RecheckCoverAtMiddle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D5D token=0x6001D5D RVA=0x13F6DD0");
    }

    [Token(Token = "0x6001D5E")]
    [Address(RVA = "0x13F7190", Offset = "0x13F5B90", VA = "0x1813F7190", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D5E token=0x6001D5E RVA=0x13F7190");
    }

    [Token(Token = "0x6001D5F")]
    [Address(RVA = "0x13F75C0", Offset = "0x13F5FC0", VA = "0x1813F75C0", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D5F token=0x6001D5F RVA=0x13F75C0");
    }

    [Token(Token = "0x6001D60")]
    [Address(RVA = "0x13F7980", Offset = "0x13F6380", VA = "0x1813F7980")]
    protected CoverSearchData RecheckCoverData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D60 token=0x6001D60 RVA=0x13F7980");
    }

    [Token(Token = "0x6001D61")]
    [Address(RVA = "0x13F7C80", Offset = "0x13F6680", VA = "0x1813F7C80", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D61 token=0x6001D61 RVA=0x13F7C80");
    }

    [Token(Token = "0x6001D62")]
    [Address(RVA = "0x13F8490", Offset = "0x13F6E90", VA = "0x1813F8490")]
    private bool WantHitMelee(bool fromDesicion, out string info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D62 token=0x6001D62 RVA=0x13F8490");
    }

    [Token(Token = "0x6001D63")]
    [Address(RVA = "0x13F88E0", Offset = "0x13F72E0", VA = "0x1813F88E0", Slot = "13")]
    protected override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D63 token=0x6001D63 RVA=0x13F88E0");
    }

    [Token(Token = "0x6001D64")]
    [Address(RVA = "0x13F8910", Offset = "0x13F7310", VA = "0x1813F8910")]
    private void SetAssaultCanKill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D64 token=0x6001D64 RVA=0x13F8910");
    }

    [Token(Token = "0x6001D65")]
    [Address(RVA = "0x13F8960", Offset = "0x13F7360", VA = "0x1813F8960", Slot = "51")]
    protected override AICoreActionEnd EndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D65 token=0x6001D65 RVA=0x13F8960");
    }

    [Token(Token = "0x6001D66")]
    [Address(RVA = "0x13F8990", Offset = "0x13F7390", VA = "0x1813F8990")]
    private void SetMeStartMelee()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D66 token=0x6001D66 RVA=0x13F8990");
    }

    [Token(Token = "0x6001D67")]
    [Address(RVA = "0x13F8A40", Offset = "0x13F7440", VA = "0x1813F8A40")]
    public bool WantMeleeAssault(out string info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D67 token=0x6001D67 RVA=0x13F8A40");
    }

    [Token(Token = "0x6001D68")]
    [Address(RVA = "0x13F9270", Offset = "0x13F7C70", VA = "0x1813F9270")]
    [CompilerGenerated]
    private bool _003CRecheckCoverAtMiddle_003Eb__22_0(GroupPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D68 token=0x6001D68 RVA=0x13F9270");
    }
}

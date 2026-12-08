// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003BA")]
public class AssaultHaveEnemyLayer : WithCutDistLayer
{
    [Token(Token = "0x4001386")]
    [FieldOffset(Offset = "0xA8")]
    private new BotLogicDecision? _nextLogic;

    [Token(Token = "0x4001387")]
    [FieldOffset(Offset = "0xB0")]
    private float _updatePointTimer;

    [Token(Token = "0x4001388")]
    [FieldOffset(Offset = "0xB4")]
    private bool _canDoFlank;

    [Token(Token = "0x4001389")]
    [FieldOffset(Offset = "0xB8")]
    private Vector3? _doFlankNext;

    [Token(Token = "0x400138A")]
    private const float END_SHOOT_FLANK = 5f;

    [Token(Token = "0x400138B")]
    [FieldOffset(Offset = "0xC8")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> _medsCacheResult;

    [Token(Token = "0x6001950")]
    [Address(RVA = "0xF285D0", Offset = "0xF26FD0", VA = "0x180F285D0")]
    public AssaultHaveEnemyLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001950 token=0x6001950 RVA=0xF285D0");
    }

    [Token(Token = "0x6001951")]
    [Address(RVA = "0xF29F60", Offset = "0xF28960", VA = "0x180F29F60", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001951 token=0x6001951 RVA=0xF29F60");
    }

    [Token(Token = "0x6001952")]
    [Address(RVA = "0xF2D8B0", Offset = "0xF2C2B0", VA = "0x180F2D8B0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001952 token=0x6001952 RVA=0xF2D8B0");
    }

    [Token(Token = "0x6001953")]
    [Address(RVA = "0xF2D8F0", Offset = "0xF2C2F0", VA = "0x180F2D8F0", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001953 token=0x6001953 RVA=0xF2D8F0");
    }

    [Token(Token = "0x6001954")]
    [Address(RVA = "0xF2DB20", Offset = "0xF2C520", VA = "0x180F2DB20", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001954 token=0x6001954 RVA=0xF2DB20");
    }

    [Token(Token = "0x6001955")]
    [Address(RVA = "0xF2F3C0", Offset = "0xF2DDC0", VA = "0x180F2F3C0")]
    private bool TryDoMeds(out AICoreActionResult<BotLogicDecision, CoreActionResultParams> aiCoreActionResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001955 token=0x6001955 RVA=0xF2F3C0");
    }

    [Token(Token = "0x6001956")]
    [Address(RVA = "0xF2F760", Offset = "0xF2E160", VA = "0x180F2F760", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001956 token=0x6001956 RVA=0xF2F760");
    }

    [Token(Token = "0x6001957")]
    [Address(RVA = "0xF2FE60", Offset = "0xF2E860", VA = "0x180F2FE60", Slot = "37")]
    protected override AICoreActionEnd EndAttackMovingFlank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001957 token=0x6001957 RVA=0xF2FE60");
    }

    [Token(Token = "0x6001958")]
    [Address(RVA = "0xF30000", Offset = "0xF2EA00", VA = "0x180F30000", Slot = "41")]
    protected override AICoreActionEnd EndSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001958 token=0x6001958 RVA=0xF30000");
    }

    [Token(Token = "0x6001959")]
    [Address(RVA = "0xF300D0", Offset = "0xF2EAD0", VA = "0x180F300D0", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001959 token=0x6001959 RVA=0xF300D0");
    }

    [Token(Token = "0x600195A")]
    [Address(RVA = "0xF30100", Offset = "0xF2EB00", VA = "0x180F30100", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600195A token=0x600195A RVA=0xF30100");
    }

    [Token(Token = "0x600195B")]
    [Address(RVA = "0xF30340", Offset = "0xF2ED40", VA = "0x180F30340")]
    protected BotLogicDecision AttackOrHold()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600195B token=0x600195B RVA=0xF30340");
    }

    [Token(Token = "0x600195C")]
    [Address(RVA = "0xF30390", Offset = "0xF2ED90", VA = "0x180F30390", Slot = "43")]
    protected override AICoreActionEnd EndHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600195C token=0x600195C RVA=0xF30390");
    }

    [Token(Token = "0x600195D")]
    [Address(RVA = "0xF30580", Offset = "0xF2EF80", VA = "0x180F30580", Slot = "26")]
    protected override AICoreActionEnd EndRunToStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600195D token=0x600195D RVA=0xF30580");
    }

    [Token(Token = "0x600195E")]
    [Address(RVA = "0xF30690", Offset = "0xF2F090", VA = "0x180F30690")]
    [CompilerGenerated]
    private void _003CGetDecision_003Eb__10_0(CustomNavigationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600195E token=0x600195E RVA=0xF30690");
    }

    [Token(Token = "0x600195F")]
    [Address(RVA = "0xF30690", Offset = "0xF2F090", VA = "0x180F30690")]
    [CompilerGenerated]
    private void _003CGetDecision_003Eb__10_1(CustomNavigationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600195F token=0x600195F RVA=0xF30690");
    }
}

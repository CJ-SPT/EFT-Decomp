// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003EC")]
public class BirdEyeFightLayer : BirdEyeAbstractLayer
{
    [Token(Token = "0x400143D")]
    private const string NAME_AGRO = "BirdEyeAgro";

    [Token(Token = "0x400143E")]
    private const string NAME_NORMAL = "BirdEyeFight";

    [Token(Token = "0x400143F")]
    [FieldOffset(Offset = "0xB8")]
    private readonly BotFindPlaceToShoot _finder;

    [Token(Token = "0x4001440")]
    [FieldOffset(Offset = "0xC0")]
    private float _changePose;

    [Token(Token = "0x4001441")]
    [FieldOffset(Offset = "0xC8")]
    private string _nameCur;

    [Token(Token = "0x4001442")]
    [FieldOffset(Offset = "0xD0")]
    private float _recheckAggroTime;

    [Token(Token = "0x4001443")]
    [FieldOffset(Offset = "0xD4")]
    private bool _canAggro;

    [Token(Token = "0x6001B46")]
    [Address(RVA = "0x1242DC0", Offset = "0x12417C0", VA = "0x181242DC0")]
    public BirdEyeFightLayer(BotOwner bot, int priority, int preferAttackDist = -1, int minStackDist = -1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B46 token=0x6001B46 RVA=0x1242DC0");
    }

    [Token(Token = "0x6001B47")]
    [Address(RVA = "0x1242FC0", Offset = "0x12419C0", VA = "0x181242FC0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B47 token=0x6001B47 RVA=0x1242FC0");
    }

    [Token(Token = "0x6001B48")]
    [Address(RVA = "0xF29F60", Offset = "0xF28960", VA = "0x180F29F60", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B48 token=0x6001B48 RVA=0xF29F60");
    }

    [Token(Token = "0x6001B49")]
    [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10", Slot = "12")]
    public override string Name()
    {
        // Reimplemented token=0x06001B49 nativeRVA=0x722D10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._nameCur;
    }

    [Token(Token = "0x6001B4A")]
    [Address(RVA = "0x1243560", Offset = "0x1241F60", VA = "0x181243560", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B4A token=0x6001B4A RVA=0x1243560");
    }

    [Token(Token = "0x6001B4B")]
    [Address(RVA = "0x1243600", Offset = "0x1242000", VA = "0x181243600", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B4B token=0x6001B4B RVA=0x1243600");
    }

    [Token(Token = "0x6001B4C")]
    [Address(RVA = "0x1243830", Offset = "0x1242230", VA = "0x181243830")]
    private bool OtherTeamAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B4C token=0x6001B4C RVA=0x1243830");
    }

    [Token(Token = "0x6001B4D")]
    [Address(RVA = "0x1243AF0", Offset = "0x12424F0", VA = "0x181243AF0", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B4D token=0x6001B4D RVA=0x1243AF0");
    }

    [Token(Token = "0x6001B4E")]
    [Address(RVA = "0x10B7E40", Offset = "0x10B6840", VA = "0x1810B7E40", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B4E token=0x6001B4E RVA=0x10B7E40");
    }

    [Token(Token = "0x6001B4F")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B4F token=0x6001B4F RVA=0xF21D40");
    }

    [Token(Token = "0x6001B50")]
    [Address(RVA = "0x1243C40", Offset = "0x1242640", VA = "0x181243C40", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B50 token=0x6001B50 RVA=0x1243C40");
    }

    [Token(Token = "0x6001B51")]
    [Address(RVA = "0x12440D0", Offset = "0x1242AD0", VA = "0x1812440D0", Slot = "117")]
    protected override ShootToPoint GetShootPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B51 token=0x6001B51 RVA=0x12440D0");
    }

    [Token(Token = "0x6001B52")]
    [Address(RVA = "0x1244100", Offset = "0x1242B00", VA = "0x181244100")]
    private void OnMemberRemove(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B52 token=0x6001B52 RVA=0x1244100");
    }

    [Token(Token = "0x6001B53")]
    [Address(RVA = "0x1244170", Offset = "0x1242B70", VA = "0x181244170")]
    private AICoreActionEnd SubEndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B53 token=0x6001B53 RVA=0x1244170");
    }

    [Token(Token = "0x6001B54")]
    [Address(RVA = "0x1244360", Offset = "0x1242D60", VA = "0x181244360")]
    private bool ShouldHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B54 token=0x6001B54 RVA=0x1244360");
    }

    [Token(Token = "0x6001B55")]
    [Address(RVA = "0x1244480", Offset = "0x1242E80", VA = "0x181244480")]
    private void RecheckCanAggro()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B55 token=0x6001B55 RVA=0x1244480");
    }

    [Token(Token = "0x6001B56")]
    [Address(RVA = "0x12448B0", Offset = "0x12432B0", VA = "0x1812448B0")]
    private void SetAgro(bool val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B56 token=0x6001B56 RVA=0x12448B0");
    }

    [Token(Token = "0x6001B57")]
    [Address(RVA = "0x1244AC0", Offset = "0x12434C0", VA = "0x181244AC0", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B57 token=0x6001B57 RVA=0x1244AC0");
    }
}

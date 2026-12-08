// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;

[Token(Token = "0x20003D0")]
public class BoarBossFightLayer : BoarFightAbstractLayer
{
    [Token(Token = "0x40013C1")]
    public const float CAN_SPRESS_DELTA_SEEN = 20f;

    [Token(Token = "0x40013C2")]
    public const float DIST_BOSS_CAN_ATTACK = 15f;

    [Token(Token = "0x40013C3")]
    public const float SUPPRESS_PERIOD = 10f;

    [Token(Token = "0x40013C4")]
    private const float ENEMY_NO_GET_DAMAGE = 5f;

    [Token(Token = "0x40013C5")]
    [FieldOffset(Offset = "0xC0")]
    private float _lastHit;

    [Token(Token = "0x40013C6")]
    [FieldOffset(Offset = "0xC4")]
    private float _lastTrigger;

    [Token(Token = "0x40013C7")]
    [FieldOffset(Offset = "0xC8")]
    private float _nextPossibleChangeCover;

    [Token(Token = "0x40013C8")]
    [FieldOffset(Offset = "0xCC")]
    private float _startSuppress;

    [Token(Token = "0x6001A44")]
    [Address(RVA = "0x10A63A0", Offset = "0x10A4DA0", VA = "0x1810A63A0")]
    public BoarBossFightLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A44 token=0x6001A44 RVA=0x10A63A0");
    }

    [Token(Token = "0x6001A45")]
    [Address(RVA = "0x10A63B0", Offset = "0x10A4DB0", VA = "0x1810A63B0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A45 token=0x6001A45 RVA=0x10A63B0");
    }

    [Token(Token = "0x6001A46")]
    [Address(RVA = "0xF29F60", Offset = "0xF28960", VA = "0x180F29F60", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A46 token=0x6001A46 RVA=0xF29F60");
    }

    [Token(Token = "0x6001A47")]
    [Address(RVA = "0x10A65D0", Offset = "0x10A4FD0", VA = "0x1810A65D0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A47 token=0x6001A47 RVA=0x10A65D0");
    }

    [Token(Token = "0x6001A48")]
    [Address(RVA = "0x10A6610", Offset = "0x10A5010", VA = "0x1810A6610", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A48 token=0x6001A48 RVA=0x10A6610");
    }

    [Token(Token = "0x6001A49")]
    [Address(RVA = "0x10A6730", Offset = "0x10A5130", VA = "0x1810A6730", Slot = "13")]
    protected override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A49 token=0x6001A49 RVA=0x10A6730");
    }

    [Token(Token = "0x6001A4A")]
    [Address(RVA = "0x10A69F0", Offset = "0x10A53F0", VA = "0x1810A69F0", Slot = "16")]
    protected override AICoreActionEnd EndAttackMovingWithSuppress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A4A token=0x6001A4A RVA=0x10A69F0");
    }

    [Token(Token = "0x6001A4B")]
    [Address(RVA = "0x10A6A60", Offset = "0x10A5460", VA = "0x1810A6A60", Slot = "30")]
    protected override AICoreActionEnd EndSuppressFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A4B token=0x6001A4B RVA=0x10A6A60");
    }

    [Token(Token = "0x6001A4C")]
    [Address(RVA = "0x10A6B70", Offset = "0x10A5570", VA = "0x1810A6B70", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A4C token=0x6001A4C RVA=0x10A6B70");
    }

    [Token(Token = "0x6001A4D")]
    [Address(RVA = "0x10A7240", Offset = "0x10A5C40", VA = "0x1810A7240")]
    private void OnHitTarget(IPlayer arg1, DamageInfo arg2, EBodyPart arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A4D token=0x6001A4D RVA=0x10A7240");
    }

    [Token(Token = "0x6001A4E")]
    [Address(RVA = "0x10A72A0", Offset = "0x10A5CA0", VA = "0x1810A72A0")]
    private void OnTriggerPressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A4E token=0x6001A4E RVA=0x10A72A0");
    }

    [Token(Token = "0x6001A4F")]
    [Address(RVA = "0x10A7300", Offset = "0x10A5D00", VA = "0x1810A7300")]
    private bool CanSuppress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A4F token=0x6001A4F RVA=0x10A7300");
    }

    [Token(Token = "0x6001A50")]
    [Address(RVA = "0x10A7430", Offset = "0x10A5E30", VA = "0x1810A7430")]
    private bool EnemyCanBeAttacked()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A50 token=0x6001A50 RVA=0x10A7430");
    }

    [Token(Token = "0x6001A51")]
    [Address(RVA = "0x10A7560", Offset = "0x10A5F60", VA = "0x1810A7560", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A51 token=0x6001A51 RVA=0x10A7560");
    }
}

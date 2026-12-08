// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200041D")]
public abstract class BossKolontayBaseFightLayer : KolontayAbstractFightLayer
{
    [Token(Token = "0x400152D")]
    [FieldOffset(Offset = "0xA0")]
    private float _endShoot;

    [Token(Token = "0x400152E")]
    [FieldOffset(Offset = "0xA4")]
    protected float _nextSetMisfire;

    [Token(Token = "0x400152F")]
    [FieldOffset(Offset = "0xA8")]
    protected float _endShootTime;

    [Token(Token = "0x4001530")]
    [FieldOffset(Offset = "0xAC")]
    protected float _startMelee;

    [Token(Token = "0x4001531")]
    [FieldOffset(Offset = "0xB0")]
    protected BotMeleeAssaultData _assaultData;

    [Token(Token = "0x4001532")]
    public const float DIST_TO_ATTACK_CLOSE = 15f;

    [Token(Token = "0x4001533")]
    public const float DIST_TO_GET_HIT_NO_ATTACK = 5f;

    [Token(Token = "0x4001534")]
    public const int MAX_ENEMIES_TO_MELEE = 1;

    [Token(Token = "0x4001535")]
    [FieldOffset(Offset = "0xB8")]
    protected bool _doCloseAttack;

    [Token(Token = "0x6001D4D")]
    [Address(RVA = "0x13F4FB0", Offset = "0x13F39B0", VA = "0x1813F4FB0")]
    protected BossKolontayBaseFightLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D4D token=0x6001D4D RVA=0x13F4FB0");
    }

    [Token(Token = "0x6001D4E")]
    [Address(RVA = "0x13F5080", Offset = "0x13F3A80", VA = "0x1813F5080")]
    protected AICoreActionResult<BotLogicDecision, CoreActionResultParams> AttackLogicOrMelee(EnemyInfo enemy, string info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D4E token=0x6001D4E RVA=0x13F5080");
    }

    [Token(Token = "0x6001D4F")]
    [Address(RVA = "0x13F5280", Offset = "0x13F3C80", VA = "0x1813F5280", Slot = "51")]
    protected override AICoreActionEnd EndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D4F token=0x6001D4F RVA=0x13F5280");
    }

    [Token(Token = "0x6001D50")]
    [Address(RVA = "0x13F54A0", Offset = "0x13F3EA0", VA = "0x1813F54A0", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D50 token=0x6001D50 RVA=0x13F54A0");
    }

    [Token(Token = "0x6001D51")]
    [Address(RVA = "0x13F5600", Offset = "0x13F4000", VA = "0x1813F5600")]
    protected bool IsTooManyToMelee()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D51 token=0x6001D51 RVA=0x13F5600");
    }

    [Token(Token = "0x6001D52")]
    [Address(RVA = "0x13F58C0", Offset = "0x13F42C0", VA = "0x1813F58C0")]
    protected AICoreActionEnd SubEndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D52 token=0x6001D52 RVA=0x13F58C0");
    }
}

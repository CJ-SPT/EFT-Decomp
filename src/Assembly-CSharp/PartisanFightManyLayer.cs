// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000434")]
public class PartisanFightManyLayer : PartisanFightBaseLayer
{
    [Token(Token = "0x2000435")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass25_0
    {
        [Token(Token = "0x40015A7")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 enemy;

        [Token(Token = "0x40015A8")]
        [FieldOffset(Offset = "0x20")]
        public PartisanFightManyLayer _003C_003E4__this;

        [Token(Token = "0x6001E4C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass25_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E4C token=0x6001E4C RVA=0x6C2000");
        }

        [Token(Token = "0x6001E4D")]
        [Address(RVA = "0x157EAE0", Offset = "0x157D4E0", VA = "0x18157EAE0")]
        internal bool _003CTryFindNextCover_003Eb__0(GroupPoint x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E4D token=0x6001E4D RVA=0x157EAE0");
        }
    }

    [Token(Token = "0x4001596")]
    [FieldOffset(Offset = "0x98")]
    private float _lastTimeChoose;

    [Token(Token = "0x4001597")]
    [FieldOffset(Offset = "0x9C")]
    private float _fightUntil;

    [Token(Token = "0x4001598")]
    [FieldOffset(Offset = "0xA0")]
    private bool _lastCalcMany;

    [Token(Token = "0x4001599")]
    [FieldOffset(Offset = "0xA4")]
    private float _nextRecalcMany;

    [Token(Token = "0x400159A")]
    [FieldOffset(Offset = "0xA8")]
    private float AUTO_PLANT_SDIST;

    [Token(Token = "0x400159B")]
    [FieldOffset(Offset = "0xAC")]
    private float SDITS_CLOSE_MANY;

    [Token(Token = "0x400159C")]
    [FieldOffset(Offset = "0xB0")]
    private float SDITS_CLOSE_MANY_TO_ME;

    [Token(Token = "0x400159D")]
    private const float TRIGGER_TIME = 4f;

    [Token(Token = "0x400159E")]
    private const float SHOOT_FROM_PLACE_PERIOD = 5f;

    [Token(Token = "0x400159F")]
    private const float PERIOD_MINES_PLANT = 5f;

    [Token(Token = "0x40015A0")]
    private const float MIN_DIST = 50f;

    [Token(Token = "0x40015A1")]
    public const float IF_SEEN_ENEMY_TOO_LATE_NO_MINES = 40f;

    [Token(Token = "0x40015A2")]
    private const float SMIN_DIST = 2500f;

    [Token(Token = "0x40015A3")]
    private const float MAX_DIST = 70f;

    [Token(Token = "0x40015A4")]
    private const float MID_DIST = 60f;

    [Token(Token = "0x40015A5")]
    [FieldOffset(Offset = "0xB8")]
    private AIPeriodAction _periodMines;

    [Token(Token = "0x40015A6")]
    [FieldOffset(Offset = "0xC0")]
    private CustomNavigationPoint _lastChoose;

    [Token(Token = "0x6001E3C")]
    [Address(RVA = "0x157BED0", Offset = "0x157A8D0", VA = "0x18157BED0")]
    public PartisanFightManyLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E3C token=0x6001E3C RVA=0x157BED0");
    }

    [Token(Token = "0x6001E3D")]
    [Address(RVA = "0x157C060", Offset = "0x157AA60", VA = "0x18157C060", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E3D token=0x6001E3D RVA=0x157C060");
    }

    [Token(Token = "0x6001E3E")]
    [Address(RVA = "0xF20700", Offset = "0xF1F100", VA = "0x180F20700", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E3E token=0x6001E3E RVA=0xF20700");
    }

    [Token(Token = "0x6001E3F")]
    [Address(RVA = "0x157C920", Offset = "0x157B320", VA = "0x18157C920", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E3F token=0x6001E3F RVA=0x157C920");
    }

    [Token(Token = "0x6001E40")]
    [Address(RVA = "0x157CAF0", Offset = "0x157B4F0", VA = "0x18157CAF0")]
    private void TryPlantMineNear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E40 token=0x6001E40 RVA=0x157CAF0");
    }

    [Token(Token = "0x6001E41")]
    [Address(RVA = "0x157CB30", Offset = "0x157B530", VA = "0x18157CB30")]
    private void PlantMineNear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E41 token=0x6001E41 RVA=0x157CB30");
    }

    [Token(Token = "0x6001E42")]
    [Address(RVA = "0x157D170", Offset = "0x157BB70", VA = "0x18157D170", Slot = "13")]
    protected override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E42 token=0x6001E42 RVA=0x157D170");
    }

    [Token(Token = "0x6001E43")]
    [Address(RVA = "0x157D1C0", Offset = "0x157BBC0", VA = "0x18157D1C0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E43 token=0x6001E43 RVA=0x157D1C0");
    }

    [Token(Token = "0x6001E44")]
    [Address(RVA = "0x157D670", Offset = "0x157C070", VA = "0x18157D670")]
    private void TryFindNextCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E44 token=0x6001E44 RVA=0x157D670");
    }

    [Token(Token = "0x6001E45")]
    [Address(RVA = "0x157E0C0", Offset = "0x157CAC0", VA = "0x18157E0C0", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E45 token=0x6001E45 RVA=0x157E0C0");
    }

    [Token(Token = "0x6001E46")]
    [Address(RVA = "0x157E200", Offset = "0x157CC00", VA = "0x18157E200")]
    protected AICoreActionResult<BotLogicDecision, CoreActionResultParams> ShootOrDogFight(string info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E46 token=0x6001E46 RVA=0x157E200");
    }

    [Token(Token = "0x6001E47")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E47 token=0x6001E47 RVA=0xF21D40");
    }

    [Token(Token = "0x6001E48")]
    [Address(RVA = "0x157E2D0", Offset = "0x157CCD0", VA = "0x18157E2D0", Slot = "25")]
    protected override AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E48 token=0x6001E48 RVA=0x157E2D0");
    }

    [Token(Token = "0x6001E49")]
    [Address(RVA = "0x157E4F0", Offset = "0x157CEF0", VA = "0x18157E4F0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E49 token=0x6001E49 RVA=0x157E4F0");
    }

    [Token(Token = "0x6001E4A")]
    [Address(RVA = "0x157E540", Offset = "0x157CF40", VA = "0x18157E540")]
    private void TryRecalcMany()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E4A token=0x6001E4A RVA=0x157E540");
    }

    [Token(Token = "0x6001E4B")]
    [Address(RVA = "0x157EAA0", Offset = "0x157D4A0", VA = "0x18157EAA0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E4B token=0x6001E4B RVA=0x157EAA0");
    }
}

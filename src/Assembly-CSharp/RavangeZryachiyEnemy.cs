// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000407")]
public class RavangeZryachiyEnemy : BaseLogicLayer
{
    [Token(Token = "0x2000408")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x40014F3")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 posEnemy;

        [Token(Token = "0x6001C99")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C99 token=0x6001C99 RVA=0x6C2000");
        }

        [Token(Token = "0x6001C9A")]
        [Address(RVA = "0x13E8460", Offset = "0x13E6E60", VA = "0x1813E8460")]
        internal bool _003CFindPlaceToTeleport_003Eb__0(GroupPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C9A token=0x6001C9A RVA=0x13E8460");
        }

        [Token(Token = "0x6001C9B")]
        [Address(RVA = "0x13E8550", Offset = "0x13E6F50", VA = "0x1813E8550")]
        internal bool _003CFindPlaceToTeleport_003Eb__1(GroupPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C9B token=0x6001C9B RVA=0x13E8550");
        }
    }

    [Token(Token = "0x40014E7")]
    public const float DIST_TO_MISFIRE = 60f;

    [Token(Token = "0x40014E8")]
    public const float DELTA_START_ATTACK = 18f;

    [Token(Token = "0x40014E9")]
    public const float DELTA_HIT_ATTACK = 12f;

    [Token(Token = "0x40014EA")]
    public const float DIST_TO_RUN_TO_ENEMY = 15f;

    [Token(Token = "0x40014EB")]
    public const float DIST_TO_TELEPORT = 60f;

    [Token(Token = "0x40014EC")]
    public const float PERFECT_DIST = 50f;

    [Token(Token = "0x40014ED")]
    public const int BUFF_UPDATE_TIME = 5;

    [Token(Token = "0x40014EE")]
    [FieldOffset(Offset = "0x90")]
    private float _nextPossibleTimeFind;

    [Token(Token = "0x40014EF")]
    [FieldOffset(Offset = "0x94")]
    private float _startFindMelee;

    [Token(Token = "0x40014F0")]
    [FieldOffset(Offset = "0x98")]
    private Vector3 _lastCheck;

    [Token(Token = "0x40014F1")]
    [FieldOffset(Offset = "0xA4")]
    private float _nextPossibleDoMisfire;

    [Token(Token = "0x40014F2")]
    [FieldOffset(Offset = "0xA8")]
    private readonly HashSet<IPlayer> _appliedMisfire;

    [Token(Token = "0x6001C8A")]
    [Address(RVA = "0x13E70E0", Offset = "0x13E5AE0", VA = "0x1813E70E0")]
    public RavangeZryachiyEnemy(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C8A token=0x6001C8A RVA=0x13E70E0");
    }

    [Token(Token = "0x6001C8B")]
    [Address(RVA = "0x13E71D0", Offset = "0x13E5BD0", VA = "0x1813E71D0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C8B token=0x6001C8B RVA=0x13E71D0");
    }

    [Token(Token = "0x6001C8C")]
    [Address(RVA = "0xF29F60", Offset = "0xF28960", VA = "0x180F29F60", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C8C token=0x6001C8C RVA=0xF29F60");
    }

    [Token(Token = "0x6001C8D")]
    [Address(RVA = "0x13E7490", Offset = "0x13E5E90", VA = "0x1813E7490", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C8D token=0x6001C8D RVA=0x13E7490");
    }

    [Token(Token = "0x6001C8E")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C8E token=0x6001C8E RVA=0xF21D40");
    }

    [Token(Token = "0x6001C8F")]
    [Address(RVA = "0x13E74D0", Offset = "0x13E5ED0", VA = "0x1813E74D0", Slot = "13")]
    protected override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C8F token=0x6001C8F RVA=0x13E74D0");
    }

    [Token(Token = "0x6001C90")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C90 token=0x6001C90 RVA=0xF21D40");
    }

    [Token(Token = "0x6001C91")]
    [Address(RVA = "0x13E7510", Offset = "0x13E5F10", VA = "0x1813E7510")]
    private bool CanShootAfterRun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C91 token=0x6001C91 RVA=0x13E7510");
    }

    [Token(Token = "0x6001C92")]
    [Address(RVA = "0x13E7580", Offset = "0x13E5F80", VA = "0x1813E7580", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C92 token=0x6001C92 RVA=0x13E7580");
    }

    [Token(Token = "0x6001C93")]
    [Address(RVA = "0x13E7720", Offset = "0x13E6120", VA = "0x1813E7720", Slot = "51")]
    protected override AICoreActionEnd EndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C93 token=0x6001C93 RVA=0x13E7720");
    }

    [Token(Token = "0x6001C94")]
    [Address(RVA = "0x13E78C0", Offset = "0x13E62C0", VA = "0x1813E78C0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C94 token=0x6001C94 RVA=0x13E78C0");
    }

    [Token(Token = "0x6001C95")]
    [Address(RVA = "0x13E79D0", Offset = "0x13E63D0", VA = "0x1813E79D0")]
    private void TryDoMisfire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C95 token=0x6001C95 RVA=0x13E79D0");
    }

    [Token(Token = "0x6001C96")]
    [Address(RVA = "0x13E7EA0", Offset = "0x13E68A0", VA = "0x1813E7EA0")]
    private void FindPlaceToTeleport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C96 token=0x6001C96 RVA=0x13E7EA0");
    }

    [Token(Token = "0x6001C97")]
    [Address(RVA = "0x13E8330", Offset = "0x13E6D30", VA = "0x1813E8330")]
    private bool PossibleDoMelee()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C97 token=0x6001C97 RVA=0x13E8330");
    }

    [Token(Token = "0x6001C98")]
    [Address(RVA = "0x13E8430", Offset = "0x13E6E30", VA = "0x1813E8430", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C98 token=0x6001C98 RVA=0x13E8430");
    }
}

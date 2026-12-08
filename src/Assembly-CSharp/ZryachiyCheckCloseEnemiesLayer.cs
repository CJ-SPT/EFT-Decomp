// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200047B")]
public class ZryachiyCheckCloseEnemiesLayer : ZryachiyBaseLayer
{
    [Token(Token = "0x40017B2")]
    public const float DIST_TO_BECOME_ENEMY = 7f;

    [Token(Token = "0x40017B3")]
    private const float DIST_CHECK_FASTER = 30f;

    [Token(Token = "0x40017B4")]
    private const float DIST_TO_START_GESTUS = 10f;

    [Token(Token = "0x40017B5")]
    private const float DIST_TO_START_GESTUS_MAX = 15f;

    [Token(Token = "0x40017B6")]
    private const float PERIOD_AFTER_CESTUS = 5f;

    [Token(Token = "0x40017B7")]
    private const float PERIOD_TO_BECOME_ENEMY = 8f;

    [Token(Token = "0x40017B8")]
    [FieldOffset(Offset = "0x98")]
    private bool _showGestus;

    [Token(Token = "0x40017B9")]
    [FieldOffset(Offset = "0x9C")]
    private float _nextPeriodCheck;

    [Token(Token = "0x40017BA")]
    [FieldOffset(Offset = "0xA0")]
    private readonly Dictionary<int, float> _gestusShowedTime;

    [Token(Token = "0x60021B6")]
    [Address(RVA = "0x1A38B80", Offset = "0x1A37580", VA = "0x181A38B80")]
    public ZryachiyCheckCloseEnemiesLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021B6 token=0x60021B6 RVA=0x1A38B80");
    }

    [Token(Token = "0x60021B7")]
    [Address(RVA = "0x1A38C60", Offset = "0x1A37660", VA = "0x181A38C60", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021B7 token=0x60021B7 RVA=0x1A38C60");
    }

    [Token(Token = "0x60021B8")]
    [Address(RVA = "0x1A38CE0", Offset = "0x1A376E0", VA = "0x181A38CE0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021B8 token=0x60021B8 RVA=0x1A38CE0");
    }

    [Token(Token = "0x60021B9")]
    [Address(RVA = "0x1A39650", Offset = "0x1A38050", VA = "0x181A39650", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021B9 token=0x60021B9 RVA=0x1A39650");
    }

    [Token(Token = "0x60021BA")]
    [Address(RVA = "0x1A39690", Offset = "0x1A38090", VA = "0x181A39690", Slot = "74")]
    protected override AICoreActionEnd EndGestus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021BA token=0x60021BA RVA=0x1A39690");
    }

    [Token(Token = "0x60021BB")]
    [Address(RVA = "0x1A39710", Offset = "0x1A38110", VA = "0x181A39710", Slot = "40")]
    protected override AICoreActionEnd EndLayNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021BB token=0x60021BB RVA=0x1A39710");
    }

    [Token(Token = "0x60021BC")]
    [Address(RVA = "0x1A397A0", Offset = "0x1A381A0", VA = "0x181A397A0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021BC token=0x60021BC RVA=0x1A397A0");
    }
}

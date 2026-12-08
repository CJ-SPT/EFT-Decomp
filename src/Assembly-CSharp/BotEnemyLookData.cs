// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200032C")]
public class BotEnemyLookData : BotData
{
    [Token(Token = "0x4001078")]
    private const float CHECK_PERIOD_SAFE = 0.5f;

    [Token(Token = "0x4001079")]
    private const float DIST_TO_CHECK = 20f;

    [Token(Token = "0x400107A")]
    [FieldOffset(Offset = "0x18")]
    private float _prevCheckTime;

    [Token(Token = "0x400107B")]
    [FieldOffset(Offset = "0x1C")]
    private float _nextCheckPeriod;

    [Token(Token = "0x400107C")]
    [FieldOffset(Offset = "0x20")]
    private float _prevResult;

    [Token(Token = "0x400107D")]
    [FieldOffset(Offset = "0x24")]
    private readonly float _checkPeriod;

    [Token(Token = "0x400107E")]
    [FieldOffset(Offset = "0x28")]
    private readonly bool _onlyIfVisible;

    [Token(Token = "0x600145F")]
    [Address(RVA = "0x8CCF10", Offset = "0x8CB910", VA = "0x1808CCF10")]
    public BotEnemyLookData(BotOwner owner, bool onlyIfVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600145F token=0x600145F RVA=0x8CCF10");
    }

    [Token(Token = "0x6001460")]
    [Address(RVA = "0x8CCF70", Offset = "0x8CB970", VA = "0x1808CCF70")]
    public void DoCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001460 token=0x6001460 RVA=0x8CCF70");
    }

    [Token(Token = "0x6001461")]
    [Address(RVA = "0x8CD150", Offset = "0x8CBB50", VA = "0x1808CD150")]
    public bool IsEnemyLookAtMeForPeriod(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001461 token=0x6001461 RVA=0x8CD150");
    }
}

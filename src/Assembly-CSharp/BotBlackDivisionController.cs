// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20007CD")]
public class BotBlackDivisionController
{
    [Token(Token = "0x4002DD0")]
    [FieldOffset(Offset = "0x10")]
    private List<BossBlackDivision> _bosses;

    [Token(Token = "0x4002DD1")]
    [FieldOffset(Offset = "0x18")]
    private BotsController _botsController;

    [Token(Token = "0x4002DD2")]
    [FieldOffset(Offset = "0x20")]
    public BlackDivisionTalkingControl TalkingControl;

    [Token(Token = "0x4002DD3")]
    private const float SDIST_TO_HELP = 10000f;

    [Token(Token = "0x4002DD4")]
    private const float DELTA_LAST_PERSONL_SEEN_TO_HELP = 20f;

    [Token(Token = "0x600372D")]
    [Address(RVA = "0x1C5E500", Offset = "0x1C5CF00", VA = "0x181C5E500")]
    public BotBlackDivisionController(BotsController botsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600372D token=0x600372D RVA=0x1C5E500");
    }

    [Token(Token = "0x600372E")]
    [Address(RVA = "0x1C5E720", Offset = "0x1C5D120", VA = "0x181C5E720")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600372E token=0x600372E RVA=0x1C5E720");
    }

    [Token(Token = "0x600372F")]
    [Address(RVA = "0x1C5E990", Offset = "0x1C5D390", VA = "0x181C5E990")]
    private void OnBotAdd(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600372F token=0x600372F RVA=0x1C5E990");
    }

    [Token(Token = "0x6003730")]
    [Address(RVA = "0x1C5EBD0", Offset = "0x1C5D5D0", VA = "0x181C5EBD0")]
    public bool AskHelpForAttack(BossBlackDivision helpRequester, bool isEnemyRunAway)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003730 token=0x6003730 RVA=0x1C5EBD0");
    }

    [Token(Token = "0x6003731")]
    [Address(RVA = "0x1C5F160", Offset = "0x1C5DB60", VA = "0x181C5F160")]
    private bool CanDoFlank(
        BossBlackDivision requester,
        BossBlackDivision potentialHelper,
        out Vector3? flankPoint,
        out Vector3? targetPoint
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003731 token=0x6003731 RVA=0x1C5F160");
    }

    [Token(Token = "0x6003732")]
    [Address(RVA = "0x1C5FE80", Offset = "0x1C5E880", VA = "0x181C5FE80")]
    public void AskHelpForDefence(BossBlackDivision helpRequester)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003732 token=0x6003732 RVA=0x1C5FE80");
    }

    [Token(Token = "0x6003733")]
    [Address(RVA = "0x1C60070", Offset = "0x1C5EA70", VA = "0x181C60070")]
    private bool CanHelp(BossBlackDivision blackDivision, BossBlackDivision helpRequester)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003733 token=0x6003733 RVA=0x1C60070");
    }

    [Token(Token = "0x6003734")]
    [Address(RVA = "0x1C60260", Offset = "0x1C5EC60", VA = "0x181C60260")]
    public float ClosestBossSdist(BossBlackDivision bossBlackDivision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003734 token=0x6003734 RVA=0x1C60260");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20006A5")]
public class AIPlaceLogicEventRaiseByGroupSize : AIPlaceInfoLogic
{
    [Token(Token = "0x400284B")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Нижняя граница диапазона, который EditorCheck старается полностью покрыть правилами.")]
    public int CoverageMin;

    [Token(Token = "0x400284C")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("Верхняя граница диапазона для автозаполнения в EditorCheck.")]
    public int CoverageMax;

    [Token(Token = "0x400284D")]
    [FieldOffset(Offset = "0x28")]
    public List<AIPlaceGroupSizeEventRule> Rules;

    [Token(Token = "0x400284E")]
    [FieldOffset(Offset = "0x30")]
    public bool EnterRaise;

    [Token(Token = "0x400284F")]
    [FieldOffset(Offset = "0x31")]
    public bool ExitRaise;

    [Token(Token = "0x4002850")]
    [FieldOffset(Offset = "0x32")]
    public bool OnlyPlayerNotAI;

    [Token(Token = "0x4002851")]
    [FieldOffset(Offset = "0x33")]
    private bool _isEventRaised;

    [Token(Token = "0x4002852")]
    [FieldOffset(Offset = "0x38")]
    private AIPlaceInfo _aiPlaceInfo;

    [Token(Token = "0x60031DA")]
    [Address(RVA = "0x1BDA760", Offset = "0x1BD9160", VA = "0x181BDA760", Slot = "4")]
    public override void Init(AIPlaceInfo aiPlaceInfo, BotsController botsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031DA token=0x60031DA RVA=0x1BDA760");
    }

    [Token(Token = "0x60031DB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public override void EditorCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031DB token=0x60031DB RVA=0x6C2000");
    }

    [Token(Token = "0x60031DC")]
    [Address(RVA = "0x1BDA940", Offset = "0x1BD9340", VA = "0x181BDA940")]
    private void NormalizeRulesInPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031DC token=0x60031DC RVA=0x1BDA940");
    }

    [Token(Token = "0x60031DD")]
    [Address(RVA = "0x1BDAAA0", Offset = "0x1BD94A0", VA = "0x181BDAAA0")]
    private void OnPlayerEnter(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031DD token=0x60031DD RVA=0x1BDAAA0");
    }

    [Token(Token = "0x60031DE")]
    [Address(RVA = "0x1BDAAB0", Offset = "0x1BD94B0", VA = "0x181BDAAB0")]
    private void OnPlayerExit(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031DE token=0x60031DE RVA=0x1BDAAB0");
    }

    [Token(Token = "0x60031DF")]
    [Address(RVA = "0x1BDAAC0", Offset = "0x1BD94C0", VA = "0x181BDAAC0")]
    private void TryRaiseForPlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031DF token=0x60031DF RVA=0x1BDAAC0");
    }

    [Token(Token = "0x60031E0")]
    [Address(RVA = "0x1BDAC70", Offset = "0x1BD9670", VA = "0x181BDAC70")]
    private AIPlaceGroupSizeEventRule FindRuleForCount(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031E0 token=0x60031E0 RVA=0x1BDAC70");
    }

    [Token(Token = "0x60031E1")]
    [Address(RVA = "0x1BDADF0", Offset = "0x1BD97F0", VA = "0x181BDADF0")]
    private int CountPlayersWithSameGroup(Player reference)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031E1 token=0x60031E1 RVA=0x1BDADF0");
    }

    [Token(Token = "0x60031E2")]
    [Address(RVA = "0x1BDB170", Offset = "0x1BD9B70", VA = "0x181BDB170", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031E2 token=0x60031E2 RVA=0x1BDB170");
    }

    [Token(Token = "0x60031E3")]
    [Address(RVA = "0x1BDB300", Offset = "0x1BD9D00", VA = "0x181BDB300")]
    public AIPlaceLogicEventRaiseByGroupSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031E3 token=0x60031E3 RVA=0x1BDB300");
    }
}

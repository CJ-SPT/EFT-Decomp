// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20007C9")]
public class BotSpawnLimiter
{
    [Token(Token = "0x4002DC1")]
    [FieldOffset(Offset = "0x10")]
    private BotsController _botsController;

    [Token(Token = "0x4002DC2")]
    [FieldOffset(Offset = "0x18")]
    private Dictionary<string, int> _playerIndividualSpawnLimits;

    [Token(Token = "0x17000917")]
    private int NonWaveSpawnBotsLimitPerPlayer
    {
        [Token(Token = "0x600371A")]
        [Address(RVA = "0x1C5CDA0", Offset = "0x1C5B7A0", VA = "0x181C5CDA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600371A token=0x600371A RVA=0x1C5CDA0"); }
    }

    [Token(Token = "0x600371B")]
    [Address(RVA = "0x1C5CE00", Offset = "0x1C5B800", VA = "0x181C5CE00")]
    public BotSpawnLimiter(BotsController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600371B token=0x600371B RVA=0x1C5CE00");
    }

    [Token(Token = "0x600371C")]
    [Address(RVA = "0x1C5CF20", Offset = "0x1C5B920", VA = "0x181C5CF20")]
    public bool IsInPlayerSpawnLimit(Player player, BotCreationData creationData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600371C token=0x600371C RVA=0x1C5CF20");
    }

    [Token(Token = "0x600371D")]
    [Address(RVA = "0x1C5D270", Offset = "0x1C5BC70", VA = "0x181C5D270")]
    private float NonWaveSpawnStartTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600371D token=0x600371D RVA=0x1C5D270");
    }

    [Token(Token = "0x600371E")]
    [Address(RVA = "0x1C5D310", Offset = "0x1C5BD10", VA = "0x181C5D310")]
    private bool ShallUseBotLimits()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600371E token=0x600371E RVA=0x1C5D310");
    }

    [Token(Token = "0x600371F")]
    [Address(RVA = "0x1C5D3A0", Offset = "0x1C5BDA0", VA = "0x181C5D3A0")]
    public void IncreaseUsedPlayerSpawns(Player player, BotCreationData creationData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600371F token=0x600371F RVA=0x1C5D3A0");
    }
}

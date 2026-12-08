// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20007FD")]
public class WavesCountControlScenario
{
    [Token(Token = "0x4002EDB")]
    [FieldOffset(Offset = "0x10")]
    private Dictionary<BotZone, SpawnedWave> _lastWaveZones;

    [Token(Token = "0x4002EDC")]
    [FieldOffset(Offset = "0x18")]
    private BotSpawner _botSpawner;

    [Token(Token = "0x4002EDD")]
    [FieldOffset(Offset = "0x20")]
    private Dictionary<PatrolPoint, BotZone> _zonesPatrols;

    [Token(Token = "0x4002EDE")]
    [FieldOffset(Offset = "0x28")]
    private bool _isInited;

    [Token(Token = "0x60038AA")]
    [Address(RVA = "0x1C873E0", Offset = "0x1C85DE0", VA = "0x181C873E0")]
    public void Init(BotSpawner botSpawner, Dictionary<PatrolPoint, BotZone> zonePatrols)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038AA token=0x60038AA RVA=0x1C873E0");
    }

    [Token(Token = "0x60038AB")]
    [Address(RVA = "0x1C87870", Offset = "0x1C86270", VA = "0x181C87870")]
    private void OnSpawnedWave(SpawnedWave obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038AB token=0x60038AB RVA=0x1C87870");
    }

    [Token(Token = "0x60038AC")]
    [Address(RVA = "0x1C87980", Offset = "0x1C86380", VA = "0x181C87980")]
    private BotZone FindClosestZoneByPatrols()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038AC token=0x60038AC RVA=0x1C87980");
    }

    [Token(Token = "0x60038AD")]
    [Address(RVA = "0x1C87B00", Offset = "0x1C86500", VA = "0x181C87B00")]
    private PatrolPoint ClosesPatrol(Player testedPlayer, out float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038AD token=0x60038AD RVA=0x1C87B00");
    }

    [Token(Token = "0x60038AE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnBotCreated(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038AE token=0x60038AE RVA=0x6C2000");
    }

    [Token(Token = "0x60038AF")]
    [Address(RVA = "0x1C87EF0", Offset = "0x1C868F0", VA = "0x181C87EF0")]
    private void OnBotRemoved(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038AF token=0x60038AF RVA=0x1C87EF0");
    }

    [Token(Token = "0x60038B0")]
    [Address(RVA = "0x1C88460", Offset = "0x1C86E60", VA = "0x181C88460")]
    private int AliveCount(BotsGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038B0 token=0x60038B0 RVA=0x1C88460");
    }

    [Token(Token = "0x60038B1")]
    [Address(RVA = "0x1C88620", Offset = "0x1C87020", VA = "0x181C88620")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038B1 token=0x60038B1 RVA=0x1C88620");
    }

    [Token(Token = "0x60038B2")]
    [Address(RVA = "0x1C88A20", Offset = "0x1C87420", VA = "0x181C88A20")]
    public WavesCountControlScenario()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038B2 token=0x60038B2 RVA=0x1C88A20");
    }
}

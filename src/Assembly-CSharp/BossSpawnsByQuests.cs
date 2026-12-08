// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.Game.Spawning;
using Il2CppDummyDll;

[Token(Token = "0x20007F4")]
public class BossSpawnsByQuests
{
    [Token(Token = "0x4002EAF")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<BossLocationSpawn> _byQuestsSpawns;

    [Token(Token = "0x4002EB0")]
    [FieldOffset(Offset = "0x18")]
    private TimerManager.ITimer _loopTimer;

    [Token(Token = "0x4002EB1")]
    [FieldOffset(Offset = "0x20")]
    private IPlayersCollection people;

    [Token(Token = "0x4002EB2")]
    [FieldOffset(Offset = "0x28")]
    private readonly Action<BossLocationSpawn> activateWave;

    [Token(Token = "0x17000946")]
    private float PeriodCheck
    {
        [Token(Token = "0x6003857")]
        [Address(RVA = "0x1C818C0", Offset = "0x1C802C0", VA = "0x181C818C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003857 token=0x6003857 RVA=0x1C818C0"); }
    }

    [Token(Token = "0x6003858")]
    [Address(RVA = "0x1C818D0", Offset = "0x1C802D0", VA = "0x181C818D0")]
    public BossSpawnsByQuests(Action<BossLocationSpawn> activateWave)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003858 token=0x6003858 RVA=0x1C818D0");
    }

    [Token(Token = "0x6003859")]
    [Address(RVA = "0x1C819F0", Offset = "0x1C803F0", VA = "0x181C819F0")]
    public void Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003859 token=0x6003859 RVA=0x1C819F0");
    }

    [Token(Token = "0x600385A")]
    [Address(RVA = "0x1C81B40", Offset = "0x1C80540", VA = "0x181C81B40")]
    public void AddWave(BossLocationSpawn wave)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600385A token=0x600385A RVA=0x1C81B40");
    }

    [Token(Token = "0x600385B")]
    [Address(RVA = "0x1C81DB0", Offset = "0x1C807B0", VA = "0x181C81DB0")]
    private void OnPersonAdd(IPlayer playerToTest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600385B token=0x600385B RVA=0x1C81DB0");
    }

    [Token(Token = "0x600385C")]
    [Address(RVA = "0x1C81E40", Offset = "0x1C80840", VA = "0x181C81E40")]
    private bool ActivateByTriggerId(BossLocationSpawn wave, string playerQuestId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600385C token=0x600385C RVA=0x1C81E40");
    }

    [Token(Token = "0x600385D")]
    [Address(RVA = "0x1C81EE0", Offset = "0x1C808E0", VA = "0x181C81EE0")]
    private void OnTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600385D token=0x600385D RVA=0x1C81EE0");
    }

    [Token(Token = "0x600385E")]
    [Address(RVA = "0x1C820D0", Offset = "0x1C80AD0", VA = "0x181C820D0")]
    private void CheckPlayerOnQuests(IPlayer playerToTest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600385E token=0x600385E RVA=0x1C820D0");
    }

    [Token(Token = "0x600385F")]
    [Address(RVA = "0x1C82BC0", Offset = "0x1C815C0", VA = "0x181C82BC0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600385F token=0x600385F RVA=0x1C82BC0");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200033E")]
public class BotGroupWarnData
{
    [Token(Token = "0x40010E1")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<IPlayer, PlayerWarnData> _playersWarned;

    [Token(Token = "0x40010E2")]
    [FieldOffset(Offset = "0x18")]
    private List<BotGroupEnemyInfo> _warnTargets;

    [Token(Token = "0x40010E3")]
    [FieldOffset(Offset = "0x20")]
    private readonly BotsGroup _group;

    [Token(Token = "0x40010E4")]
    [FieldOffset(Offset = "0x28")]
    private readonly HashSet<int> _warningPlayers;

    [Token(Token = "0x170004D3")]
    public BotOwner Boss
    {
        [Token(Token = "0x600150B")]
        [Address(RVA = "0xA5A050", Offset = "0xA58A50", VA = "0x180A5A050")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600150B token=0x600150B RVA=0xA5A050"); }
    }

    [Token(Token = "0x170004D4")]
    private float WARN_PLAYER_PERIOD
    {
        [Token(Token = "0x600150C")]
        [Address(RVA = "0xA5A080", Offset = "0xA58A80", VA = "0x180A5A080")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600150C token=0x600150C RVA=0xA5A080"); }
    }

    [Token(Token = "0x600150D")]
    [Address(RVA = "0xA5A0D0", Offset = "0xA58AD0", VA = "0x180A5A0D0")]
    public BotGroupWarnData(BotsGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600150D token=0x600150D RVA=0xA5A0D0");
    }

    [Token(Token = "0x600150E")]
    [Address(RVA = "0xA5A330", Offset = "0xA58D30", VA = "0x180A5A330", Slot = "4")]
    public virtual void UpdateDistToScavsPlayersAndWarnIntruders()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600150E token=0x600150E RVA=0xA5A330");
    }

    [Token(Token = "0x600150F")]
    [Address(RVA = "0xA5AB20", Offset = "0xA59520", VA = "0x180A5AB20")]
    private void FindNearestAllyToWarnAndWarnIntruders(BotGroupEnemyInfo targetToWarn, ref List<IPlayer> players2Enemies)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600150F token=0x600150F RVA=0xA5AB20");
    }

    [Token(Token = "0x6001510")]
    [Address(RVA = "0xA5B7D0", Offset = "0xA5A1D0", VA = "0x180A5B7D0")]
    private float MaxYDistToStartWarnRequestToRequester(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001510 token=0x6001510 RVA=0xA5B7D0");
    }

    [Token(Token = "0x6001511")]
    [Address(RVA = "0xA5B910", Offset = "0xA5A310", VA = "0x180A5B910")]
    private float DistToShootSQR(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001511 token=0x6001511 RVA=0xA5B910");
    }

    [Token(Token = "0x6001512")]
    [Address(RVA = "0xA5BA50", Offset = "0xA5A450", VA = "0x180A5BA50")]
    private float DistToWarningSQR(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001512 token=0x6001512 RVA=0xA5BA50");
    }

    [Token(Token = "0x6001513")]
    [Address(RVA = "0xA5BB90", Offset = "0xA5A590", VA = "0x180A5BB90")]
    private float DistToWarningSQRBear(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001513 token=0x6001513 RVA=0xA5BB90");
    }

    [Token(Token = "0x6001514")]
    [Address(RVA = "0xA5BCD0", Offset = "0xA5A6D0", VA = "0x180A5BCD0")]
    private float DistToWarningSQRUsec(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001514 token=0x6001514 RVA=0xA5BCD0");
    }

    [Token(Token = "0x6001515")]
    [Address(RVA = "0xA5BE10", Offset = "0xA5A810", VA = "0x180A5BE10")]
    public void PlayerDead(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001515 token=0x6001515 RVA=0xA5BE10");
    }

    [Token(Token = "0x6001516")]
    [Address(RVA = "0xA5BE70", Offset = "0xA5A870", VA = "0x180A5BE70")]
    private void AddPlayersToEnemies(List<IPlayer> players2Enemies)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001516 token=0x6001516 RVA=0xA5BE70");
    }

    [Token(Token = "0x6001517")]
    [Address(RVA = "0xA5C470", Offset = "0xA5AE70", VA = "0x180A5C470")]
    private void StartWarnTarget(IPlayer playerToWarn, IBotOwner closestBot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001517 token=0x6001517 RVA=0xA5C470");
    }

    [Token(Token = "0x6001518")]
    [Address(RVA = "0xA5C920", Offset = "0xA5B320", VA = "0x180A5C920")]
    private void CollectWarnTargets(Dictionary<int, BotGroupEnemyInfo> warnTargets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001518 token=0x6001518 RVA=0xA5C920");
    }

    [Token(Token = "0x6001519")]
    [Address(RVA = "0xA5D0A0", Offset = "0xA5BAA0", VA = "0x180A5D0A0")]
    private bool ShallBossAttack(Player enemyInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001519 token=0x6001519 RVA=0xA5D0A0");
    }

    [Token(Token = "0x600151A")]
    [Address(RVA = "0xA5D1B0", Offset = "0xA5BBB0", VA = "0x180A5D1B0")]
    private List<BotGroupEnemyInfo> UpdateWarnTargets(List<BotGroupEnemyInfo> warnTargets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600151A token=0x600151A RVA=0xA5D1B0");
    }

    [Token(Token = "0x600151B")]
    [Address(RVA = "0xA5D950", Offset = "0xA5C350", VA = "0x180A5D950")]
    private bool IsCorrectTarget(BotGroupEnemyInfo enemyInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600151B token=0x600151B RVA=0xA5D950");
    }

    [Token(Token = "0x600151C")]
    [Address(RVA = "0xA5DBE0", Offset = "0xA5C5E0", VA = "0x180A5DBE0")]
    public void WarnComplete(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600151C token=0x600151C RVA=0xA5DBE0");
    }

    [Token(Token = "0x600151D")]
    [Address(RVA = "0xA5DD00", Offset = "0xA5C700", VA = "0x180A5DD00")]
    public void DisposeCallback(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600151D token=0x600151D RVA=0xA5DD00");
    }
}

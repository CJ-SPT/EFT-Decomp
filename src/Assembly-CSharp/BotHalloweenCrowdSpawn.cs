// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JsonType;

[Token(Token = "0x20007D0")]
public class BotHalloweenCrowdSpawn
{
    [Token(Token = "0x20007D1")]
    private class PlayerCrowdSpawnInfo
    {
        [Token(Token = "0x4002DE4")]
        [FieldOffset(Offset = "0x10")]
        public int spawnsRemains;

        [Token(Token = "0x4002DE5")]
        [FieldOffset(Offset = "0x14")]
        public float nextSpawnsTime;

        [Token(Token = "0x6003741")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PlayerCrowdSpawnInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003741 token=0x6003741 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20007D2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4002DE6")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4002DE7")]
        [FieldOffset(Offset = "0x8")]
        public static Func<LocationSettings.Location.CrowdAttackSpawnParam, int> _003C_003E9__13_0;

        [Token(Token = "0x6003742")]
        [Address(RVA = "0x1C61BE0", Offset = "0x1C605E0", VA = "0x181C61BE0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003742 token=0x6003742 RVA=0x1C61BE0");
        }

        [Token(Token = "0x6003743")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003743 token=0x6003743 RVA=0x6C2000");
        }

        [Token(Token = "0x6003744")]
        [Address(RVA = "0x9381C0", Offset = "0x936BC0", VA = "0x1809381C0")]
        internal int _003CGetRandomSpawnParams_003Eb__13_0(LocationSettings.Location.CrowdAttackSpawnParam x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003744 token=0x6003744 RVA=0x9381C0");
        }
    }

    [Token(Token = "0x20007D3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x4002DE8")]
        [FieldOffset(Offset = "0x10")]
        public LocationSettings.Location.CrowdAttackSpawnParam spawnParams;

        [Token(Token = "0x4002DE9")]
        [FieldOffset(Offset = "0x18")]
        public BotHalloweenCrowdSpawn _003C_003E4__this;

        [Token(Token = "0x6003745")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003745 token=0x6003745 RVA=0x6C2000");
        }

        [Token(Token = "0x6003746")]
        [Address(RVA = "0x1C61C80", Offset = "0x1C60680", VA = "0x181C61C80")]
        internal void _003CDoSpawn_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003746 token=0x6003746 RVA=0x1C61C80");
        }
    }

    [Token(Token = "0x4002DDF")]
    [FieldOffset(Offset = "0x10")]
    private Dictionary<string, PlayerCrowdSpawnInfo> _playersInfo;

    [Token(Token = "0x4002DE0")]
    [FieldOffset(Offset = "0x18")]
    private List<BotHalloweenEventPursuit> _activePursuits;

    [Token(Token = "0x4002DE1")]
    [FieldOffset(Offset = "0x20")]
    private BotSpawner _spawner;

    [Token(Token = "0x4002DE2")]
    [FieldOffset(Offset = "0x28")]
    private AIPeriodAction _spawnerPeriodicAction;

    [Token(Token = "0x4002DE3")]
    [FieldOffset(Offset = "0x30")]
    private LocationSettings.Location.BotHalloween2024 _halloweenConfig;

    [Token(Token = "0x6003737")]
    [Address(RVA = "0x1C605E0", Offset = "0x1C5EFE0", VA = "0x181C605E0")]
    public BotHalloweenCrowdSpawn(
        List<BotHalloweenEventPursuit> activePursuits,
        BotSpawner spawner,
        LocationSettings.Location.BotHalloween2024 halloweenConfig
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003737 token=0x6003737 RVA=0x1C605E0");
    }

    [Token(Token = "0x6003738")]
    [Address(RVA = "0x1C60960", Offset = "0x1C5F360", VA = "0x181C60960")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003738 token=0x6003738 RVA=0x1C60960");
    }

    [Token(Token = "0x6003739")]
    [Address(RVA = "0x1C60980", Offset = "0x1C5F380", VA = "0x181C60980")]
    private void DoSpawn(PlayerCrowdSpawnInfo pcsInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003739 token=0x6003739 RVA=0x1C60980");
    }

    [Token(Token = "0x600373A")]
    [Address(RVA = "0x1C60EF0", Offset = "0x1C5F8F0", VA = "0x181C60EF0")]
    private void CheckSpawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600373A token=0x600373A RVA=0x1C60EF0");
    }

    [Token(Token = "0x600373B")]
    [Address(RVA = "0x1C61330", Offset = "0x1C5FD30", VA = "0x181C61330")]
    private PlayerCrowdSpawnInfo GetPlayerCrowdSpawnInfo(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600373B token=0x600373B RVA=0x1C61330");
    }

    [Token(Token = "0x600373C")]
    [Address(RVA = "0x1C616B0", Offset = "0x1C600B0", VA = "0x181C616B0")]
    private void BeginCrowdSpawn(PlayerCrowdSpawnInfo pcsInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600373C token=0x600373C RVA=0x1C616B0");
    }

    [Token(Token = "0x600373D")]
    [Address(RVA = "0x1C617F0", Offset = "0x1C601F0", VA = "0x181C617F0")]
    private int CalcBotsCanSpawnedPerCrowd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600373D token=0x600373D RVA=0x1C617F0");
    }

    [Token(Token = "0x600373E")]
    [Address(RVA = "0x1C61880", Offset = "0x1C60280", VA = "0x181C61880")]
    private LocationSettings.Location.CrowdAttackSpawnParam GetRandomSpawnParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600373E token=0x600373E RVA=0x1C61880");
    }

    [Token(Token = "0x600373F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void CheckSpawnForPursuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600373F token=0x600373F RVA=0x6C2000");
    }

    [Token(Token = "0x6003740")]
    [Address(RVA = "0x1C61B50", Offset = "0x1C60550", VA = "0x181C61B50")]
    private void InvokeCrowdSpawnEvent(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003740 token=0x6003740 RVA=0x1C61B50");
    }
}

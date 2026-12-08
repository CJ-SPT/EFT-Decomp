// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x20007EF")]
public class BossSpawnScenario
{
    [Serializable]
    [Token(Token = "0x20007F0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4002EA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4002EA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<BossLocationSpawn, bool> _003C_003E9__16_0;

        [Token(Token = "0x4002EA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<BossLocationSpawn, bool> _003C_003E9__17_0;

        [Token(Token = "0x600384C")]
        [Address(RVA = "0x1C81370", Offset = "0x1C7FD70", VA = "0x181C81370")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600384C token=0x600384C RVA=0x1C81370");
        }

        [Token(Token = "0x600384D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600384D token=0x600384D RVA=0x6C2000");
        }

        [Token(Token = "0x600384E")]
        [Address(RVA = "0x1C81410", Offset = "0x1C7FE10", VA = "0x181C81410")]
        internal bool _003CSetShuffledSeason01Zones_003Eb__16_0(BossLocationSpawn wave)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600384E token=0x600384E RVA=0x1C81410");
        }

        [Token(Token = "0x600384F")]
        [Address(RVA = "0x1C81430", Offset = "0x1C7FE30", VA = "0x181C81430")]
        internal bool _003CSetShuffledPmcBotZones_003Eb__17_0(BossLocationSpawn wave)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600384F token=0x600384F RVA=0x1C81430");
        }
    }

    [Token(Token = "0x20007F1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x4002EA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BossLocationSpawn wave;

        [Token(Token = "0x4002EA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BossSpawnScenario _003C_003E4__this;

        [Token(Token = "0x4002EA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TimerManager.ITimer timer;

        [Token(Token = "0x6003850")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003850 token=0x6003850 RVA=0x6C2000");
        }

        [Token(Token = "0x6003851")]
        [Address(RVA = "0x1C81530", Offset = "0x1C7FF30", VA = "0x181C81530")]
        internal void _003CActivateWavesAfterGameStarted_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003851 token=0x6003851 RVA=0x1C81530");
        }
    }

    [Token(Token = "0x20007F2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x4002EA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BossSpawnScenario _003C_003E4__this;

        [Token(Token = "0x4002EA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BossLocationSpawn wave;

        [Token(Token = "0x4002EAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TimerManager.ITimer timer;

        [Token(Token = "0x4002EAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action<string> onEvent;

        [Token(Token = "0x4002EAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public GlobalEventDispatcher.WorldInteractiveObjectDelegate delActions;

        [Token(Token = "0x6003852")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003852 token=0x6003852 RVA=0x6C2000");
        }

        [Token(Token = "0x6003853")]
        [Address(RVA = "0x1C815C0", Offset = "0x1C7FFC0", VA = "0x181C815C0")]
        internal void _003CSubscribeWave_003Eb__0(string eventId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003853 token=0x6003853 RVA=0x1C815C0");
        }

        [Token(Token = "0x6003854")]
        [Address(RVA = "0x1C81720", Offset = "0x1C80120", VA = "0x181C81720")]
        internal void _003CSubscribeWave_003Eb__1(string eventId, Vector3 position)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003854 token=0x6003854 RVA=0x1C81720");
        }
    }

    [Token(Token = "0x20007F3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x4002EAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BossSpawnScenario _003C_003E4__this;

        [Token(Token = "0x4002EAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BossLocationSpawn wave;

        [Token(Token = "0x6003855")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003855 token=0x6003855 RVA=0x6C2000");
        }

        [Token(Token = "0x6003856")]
        [Address(RVA = "0x1C81880", Offset = "0x1C80280", VA = "0x181C81880")]
        internal void _003CActivateWave_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003856 token=0x6003856 RVA=0x1C81880");
        }
    }

    [Token(Token = "0x4002E9B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly List<TimerManager.ITimer> Timers;

    [Token(Token = "0x4002E9C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private Action<BossLocationSpawn> _spawnBossAction;

    [Token(Token = "0x4002E9D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public readonly List<CountTypeBotWave> BotsCountProfiles;

    [Token(Token = "0x4002E9E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private BossLocationSpawn[] BossSpawnWaves__BackingField;

    [Token(Token = "0x4002E9F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private BossSpawnsByQuests _questsSpanws;

    [Token(Token = "0x4002EA0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private bool HaveSectants__BackingField;

    [Token(Token = "0x4002EA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x39")]
    private bool _isSubscribed;

    [Token(Token = "0x17000944")]
    public BossLocationSpawn[] BossSpawnWaves
    {
        [Token(Token = "0x600383D")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600383D nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BossSpawnWaves__BackingField;
        }
        [Token(Token = "0x600383E")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600383E token=0x600383E RVA=0x7246B0"); }
    }

    [Token(Token = "0x17000945")]
    public bool HaveSectants
    {
        [Token(Token = "0x600383F")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600383F nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveSectants__BackingField;
        }
        [Token(Token = "0x6003840")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06003840 nativeRVA=0x73CB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveSectants__BackingField = value;
        }
    }

    [Token(Token = "0x6003841")]
    [Address(RVA = "0x1C7E830", Offset = "0x1C7D230", VA = "0x181C7E830")]
    internal static BossSpawnScenario Create(BossLocationSpawn[] bossWaves, Action<BossLocationSpawn> spawnBossAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003841 token=0x6003841 RVA=0x1C7E830");
    }

    [Token(Token = "0x6003842")]
    [Address(RVA = "0x1C7EA40", Offset = "0x1C7D440", VA = "0x181C7EA40")]
    private void Init(BossLocationSpawn[] bossWaves)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003842 token=0x6003842 RVA=0x1C7EA40");
    }

    [Token(Token = "0x6003843")]
    [Address(RVA = "0x1C7F370", Offset = "0x1C7DD70", VA = "0x181C7F370")]
    public void Run(
        List<BotZone> pmcZones,
        List<BotZone> s01Zones,
        [Optional] [MetadataOffset(Offset = "0x104FFE")] EBotsSpawnMode spawnMode
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003843 token=0x6003843 RVA=0x1C7F370");
    }

    [Token(Token = "0x6003844")]
    [Address(RVA = "0x1C7F740", Offset = "0x1C7E140", VA = "0x181C7F740")]
    private void SetShuffledSeason01Zones(List<BotZone> s01Zones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003844 token=0x6003844 RVA=0x1C7F740");
    }

    [Token(Token = "0x6003845")]
    [Address(RVA = "0x1C7FD80", Offset = "0x1C7E780", VA = "0x181C7FD80")]
    private void SetShuffledPmcBotZones(List<BotZone> pmcZones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003845 token=0x6003845 RVA=0x1C7FD80");
    }

    [Token(Token = "0x6003846")]
    [Address(RVA = "0x1C803C0", Offset = "0x1C7EDC0", VA = "0x181C803C0")]
    private void ActivateWavesAfterGameStarted(BossLocationSpawn wave)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003846 token=0x6003846 RVA=0x1C803C0");
    }

    [Token(Token = "0x6003847")]
    [Address(RVA = "0x1C806C0", Offset = "0x1C7F0C0", VA = "0x181C806C0")]
    private void SubscribeWave(BossLocationSpawn wave, [CanBeNull] TimerManager.ITimer timer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003847 token=0x6003847 RVA=0x1C806C0");
    }

    [Token(Token = "0x6003848")]
    [Address(RVA = "0x1C80BC0", Offset = "0x1C7F5C0", VA = "0x181C80BC0")]
    private bool ActivateByTriggerId(BossLocationSpawn wave, string trgId, [CanBeNull] TimerManager.ITimer timer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003848 token=0x6003848 RVA=0x1C80BC0");
    }

    [Token(Token = "0x6003849")]
    [Address(RVA = "0x1C80CA0", Offset = "0x1C7F6A0", VA = "0x181C80CA0")]
    private void ActivateWave(BossLocationSpawn wave)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003849 token=0x6003849 RVA=0x1C80CA0");
    }

    [Token(Token = "0x600384A")]
    [Address(RVA = "0x1C81010", Offset = "0x1C7FA10", VA = "0x181C81010")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600384A token=0x600384A RVA=0x1C81010");
    }

    [Token(Token = "0x600384B")]
    [Address(RVA = "0x1C81210", Offset = "0x1C7FC10", VA = "0x181C81210")]
    public BossSpawnScenario()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600384B token=0x600384B RVA=0x1C81210");
    }
}

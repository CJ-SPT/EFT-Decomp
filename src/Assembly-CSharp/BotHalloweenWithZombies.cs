// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

[Token(Token = "0x20007D9")]
public class BotHalloweenWithZombies
{
    [Serializable]
    [Token(Token = "0x20007DA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4002E19")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4002E1A")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BossLocationSpawn, bool> _003C_003E9__21_0;

        [Token(Token = "0x6003790")]
        [Address(RVA = "0x1C6A0C0", Offset = "0x1C68AC0", VA = "0x181C6A0C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003790 token=0x6003790 RVA=0x1C6A0C0");
        }

        [Token(Token = "0x6003791")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003791 token=0x6003791 RVA=0x6C2000");
        }

        [Token(Token = "0x6003792")]
        [Address(RVA = "0x1BDED60", Offset = "0x1BDD760", VA = "0x181BDED60")]
        internal bool _003CStopPartisan_003Eb__21_0(BossLocationSpawn x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003792 token=0x6003792 RVA=0x1BDED60");
        }
    }

    [Token(Token = "0x20007DB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x4002E1B")]
        [FieldOffset(Offset = "0x10")]
        public BotHalloweenWithZombies _003C_003E4__this;

        [Token(Token = "0x4002E1C")]
        [FieldOffset(Offset = "0x18")]
        public BotOwner bot;

        [Token(Token = "0x6003793")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003793 token=0x6003793 RVA=0x6C2000");
        }

        [Token(Token = "0x6003794")]
        [Address(RVA = "0x1C6A160", Offset = "0x1C68B60", VA = "0x181C6A160")]
        internal void _003CSubscribeOnZombie_003Eb__0(DamageInfo di, EBodyPart bp, float t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003794 token=0x6003794 RVA=0x1C6A160");
        }

        [Token(Token = "0x6003795")]
        [Address(RVA = "0x1C6A300", Offset = "0x1C68D00", VA = "0x181C6A300")]
        internal void _003CSubscribeOnZombie_003Eb__1(IPlayer trg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003795 token=0x6003795 RVA=0x1C6A300");
        }
    }

    [Token(Token = "0x4002E10")]
    private const string MINIMAL_INFECTED_SPAWN_TRIGGER = "MinimalInfectedBotOnStart";

    [Token(Token = "0x4002E11")]
    [FieldOffset(Offset = "0x10")]
    private BotsList _list;

    [Token(Token = "0x4002E12")]
    [FieldOffset(Offset = "0x18")]
    private List<BotHalloweenEventPursuit> _activePursuits;

    [Token(Token = "0x4002E13")]
    [FieldOffset(Offset = "0x20")]
    private LocationSettings.Location.BotHalloween2024 _halloweenConfig;

    [Token(Token = "0x4002E14")]
    [FieldOffset(Offset = "0x28")]
    private BotHalloweenCrowdSpawn _crowdSpawn;

    [Token(Token = "0x4002E15")]
    [FieldOffset(Offset = "0x30")]
    private BotHalloweenDistributions _botHalloweenDistributions;

    [Token(Token = "0x4002E16")]
    [FieldOffset(Offset = "0x38")]
    private bool _isInited;

    [Token(Token = "0x4002E17")]
    [FieldOffset(Offset = "0x40")]
    private BotSpawner _spawner;

    [Token(Token = "0x4002E18")]
    [FieldOffset(Offset = "0x48")]
    private bool _midSessionSpawned;

    [Token(Token = "0x17000925")]
    public float TargetPointSearchRadiusLimit
    {
        [Token(Token = "0x600377A")]
        [Address(RVA = "0x1C66C40", Offset = "0x1C65640", VA = "0x181C66C40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600377A token=0x600377A RVA=0x1C66C40"); }
    }

    [Token(Token = "0x17000926")]
    public float MinSpawnDistToPlayer
    {
        [Token(Token = "0x600377B")]
        [Address(RVA = "0x1C66C60", Offset = "0x1C65660", VA = "0x181C66C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600377B token=0x600377B RVA=0x1C66C60"); }
    }

    [Token(Token = "0x17000927")]
    public int InfectionPercentage
    {
        [Token(Token = "0x600377C")]
        [Address(RVA = "0x1C66C80", Offset = "0x1C65680", VA = "0x181C66C80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600377C token=0x600377C RVA=0x1C66C80"); }
    }

    [Token(Token = "0x17000928")]
    public float ZombieLookCoeff
    {
        [Token(Token = "0x600377D")]
        [Address(RVA = "0x1C66CA0", Offset = "0x1C656A0", VA = "0x181C66CA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600377D token=0x600377D RVA=0x1C66CA0"); }
    }

    [Token(Token = "0x600377E")]
    [Address(RVA = "0x1C66CC0", Offset = "0x1C656C0", VA = "0x181C66CC0")]
    public BotHalloweenWithZombies(
        BotsEventsController botsEventsController,
        BotsList botsList,
        BotSpawner spawner,
        LocationSettings.Location.BotHalloween2024 halloweenConfig
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600377E token=0x600377E RVA=0x1C66CC0");
    }

    [Token(Token = "0x600377F")]
    [Address(RVA = "0x1C671E0", Offset = "0x1C65BE0", VA = "0x181C671E0")]
    public bool ShallUseInfectedLookCoeff(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600377F token=0x600377F RVA=0x1C671E0");
    }

    [Token(Token = "0x6003780")]
    [Address(RVA = "0x1C672B0", Offset = "0x1C65CB0", VA = "0x181C672B0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003780 token=0x6003780 RVA=0x1C672B0");
    }

    [Token(Token = "0x6003781")]
    [Address(RVA = "0x1C67530", Offset = "0x1C65F30", VA = "0x181C67530")]
    public void SpawnAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003781 token=0x6003781 RVA=0x1C67530");
    }

    [Token(Token = "0x6003782")]
    [Address(RVA = "0x1C67700", Offset = "0x1C66100", VA = "0x181C67700")]
    private void StopPartisan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003782 token=0x6003782 RVA=0x1C67700");
    }

    [Token(Token = "0x6003783")]
    [Address(RVA = "0x1C67B50", Offset = "0x1C66550", VA = "0x181C67B50")]
    private void AddBackupProfiles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003783 token=0x6003783 RVA=0x1C67B50");
    }

    [Token(Token = "0x6003784")]
    [Address(RVA = "0x1C681F0", Offset = "0x1C66BF0", VA = "0x181C681F0")]
    public Vector3 GetNearestPursuitCenter(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003784 token=0x6003784 RVA=0x1C681F0");
    }

    [Token(Token = "0x6003785")]
    [Address(RVA = "0x1C689D0", Offset = "0x1C673D0", VA = "0x181C689D0")]
    private void SubscribeOnZombie(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003785 token=0x6003785 RVA=0x1C689D0");
    }

    [Token(Token = "0x6003786")]
    [Address(RVA = "0x1C68CE0", Offset = "0x1C676E0", VA = "0x181C68CE0")]
    private void OnBotAdd(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003786 token=0x6003786 RVA=0x1C68CE0");
    }

    [Token(Token = "0x6003787")]
    [Address(RVA = "0x1C68D10", Offset = "0x1C67710", VA = "0x181C68D10")]
    private void DistributeZombie(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003787 token=0x6003787 RVA=0x1C68D10");
    }

    [Token(Token = "0x6003788")]
    [Address(RVA = "0x1C69360", Offset = "0x1C67D60", VA = "0x181C69360")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003788 token=0x6003788 RVA=0x1C69360");
    }

    [Token(Token = "0x6003789")]
    [Address(RVA = "0x1C694D0", Offset = "0x1C67ED0", VA = "0x181C694D0")]
    private void CheckMidSessionTriggerBotsSpawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003789 token=0x6003789 RVA=0x1C694D0");
    }

    [Token(Token = "0x600378A")]
    [Address(RVA = "0x1C69600", Offset = "0x1C68000", VA = "0x181C69600")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600378A token=0x600378A RVA=0x1C69600");
    }

    [Token(Token = "0x600378B")]
    [Address(RVA = "0x1C696A0", Offset = "0x1C680A0", VA = "0x181C696A0")]
    private void OnGetHit(BotOwner zombieCaller, DamageInfo damageInfo, EBodyPart bodyPart, float arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600378B token=0x600378B RVA=0x1C696A0");
    }

    [Token(Token = "0x600378C")]
    [Address(RVA = "0x1C69840", Offset = "0x1C68240", VA = "0x181C69840")]
    private void OnSeeEnemy(BotOwner zombieCaller, IPlayer target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600378C token=0x600378C RVA=0x1C69840");
    }

    [Token(Token = "0x600378D")]
    [Address(RVA = "0x1C69850", Offset = "0x1C68250", VA = "0x181C69850")]
    private void StartPursuit(BotOwner zombieCaller, IPlayer target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600378D token=0x600378D RVA=0x1C69850");
    }

    [Token(Token = "0x600378E")]
    [Address(RVA = "0x1C69D80", Offset = "0x1C68780", VA = "0x181C69D80")]
    private void OnStop(BotHalloweenEventPursuit obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600378E token=0x600378E RVA=0x1C69D80");
    }

    [Token(Token = "0x600378F")]
    [Address(RVA = "0x1C69DE0", Offset = "0x1C687E0", VA = "0x181C69DE0")]
    public static IEnumerable<CountTypeBotWave> GetProfilesOnStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600378F token=0x600378F RVA=0x1C69DE0");
    }
}

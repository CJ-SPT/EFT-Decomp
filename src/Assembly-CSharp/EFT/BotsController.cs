// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Ballistics;
using EFT.Bots;
using EFT.Game.Spawning;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001871")]
public class BotsController : IBotZoneCollection
{
    [Serializable]
    [Token(Token = "0x2001872")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40091AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40091AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<BotZone, string> _003C_003E9__92_0;

        [Token(Token = "0x40091AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<BotZone, IEnumerable<ISpawnPoint>> _003C_003E9__93_0;

        [Token(Token = "0x40091AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<Player, string> _003C_003E9__94_0;

        [Token(Token = "0x40091AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<Player, string> _003C_003E9__95_0;

        [Token(Token = "0x6009C1F")]
        [Address(RVA = "0x2558250", Offset = "0x2556C50", VA = "0x182558250")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C1F token=0x6009C1F RVA=0x2558250");
        }

        [Token(Token = "0x6009C20")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C20 token=0x6009C20 RVA=0x6C2000");
        }

        [Token(Token = "0x6009C21")]
        [Address(RVA = "0x1D7B520", Offset = "0x1D79F20", VA = "0x181D7B520")]
        internal string _003CEFT_002EGame_002ESpawning_002EIBotZoneCollection_002EZoneNames_003Eb__92_0(BotZone zone)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C21 token=0x6009C21 RVA=0x1D7B520");
        }

        [Token(Token = "0x6009C22")]
        [Address(RVA = "0x25582F0", Offset = "0x2556CF0", VA = "0x1825582F0")]
        internal IEnumerable<ISpawnPoint> _003CEFT_002EGame_002ESpawning_002EIBotZoneCollection_002EAllZonesSpawnPoints_003Eb__93_0(
            BotZone zone
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C22 token=0x6009C22 RVA=0x25582F0");
        }

        [Token(Token = "0x6009C23")]
        [Address(RVA = "0x2558310", Offset = "0x2556D10", VA = "0x182558310")]
        internal string _003CActivateBotsByWave_003Eb__94_0(Player player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C23 token=0x6009C23 RVA=0x2558310");
        }

        [Token(Token = "0x6009C24")]
        [Address(RVA = "0x2558420", Offset = "0x2556E20", VA = "0x182558420")]
        internal string _003CActivateBotsByWave_003Eb__95_0(Player player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C24 token=0x6009C24 RVA=0x2558420");
        }
    }

    [Token(Token = "0x2001873")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass118_0
    {
        [Token(Token = "0x40091AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Vector3 requestedPosition;

        [Token(Token = "0x40091B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GroupPoint closetsGroupPoint;

        [Token(Token = "0x40091B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public List<BotOwner> botsWithSameCG;

        [Token(Token = "0x6009C25")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass118_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C25 token=0x6009C25 RVA=0x6C2000");
        }

        [Token(Token = "0x6009C26")]
        [Address(RVA = "0x2558530", Offset = "0x2556F30", VA = "0x182558530")]
        internal bool _003CDevelopmentTeleportBot_003Eb__0(BotOwner x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C26 token=0x6009C26 RVA=0x2558530");
        }

        [Token(Token = "0x6009C27")]
        [Address(RVA = "0x2558580", Offset = "0x2556F80", VA = "0x182558580")]
        internal Vector3 _003CDevelopmentTeleportBot_003Eb__1(int i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C27 token=0x6009C27 RVA=0x2558580");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001874")]
    [CompilerGenerated]
    private struct _003CActivateBotsByWave_003Ed__94 : IAsyncStateMachine
    {
        [Token(Token = "0x40091B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40091B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40091B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SpawnWave wave;

        [Token(Token = "0x40091B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotsController _003C_003E4__this;

        [Token(Token = "0x40091B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6009C28")]
        [Address(RVA = "0x2558680", Offset = "0x2557080", VA = "0x182558680", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C28 token=0x6009C28 RVA=0x2558680");
        }

        [Token(Token = "0x6009C29")]
        [Address(RVA = "0x2558C10", Offset = "0x2557610", VA = "0x182558C10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C29 token=0x6009C29 RVA=0x2558C10");
        }
    }

    [Token(Token = "0x400918E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public BotOnlineDependenceSettings OnlineDependenceSettings;

    [Token(Token = "0x400918F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static WildSpawnType[] _allTypes;

    [Token(Token = "0x4009190")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public readonly BotsList Bots;

    [Token(Token = "0x4009191")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private bool _canSpawn;

    [Token(Token = "0x4009192")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private BotSpawner _botSpawner;

    [Token(Token = "0x4009193")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public AICoreController AICoreController;

    [Token(Token = "0x4009194")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private AITaskManager AiTaskManager__BackingField;

    [Token(Token = "0x4009195")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public AIStationaryController StationaryWeapons;

    [Token(Token = "0x4009196")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action<BotSpawner> m_OnSpawnerSetted;

    [Token(Token = "0x4009197")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private BotsEventsController EventsController__BackingField;

    [Token(Token = "0x4009198")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private BotsConnections _connections;

    [Token(Token = "0x4009199")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private AICoversData _coversData;

    [Token(Token = "0x400919A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private IBotGame BotGame__BackingField;

    [Token(Token = "0x400919B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public BotZonesLeaveController ZonesLeaveController;

    [Token(Token = "0x400919C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public BotArtilleryZonesController ArtilleryZonesController;

    [Token(Token = "0x400919D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public readonly Dictionary<GameObject, ELookObstacleType> AILayerLookObstaclesCache;

    [Token(Token = "0x400919E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private int _maxCount;

    [Token(Token = "0x400919F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public BotLocationModifier BotLocationModifier;

    [Token(Token = "0x40091A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public NavMeshCutController CutController;

    [Token(Token = "0x40091A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private WavesCountControlScenario _spawnControlScenario;

    [Token(Token = "0x40091A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private BotPreset[] _botPresets;

    [Token(Token = "0x40091A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private BotWeaponScattering[] _botScatterings;

    [Token(Token = "0x40091A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private IPlayersCollection Players__BackingField;

    [Token(Token = "0x40091A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private BotsPlantedMinesController PlantedMines__BackingField;

    [Token(Token = "0x40091A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private BotTradersServices _botTradersServices;

    [Token(Token = "0x40091A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private BotSpawnLimiter BotSpawnLimiter__BackingField;

    [Token(Token = "0x40091A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private BotsSmokesVisionSystem BotSmokesVisionSystem__BackingField;

    [Token(Token = "0x40091A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly Stopwatch _updateMeasureSw;

    [Token(Token = "0x170017E2")]
    public static WildSpawnType[] AllTypes
    {
        [Token(Token = "0x6009BD3")]
        [Address(RVA = "0x254E360", Offset = "0x254CD60", VA = "0x18254E360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BD3 token=0x6009BD3 RVA=0x254E360"); }
    }

    [Token(Token = "0x170017E3")]
    public bool CanSpawn
    {
        [Token(Token = "0x6009BD4")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x06009BD4 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._canSpawn;
        }
    }

    [Token(Token = "0x170017E4")]
    public AITaskManager AiTaskManager
    {
        [Token(Token = "0x6009BD5")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009BD5 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AiTaskManager__BackingField;
        }
        [Token(Token = "0x6009BD6")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BD6 token=0x6009BD6 RVA=0x72C160"); }
    }

    [Token(Token = "0x170017E5")]
    public BotsEventsController EventsController
    {
        [Token(Token = "0x6009BD9")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009BD9 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EventsController__BackingField;
        }
        [Token(Token = "0x6009BDA")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BDA token=0x6009BDA RVA=0x7226F0"); }
    }

    [Token(Token = "0x170017E6")]
    public IBotGame BotGame
    {
        [Token(Token = "0x6009BDB")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009BDB nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotGame__BackingField;
        }
        [Token(Token = "0x6009BDC")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BDC token=0x6009BDC RVA=0x722840"); }
    }

    [Token(Token = "0x170017E7")]
    public AICoversData CoversData
    {
        [Token(Token = "0x6009BDD")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06009BDD nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._coversData;
        }
    }

    [Token(Token = "0x170017E8")]
    public GameDateTime GameDateTime
    {
        [Token(Token = "0x6009BDE")]
        [Address(RVA = "0x254E7B0", Offset = "0x254D1B0", VA = "0x18254E7B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BDE token=0x6009BDE RVA=0x254E7B0"); }
    }

    [Token(Token = "0x170017E9")]
    public bool IsEnable
    {
        [Token(Token = "0x6009BDF")]
        [Address(RVA = "0x8BC6D0", Offset = "0x8BB0D0", VA = "0x1808BC6D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BDF token=0x6009BDF RVA=0x8BC6D0"); }
    }

    [Token(Token = "0x170017EA")]
    public int AliveAndLoadingBotsCount
    {
        [Token(Token = "0x6009BE0")]
        [Address(RVA = "0x254E800", Offset = "0x254D200", VA = "0x18254E800")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BE0 token=0x6009BE0 RVA=0x254E800"); }
    }

    [Token(Token = "0x170017EB")]
    public int AliveLoadingDelayedBotsCount
    {
        [Token(Token = "0x6009BE1")]
        [Address(RVA = "0x254E860", Offset = "0x254D260", VA = "0x18254E860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BE1 token=0x6009BE1 RVA=0x254E860"); }
    }

    [Token(Token = "0x170017EC")]
    public BotSpawner BotSpawner
    {
        [Token(Token = "0x6009BE2")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06009BE2 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._botSpawner;
        }
    }

    [Token(Token = "0x170017ED")]
    public IPlayersCollection Players
    {
        [Token(Token = "0x6009BE3")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009BE3 nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Players__BackingField;
        }
        [Token(Token = "0x6009BE4")]
        [Address(RVA = "0x722C40", Offset = "0x721640", VA = "0x180722C40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BE4 token=0x6009BE4 RVA=0x722C40"); }
    }

    [Token(Token = "0x170017EE")]
    public BotsPlantedMinesController PlantedMines
    {
        [Token(Token = "0x6009BE5")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009BE5 nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlantedMines__BackingField;
        }
        [Token(Token = "0x6009BE6")]
        [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BE6 token=0x6009BE6 RVA=0x722CB0"); }
    }

    [Token(Token = "0x170017EF")]
    public BotTradersServices BotTradersServices
    {
        [Token(Token = "0x6009BE7")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        get
        {
            // Reimplemented token=0x06009BE7 nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._botTradersServices;
        }
    }

    [Token(Token = "0x170017F0")]
    public BotSpawnLimiter BotSpawnLimiter
    {
        [Token(Token = "0x6009BE8")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009BE8 nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotSpawnLimiter__BackingField;
        }
        [Token(Token = "0x6009BE9")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BE9 token=0x6009BE9 RVA=0x722D80"); }
    }

    [Token(Token = "0x170017F1")]
    public BotsSmokesVisionSystem BotSmokesVisionSystem
    {
        [Token(Token = "0x6009BEA")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009BEA nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotSmokesVisionSystem__BackingField;
        }
        [Token(Token = "0x6009BEB")]
        [Address(RVA = "0x722DF0", Offset = "0x7217F0", VA = "0x180722DF0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BEB token=0x6009BEB RVA=0x722DF0"); }
    }

    [Token(Token = "0x170017F2")]
    public bool IsPvE
    {
        [Token(Token = "0x6009BEC")]
        [Address(RVA = "0x254E920", Offset = "0x254D320", VA = "0x18254E920")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BEC token=0x6009BEC RVA=0x254E920"); }
    }

    [Token(Token = "0x140001A2")]
    public event Action<BotSpawner> OnSpawnerSetted
    {
        [Token(Token = "0x6009BD7")]
        [Address(RVA = "0x254E590", Offset = "0x254CF90", VA = "0x18254E590")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BD7 token=0x6009BD7 RVA=0x254E590"); }
        [Token(Token = "0x6009BD8")]
        [Address(RVA = "0x254E6A0", Offset = "0x254D0A0", VA = "0x18254E6A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BD8 token=0x6009BD8 RVA=0x254E6A0"); }
    }

    [Token(Token = "0x6009BED")]
    [Address(RVA = "0x254E9C0", Offset = "0x254D3C0", VA = "0x18254E9C0")]
    public BotsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BED token=0x6009BED RVA=0x254E9C0");
    }

    [Token(Token = "0x6009BEE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void CheckNavMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BEE token=0x6009BEE RVA=0x6C2000");
    }

    [Token(Token = "0x6009BEF")]
    [Address(RVA = "0x254F100", Offset = "0x254DB00", VA = "0x18254F100")]
    public void Init(
        IBotGame botGame,
        IBotCreator botCreator,
        BotZone[] botZones,
        ISpawnSystem spawnSystem,
        BotLocationModifier botLocationModifier,
        bool botEnable,
        bool freeForAll,
        bool enableWaveControl,
        bool online,
        bool haveSectants,
        [NotNull] IPlayersCollection players,
        string openZones,
        LocationSettings.Location.BotLocationEvents events
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BEF token=0x6009BEF RVA=0x254F100");
    }

    [Token(Token = "0x6009BF0")]
    [Address(RVA = "0x25517A0", Offset = "0x25501A0", VA = "0x1825517A0")]
    private static void SpatialControllerActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BF0 token=0x6009BF0 RVA=0x25517A0");
    }

    [Token(Token = "0x6009BF1")]
    [Address(RVA = "0x174B3B0", Offset = "0x1749DB0", VA = "0x18174B3B0")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BF1 token=0x6009BF1 RVA=0x174B3B0");
    }

    [Token(Token = "0x6009BF2")]
    [Address(RVA = "0x25519D0", Offset = "0x25503D0", VA = "0x1825519D0")]
    public void DebugSpawnErrorCase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BF2 token=0x6009BF2 RVA=0x25519D0");
    }

    [Token(Token = "0x6009BF3")]
    [Address(RVA = "0x2551AA0", Offset = "0x25504A0", VA = "0x182551AA0")]
    private void UpdateByUnity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BF3 token=0x6009BF3 RVA=0x2551AA0");
    }

    [Token(Token = "0x6009BF4")]
    [Address(RVA = "0x1B96B50", Offset = "0x1B95550", VA = "0x181B96B50")]
    private static void MeasureUpdateStep(string stepName, Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BF4 token=0x6009BF4 RVA=0x1B96B50");
    }

    [Token(Token = "0x6009BF5")]
    [Address(RVA = "0x2551D60", Offset = "0x2550760", VA = "0x182551D60")]
    public BotZoneGroupsDictionary Groups()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BF5 token=0x6009BF5 RVA=0x2551D60");
    }

    [Token(Token = "0x6009BF6")]
    [Address(RVA = "0x2551D80", Offset = "0x2550780", VA = "0x182551D80")]
    private Dictionary<PatrolPoint, BotZone> CachedPatrolsZones(BotZone[] zones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BF6 token=0x6009BF6 RVA=0x2551D80");
    }

    [Token(Token = "0x6009BF7")]
    [Address(RVA = "0x2552040", Offset = "0x2550A40", VA = "0x182552040")]
    private void AIPlacesInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BF7 token=0x6009BF7 RVA=0x2552040");
    }

    [Token(Token = "0x6009BF8")]
    [Address(RVA = "0x25522A0", Offset = "0x2550CA0", VA = "0x1825522A0")]
    private void OnGrenadeExplosive(
        Vector3 explosionPosition,
        int playerRaidIDWhoThrew,
        bool isSmoke,
        float smokeRadius,
        float smokeLifeTime,
        int throwableId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BF8 token=0x6009BF8 RVA=0x25522A0");
    }

    [Token(Token = "0x6009BF9")]
    [Address(RVA = "0x2552990", Offset = "0x2551390", VA = "0x182552990")]
    private void OnRocketExplosive(Vector3 explosionPosition, int playerRaidIDWhoThrew)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BF9 token=0x6009BF9 RVA=0x2552990");
    }

    [Token(Token = "0x6009BFA")]
    [Address(RVA = "0x2552BB0", Offset = "0x25515B0", VA = "0x182552BB0")]
    private void OnGrenadeThrow(Grenade grenade, Vector3 position, Vector3 force, float mass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BFA token=0x6009BFA RVA=0x2552BB0");
    }

    [Token(Token = "0x6009BFB")]
    [Address(RVA = "0x2552FA0", Offset = "0x25519A0", VA = "0x182552FA0")]
    private void ApplyFriendlyUsecs(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BFB token=0x6009BFB RVA=0x2552FA0");
    }

    [Token(Token = "0x6009BFC")]
    [Address(RVA = "0x2552FD0", Offset = "0x25519D0", VA = "0x182552FD0")]
    private void ApplyFriendlyZryachiy(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BFC token=0x6009BFC RVA=0x2552FD0");
    }

    [Token(Token = "0x6009BFD")]
    [Address(RVA = "0x25530E0", Offset = "0x2551AE0", VA = "0x1825530E0")]
    private void ApplyBTRSupport(List<Player> passengers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BFD token=0x6009BFD RVA=0x25530E0");
    }

    [Token(Token = "0x6009BFE")]
    [Address(RVA = "0x2553110", Offset = "0x2551B10", VA = "0x182553110")]
    private void StopBTRSupport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BFE token=0x6009BFE RVA=0x2553110");
    }

    [Token(Token = "0x6009BFF")]
    [Address(RVA = "0x2553190", Offset = "0x2551B90", VA = "0x182553190")]
    private void InterruptBTRSupportByBetrayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009BFF token=0x6009BFF RVA=0x2553190");
    }

    [Token(Token = "0x6009C00")]
    [Address(RVA = "0x25531C0", Offset = "0x2551BC0", VA = "0x1825531C0", Slot = "7")]
    private Vector3? EFT_002EGame_002ESpawning_002EIBotZoneCollection_002EGetBossPosition(BotZone zone, Vector3? closestBossPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C00 token=0x6009C00 RVA=0x25531C0");
    }

    [Token(Token = "0x6009C01")]
    [Address(RVA = "0x25534C0", Offset = "0x2551EC0", VA = "0x1825534C0", Slot = "5")]
    private ISpawnPoint[] EFT_002EGame_002ESpawning_002EIBotZoneCollection_002EZoneSpawnPoints(string zoneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C01 token=0x6009C01 RVA=0x25534C0");
    }

    [Token(Token = "0x6009C02")]
    [Address(RVA = "0x2553630", Offset = "0x2552030", VA = "0x182553630", Slot = "4")]
    private IEnumerable<string> EFT_002EGame_002ESpawning_002EIBotZoneCollection_002EZoneNames(bool canBeSnipe)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C02 token=0x6009C02 RVA=0x2553630");
    }

    [Token(Token = "0x6009C03")]
    [Address(RVA = "0x2553870", Offset = "0x2552270", VA = "0x182553870", Slot = "6")]
    private ISpawnPoint[] EFT_002EGame_002ESpawning_002EIBotZoneCollection_002EAllZonesSpawnPoints(bool canBeSnipe)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C03 token=0x6009C03 RVA=0x2553870");
    }

    [Token(Token = "0x6009C04")]
    [Address(RVA = "0x2553A90", Offset = "0x2552490", VA = "0x182553A90")]
    [AsyncStateMachine(typeof(_003CActivateBotsByWave_003Ed__94))]
    public Task ActivateBotsByWave(SpawnWave wave)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C04 token=0x6009C04 RVA=0x2553A90");
    }

    [Token(Token = "0x6009C05")]
    [Address(RVA = "0x2553C90", Offset = "0x2552690", VA = "0x182553C90")]
    public void ActivateBotsByWave(BossLocationSpawn wave)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C05 token=0x6009C05 RVA=0x2553C90");
    }

    [Token(Token = "0x6009C06")]
    [Address(RVA = "0x2554050", Offset = "0x2552A50", VA = "0x182554050")]
    public void ActivateBotsWithoutWave(int count, IGetProfileData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C06 token=0x6009C06 RVA=0x2554050");
    }

    [Token(Token = "0x6009C07")]
    [Address(RVA = "0x2554140", Offset = "0x2552B40", VA = "0x182554140")]
    private void OnKill(IPlayer killer, IPlayer target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C07 token=0x6009C07 RVA=0x2554140");
    }

    [Token(Token = "0x6009C08")]
    [Address(RVA = "0x2554E20", Offset = "0x2553820", VA = "0x182554E20")]
    private void OnBeingHit(DamageInfo damageInfo, Player target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C08 token=0x6009C08 RVA=0x2554E20");
    }

    [Token(Token = "0x6009C09")]
    [Address(RVA = "0x2555190", Offset = "0x2553B90", VA = "0x182555190")]
    public void AddEnemyToAllGroupsInBotZone(IPlayer aggressor, IPlayer groupOwner, IPlayer target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C09 token=0x6009C09 RVA=0x2555190");
    }

    [Token(Token = "0x6009C0A")]
    [Address(RVA = "0x2555930", Offset = "0x2554330", VA = "0x182555930")]
    public BotZone GetClosestZone(Vector3 position, out float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C0A token=0x6009C0A RVA=0x2555930");
    }

    [Token(Token = "0x6009C0B")]
    [Address(RVA = "0x2555980", Offset = "0x2554380", VA = "0x182555980")]
    public void StopGettingInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C0B token=0x6009C0B RVA=0x2555980");
    }

    [Token(Token = "0x6009C0C")]
    [Address(RVA = "0x2556230", Offset = "0x2554C30", VA = "0x182556230")]
    public void DestroyInfo(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C0C token=0x6009C0C RVA=0x2556230");
    }

    [Token(Token = "0x6009C0D")]
    [Address(RVA = "0x25562B0", Offset = "0x2554CB0", VA = "0x1825562B0")]
    public void AddActivePLayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C0D token=0x6009C0D RVA=0x25562B0");
    }

    [Token(Token = "0x6009C0E")]
    [Address(RVA = "0x25562D0", Offset = "0x2554CD0", VA = "0x1825562D0")]
    [CanBeNull]
    public BotOwner ClosestBotToPoint(Vector3 p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C0E token=0x6009C0E RVA=0x25562D0");
    }

    [Token(Token = "0x6009C0F")]
    [Address(RVA = "0x2556310", Offset = "0x2554D10", VA = "0x182556310")]
    public void SetSettings(int maxCount, BotPreset[] botPresets, BotWeaponScattering[] botScatterings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C0F token=0x6009C0F RVA=0x2556310");
    }

    [Token(Token = "0x6009C10")]
    [Address(RVA = "0x25565D0", Offset = "0x2554FD0", VA = "0x1825565D0")]
    public static BotsController FindBotControllerEditorOnly()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C10 token=0x6009C10 RVA=0x25565D0");
    }

    [Token(Token = "0x6009C11")]
    [Address(RVA = "0x2556660", Offset = "0x2555060", VA = "0x182556660")]
    public bool DebugUpdateSettingsToAllBots()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C11 token=0x6009C11 RVA=0x2556660");
    }

    [Token(Token = "0x6009C12")]
    [Address(RVA = "0x2556A30", Offset = "0x2555430", VA = "0x182556A30")]
    public bool DebugChangeParameter(string cls, string prm, object val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C12 token=0x6009C12 RVA=0x2556A30");
    }

    [Token(Token = "0x6009C13")]
    [Address(RVA = "0x2556D10", Offset = "0x2555710", VA = "0x182556D10")]
    public void SpawnBossDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C13 token=0x6009C13 RVA=0x2556D10");
    }

    [Token(Token = "0x6009C14")]
    [Address(RVA = "0x2556E00", Offset = "0x2555800", VA = "0x182556E00")]
    public void ResetGameDateTime(int hour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C14 token=0x6009C14 RVA=0x2556E00");
    }

    [Token(Token = "0x6009C15")]
    [Address(RVA = "0x2557160", Offset = "0x2555B60", VA = "0x182557160")]
    public List<Player> GetAllBossPlayers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C15 token=0x6009C15 RVA=0x2557160");
    }

    [Token(Token = "0x6009C16")]
    [Address(RVA = "0x2557180", Offset = "0x2555B80", VA = "0x182557180")]
    public void BotDied(BotOwner botOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C16 token=0x6009C16 RVA=0x2557180");
    }

    [Token(Token = "0x6009C17")]
    [Address(RVA = "0x25571A0", Offset = "0x2555BA0", VA = "0x1825571A0")]
    public void DebugSpawnServerAnyway()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C17 token=0x6009C17 RVA=0x25571A0");
    }

    [Token(Token = "0x6009C18")]
    [Address(RVA = "0x2557360", Offset = "0x2555D60", VA = "0x182557360")]
    public void SetAllPlayersPursuitDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C18 token=0x6009C18 RVA=0x2557360");
    }

    [Token(Token = "0x6009C19")]
    [Address(RVA = "0x2557380", Offset = "0x2555D80", VA = "0x182557380")]
    public void DebugLogsAboultRemoveEnemies()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C19 token=0x6009C19 RVA=0x2557380");
    }

    [Token(Token = "0x6009C1A")]
    [Address(RVA = "0x25573A0", Offset = "0x2555DA0", VA = "0x1825573A0")]
    public string FullBotsCountInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C1A token=0x6009C1A RVA=0x25573A0");
    }

    [Token(Token = "0x6009C1B")]
    [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
    public BotSpawner GetSpawner()
    {
        // Reimplemented token=0x06009C1B nativeRVA=0x7246A0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._botSpawner;
    }

    [Token(Token = "0x6009C1C")]
    [Address(RVA = "0x25574F0", Offset = "0x2555EF0", VA = "0x1825574F0")]
    public void DevelopmentTeleportBot(Vector3 requestedPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C1C token=0x6009C1C RVA=0x25574F0");
    }

    [Token(Token = "0x6009C1D")]
    [Address(RVA = "0x2557F90", Offset = "0x2556990", VA = "0x182557F90")]
    public void DevelopmentTeleportBot(BotOwner ownerToMove, Vector3 requestedPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C1D token=0x6009C1D RVA=0x2557F90");
    }

    [Token(Token = "0x6009C1E")]
    [Address(RVA = "0x2558190", Offset = "0x2556B90", VA = "0x182558190")]
    static BotsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C1E token=0x6009C1E RVA=0x2558190");
    }
}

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

[Token(Token = "0x20005BE")]
public class BotsGroup : IBotsGroup
{
    [Token(Token = "0x20005BF")]
    public enum BotCurrentTactic
    {
        [Token(Token = "0x4001F60")]
        Attack,

        [Token(Token = "0x4001F61")]
        Ambush,

        [Token(Token = "0x4001F62")]
        Protect,
    }

    [Serializable]
    [Token(Token = "0x20005C0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001F63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001F64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<IPlayer, BotGroupEnemyInfo>, bool> _003C_003E9__121_0;

        [Token(Token = "0x4001F65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<IPlayer, BotGroupEnemyInfo>, float> _003C_003E9__121_1;

        [Token(Token = "0x4001F66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<EnemyInfo, float> _003C_003E9__185_0;

        [Token(Token = "0x4001F67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Predicate<PlaceForCheck> _003C_003E9__187_0;

        [Token(Token = "0x4001F68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<KeyValuePair<IPlayer, BotGroupEnemyInfo>, bool> _003C_003E9__190_0;

        [Token(Token = "0x4001F69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<KeyValuePair<IPlayer, BotGroupEnemyInfo>, BotGroupEnemyInfo> _003C_003E9__190_1;

        [Token(Token = "0x4001F6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<BotOwner, float> _003C_003E9__192_0;

        [Token(Token = "0x6002B25")]
        [Address(RVA = "0x1B43110", Offset = "0x1B41B10", VA = "0x181B43110")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B25 token=0x6002B25 RVA=0x1B43110");
        }

        [Token(Token = "0x6002B26")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B26 token=0x6002B26 RVA=0x6C2000");
        }

        [Token(Token = "0x6002B27")]
        [Address(RVA = "0x1B431B0", Offset = "0x1B41BB0", VA = "0x181B431B0")]
        internal bool _003Cget_EnemiesPower_003Eb__121_0(KeyValuePair<IPlayer, BotGroupEnemyInfo> player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B27 token=0x6002B27 RVA=0x1B431B0");
        }

        [Token(Token = "0x6002B28")]
        [Address(RVA = "0x1B43200", Offset = "0x1B41C00", VA = "0x181B43200")]
        internal float _003Cget_EnemiesPower_003Eb__121_1(KeyValuePair<IPlayer, BotGroupEnemyInfo> player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B28 token=0x6002B28 RVA=0x1B43200");
        }

        [Token(Token = "0x6002B29")]
        [Address(RVA = "0x1B43290", Offset = "0x1B41C90", VA = "0x181B43290")]
        internal float _003CCheckWhoCanSearch_003Eb__185_0(EnemyInfo info)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B29 token=0x6002B29 RVA=0x1B43290");
        }

        [Token(Token = "0x6002B2A")]
        [Address(RVA = "0x1B43350", Offset = "0x1B41D50", VA = "0x181B43350")]
        internal bool _003CCheckPointsToLifeTime_003Eb__187_0(PlaceForCheck placeForCheck)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B2A token=0x6002B2A RVA=0x1B43350");
        }

        [Token(Token = "0x6002B2B")]
        [Address(RVA = "0x1B433C0", Offset = "0x1B41DC0", VA = "0x181B433C0")]
        internal bool _003CGetLastSeenPositions_003Eb__190_0(KeyValuePair<IPlayer, BotGroupEnemyInfo> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B2B token=0x6002B2B RVA=0x1B433C0");
        }

        [Token(Token = "0x6002B2C")]
        [Address(RVA = "0x1B43480", Offset = "0x1B41E80", VA = "0x181B43480")]
        internal BotGroupEnemyInfo _003CGetLastSeenPositions_003Eb__190_1(KeyValuePair<IPlayer, BotGroupEnemyInfo> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B2C token=0x6002B2C RVA=0x1B43480");
        }

        [Token(Token = "0x6002B2D")]
        [Address(RVA = "0x1B434C0", Offset = "0x1B41EC0", VA = "0x181B434C0")]
        internal float _003CMakeStrategyDecision_003Eb__192_0(BotOwner x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B2D token=0x6002B2D RVA=0x1B434C0");
        }
    }

    [Token(Token = "0x20005C1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass158_0
    {
        [Token(Token = "0x4001F6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotsGroup _003C_003E4__this;

        [Token(Token = "0x4001F6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public AISmokeGrenadePlace place;

        [Token(Token = "0x6002B2E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass158_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B2E token=0x6002B2E RVA=0x6C2000");
        }

        [Token(Token = "0x6002B2F")]
        [Address(RVA = "0x1B434F0", Offset = "0x1B41EF0", VA = "0x181B434F0")]
        internal void _003CAddSmokePlace_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B2F token=0x6002B2F RVA=0x1B434F0");
        }
    }

    [Token(Token = "0x20005C2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass191_0
    {
        [Token(Token = "0x4001F6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public PlaceForCheck place;

        [Token(Token = "0x6002B30")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass191_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B30 token=0x6002B30 RVA=0x6C2000");
        }

        [Token(Token = "0x6002B31")]
        [Address(RVA = "0x1B43550", Offset = "0x1B41F50", VA = "0x181B43550")]
        internal bool _003CPointReached_003Eb__0(PlaceForCheck check)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B31 token=0x6002B31 RVA=0x1B43550");
        }
    }

    [Token(Token = "0x4001F32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly IBotGame _botGame;

    [Token(Token = "0x4001F33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly BotGroupHostility BotGroupHostility__BackingField;

    [Token(Token = "0x4001F34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public EPlayerSide Side;

    [Token(Token = "0x4001F35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private bool Locked__BackingField;

    [Token(Token = "0x4001F36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public BotGroupCurrentEnemies CurrentEnemies;

    [Token(Token = "0x4001F37")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly List<BotOwner> _members;

    [Token(Token = "0x4001F38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly List<AISmokeGrenadePlace> _grenadeSmokePlaces;

    [Token(Token = "0x4001F39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private float _nextGetGoalTime;

    [Token(Token = "0x4001F3A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private float _nextCheckDestination;

    [Token(Token = "0x4001F3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private int _requestsMember;

    [Token(Token = "0x4001F3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly BotGroupDangerAreas GroupDangerAreas;

    [Token(Token = "0x4001F3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly WildSpawnType _defWildSpawnType;

    [Token(Token = "0x4001F3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly BotGlobalsMindSettings _initialBotMindSettings;

    [Token(Token = "0x4001F3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly List<string> _enemyPlayerGroups;

    [Token(Token = "0x4001F40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private BotOwner _initialBot;

    [Token(Token = "0x4001F41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private OnReportEnemyDelegate m_OnReportEnemy;

    [Token(Token = "0x4001F42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action<BotOwner> m_OnBossSetted;

    [Token(Token = "0x4001F43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Action<BotOwner> m_OnMemberRemove;

    [Token(Token = "0x4001F44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private readonly WildSpawnType InitialBotType__BackingField;

    [Token(Token = "0x4001F45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    [CompilerGenerated]
    private readonly BotDifficulty InitialBotDifficulty__BackingField;

    [Token(Token = "0x4001F46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private readonly BotSettingsComponents InitialFileSettings__BackingField;

    [Token(Token = "0x4001F47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private BossGroup BossGroup__BackingField;

    [Token(Token = "0x4001F48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private float EnemyLastSeenTimeSence__BackingField;

    [Token(Token = "0x4001F49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    [CompilerGenerated]
    private float EnemyLastSeenTimeReal__BackingField;

    [Token(Token = "0x4001F4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private readonly BotsGroupMarkOfUnknown GroupMarkOfUnknown__BackingField;

    [Token(Token = "0x4001F4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private readonly BotsGroupGrenade GroupGrenade__BackingField;

    [Token(Token = "0x4001F4C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private readonly BotsGroupLaying GroupLaying__BackingField;

    [Token(Token = "0x4001F4D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private readonly BotGroupTalk GroupTalk__BackingField;

    [Token(Token = "0x4001F4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private Vector3 EnemyLastSeenPositionReal__BackingField;

    [Token(Token = "0x4001F4F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xDC")]
    [CompilerGenerated]
    private Vector3 EnemyLastSeenPositionSence__BackingField;

    [Token(Token = "0x4001F50")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private readonly LastSoundsController LastSoundsController__BackingField;

    [Token(Token = "0x4001F51")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private readonly CoverPointMaster CoverPointMaster__BackingField;

    [Token(Token = "0x4001F52")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private readonly IBotZone BotZone__BackingField;

    [Token(Token = "0x4001F53")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private readonly DeadBodiesController DeadBodiesController__BackingField;

    [Token(Token = "0x4001F54")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private BotGroupWarnData BotGroupWarnData__BackingField;

    [Token(Token = "0x4001F55")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private readonly string Name__BackingField;

    [Token(Token = "0x4001F56")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private readonly int Id__BackingField;

    [Token(Token = "0x4001F57")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x11C")]
    [CompilerGenerated]
    private bool IsLastPositionOld__BackingField;

    [Token(Token = "0x4001F58")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private readonly BotGroupRequestController RequestsController__BackingField;

    [Token(Token = "0x4001F59")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private int HaveMaxMembers__BackingField;

    [Token(Token = "0x4001F5A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private readonly List<PlaceForCheck> PlacesForCheck__BackingField;

    [Token(Token = "0x4001F5B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private bool AnyBodyShootImmediately__BackingField;

    [Token(Token = "0x4001F5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x13C")]
    [CompilerGenerated]
    private int TargetMembersCount__BackingField;

    [Token(Token = "0x4001F5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private bool IsFull__BackingField;

    [Token(Token = "0x4001F5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static int _groupsIds;

    [Token(Token = "0x17000697")]
    public IBotGame BotGame
    {
        [Token(Token = "0x6002AB1")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "6")]
        get
        {
            // Reimplemented token=0x06002AB1 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._botGame;
        }
    }

    [Token(Token = "0x17000698")]
    public BotGroupHostility BotGroupHostility
    {
        [Token(Token = "0x6002AB2")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002AB2 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotGroupHostility__BackingField;
        }
    }

    [Token(Token = "0x17000699")]
    public IReadOnlyDictionary<IPlayer, BotGroupEnemyInfo> Enemies
    {
        [Token(Token = "0x6002AB3")]
        [Address(RVA = "0x105A580", Offset = "0x1058F80", VA = "0x18105A580")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AB3 token=0x6002AB3 RVA=0x105A580"); }
    }

    [Token(Token = "0x1700069A")]
    public IReadOnlyDictionary<IPlayer, BotGroupEnemyInfo> Warns
    {
        [Token(Token = "0x6002AB4")]
        [Address(RVA = "0x1B39C40", Offset = "0x1B38640", VA = "0x181B39C40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AB4 token=0x6002AB4 RVA=0x1B39C40"); }
    }

    [Token(Token = "0x1700069B")]
    public IReadOnlyDictionary<IPlayer, BotGroupEnemyInfo> Neutrals
    {
        [Token(Token = "0x6002AB5")]
        [Address(RVA = "0xF89080", Offset = "0xF87A80", VA = "0x180F89080")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AB5 token=0x6002AB5 RVA=0xF89080"); }
    }

    [Token(Token = "0x1700069C")]
    public IReadOnlyDictionary<IPlayer, BotGroupEnemyInfo> Allies
    {
        [Token(Token = "0x6002AB6")]
        [Address(RVA = "0x1B39C60", Offset = "0x1B38660", VA = "0x181B39C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AB6 token=0x6002AB6 RVA=0x1B39C60"); }
    }

    [Token(Token = "0x1700069D")]
    public bool Locked
    {
        [Token(Token = "0x6002AB7")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002AB7 nativeRVA=0x6C3560.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Locked__BackingField;
        }
        [Token(Token = "0x6002AB8")]
        [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002AB8 nativeRVA=0x6C3570.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Locked__BackingField = value;
        }
    }

    [Token(Token = "0x1700069E")]
    public BotGlobalsMindSettings InitialBotMindSettings
    {
        [Token(Token = "0x6002AB9")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06002AB9 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._initialBotMindSettings;
        }
    }

    [Token(Token = "0x1700069F")]
    public WildSpawnType InitialBotType
    {
        [Token(Token = "0x6002AC0")]
        [Address(RVA = "0x85C030", Offset = "0x85AA30", VA = "0x18085C030", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002AC0 nativeRVA=0x85C030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InitialBotType__BackingField;
        }
    }

    [Token(Token = "0x170006A0")]
    public BotDifficulty InitialBotDifficulty
    {
        [Token(Token = "0x6002AC1")]
        [Address(RVA = "0x13E9B80", Offset = "0x13E8580", VA = "0x1813E9B80", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002AC1 nativeRVA=0x13E9B80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InitialBotDifficulty__BackingField;
        }
    }

    [Token(Token = "0x170006A1")]
    public HashSet<WildSpawnType> WarnBotTypes
    {
        [Token(Token = "0x6002AC2")]
        [Address(RVA = "0x1B3A2E0", Offset = "0x1B38CE0", VA = "0x181B3A2E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AC2 token=0x6002AC2 RVA=0x1B3A2E0"); }
    }

    [Token(Token = "0x170006A2")]
    public BotSettingsComponents InitialFileSettings
    {
        [Token(Token = "0x6002AC3")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002AC3 nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InitialFileSettings__BackingField;
        }
    }

    [Token(Token = "0x170006A3")]
    public BossGroup BossGroup
    {
        [Token(Token = "0x6002AC4")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002AC4 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BossGroup__BackingField;
        }
        [Token(Token = "0x6002AC5")]
        [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AC5 token=0x6002AC5 RVA=0x722B00"); }
    }

    [Token(Token = "0x170006A4")]
    public int DangerAreasCount
    {
        [Token(Token = "0x6002AC6")]
        [Address(RVA = "0x1B3A310", Offset = "0x1B38D10", VA = "0x181B3A310")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AC6 token=0x6002AC6 RVA=0x1B3A310"); }
    }

    [Token(Token = "0x170006A5")]
    public int AssaultGroupsCount
    {
        [Token(Token = "0x6002AC7")]
        [Address(RVA = "0x1B3A370", Offset = "0x1B38D70", VA = "0x181B3A370")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AC7 token=0x6002AC7 RVA=0x1B3A370"); }
    }

    [Token(Token = "0x170006A6")]
    public float EnemyLastSeenTimeSence
    {
        [Token(Token = "0x6002AC8")]
        [Address(RVA = "0x72C2D0", Offset = "0x72ACD0", VA = "0x18072C2D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002AC8 nativeRVA=0x72C2D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemyLastSeenTimeSence__BackingField;
        }
        [Token(Token = "0x6002AC9")]
        [Address(RVA = "0x72C2E0", Offset = "0x72ACE0", VA = "0x18072C2E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002AC9 nativeRVA=0x72C2E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EnemyLastSeenTimeSence__BackingField = value;
        }
    }

    [Token(Token = "0x170006A7")]
    public float EnemyLastSeenTimeReal
    {
        [Token(Token = "0x6002ACA")]
        [Address(RVA = "0x71BCE0", Offset = "0x71A6E0", VA = "0x18071BCE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002ACA nativeRVA=0x71BCE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemyLastSeenTimeReal__BackingField;
        }
        [Token(Token = "0x6002ACB")]
        [Address(RVA = "0x72C2F0", Offset = "0x72ACF0", VA = "0x18072C2F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002ACB nativeRVA=0x72C2F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EnemyLastSeenTimeReal__BackingField = value;
        }
    }

    [Token(Token = "0x170006A8")]
    public BotsGroupMarkOfUnknown GroupMarkOfUnknown
    {
        [Token(Token = "0x6002ACC")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002ACC nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GroupMarkOfUnknown__BackingField;
        }
    }

    [Token(Token = "0x170006A9")]
    public BotsGroupGrenade GroupGrenade
    {
        [Token(Token = "0x6002ACD")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002ACD nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GroupGrenade__BackingField;
        }
    }

    [Token(Token = "0x170006AA")]
    public BotsGroupLaying GroupLaying
    {
        [Token(Token = "0x6002ACE")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002ACE nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GroupLaying__BackingField;
        }
    }

    [Token(Token = "0x170006AB")]
    public BotGroupTalk GroupTalk
    {
        [Token(Token = "0x6002ACF")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002ACF nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GroupTalk__BackingField;
        }
    }

    [Token(Token = "0x170006AC")]
    public Vector3 EnemyLastSeenPositionReal
    {
        [Token(Token = "0x6002AD0")]
        [Address(RVA = "0xFCDAB0", Offset = "0xFCC4B0", VA = "0x180FCDAB0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AD0 token=0x6002AD0 RVA=0xFCDAB0"); }
        [Token(Token = "0x6002AD1")]
        [Address(RVA = "0x1B3A3C0", Offset = "0x1B38DC0", VA = "0x181B3A3C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AD1 token=0x6002AD1 RVA=0x1B3A3C0"); }
    }

    [Token(Token = "0x170006AD")]
    public Vector3 EnemyLastSeenPositionSence
    {
        [Token(Token = "0x6002AD2")]
        [Address(RVA = "0x1B3A3E0", Offset = "0x1B38DE0", VA = "0x181B3A3E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AD2 token=0x6002AD2 RVA=0x1B3A3E0"); }
        [Token(Token = "0x6002AD3")]
        [Address(RVA = "0x1B3A400", Offset = "0x1B38E00", VA = "0x181B3A400")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AD3 token=0x6002AD3 RVA=0x1B3A400"); }
    }

    [Token(Token = "0x170006AE")]
    public LastSoundsController LastSoundsController
    {
        [Token(Token = "0x6002AD4")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002AD4 nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastSoundsController__BackingField;
        }
    }

    [Token(Token = "0x170006AF")]
    public CoverPointMaster CoverPointMaster
    {
        [Token(Token = "0x6002AD5")]
        [Address(RVA = "0x722F30", Offset = "0x721930", VA = "0x180722F30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002AD5 nativeRVA=0x722F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CoverPointMaster__BackingField;
        }
    }

    [Token(Token = "0x170006B0")]
    public IBotZone BotZone
    {
        [Token(Token = "0x6002AD6")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002AD6 nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotZone__BackingField;
        }
    }

    [Token(Token = "0x170006B1")]
    public DeadBodiesController DeadBodiesController
    {
        [Token(Token = "0x6002AD7")]
        [Address(RVA = "0x723010", Offset = "0x721A10", VA = "0x180723010")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002AD7 nativeRVA=0x723010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DeadBodiesController__BackingField;
        }
    }

    [Token(Token = "0x170006B2")]
    public BotGroupWarnData BotGroupWarnData
    {
        [Token(Token = "0x6002AD8")]
        [Address(RVA = "0x723080", Offset = "0x721A80", VA = "0x180723080")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002AD8 nativeRVA=0x723080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotGroupWarnData__BackingField;
        }
        [Token(Token = "0x6002AD9")]
        [Address(RVA = "0x723090", Offset = "0x721A90", VA = "0x180723090")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AD9 token=0x6002AD9 RVA=0x723090"); }
    }

    [Token(Token = "0x170006B3")]
    public string Name
    {
        [Token(Token = "0x6002ADA")]
        [Address(RVA = "0x702DA0", Offset = "0x7017A0", VA = "0x180702DA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002ADA nativeRVA=0x702DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Name__BackingField;
        }
    }

    [Token(Token = "0x170006B4")]
    public int Id
    {
        [Token(Token = "0x6002ADB")]
        [Address(RVA = "0x729C70", Offset = "0x728670", VA = "0x180729C70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002ADB nativeRVA=0x729C70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
    }

    [Token(Token = "0x170006B5")]
    public bool IsLastPositionOld
    {
        [Token(Token = "0x6002ADC")]
        [Address(RVA = "0x1B3A420", Offset = "0x1B38E20", VA = "0x181B3A420")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002ADC nativeRVA=0x1B3A420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsLastPositionOld__BackingField;
        }
        [Token(Token = "0x6002ADD")]
        [Address(RVA = "0x1B3A430", Offset = "0x1B38E30", VA = "0x181B3A430")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002ADD nativeRVA=0x1B3A430.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsLastPositionOld__BackingField = value;
        }
    }

    [Token(Token = "0x170006B6")]
    public BotGroupRequestController RequestsController
    {
        [Token(Token = "0x6002ADE")]
        [Address(RVA = "0x7231B0", Offset = "0x721BB0", VA = "0x1807231B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002ADE nativeRVA=0x7231B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RequestsController__BackingField;
        }
    }

    [Token(Token = "0x170006B7")]
    public float GroupPower
    {
        [Token(Token = "0x6002ADF")]
        [Address(RVA = "0x1B3A440", Offset = "0x1B38E40", VA = "0x181B3A440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ADF token=0x6002ADF RVA=0x1B3A440"); }
    }

    [Token(Token = "0x170006B8")]
    private float EnemiesPower
    {
        [Token(Token = "0x6002AE0")]
        [Address(RVA = "0x1B3A690", Offset = "0x1B39090", VA = "0x181B3A690")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AE0 token=0x6002AE0 RVA=0x1B3A690"); }
    }

    [Token(Token = "0x170006B9")]
    public int MembersCount
    {
        [Token(Token = "0x6002AE1")]
        [Address(RVA = "0x1B3A980", Offset = "0x1B39380", VA = "0x181B3A980", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AE1 token=0x6002AE1 RVA=0x1B3A980"); }
    }

    [Token(Token = "0x170006BA")]
    public int HaveMaxMembers
    {
        [Token(Token = "0x6002AE2")]
        [Address(RVA = "0x729CF0", Offset = "0x7286F0", VA = "0x180729CF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002AE2 nativeRVA=0x729CF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveMaxMembers__BackingField;
        }
        [Token(Token = "0x6002AE3")]
        [Address(RVA = "0x729D00", Offset = "0x728700", VA = "0x180729D00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002AE3 nativeRVA=0x729D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveMaxMembers__BackingField = value;
        }
    }

    [Token(Token = "0x170006BB")]
    public int AllyCount
    {
        [Token(Token = "0x6002AE4")]
        [Address(RVA = "0x1B3A9D0", Offset = "0x1B393D0", VA = "0x181B3A9D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AE4 token=0x6002AE4 RVA=0x1B3A9D0"); }
    }

    [Token(Token = "0x170006BC")]
    public List<PlaceForCheck> PlacesForCheck
    {
        [Token(Token = "0x6002AE5")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002AE5 nativeRVA=0x723290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlacesForCheck__BackingField;
        }
    }

    [Token(Token = "0x170006BD")]
    public bool AnyBodyShootImmediately
    {
        [Token(Token = "0x6002AE6")]
        [Address(RVA = "0xD330F0", Offset = "0xD31AF0", VA = "0x180D330F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002AE6 nativeRVA=0xD330F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AnyBodyShootImmediately__BackingField;
        }
        [Token(Token = "0x6002AE7")]
        [Address(RVA = "0xD33100", Offset = "0xD31B00", VA = "0x180D33100")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06002AE7 nativeRVA=0xD33100.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AnyBodyShootImmediately__BackingField = value;
        }
    }

    [Token(Token = "0x170006BE")]
    public int TargetMembersCount
    {
        [Token(Token = "0x6002AE8")]
        [Address(RVA = "0x729D90", Offset = "0x728790", VA = "0x180729D90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002AE8 nativeRVA=0x729D90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TargetMembersCount__BackingField;
        }
        [Token(Token = "0x6002AE9")]
        [Address(RVA = "0x729DA0", Offset = "0x7287A0", VA = "0x180729DA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06002AE9 nativeRVA=0x729DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TargetMembersCount__BackingField = value;
        }
    }

    [Token(Token = "0x170006BF")]
    public bool IsFull
    {
        [Token(Token = "0x6002AEA")]
        [Address(RVA = "0x15EADE0", Offset = "0x15E97E0", VA = "0x1815EADE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002AEA nativeRVA=0x15EADE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsFull__BackingField;
        }
        [Token(Token = "0x6002AEB")]
        [Address(RVA = "0x15EADF0", Offset = "0x15E97F0", VA = "0x1815EADF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002AEB nativeRVA=0x15EADF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsFull__BackingField = value;
        }
    }

    [Token(Token = "0x14000054")]
    public event OnReportEnemyDelegate OnReportEnemy
    {
        [Token(Token = "0x6002ABA")]
        [Address(RVA = "0x1B39C80", Offset = "0x1B38680", VA = "0x181B39C80")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ABA token=0x6002ABA RVA=0x1B39C80"); }
        [Token(Token = "0x6002ABB")]
        [Address(RVA = "0x1B39D70", Offset = "0x1B38770", VA = "0x181B39D70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ABB token=0x6002ABB RVA=0x1B39D70"); }
    }

    [Token(Token = "0x14000055")]
    public event Action<BotOwner> OnBossSetted
    {
        [Token(Token = "0x6002ABC")]
        [Address(RVA = "0x1B39E60", Offset = "0x1B38860", VA = "0x181B39E60")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ABC token=0x6002ABC RVA=0x1B39E60"); }
        [Token(Token = "0x6002ABD")]
        [Address(RVA = "0x1B39F80", Offset = "0x1B38980", VA = "0x181B39F80")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ABD token=0x6002ABD RVA=0x1B39F80"); }
    }

    [Token(Token = "0x14000056")]
    public event Action<BotOwner> OnMemberRemove
    {
        [Token(Token = "0x6002ABE")]
        [Address(RVA = "0x1B3A0A0", Offset = "0x1B38AA0", VA = "0x181B3A0A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ABE token=0x6002ABE RVA=0x1B3A0A0"); }
        [Token(Token = "0x6002ABF")]
        [Address(RVA = "0x1B3A1C0", Offset = "0x1B38BC0", VA = "0x181B3A1C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ABF token=0x6002ABF RVA=0x1B3A1C0"); }
    }

    [Token(Token = "0x6002AEC")]
    [Address(RVA = "0x1B3AA30", Offset = "0x1B39430", VA = "0x181B3AA30")]
    public BotsGroup(BotZone zone, IBotGame botGame, BotOwner initialBot, DeadBodiesController deadBodiesController, bool forBoss)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AEC token=0x6002AEC RVA=0x1B3AA30");
    }

    [Token(Token = "0x6002AED")]
    [Address(RVA = "0x1B3C030", Offset = "0x1B3AA30", VA = "0x181B3C030")]
    public void Lock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AED token=0x6002AED RVA=0x1B3C030");
    }

    [Token(Token = "0x6002AEE")]
    [Address(RVA = "0x1B3C120", Offset = "0x1B3AB20", VA = "0x181B3C120")]
    public bool IsAlly(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AEE token=0x6002AEE RVA=0x1B3C120");
    }

    [Token(Token = "0x6002AEF")]
    [Address(RVA = "0x1B3C190", Offset = "0x1B3AB90", VA = "0x181B3C190")]
    public bool HaveMemberWithRole(WildSpawnType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AEF token=0x6002AEF RVA=0x1B3C190");
    }

    [Token(Token = "0x6002AF0")]
    [Address(RVA = "0x1B3C310", Offset = "0x1B3AD10", VA = "0x181B3C310", Slot = "8")]
    public IBotOwner Member(int i)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AF0 token=0x6002AF0 RVA=0x1B3C310");
    }

    [Token(Token = "0x6002AF1")]
    [Address(RVA = "0x1B3C390", Offset = "0x1B3AD90", VA = "0x181B3C390")]
    public bool Contains(IBotOwner member)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AF1 token=0x6002AF1 RVA=0x1B3C390");
    }

    [Token(Token = "0x6002AF2")]
    [Address(RVA = "0x1B3C3E0", Offset = "0x1B3ADE0", VA = "0x181B3C3E0")]
    public void CalcGoalForBot(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AF2 token=0x6002AF2 RVA=0x1B3C3E0");
    }

    [Token(Token = "0x6002AF3")]
    [Address(RVA = "0x1B3C410", Offset = "0x1B3AE10", VA = "0x181B3C410")]
    [CanBeNull]
    public PlaceForCheck YoungestFastPlace(BotOwner owner, float distRestriction, float timeOld)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AF3 token=0x6002AF3 RVA=0x1B3C410");
    }

    [Token(Token = "0x6002AF4")]
    [Address(RVA = "0x1B3C5C0", Offset = "0x1B3AFC0", VA = "0x181B3C5C0")]
    [CanBeNull]
    public PlaceForCheck YoungestPlace(BotOwner owner, float distRestriction, bool priorityDanger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AF4 token=0x6002AF4 RVA=0x1B3C5C0");
    }

    [Token(Token = "0x6002AF5")]
    [Address(RVA = "0x1B3C7F0", Offset = "0x1B3B1F0", VA = "0x181B3C7F0")]
    public void RemoveMember(BotOwner member)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AF5 token=0x6002AF5 RVA=0x1B3C7F0");
    }

    [Token(Token = "0x6002AF6")]
    [Address(RVA = "0x1B3CBD0", Offset = "0x1B3B5D0", VA = "0x181B3CBD0")]
    public void ReportAboutEnemy([NotNull] IPlayer enemy, EEnemyPartVisibleType isVisibleOnlyBySence, BotOwner reporter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AF6 token=0x6002AF6 RVA=0x1B3CBD0");
    }

    [Token(Token = "0x6002AF7")]
    [Address(RVA = "0x1B3CCE0", Offset = "0x1B3B6E0", VA = "0x181B3CCE0")]
    public bool IsInSmoke(Vector3 p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AF7 token=0x6002AF7 RVA=0x1B3CCE0");
    }

    [Token(Token = "0x6002AF8")]
    [Address(RVA = "0x1B3CEC0", Offset = "0x1B3B8C0", VA = "0x181B3CEC0")]
    public void AddSmokePlace(Vector3 pos, float duration, float radius, Vector3 throwPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AF8 token=0x6002AF8 RVA=0x1B3CEC0");
    }

    [Token(Token = "0x6002AF9")]
    [Address(RVA = "0x1B3D420", Offset = "0x1B3BE20", VA = "0x181B3D420")]
    [CanBeNull]
    public PlaceForCheck AddPointToSearch(
        Vector3 suspectedPoint,
        float power,
        BotOwner owner,
        bool baseReacheble = true,
        bool canUseCovers = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AF9 token=0x6002AF9 RVA=0x1B3D420");
    }

    [Token(Token = "0x6002AFA")]
    [Address(RVA = "0x1B3D630", Offset = "0x1B3C030", VA = "0x181B3D630")]
    public void RemoveInfo(IPlayer person)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AFA token=0x6002AFA RVA=0x1B3D630");
    }

    [Token(Token = "0x6002AFB")]
    [Address(RVA = "0x1B3D6D0", Offset = "0x1B3C0D0", VA = "0x181B3D6D0")]
    public void PlaceChecked(PlaceForCheck currentPlaceForCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AFB token=0x6002AFB RVA=0x1B3D6D0");
    }

    [Token(Token = "0x6002AFC")]
    [Address(RVA = "0x1B3D730", Offset = "0x1B3C130", VA = "0x181B3D730")]
    public void PointChecked(PlaceForCheck place)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AFC token=0x6002AFC RVA=0x1B3D730");
    }

    [Token(Token = "0x6002AFD")]
    [Address(RVA = "0x1B3D7A0", Offset = "0x1B3C1A0", VA = "0x181B3D7A0")]
    public void LoseVision(IPlayer target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AFD token=0x6002AFD RVA=0x1B3D7A0");
    }

    [Token(Token = "0x6002AFE")]
    [Address(RVA = "0x1B3D9A0", Offset = "0x1B3C3A0", VA = "0x181B3D9A0")]
    public void GetVision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AFE token=0x6002AFE RVA=0x1B3D9A0");
    }

    [Token(Token = "0x6002AFF")]
    [Address(RVA = "0x1B3D9B0", Offset = "0x1B3C3B0", VA = "0x181B3D9B0")]
    public string MessageInfoWide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AFF token=0x6002AFF RVA=0x1B3D9B0");
    }

    [Token(Token = "0x6002B00")]
    [Address(RVA = "0x1B3DB80", Offset = "0x1B3C580", VA = "0x181B3DB80")]
    public string MessageInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B00 token=0x6002B00 RVA=0x1B3DB80");
    }

    [Token(Token = "0x6002B01")]
    [Address(RVA = "0x1B3DE60", Offset = "0x1B3C860", VA = "0x181B3DE60")]
    public bool IsEnemy(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B01 token=0x6002B01 RVA=0x1B3DE60");
    }

    [Token(Token = "0x6002B02")]
    [Address(RVA = "0x1B3E0E0", Offset = "0x1B3CAE0", VA = "0x181B3E0E0")]
    public void SetLastVisionEnemyTimeSence(float enemyLastSeenTime, Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B02 token=0x6002B02 RVA=0x1B3E0E0");
    }

    [Token(Token = "0x6002B03")]
    [Address(RVA = "0x1B3E100", Offset = "0x1B3CB00", VA = "0x181B3E100")]
    public void SetLastVisionEnemyTimeReal(float enemyLastSeenTime, Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B03 token=0x6002B03 RVA=0x1B3E100");
    }

    [Token(Token = "0x6002B04")]
    [Address(RVA = "0x1B3E120", Offset = "0x1B3CB20", VA = "0x181B3E120")]
    public void BossAppear(BotOwner botBoss)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B04 token=0x6002B04 RVA=0x1B3E120");
    }

    [Token(Token = "0x6002B05")]
    [Address(RVA = "0x1B3E520", Offset = "0x1B3CF20", VA = "0x181B3E520")]
    public bool ContainsEnemy(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B05 token=0x6002B05 RVA=0x1B3E520");
    }

    [Token(Token = "0x6002B06")]
    [Address(RVA = "0x1B3E590", Offset = "0x1B3CF90", VA = "0x181B3E590")]
    public bool IsSuitable(WildSpawnType tested)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B06 token=0x6002B06 RVA=0x1B3E590");
    }

    [Token(Token = "0x6002B07")]
    [Address(RVA = "0x1B3E630", Offset = "0x1B3D030", VA = "0x181B3E630")]
    public void SetEnemyPos(IPlayer enemy, Vector3 enemyPos, EEnemyPartVisibleType isVisibleOnlyBySense)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B07 token=0x6002B07 RVA=0x1B3E630");
    }

    [Token(Token = "0x6002B08")]
    [Address(RVA = "0x1B3E860", Offset = "0x1B3D260", VA = "0x181B3E860")]
    public BotOwner ClosestMemberToPoint(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B08 token=0x6002B08 RVA=0x1B3E860");
    }

    [Token(Token = "0x6002B09")]
    [Address(RVA = "0x1B3EA50", Offset = "0x1B3D450", VA = "0x181B3EA50")]
    private bool IsPlayerBadUsec(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B09 token=0x6002B09 RVA=0x1B3EA50");
    }

    [Token(Token = "0x6002B0A")]
    [Address(RVA = "0x1B3EDD0", Offset = "0x1B3D7D0", VA = "0x181B3EDD0")]
    private void AddMember(BotOwner member)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B0A token=0x6002B0A RVA=0x1B3EDD0");
    }

    [Token(Token = "0x6002B0B")]
    [Address(RVA = "0x1B3EF70", Offset = "0x1B3D970", VA = "0x181B3EF70")]
    public void AddMember(BotOwner member, bool onActivation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B0B token=0x6002B0B RVA=0x1B3EF70");
    }

    [Token(Token = "0x6002B0C")]
    [Address(RVA = "0x1B3F490", Offset = "0x1B3DE90", VA = "0x181B3F490")]
    private void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B0C token=0x6002B0C RVA=0x1B3F490");
    }

    [Token(Token = "0x6002B0D")]
    [Address(RVA = "0x1B3F5F0", Offset = "0x1B3DFF0", VA = "0x181B3F5F0")]
    private void CheckIsLastPositionOld()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B0D token=0x6002B0D RVA=0x1B3F5F0");
    }

    [Token(Token = "0x6002B0E")]
    [Address(RVA = "0x1B3F9D0", Offset = "0x1B3E3D0", VA = "0x181B3F9D0")]
    private bool CheckIsLastPositionOld(float newestPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B0E token=0x6002B0E RVA=0x1B3F9D0");
    }

    [Token(Token = "0x6002B0F")]
    [Address(RVA = "0x1B3FAB0", Offset = "0x1B3E4B0", VA = "0x181B3FAB0")]
    private bool CheckOnDestinationsPrev(Vector3 pos, PlaceForCheck place2check)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B0F token=0x6002B0F RVA=0x1B3FAB0");
    }

    [Token(Token = "0x6002B10")]
    [Address(RVA = "0x1B3FEF0", Offset = "0x1B3E8F0", VA = "0x181B3FEF0")]
    private bool CheckOnDestinationsPrev(PlaceForCheck place2check)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B10 token=0x6002B10 RVA=0x1B3FEF0");
    }

    [Token(Token = "0x6002B11")]
    [Address(RVA = "0x1B3FFD0", Offset = "0x1B3E9D0", VA = "0x181B3FFD0")]
    private void TryUpdAttackGoals()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B11 token=0x6002B11 RVA=0x1B3FFD0");
    }

    [Token(Token = "0x6002B12")]
    [Address(RVA = "0x1B40040", Offset = "0x1B3EA40", VA = "0x181B40040")]
    private void UpdateAttackGoals()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B12 token=0x6002B12 RVA=0x1B40040");
    }

    [Token(Token = "0x6002B13")]
    [Address(RVA = "0x1B40290", Offset = "0x1B3EC90", VA = "0x181B40290")]
    private void CheckWhoCanSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B13 token=0x6002B13 RVA=0x1B40290");
    }

    [Token(Token = "0x6002B14")]
    [Address(RVA = "0x1B40A40", Offset = "0x1B3F440", VA = "0x181B40A40")]
    private void AddPlaceForCheck(PlaceForCheck placeForCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B14 token=0x6002B14 RVA=0x1B40A40");
    }

    [Token(Token = "0x6002B15")]
    [Address(RVA = "0x1B40C10", Offset = "0x1B3F610", VA = "0x181B40C10")]
    private void CheckPointsToLifeTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B15 token=0x6002B15 RVA=0x1B40C10");
    }

    [Token(Token = "0x6002B16")]
    [Address(RVA = "0x1B40D90", Offset = "0x1B3F790", VA = "0x181B40D90")]
    private PlaceForCheck CreatePlaceForChecking(
        BotOwner owner,
        Vector3 suspectedPoint,
        PlaceForCheckType type,
        bool canUseCovrPoints = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B16 token=0x6002B16 RVA=0x1B40D90");
    }

    [Token(Token = "0x6002B17")]
    [Address(RVA = "0x1B410A0", Offset = "0x1B3FAA0", VA = "0x181B410A0")]
    private List<PlaceForCheck> RemoveClosestPlaceForCheck(Vector3 pos, [Optional] PlaceForCheck pfc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B17 token=0x6002B17 RVA=0x1B410A0");
    }

    [Token(Token = "0x6002B18")]
    [Address(RVA = "0x1B413A0", Offset = "0x1B3FDA0", VA = "0x181B413A0")]
    public List<BotGroupEnemyInfo> GetLastSeenPositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B18 token=0x6002B18 RVA=0x1B413A0");
    }

    [Token(Token = "0x6002B19")]
    [Address(RVA = "0x1B416F0", Offset = "0x1B400F0", VA = "0x181B416F0")]
    private void PointReached(PlaceForCheck place)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B19 token=0x6002B19 RVA=0x1B416F0");
    }

    [Token(Token = "0x6002B1A")]
    [Address(RVA = "0x1B41A50", Offset = "0x1B40450", VA = "0x181B41A50")]
    public void MakeStrategyDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B1A token=0x6002B1A RVA=0x1B41A50");
    }

    [Token(Token = "0x6002B1B")]
    [Address(RVA = "0x1B41F30", Offset = "0x1B40930", VA = "0x181B41F30")]
    public int GetMemberIndex(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B1B token=0x6002B1B RVA=0x1B41F30");
    }

    [Token(Token = "0x6002B1C")]
    [Address(RVA = "0x1B42100", Offset = "0x1B40B00", VA = "0x181B42100")]
    private void SetTactic(BotOwner botOwner, BotCurrentTactic globalCurrentTactic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B1C token=0x6002B1C RVA=0x1B42100");
    }

    [Token(Token = "0x6002B1D")]
    [Address(RVA = "0x1B421D0", Offset = "0x1B40BD0", VA = "0x181B421D0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B1D token=0x6002B1D RVA=0x1B421D0");
    }

    [Token(Token = "0x6002B1E")]
    [Address(RVA = "0x1B42790", Offset = "0x1B41190", VA = "0x181B42790")]
    public bool ShallRevengeFor(IPlayer target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B1E token=0x6002B1E RVA=0x1B42790");
    }

    [Token(Token = "0x6002B1F")]
    [Address(RVA = "0x1B42920", Offset = "0x1B41320", VA = "0x181B42920")]
    public bool HaveBoss(out BotOwner botBoss)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B1F token=0x6002B1F RVA=0x1B42920");
    }

    [Token(Token = "0x6002B20")]
    [Address(RVA = "0x1B42AD0", Offset = "0x1B414D0", VA = "0x181B42AD0")]
    public bool HaveFollowTarget(IPlayer aggressor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B20 token=0x6002B20 RVA=0x1B42AD0");
    }

    [Token(Token = "0x6002B21")]
    [Address(RVA = "0x1B42CE0", Offset = "0x1B416E0", VA = "0x181B42CE0")]
    public BotOwner GetRandomMember()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B21 token=0x6002B21 RVA=0x1B42CE0");
    }

    [Token(Token = "0x6002B22")]
    [Address(RVA = "0x1B42D50", Offset = "0x1B41750", VA = "0x181B42D50")]
    public Vector3 Center()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B22 token=0x6002B22 RVA=0x1B42D50");
    }

    [Token(Token = "0x6002B23")]
    [Address(RVA = "0x1B430A0", Offset = "0x1B41AA0", VA = "0x181B430A0")]
    public void AddMemberRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B23 token=0x6002B23 RVA=0x1B430A0");
    }

    [Token(Token = "0x6002B24")]
    [Address(RVA = "0x1B430D0", Offset = "0x1B41AD0", VA = "0x181B430D0")]
    static BotsGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B24 token=0x6002B24 RVA=0x1B430D0");
    }
}

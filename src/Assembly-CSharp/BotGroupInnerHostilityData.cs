// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200062E")]
public class BotGroupInnerHostilityData
{
    [Token(Token = "0x40022E4")]
    [FieldOffset(Offset = "0x10")]
    public readonly IBotsGroup OwnedGroup;

    [Token(Token = "0x40022E5")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private BotSettingsComponents InitialBotSettings__BackingField;

    [Token(Token = "0x40022E6")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private WildSpawnType InitialBotRole__BackingField;

    [Token(Token = "0x40022E7")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private HashSet<WildSpawnType> AlwaysFriendsByBackendHostility__BackingField;

    [Token(Token = "0x40022E8")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private HashSet<WildSpawnType> EnemiesByDefault__BackingField;

    [Token(Token = "0x40022E9")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private HashSet<WildSpawnType> EnemiesByBackendHostility__BackingField;

    [Token(Token = "0x40022EA")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private HashSet<WildSpawnType> WarnByDefault__BackingField;

    [Token(Token = "0x40022EB")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private HashSet<WildSpawnType> WarnByBackendHostility__BackingField;

    [Token(Token = "0x40022EC")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private HashSet<WildSpawnType> RevengeRolesList__BackingField;

    [Token(Token = "0x40022ED")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Dictionary<WildSpawnType, int> ChancedEnemiesByBackendHostility__BackingField;

    [Token(Token = "0x40022EE")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private HashSet<int> EnemiesByPairLogic__BackingField;

    [Token(Token = "0x40022EF")]
    [FieldOffset(Offset = "0x68")]
    private int _seed;

    [Token(Token = "0x40022F0")]
    [FieldOffset(Offset = "0x6C")]
    [CompilerGenerated]
    private EWarnBehaviour DefaultBearBehaviour__BackingField;

    [Token(Token = "0x40022F1")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private EWarnBehaviour DefaultUsecBehaviour__BackingField;

    [Token(Token = "0x40022F2")]
    [FieldOffset(Offset = "0x74")]
    [CompilerGenerated]
    private EWarnBehaviour DefaultSavageBehaviour__BackingField;

    [Token(Token = "0x40022F3")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private EWarnBehaviour BackendBearBehaviour__BackingField;

    [Token(Token = "0x40022F4")]
    [FieldOffset(Offset = "0x7C")]
    [CompilerGenerated]
    private EWarnBehaviour BackendUsecBehaviour__BackingField;

    [Token(Token = "0x40022F5")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private EWarnBehaviour BackendSavageBehaviour__BackingField;

    [Token(Token = "0x40022F6")]
    [FieldOffset(Offset = "0x84")]
    [CompilerGenerated]
    private int BearEnemyChance__BackingField;

    [Token(Token = "0x40022F7")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private int UsecEnemyChance__BackingField;

    [Token(Token = "0x40022F8")]
    [FieldOffset(Offset = "0x8C")]
    [CompilerGenerated]
    private int SavageEnemyChance__BackingField;

    [Token(Token = "0x40022F9")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private HashSet<int> BotKillersByWitness__BackingField;

    [Token(Token = "0x40022FA")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private HashSet<int> EnemiesByMarkOfUnknownDistance__BackingField;

    [Token(Token = "0x40022FB")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private HashSet<int> NeutralsByFollow__BackingField;

    [Token(Token = "0x40022FC")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private HashSet<int> EnemiesByFollowGetHit__BackingField;

    [Token(Token = "0x40022FD")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private HashSet<int> EnemiesByAiPlaceAllEnemy__BackingField;

    [Token(Token = "0x40022FE")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private HashSet<int> EnemiesByWarn__BackingField;

    [Token(Token = "0x40022FF")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private HashSet<int> EnemiesByKhorovod__BackingField;

    [Token(Token = "0x4002300")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private Dictionary<int, float> EnemiesByHitVsRF__BackingField;

    [Token(Token = "0x4002301")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private HashSet<int> NeutralsByVsRF__BackingField;

    [Token(Token = "0x4002302")]
    [FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private HashSet<int> EnemiesByHit__BackingField;

    [Token(Token = "0x4002303")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private HashSet<int> EnemiesByMigrate__BackingField;

    [Token(Token = "0x4002304")]
    [FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private HashSet<int> AlliesBySentryAcces__BackingField;

    [Token(Token = "0x4002305")]
    [FieldOffset(Offset = "0xF0")]
    public bool PmcLostLeader;

    [Token(Token = "0x4002306")]
    [FieldOffset(Offset = "0xF1")]
    public bool PmcBearLostLeader;

    [Token(Token = "0x4002307")]
    [FieldOffset(Offset = "0xF2")]
    public bool PmcUsecLostLeader;

    [Token(Token = "0x4002308")]
    [FieldOffset(Offset = "0xF3")]
    public bool CalledForHelp;

    [Token(Token = "0x170007E3")]
    public BotSettingsComponents InitialBotSettings
    {
        [Token(Token = "0x6002F83")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F83 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InitialBotSettings__BackingField;
        }
        [Token(Token = "0x6002F84")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F84 token=0x6002F84 RVA=0x759C30"); }
    }

    [Token(Token = "0x170007E4")]
    public virtual float CurrentTime
    {
        [Token(Token = "0x6002F85")]
        [Address(RVA = "0x1211E50", Offset = "0x1210850", VA = "0x181211E50", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F85 token=0x6002F85 RVA=0x1211E50"); }
    }

    [Token(Token = "0x170007E5")]
    public WildSpawnType InitialBotRole
    {
        [Token(Token = "0x6002F86")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F86 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InitialBotRole__BackingField;
        }
        [Token(Token = "0x6002F87")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002F87 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InitialBotRole__BackingField = value;
        }
    }

    [Token(Token = "0x170007E6")]
    public HashSet<WildSpawnType> AlwaysFriendsByBackendHostility
    {
        [Token(Token = "0x6002F88")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F88 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AlwaysFriendsByBackendHostility__BackingField;
        }
        [Token(Token = "0x6002F89")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F89 token=0x6002F89 RVA=0x7246B0"); }
    }

    [Token(Token = "0x170007E7")]
    public HashSet<WildSpawnType> EnemiesByDefault
    {
        [Token(Token = "0x6002F8A")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F8A nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemiesByDefault__BackingField;
        }
        [Token(Token = "0x6002F8B")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F8B token=0x6002F8B RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x170007E8")]
    public HashSet<WildSpawnType> EnemiesByBackendHostility
    {
        [Token(Token = "0x6002F8C")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F8C nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemiesByBackendHostility__BackingField;
        }
        [Token(Token = "0x6002F8D")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F8D token=0x6002F8D RVA=0x72C160"); }
    }

    [Token(Token = "0x170007E9")]
    public HashSet<WildSpawnType> WarnByDefault
    {
        [Token(Token = "0x6002F8E")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F8E nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WarnByDefault__BackingField;
        }
        [Token(Token = "0x6002F8F")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F8F token=0x6002F8F RVA=0x7397B0"); }
    }

    [Token(Token = "0x170007EA")]
    public HashSet<WildSpawnType> WarnByBackendHostility
    {
        [Token(Token = "0x6002F90")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F90 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WarnByBackendHostility__BackingField;
        }
        [Token(Token = "0x6002F91")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F91 token=0x6002F91 RVA=0x718790"); }
    }

    [Token(Token = "0x170007EB")]
    public HashSet<WildSpawnType> RevengeRolesList
    {
        [Token(Token = "0x6002F92")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F92 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RevengeRolesList__BackingField;
        }
        [Token(Token = "0x6002F93")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F93 token=0x6002F93 RVA=0x7226F0"); }
    }

    [Token(Token = "0x170007EC")]
    public Dictionary<WildSpawnType, int> ChancedEnemiesByBackendHostility
    {
        [Token(Token = "0x6002F94")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F94 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ChancedEnemiesByBackendHostility__BackingField;
        }
        [Token(Token = "0x6002F95")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F95 token=0x6002F95 RVA=0x722760"); }
    }

    [Token(Token = "0x170007ED")]
    public HashSet<int> EnemiesByPairLogic
    {
        [Token(Token = "0x6002F96")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F96 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemiesByPairLogic__BackingField;
        }
        [Token(Token = "0x6002F97")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F97 token=0x6002F97 RVA=0x7227D0"); }
    }

    [Token(Token = "0x170007EE")]
    public int Seed
    {
        [Token(Token = "0x6002F98")]
        [Address(RVA = "0x739D10", Offset = "0x738710", VA = "0x180739D10")]
        get
        {
            // Reimplemented token=0x06002F98 nativeRVA=0x739D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._seed;
        }
    }

    [Token(Token = "0x170007EF")]
    public EWarnBehaviour DefaultBearBehaviour
    {
        [Token(Token = "0x6002F99")]
        [Address(RVA = "0xCC4400", Offset = "0xCC2E00", VA = "0x180CC4400")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F99 nativeRVA=0xCC4400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DefaultBearBehaviour__BackingField;
        }
        [Token(Token = "0x6002F9A")]
        [Address(RVA = "0x1350550", Offset = "0x134EF50", VA = "0x181350550")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002F9A nativeRVA=0x1350550.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DefaultBearBehaviour__BackingField = value;
        }
    }

    [Token(Token = "0x170007F0")]
    public EWarnBehaviour DefaultUsecBehaviour
    {
        [Token(Token = "0x6002F9B")]
        [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F9B nativeRVA=0xFCDD40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DefaultUsecBehaviour__BackingField;
        }
        [Token(Token = "0x6002F9C")]
        [Address(RVA = "0xFCDD50", Offset = "0xFCC750", VA = "0x180FCDD50")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002F9C nativeRVA=0xFCDD50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DefaultUsecBehaviour__BackingField = value;
        }
    }

    [Token(Token = "0x170007F1")]
    public EWarnBehaviour DefaultSavageBehaviour
    {
        [Token(Token = "0x6002F9D")]
        [Address(RVA = "0x1A08D10", Offset = "0x1A07710", VA = "0x181A08D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F9D nativeRVA=0x1A08D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DefaultSavageBehaviour__BackingField;
        }
        [Token(Token = "0x6002F9E")]
        [Address(RVA = "0x1A08D20", Offset = "0x1A07720", VA = "0x181A08D20")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002F9E nativeRVA=0x1A08D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DefaultSavageBehaviour__BackingField = value;
        }
    }

    [Token(Token = "0x170007F2")]
    public EWarnBehaviour BackendBearBehaviour
    {
        [Token(Token = "0x6002F9F")]
        [Address(RVA = "0x927290", Offset = "0x925C90", VA = "0x180927290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F9F nativeRVA=0x927290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BackendBearBehaviour__BackingField;
        }
        [Token(Token = "0x6002FA0")]
        [Address(RVA = "0xBBFAF0", Offset = "0xBBE4F0", VA = "0x180BBFAF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002FA0 nativeRVA=0xBBFAF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BackendBearBehaviour__BackingField = value;
        }
    }

    [Token(Token = "0x170007F3")]
    public EWarnBehaviour BackendUsecBehaviour
    {
        [Token(Token = "0x6002FA1")]
        [Address(RVA = "0x104A1F0", Offset = "0x1048BF0", VA = "0x18104A1F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FA1 nativeRVA=0x104A1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BackendUsecBehaviour__BackingField;
        }
        [Token(Token = "0x6002FA2")]
        [Address(RVA = "0x19E8750", Offset = "0x19E7150", VA = "0x1819E8750")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002FA2 nativeRVA=0x19E8750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BackendUsecBehaviour__BackingField = value;
        }
    }

    [Token(Token = "0x170007F4")]
    public EWarnBehaviour BackendSavageBehaviour
    {
        [Token(Token = "0x6002FA3")]
        [Address(RVA = "0xBAC3F0", Offset = "0xBAADF0", VA = "0x180BAC3F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FA3 nativeRVA=0xBAC3F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BackendSavageBehaviour__BackingField;
        }
        [Token(Token = "0x6002FA4")]
        [Address(RVA = "0xBAC400", Offset = "0xBAAE00", VA = "0x180BAC400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002FA4 nativeRVA=0xBAC400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BackendSavageBehaviour__BackingField = value;
        }
    }

    [Token(Token = "0x170007F5")]
    public int BearEnemyChance
    {
        [Token(Token = "0x6002FA5")]
        [Address(RVA = "0x1BA7D20", Offset = "0x1BA6720", VA = "0x181BA7D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FA5 nativeRVA=0x1BA7D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BearEnemyChance__BackingField;
        }
        [Token(Token = "0x6002FA6")]
        [Address(RVA = "0x1BA7D30", Offset = "0x1BA6730", VA = "0x181BA7D30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002FA6 nativeRVA=0x1BA7D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BearEnemyChance__BackingField = value;
        }
    }

    [Token(Token = "0x170007F6")]
    public int UsecEnemyChance
    {
        [Token(Token = "0x6002FA7")]
        [Address(RVA = "0xD02510", Offset = "0xD00F10", VA = "0x180D02510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FA7 nativeRVA=0xD02510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UsecEnemyChance__BackingField;
        }
        [Token(Token = "0x6002FA8")]
        [Address(RVA = "0xDC1F90", Offset = "0xDC0990", VA = "0x180DC1F90")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002FA8 nativeRVA=0xDC1F90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UsecEnemyChance__BackingField = value;
        }
    }

    [Token(Token = "0x170007F7")]
    public int SavageEnemyChance
    {
        [Token(Token = "0x6002FA9")]
        [Address(RVA = "0x1927570", Offset = "0x1925F70", VA = "0x181927570")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FA9 nativeRVA=0x1927570.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SavageEnemyChance__BackingField;
        }
        [Token(Token = "0x6002FAA")]
        [Address(RVA = "0x1927580", Offset = "0x1925F80", VA = "0x181927580")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002FAA nativeRVA=0x1927580.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SavageEnemyChance__BackingField = value;
        }
    }

    [Token(Token = "0x170007F8")]
    public HashSet<int> BotKillersByWitness
    {
        [Token(Token = "0x6002FAB")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FAB nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotKillersByWitness__BackingField;
        }
        [Token(Token = "0x6002FAC")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FAC token=0x6002FAC RVA=0x722A40"); }
    }

    [Token(Token = "0x170007F9")]
    public HashSet<int> EnemiesByMarkOfUnknownDistance
    {
        [Token(Token = "0x6002FAD")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FAD nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemiesByMarkOfUnknownDistance__BackingField;
        }
        [Token(Token = "0x6002FAE")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FAE token=0x6002FAE RVA=0x722AA0"); }
    }

    [Token(Token = "0x170007FA")]
    public HashSet<int> NeutralsByFollow
    {
        [Token(Token = "0x6002FAF")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FAF nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NeutralsByFollow__BackingField;
        }
        [Token(Token = "0x6002FB0")]
        [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FB0 token=0x6002FB0 RVA=0x722B00"); }
    }

    [Token(Token = "0x170007FB")]
    public HashSet<int> EnemiesByFollowGetHit
    {
        [Token(Token = "0x6002FB1")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FB1 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemiesByFollowGetHit__BackingField;
        }
        [Token(Token = "0x6002FB2")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FB2 token=0x6002FB2 RVA=0x722B60"); }
    }

    [Token(Token = "0x170007FC")]
    public HashSet<int> EnemiesByAiPlaceAllEnemy
    {
        [Token(Token = "0x6002FB3")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FB3 nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemiesByAiPlaceAllEnemy__BackingField;
        }
        [Token(Token = "0x6002FB4")]
        [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FB4 token=0x6002FB4 RVA=0x722BD0"); }
    }

    [Token(Token = "0x170007FD")]
    public HashSet<int> EnemiesByWarn
    {
        [Token(Token = "0x6002FB5")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FB5 nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemiesByWarn__BackingField;
        }
        [Token(Token = "0x6002FB6")]
        [Address(RVA = "0x722C40", Offset = "0x721640", VA = "0x180722C40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FB6 token=0x6002FB6 RVA=0x722C40"); }
    }

    [Token(Token = "0x170007FE")]
    public HashSet<int> EnemiesByKhorovod
    {
        [Token(Token = "0x6002FB7")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FB7 nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemiesByKhorovod__BackingField;
        }
        [Token(Token = "0x6002FB8")]
        [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FB8 token=0x6002FB8 RVA=0x722CB0"); }
    }

    [Token(Token = "0x170007FF")]
    public Dictionary<int, float> EnemiesByHitVsRF
    {
        [Token(Token = "0x6002FB9")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FB9 nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemiesByHitVsRF__BackingField;
        }
        [Token(Token = "0x6002FBA")]
        [Address(RVA = "0x722D20", Offset = "0x721720", VA = "0x180722D20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FBA token=0x6002FBA RVA=0x722D20"); }
    }

    [Token(Token = "0x17000800")]
    public HashSet<int> NeutralsByVsRF
    {
        [Token(Token = "0x6002FBB")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FBB nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NeutralsByVsRF__BackingField;
        }
        [Token(Token = "0x6002FBC")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FBC token=0x6002FBC RVA=0x722D80"); }
    }

    [Token(Token = "0x17000801")]
    public HashSet<int> EnemiesByHit
    {
        [Token(Token = "0x6002FBD")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FBD nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemiesByHit__BackingField;
        }
        [Token(Token = "0x6002FBE")]
        [Address(RVA = "0x722DF0", Offset = "0x7217F0", VA = "0x180722DF0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FBE token=0x6002FBE RVA=0x722DF0"); }
    }

    [Token(Token = "0x17000802")]
    public HashSet<int> EnemiesByMigrate
    {
        [Token(Token = "0x6002FBF")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FBF nativeRVA=0x722E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemiesByMigrate__BackingField;
        }
        [Token(Token = "0x6002FC0")]
        [Address(RVA = "0x722E60", Offset = "0x721860", VA = "0x180722E60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FC0 token=0x6002FC0 RVA=0x722E60"); }
    }

    [Token(Token = "0x17000803")]
    public HashSet<int> AlliesBySentryAcces
    {
        [Token(Token = "0x6002FC1")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FC1 nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AlliesBySentryAcces__BackingField;
        }
        [Token(Token = "0x6002FC2")]
        [Address(RVA = "0x722ED0", Offset = "0x7218D0", VA = "0x180722ED0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FC2 token=0x6002FC2 RVA=0x722ED0"); }
    }

    [Token(Token = "0x6002FC3")]
    [Address(RVA = "0x1BA7D40", Offset = "0x1BA6740", VA = "0x181BA7D40")]
    public BotGroupInnerHostilityData(
        IBotsGroup ownedGroup,
        BotSettingsComponents initialBotSettings,
        AdditionalHostilitySettings initialBotBackendHostility,
        int seed = -1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FC3 token=0x6002FC3 RVA=0x1BA7D40");
    }
}

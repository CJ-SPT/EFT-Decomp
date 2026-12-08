// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200061D")]
public class BossLocationSpawn
{
    [Token(Token = "0x200061E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass79_0
    {
        [Token(Token = "0x40021E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Vector3 closestsPos;

        [Token(Token = "0x6002F3C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass79_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F3C token=0x6002F3C RVA=0x6C2000");
        }

        [Token(Token = "0x6002F3D")]
        [Address(RVA = "0x1BA26F0", Offset = "0x1BA10F0", VA = "0x181BA26F0")]
        internal int _003CGetPossibleZones_003Eg__DistToPoint_007C0(BotZone x, BotZone y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F3D token=0x6002F3D RVA=0x1BA26F0");
        }
    }

    [Token(Token = "0x40021BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public string BossName;

    [Token(Token = "0x40021C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public float BossChance;

    [Token(Token = "0x40021C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public string BossZone;

    [Token(Token = "0x40021C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public bool BossPlayer;

    [Token(Token = "0x40021C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public string BossDifficult;

    [Token(Token = "0x40021C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public string BossEscortDifficult;

    [Token(Token = "0x40021C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public string BossEscortType;

    [Token(Token = "0x40021C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public string BossEscortAmount;

    [Token(Token = "0x40021C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public float Time;

    [Token(Token = "0x40021C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    public float Delay;

    [Token(Token = "0x40021C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public string TriggerId;

    [Token(Token = "0x40021CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public string TriggerName;

    [Token(Token = "0x40021CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public bool IgnoreMaxBots;

    [Token(Token = "0x40021CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x69")]
    public bool ForceSpawn;

    [Token(Token = "0x40021CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6A")]
    public bool DependKarma;

    [Token(Token = "0x40021CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    public Vector3? PerfectPos;

    [Token(Token = "0x40021CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public WildSpawnSupports[] Supports;

    [Token(Token = "0x40021D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public bool ShowOnTarkovMap;

    [Token(Token = "0x40021D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x89")]
    public bool ShowOnTarkovMapPvE;

    [Token(Token = "0x40021D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private List<BossLocationSpawnSubData> _subDatas;

    [Token(Token = "0x40021D3")]
    private const string OriginPpfnm = "PPFNM";

    [Token(Token = "0x40021D4")]
    private const string OriginPpfnr = "PPFNR";

    [Token(Token = "0x40021D5")]
    private const string OriginPpdst = "PPDST";

    [Token(Token = "0x40021D6")]
    private const string OriginSplnm = "SPLNM";

    [Token(Token = "0x40021D7")]
    private const string OriginSplnr = "SPLNR";

    [Token(Token = "0x40021D8")]
    private const string OriginSplsh = "SPLSH";

    [Token(Token = "0x40021D9")]
    private const string OriginSpldb = "SPLDB";

    [Token(Token = "0x40021DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private List<BotZone> _possibleShuffledZones;

    [Token(Token = "0x40021DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private WildSpawnType BossType__BackingField;

    [Token(Token = "0x40021DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    [CompilerGenerated]
    private WildSpawnType EscortType__BackingField;

    [Token(Token = "0x40021DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private int EscortCount__BackingField;

    [Token(Token = "0x40021DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private string BornZone__BackingField;

    [Token(Token = "0x40021DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private bool ShallSpawn__BackingField;

    [Token(Token = "0x40021E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
    [CompilerGenerated]
    private BotDifficulty BossDif__BackingField;

    [Token(Token = "0x40021E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private BotDifficulty EscortDif__BackingField;

    [Token(Token = "0x40021E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    [CompilerGenerated]
    private SpawnTriggerType TriggerType__BackingField;

    [Token(Token = "0x40021E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private bool Activated__BackingField;

    [Token(Token = "0x170007C0")]
    public IReadOnlyList<BotZone> PossibleShuffledZones
    {
        [Token(Token = "0x6002F15")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F15 token=0x6002F15 RVA=0x702D40"); }
    }

    [Token(Token = "0x170007C1")]
    public WildSpawnType BossType
    {
        [Token(Token = "0x6002F16")]
        [Address(RVA = "0x7298B0", Offset = "0x7282B0", VA = "0x1807298B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F16 nativeRVA=0x7298B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BossType__BackingField;
        }
        [Token(Token = "0x6002F17")]
        [Address(RVA = "0x7298C0", Offset = "0x7282C0", VA = "0x1807298C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002F17 nativeRVA=0x7298C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BossType__BackingField = value;
        }
    }

    [Token(Token = "0x170007C2")]
    public WildSpawnType EscortType
    {
        [Token(Token = "0x6002F18")]
        [Address(RVA = "0x7298D0", Offset = "0x7282D0", VA = "0x1807298D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F18 nativeRVA=0x7298D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EscortType__BackingField;
        }
        [Token(Token = "0x6002F19")]
        [Address(RVA = "0x7298E0", Offset = "0x7282E0", VA = "0x1807298E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002F19 nativeRVA=0x7298E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EscortType__BackingField = value;
        }
    }

    [Token(Token = "0x170007C3")]
    public int EscortCount
    {
        [Token(Token = "0x6002F1A")]
        [Address(RVA = "0x7298F0", Offset = "0x7282F0", VA = "0x1807298F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F1A nativeRVA=0x7298F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EscortCount__BackingField;
        }
        [Token(Token = "0x6002F1B")]
        [Address(RVA = "0x729900", Offset = "0x728300", VA = "0x180729900")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002F1B nativeRVA=0x729900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EscortCount__BackingField = value;
        }
    }

    [Token(Token = "0x170007C4")]
    public string BornZone
    {
        [Token(Token = "0x6002F1C")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F1C nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BornZone__BackingField;
        }
        [Token(Token = "0x6002F1D")]
        [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F1D token=0x6002F1D RVA=0x722BD0"); }
    }

    [Token(Token = "0x170007C5")]
    public bool ShallSpawn
    {
        [Token(Token = "0x6002F1E")]
        [Address(RVA = "0x72C300", Offset = "0x72AD00", VA = "0x18072C300")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F1E nativeRVA=0x72C300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShallSpawn__BackingField;
        }
        [Token(Token = "0x6002F1F")]
        [Address(RVA = "0x72C310", Offset = "0x72AD10", VA = "0x18072C310")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002F1F nativeRVA=0x72C310.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShallSpawn__BackingField = value;
        }
    }

    [Token(Token = "0x170007C6")]
    public BotDifficulty BossDif
    {
        [Token(Token = "0x6002F20")]
        [Address(RVA = "0x729990", Offset = "0x728390", VA = "0x180729990")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F20 nativeRVA=0x729990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BossDif__BackingField;
        }
        [Token(Token = "0x6002F21")]
        [Address(RVA = "0x7299A0", Offset = "0x7283A0", VA = "0x1807299A0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002F21 nativeRVA=0x7299A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BossDif__BackingField = value;
        }
    }

    [Token(Token = "0x170007C7")]
    public BotDifficulty EscortDif
    {
        [Token(Token = "0x6002F22")]
        [Address(RVA = "0x7299B0", Offset = "0x7283B0", VA = "0x1807299B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F22 nativeRVA=0x7299B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EscortDif__BackingField;
        }
        [Token(Token = "0x6002F23")]
        [Address(RVA = "0x7299C0", Offset = "0x7283C0", VA = "0x1807299C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002F23 nativeRVA=0x7299C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EscortDif__BackingField = value;
        }
    }

    [Token(Token = "0x170007C8")]
    public SpawnTriggerType TriggerType
    {
        [Token(Token = "0x6002F24")]
        [Address(RVA = "0x7299D0", Offset = "0x7283D0", VA = "0x1807299D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F24 nativeRVA=0x7299D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TriggerType__BackingField;
        }
        [Token(Token = "0x6002F25")]
        [Address(RVA = "0x7299E0", Offset = "0x7283E0", VA = "0x1807299E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002F25 nativeRVA=0x7299E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TriggerType__BackingField = value;
        }
    }

    [Token(Token = "0x170007C9")]
    public bool Activated
    {
        [Token(Token = "0x6002F26")]
        [Address(RVA = "0x171B860", Offset = "0x171A260", VA = "0x18171B860")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002F26 nativeRVA=0x171B860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Activated__BackingField;
        }
        [Token(Token = "0x6002F27")]
        [Address(RVA = "0x171B870", Offset = "0x171A270", VA = "0x18171B870")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06002F27 nativeRVA=0x171B870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Activated__BackingField = value;
        }
    }

    [Token(Token = "0x6002F28")]
    [Address(RVA = "0x1B9E510", Offset = "0x1B9CF10", VA = "0x181B9E510")]
    public bool IsStartWave()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F28 token=0x6002F28 RVA=0x1B9E510");
    }

    [Token(Token = "0x6002F29")]
    [Address(RVA = "0x1B9E530", Offset = "0x1B9CF30", VA = "0x181B9E530")]
    public void ParseMainTypesTypes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F29 token=0x6002F29 RVA=0x1B9E530");
    }

    [Token(Token = "0x6002F2A")]
    [Address(RVA = "0x1B9EAE0", Offset = "0x1B9D4E0", VA = "0x181B9EAE0")]
    public void CalculateChance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F2A token=0x6002F2A RVA=0x1B9EAE0");
    }

    [Token(Token = "0x6002F2B")]
    [Address(RVA = "0x1B9EB90", Offset = "0x1B9D590", VA = "0x181B9EB90")]
    private void ParseEscortDif()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F2B token=0x6002F2B RVA=0x1B9EB90");
    }

    [Token(Token = "0x6002F2C")]
    [Address(RVA = "0x1B9ECB0", Offset = "0x1B9D6B0", VA = "0x181B9ECB0")]
    private void ParseDifficulty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F2C token=0x6002F2C RVA=0x1B9ECB0");
    }

    [Token(Token = "0x6002F2D")]
    [Address(RVA = "0x1B9EDD0", Offset = "0x1B9D7D0", VA = "0x181B9EDD0")]
    private void ParseExcortType()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F2D token=0x6002F2D RVA=0x1B9EDD0");
    }

    [Token(Token = "0x6002F2E")]
    [Address(RVA = "0x1B9EEF0", Offset = "0x1B9D8F0", VA = "0x181B9EEF0")]
    private void ParseBossName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F2E token=0x6002F2E RVA=0x1B9EEF0");
    }

    [Token(Token = "0x6002F2F")]
    [Address(RVA = "0x1B9F010", Offset = "0x1B9DA10", VA = "0x181B9F010")]
    private void ParseTriggerName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F2F token=0x6002F2F RVA=0x1B9F010");
    }

    [Token(Token = "0x6002F30")]
    [Address(RVA = "0x1B9F140", Offset = "0x1B9DB40", VA = "0x181B9F140")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F30 token=0x6002F30 RVA=0x1B9F140");
    }

    [Token(Token = "0x6002F31")]
    [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
    public List<BossLocationSpawnSubData> GetEscors()
    {
        // Reimplemented token=0x06002F31 nativeRVA=0x702D30.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._subDatas;
    }

    [Token(Token = "0x6002F32")]
    [Address(RVA = "0x1B9FDA0", Offset = "0x1B9E7A0", VA = "0x181B9FDA0")]
    public BossLocationSpawn Copy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F32 token=0x6002F32 RVA=0x1B9FDA0");
    }

    [Token(Token = "0x6002F33")]
    [Address(RVA = "0x1BA02B0", Offset = "0x1B9ECB0", VA = "0x181BA02B0")]
    public List<CountTypeBotWave> GetUsingTypes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F33 token=0x6002F33 RVA=0x1BA02B0");
    }

    [Token(Token = "0x6002F34")]
    [Address(RVA = "0x1BA05F0", Offset = "0x1B9EFF0", VA = "0x181BA05F0")]
    public string DebugInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F34 token=0x6002F34 RVA=0x1BA05F0");
    }

    [Token(Token = "0x6002F35")]
    [Address(RVA = "0x1BA0A80", Offset = "0x1B9F480", VA = "0x181BA0A80")]
    public List<BotZone> GetPossibleZones(BotZone[] allZones, List<BotZone> markedBossZone, Vector3 closestsPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F35 token=0x6002F35 RVA=0x1BA0A80");
    }

    [Token(Token = "0x6002F36")]
    [Address(RVA = "0x1BA0D90", Offset = "0x1B9F790", VA = "0x181BA0D90")]
    public List<BotZone> GetPossibleZones(BotZone[] allZones, List<BotZone> markedBossZone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F36 token=0x6002F36 RVA=0x1BA0D90");
    }

    [Token(Token = "0x6002F37")]
    [Address(RVA = "0x1BA0F70", Offset = "0x1B9F970", VA = "0x181BA0F70")]
    private void LogPossibleShuffledZonesFilled(string fillOrigin, int candidateZonesCount, [Optional] Vector3? distanceSortPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F37 token=0x6002F37 RVA=0x1BA0F70");
    }

    [Token(Token = "0x6002F38")]
    [Address(RVA = "0x1BA1740", Offset = "0x1BA0140", VA = "0x181BA1740")]
    private void FindZoneWithCorrectName(
        BotZone[] allZones,
        List<BotZone> markedBossZone,
        string fillOriginMatch,
        string fillOriginMissRandom
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F38 token=0x6002F38 RVA=0x1BA1740");
    }

    [Token(Token = "0x6002F39")]
    [Address(RVA = "0x1BA1BD0", Offset = "0x1BA05D0", VA = "0x181BA1BD0")]
    public bool ShouldSpawnByKarma()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F39 token=0x6002F39 RVA=0x1BA1BD0");
    }

    [Token(Token = "0x6002F3A")]
    [Address(RVA = "0x1BA2350", Offset = "0x1BA0D50", VA = "0x181BA2350")]
    public void ClearPossibleZones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F3A token=0x6002F3A RVA=0x1BA2350");
    }

    [Token(Token = "0x6002F3B")]
    [Address(RVA = "0x1BA23C0", Offset = "0x1BA0DC0", VA = "0x181BA23C0")]
    public BossLocationSpawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F3B token=0x6002F3B RVA=0x1BA23C0");
    }
}

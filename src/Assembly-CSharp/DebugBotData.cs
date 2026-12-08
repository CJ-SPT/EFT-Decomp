// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000224")]
public class DebugBotData : ScriptableObject
{
    [Token(Token = "0x2000225")]
    private class ZoneCount
    {
        [Token(Token = "0x4000A9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotZone Zone;

        [Token(Token = "0x4000A9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int PosibleSlots;

        [Token(Token = "0x6000C02")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ZoneCount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C02 token=0x6000C02 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2000226")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000AA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000AA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<ZoneCount, int> _003C_003E9__81_0;

        [Token(Token = "0x4000AA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<WildSpawnWave, int> _003C_003E9__81_2;

        [Token(Token = "0x6000C03")]
        [Address(RVA = "0x1FEB260", Offset = "0x1FE9C60", VA = "0x181FEB260")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C03 token=0x6000C03 RVA=0x1FEB260");
        }

        [Token(Token = "0x6000C04")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C04 token=0x6000C04 RVA=0x6C2000");
        }

        [Token(Token = "0x6000C05")]
        [Address(RVA = "0x9381C0", Offset = "0x936BC0", VA = "0x1809381C0")]
        internal int _003CChooseZonesToSpawn_003Eb__81_0(ZoneCount x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C05 token=0x6000C05 RVA=0x9381C0");
        }

        [Token(Token = "0x6000C06")]
        [Address(RVA = "0x1113460", Offset = "0x1111E60", VA = "0x181113460")]
        internal int _003CChooseZonesToSpawn_003Eb__81_2(WildSpawnWave x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C06 token=0x6000C06 RVA=0x1113460");
        }
    }

    [Token(Token = "0x2000227")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass81_0
    {
        [Token(Token = "0x4000AA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotZone botZone;

        [Token(Token = "0x6000C07")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass81_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C07 token=0x6000C07 RVA=0x6C2000");
        }

        [Token(Token = "0x6000C08")]
        [Address(RVA = "0x1FEB300", Offset = "0x1FE9D00", VA = "0x181FEB300")]
        internal bool _003CChooseZonesToSpawn_003Eb__1(ZoneCount x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C08 token=0x6000C08 RVA=0x1FEB300");
        }
    }

    [Token(Token = "0x4000A5B")]
    private const string FILE_PATH = "DebugBotData.txt";

    [Token(Token = "0x4000A5C")]
    private const float SPAWN_DELAY = 1f;

    [Token(Token = "0x4000A5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static DebugBotData _instance;

    [Token(Token = "0x4000A5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static bool _isCachedAndOff;

    [Token(Token = "0x4000A5F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [SerializeField]
    public List<WildSpawnWave> StartWaves;

    [Token(Token = "0x4000A60")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    public List<BossLocationSpawn> BossStartWaves;

    [Token(Token = "0x4000A61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public GizmosConfig Gizmos;

    [Token(Token = "0x4000A62")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public bool autoRespawn;

    [Token(Token = "0x4000A63")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x31")]
    public bool evenlyDistribute;

    [Token(Token = "0x4000A64")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x32")]
    public bool spawnInstantly;

    [Token(Token = "0x4000A65")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x33")]
    public bool localProfiles;

    [Token(Token = "0x4000A66")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    public bool AnySideBornUse;

    [Token(Token = "0x4000A67")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x35")]
    public bool DebugBrain;

    [Token(Token = "0x4000A68")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x36")]
    public bool UseCustomHostilitySettings;

    [Token(Token = "0x4000A69")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public string CustomHostilitySettings;

    [Token(Token = "0x4000A6A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public DebugBotDesition DebugBotDesition;

    [Token(Token = "0x4000A6B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    public DebugBotTactic DebugBotTactic;

    [Token(Token = "0x4000A6C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public bool BadShooting;

    [Token(Token = "0x4000A6D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x49")]
    public bool UseDebugWawes;

    [Token(Token = "0x4000A6E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4A")]
    public bool UseNewSpawn;

    [Token(Token = "0x4000A6F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    public int respawnCount;

    [Token(Token = "0x4000A70")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public int MaxBotsCount;

    [Token(Token = "0x4000A71")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    public int SummonSavages;

    [Token(Token = "0x4000A72")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public bool BadVision;

    [Token(Token = "0x4000A73")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x59")]
    public bool BadHearing;

    [Token(Token = "0x4000A74")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5A")]
    public bool NoShoot;

    [Token(Token = "0x4000A75")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5B")]
    public bool BadShootingAsCount;

    [Token(Token = "0x4000A76")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    public bool MaxAgression;

    [Token(Token = "0x4000A77")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5D")]
    public bool NoMinMax;

    [Token(Token = "0x4000A78")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5E")]
    public bool DebugCoverLogs;

    [Token(Token = "0x4000A79")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5F")]
    public bool NoReciol;

    [Token(Token = "0x4000A7A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public bool FreeForAll;

    [Token(Token = "0x4000A7B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x61")]
    public bool FreeForAllOverride;

    [Token(Token = "0x4000A7C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x62")]
    public bool DrawColorCanShoot;

    [Token(Token = "0x4000A7D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x63")]
    public bool DrawColorLinesWeight;

    [Token(Token = "0x4000A7E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    public bool NoArmorToPower;

    [Token(Token = "0x4000A7F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x65")]
    public bool GoodShooting;

    [Token(Token = "0x4000A80")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x66")]
    public bool NoSleepMode;

    [Token(Token = "0x4000A81")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x67")]
    public bool LoadSettingsFromCode;

    [Token(Token = "0x4000A82")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public bool DebugMalfunctions;

    [Token(Token = "0x4000A83")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x69")]
    public bool AlwaysSprint;

    [Token(Token = "0x4000A84")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6A")]
    public bool SprintOverride;

    [Token(Token = "0x4000A85")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6B")]
    public bool CheckStuck;

    [Token(Token = "0x4000A86")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    public float SprintSpeed;

    [Token(Token = "0x4000A87")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public float FogMaxDebuffDistanceK;

    [Token(Token = "0x4000A88")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    public float RainMaxDebuffDistanceK;

    [Token(Token = "0x4000A89")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public bool useThisData;

    [Token(Token = "0x4000A8A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [HideInInspector]
    public List<WildSpawnWave> waves;

    [Token(Token = "0x4000A8B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [HideInInspector]
    public List<BossLocationSpawn> bossWaves;

    [Token(Token = "0x4000A8C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public bool NoZoneBlocks;

    [Token(Token = "0x4000A8D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x91")]
    public bool NoRoleBlocks;

    [Token(Token = "0x4000A8E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x92")]
    public bool NoGrenadeOffset;

    [Token(Token = "0x4000A8F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x93")]
    public bool NoGrenadeThrow;

    [Token(Token = "0x4000A90")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    public bool UseGrenadeThrowSpeed;

    [Token(Token = "0x4000A91")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public float GrenadeThrowSpeed;

    [Token(Token = "0x4000A92")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
    public bool TrueAim;

    [Token(Token = "0x4000A93")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public DebugLook DebugRaysSystem;

    [Token(Token = "0x4000A94")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    public bool NoStopServer;

    [Token(Token = "0x4000A95")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA5")]
    public bool AlwaysLayWhenDanger;

    [Token(Token = "0x4000A96")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA6")]
    public bool IgnoreBotLimits;

    [Token(Token = "0x4000A97")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA7")]
    public bool UseDebugMoverObject;

    [Token(Token = "0x4000A98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    public bool ActivatedStatus;

    [Token(Token = "0x4000A99")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA9")]
    public bool PhraseRequestAlwaysGood;

    [Token(Token = "0x4000A9A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private BotSpawner _botSpawner;

    [Token(Token = "0x4000A9B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private BotZoneGroupsDictionary _groups;

    [Token(Token = "0x4000A9C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private float nextRespawnTime;

    [Token(Token = "0x4000A9D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    public bool StartWithNoPlayers;

    [Token(Token = "0x170002D5")]
    public float BadShootOffset
    {
        [Token(Token = "0x6000BF6")]
        [Address(RVA = "0x8CAEA0", Offset = "0x8C98A0", VA = "0x1808CAEA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BF6 token=0x6000BF6 RVA=0x8CAEA0"); }
    }

    [Token(Token = "0x170002D6")]
    public static DebugBotData Instance
    {
        [Token(Token = "0x6000BF7")]
        [Address(RVA = "0x1FE8DB0", Offset = "0x1FE77B0", VA = "0x181FE8DB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BF7 token=0x6000BF7 RVA=0x1FE8DB0"); }
    }

    [Token(Token = "0x170002D7")]
    public static bool UseDebugData
    {
        [Token(Token = "0x6000BF8")]
        [Address(RVA = "0x1FE8E60", Offset = "0x1FE7860", VA = "0x181FE8E60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BF8 token=0x6000BF8 RVA=0x1FE8E60"); }
    }

    [Token(Token = "0x6000BF5")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
    public static DebugBotData Load()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BF5 token=0x6000BF5 RVA=0x6C36F0");
    }

    [Token(Token = "0x6000BF9")]
    [Address(RVA = "0x1FE8F80", Offset = "0x1FE7980", VA = "0x181FE8F80")]
    public void StartUseAutoRespawn(BotSpawner botSpawner, BotsList bots, BotZoneGroupsDictionary groups)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BF9 token=0x6000BF9 RVA=0x1FE8F80");
    }

    [Token(Token = "0x6000BFA")]
    [Address(RVA = "0x1FE9040", Offset = "0x1FE7A40", VA = "0x181FE9040")]
    public void InitMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BFA token=0x6000BFA RVA=0x1FE9040");
    }

    [Token(Token = "0x6000BFB")]
    [Address(RVA = "0x1FE90D0", Offset = "0x1FE7AD0", VA = "0x181FE90D0")]
    public void Init([Optional] BotZone[] botZones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BFB token=0x6000BFB RVA=0x1FE90D0");
    }

    [Token(Token = "0x6000BFC")]
    [Address(RVA = "0x1FE9A50", Offset = "0x1FE8450", VA = "0x181FE9A50")]
    public void Serialize(string path = "DebugBotData.txt")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BFC token=0x6000BFC RVA=0x1FE9A50");
    }

    [Token(Token = "0x6000BFD")]
    [Address(RVA = "0x1FE9B90", Offset = "0x1FE8590", VA = "0x181FE9B90")]
    public void DebugActivateAllBots(bool val = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BFD token=0x6000BFD RVA=0x1FE9B90");
    }

    [Token(Token = "0x6000BFE")]
    [Address(RVA = "0x1FE9DC0", Offset = "0x1FE87C0", VA = "0x181FE9DC0")]
    public void SetData(DebugBotDataStore result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BFE token=0x6000BFE RVA=0x1FE9DC0");
    }

    [Token(Token = "0x6000BFF")]
    [Address(RVA = "0x1FE9F40", Offset = "0x1FE8940", VA = "0x181FE9F40")]
    private List<WildSpawnWave> ChooseZonesToSpawn(List<ZoneCount> zonesSpace, List<WildSpawnWave> wavesToCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BFF token=0x6000BFF RVA=0x1FE9F40");
    }

    [Token(Token = "0x6000C00")]
    [Address(RVA = "0x1FEAAC0", Offset = "0x1FE94C0", VA = "0x181FEAAC0")]
    private void OnUpdateManual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C00 token=0x6000C00 RVA=0x1FEAAC0");
    }

    [Token(Token = "0x6000C01")]
    [Address(RVA = "0x1FEAFE0", Offset = "0x1FE99E0", VA = "0x181FEAFE0")]
    public DebugBotData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C01 token=0x6000C01 RVA=0x1FEAFE0");
    }
}

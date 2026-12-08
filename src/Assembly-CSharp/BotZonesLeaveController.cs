// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Game.Spawning;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x20007F8")]
public class BotZonesLeaveController
{
    [Serializable]
    [Token(Token = "0x20007F9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4002ECE")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4002ECF")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BotOwner, bool> _003C_003E9__35_0;

        [Token(Token = "0x600388C")]
        [Address(RVA = "0x1C85AB0", Offset = "0x1C844B0", VA = "0x181C85AB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600388C token=0x600388C RVA=0x1C85AB0");
        }

        [Token(Token = "0x600388D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600388D token=0x600388D RVA=0x6C2000");
        }

        [Token(Token = "0x600388E")]
        [Address(RVA = "0x1C85B50", Offset = "0x1C84550", VA = "0x181C85B50")]
        internal bool _003CClearForPlaces_003Eb__35_0(BotOwner x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600388E token=0x600388E RVA=0x1C85B50");
        }
    }

    [Token(Token = "0x20007FA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass44_0
    {
        [Token(Token = "0x4002ED0")]
        [FieldOffset(Offset = "0x10")]
        public BotZonesLeaveController _003C_003E4__this;

        [Token(Token = "0x4002ED1")]
        [FieldOffset(Offset = "0x18")]
        public WildSpawnType type;

        [Token(Token = "0x600388F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass44_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600388F token=0x600388F RVA=0x6C2000");
        }

        [Token(Token = "0x6003890")]
        [Address(RVA = "0x1C85B80", Offset = "0x1C84580", VA = "0x181C85B80")]
        internal void _003CBlockAndClear_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003890 token=0x6003890 RVA=0x1C85B80");
        }
    }

    [Token(Token = "0x4002EBE")]
    private const float DAY_ENDS_HOUR = 23f;

    [Token(Token = "0x4002EBF")]
    [FieldOffset(Offset = "0x10")]
    private readonly float MIN_START_DAY_HOUR;

    [Token(Token = "0x4002EC0")]
    [FieldOffset(Offset = "0x14")]
    private readonly float MAX_START_DAY_HOUR;

    [Token(Token = "0x4002EC1")]
    [FieldOffset(Offset = "0x18")]
    private readonly BotsList _botsList;

    [Token(Token = "0x4002EC2")]
    [FieldOffset(Offset = "0x20")]
    private readonly float CHECK_TIME_PERIOD_SEC;

    [Token(Token = "0x4002EC3")]
    [FieldOffset(Offset = "0x24")]
    private float BLOCK_NIGHT_PERIOD_SEC;

    [Token(Token = "0x4002EC4")]
    [FieldOffset(Offset = "0x28")]
    private readonly int _startDayHour;

    [Token(Token = "0x4002EC5")]
    [FieldOffset(Offset = "0x2C")]
    private readonly int _startDayMin;

    [Token(Token = "0x4002EC6")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool NoZoneBlocks__BackingField;

    [Token(Token = "0x4002EC7")]
    [FieldOffset(Offset = "0x38")]
    private readonly Dictionary<IBotZone, HashSet<WildSpawnType>> _blockedTypes;

    [Token(Token = "0x4002EC8")]
    [FieldOffset(Offset = "0x40")]
    private readonly GameDateTime _gameTime;

    [Token(Token = "0x4002EC9")]
    [FieldOffset(Offset = "0x48")]
    private DateTime _prevTime;

    [Token(Token = "0x4002ECA")]
    [FieldOffset(Offset = "0x50")]
    private readonly IPlayersCollection _players;

    [Token(Token = "0x4002ECB")]
    [FieldOffset(Offset = "0x58")]
    private bool _prevIsDay;

    [Token(Token = "0x4002ECC")]
    [FieldOffset(Offset = "0x59")]
    private readonly bool _haveSectants;

    [Token(Token = "0x4002ECD")]
    [FieldOffset(Offset = "0x5C")]
    private int _maxCount;

    [Token(Token = "0x1700094B")]
    public bool NoZoneBlocks
    {
        [Token(Token = "0x600386C")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600386C nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NoZoneBlocks__BackingField;
        }
        [Token(Token = "0x600386D")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600386D nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.NoZoneBlocks__BackingField = value;
        }
    }

    [Token(Token = "0x600386E")]
    [Address(RVA = "0x1C82D60", Offset = "0x1C81760", VA = "0x181C82D60")]
    public BotZonesLeaveController(
        [CanBeNull] BotsList botsList,
        GameDateTime gameTime,
        BotZone[] allZones,
        bool haveSectants,
        int maxBots,
        [NotNull] IPlayersCollection players
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600386E token=0x600386E RVA=0x1C82D60");
    }

    [Token(Token = "0x600386F")]
    [Address(RVA = "0x702D10", Offset = "0x701710", VA = "0x180702D10")]
    public void SetMaxBots(int maxBots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600386F token=0x600386F RVA=0x702D10");
    }

    [Token(Token = "0x6003870")]
    [Address(RVA = "0x1C832C0", Offset = "0x1C81CC0", VA = "0x181C832C0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003870 token=0x6003870 RVA=0x1C832C0");
    }

    [Token(Token = "0x6003871")]
    [Address(RVA = "0x1C83450", Offset = "0x1C81E50", VA = "0x181C83450")]
    public bool IsDay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003871 token=0x6003871 RVA=0x1C83450");
    }

    [Token(Token = "0x6003872")]
    [Address(RVA = "0x1C83460", Offset = "0x1C81E60", VA = "0x181C83460")]
    public bool IsDayByHour(DateTime dateTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003872 token=0x6003872 RVA=0x1C83460");
    }

    [Token(Token = "0x6003873")]
    [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
    public Dictionary<IBotZone, HashSet<WildSpawnType>> GetForDebug()
    {
        // Reimplemented token=0x06003873 nativeRVA=0x72C150.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._blockedTypes;
    }

    [Token(Token = "0x6003874")]
    [Address(RVA = "0x1C83550", Offset = "0x1C81F50", VA = "0x181C83550")]
    public void RunScenarionTimeChecks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003874 token=0x6003874 RVA=0x1C83550");
    }

    [Token(Token = "0x6003875")]
    [Address(RVA = "0x1C835D0", Offset = "0x1C81FD0", VA = "0x181C835D0")]
    public bool IsZoneBlockFor(BotZone zone, WildSpawnType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003875 token=0x6003875 RVA=0x1C835D0");
    }

    [Token(Token = "0x6003876")]
    [Address(RVA = "0x1C83730", Offset = "0x1C82130", VA = "0x181C83730")]
    public void BotSpawned(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003876 token=0x6003876 RVA=0x1C83730");
    }

    [Token(Token = "0x6003877")]
    [Address(RVA = "0x1C83840", Offset = "0x1C82240", VA = "0x181C83840")]
    public void ClearByTypeAll(WildSpawnType wildSpawnType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003877 token=0x6003877 RVA=0x1C83840");
    }

    [Token(Token = "0x6003878")]
    [Address(RVA = "0x1C83BA0", Offset = "0x1C825A0", VA = "0x181C83BA0")]
    public void ClearZone(BotZone zone, WildSpawnType wildSpawnType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003878 token=0x6003878 RVA=0x1C83BA0");
    }

    [Token(Token = "0x6003879")]
    [Address(RVA = "0x1C83EE0", Offset = "0x1C828E0", VA = "0x181C83EE0")]
    public void UnBlockZoneFor(BotZone botZone, WildSpawnType spawnType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003879 token=0x6003879 RVA=0x1C83EE0");
    }

    [Token(Token = "0x600387A")]
    [Address(RVA = "0x1C83F90", Offset = "0x1C82990", VA = "0x181C83F90")]
    public void BlockZoneFor(BotZone botZone, WildSpawnType spawnType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600387A token=0x600387A RVA=0x1C83F90");
    }

    [Token(Token = "0x600387B")]
    [Address(RVA = "0x1C84260", Offset = "0x1C82C60", VA = "0x181C84260")]
    public DebugZoneInfoStruct GetDebugData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600387B token=0x600387B RVA=0x1C84260");
    }

    [Token(Token = "0x600387C")]
    [Address(RVA = "0x1C84290", Offset = "0x1C82C90", VA = "0x181C84290")]
    public int GetHour()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600387C token=0x600387C RVA=0x1C84290");
    }

    [Token(Token = "0x600387D")]
    [Address(RVA = "0x1C842E0", Offset = "0x1C82CE0", VA = "0x181C842E0")]
    public void LeaveAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600387D token=0x600387D RVA=0x1C842E0");
    }

    [Token(Token = "0x600387E")]
    [Address(RVA = "0x1C844D0", Offset = "0x1C82ED0", VA = "0x181C844D0")]
    public void ClearForPlaces(int waveEscortCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600387E token=0x600387E RVA=0x1C844D0");
    }

    [Token(Token = "0x600387F")]
    [Address(RVA = "0x1C84D10", Offset = "0x1C83710", VA = "0x181C84D10")]
    public void BlockAllZonesSimpleTypes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600387F token=0x600387F RVA=0x1C84D10");
    }

    [Token(Token = "0x6003880")]
    [Address(RVA = "0x1C84E20", Offset = "0x1C83820", VA = "0x181C84E20")]
    public void UnBlockAllZonesAsDay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003880 token=0x6003880 RVA=0x1C84E20");
    }

    [Token(Token = "0x6003881")]
    [Address(RVA = "0x1C84F30", Offset = "0x1C83930", VA = "0x181C84F30")]
    public void ClearZoneAndBlockForSimlpe(BotZone botZone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003881 token=0x6003881 RVA=0x1C84F30");
    }

    [Token(Token = "0x6003882")]
    [Address(RVA = "0x1C850B0", Offset = "0x1C83AB0", VA = "0x181C850B0")]
    private int ConvertToMinutes(float remain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003882 token=0x6003882 RVA=0x1C850B0");
    }

    [Token(Token = "0x6003883")]
    [Address(RVA = "0x1C83730", Offset = "0x1C82130", VA = "0x181C83730")]
    private void OnBotAdd(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003883 token=0x6003883 RVA=0x1C83730");
    }

    [Token(Token = "0x6003884")]
    [Address(RVA = "0x1C850E0", Offset = "0x1C83AE0", VA = "0x181C850E0")]
    private void DayBlocks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003884 token=0x6003884 RVA=0x1C850E0");
    }

    [Token(Token = "0x6003885")]
    [Address(RVA = "0x1C85250", Offset = "0x1C83C50", VA = "0x181C85250")]
    private void NightBlocks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003885 token=0x6003885 RVA=0x1C85250");
    }

    [Token(Token = "0x6003886")]
    [Address(RVA = "0x1C83550", Offset = "0x1C81F50", VA = "0x181C83550")]
    private void TimeCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003886 token=0x6003886 RVA=0x1C83550");
    }

    [Token(Token = "0x6003887")]
    [Address(RVA = "0x1C85370", Offset = "0x1C83D70", VA = "0x181C85370")]
    private void BlockAndClear(WildSpawnType type, float blockPeriodSec = -1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003887 token=0x6003887 RVA=0x1C85370");
    }

    [Token(Token = "0x6003888")]
    [Address(RVA = "0x1C85540", Offset = "0x1C83F40", VA = "0x181C85540")]
    private void BlockAllFor(WildSpawnType typeToBlock)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003888 token=0x6003888 RVA=0x1C85540");
    }

    [Token(Token = "0x6003889")]
    [Address(RVA = "0x1C85800", Offset = "0x1C84200", VA = "0x181C85800")]
    private void UnBlockAllZoneFor(WildSpawnType typeToBlock)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003889 token=0x6003889 RVA=0x1C85800");
    }

    [Token(Token = "0x600388A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnBotRemove(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600388A token=0x600388A RVA=0x6C2000");
    }

    [Token(Token = "0x600388B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600388B token=0x600388B RVA=0x6C2000");
    }
}

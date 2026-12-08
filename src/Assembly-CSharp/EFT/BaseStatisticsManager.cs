// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using EFT.Counters;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001CE2")]
public abstract class BaseStatisticsManager : HealthStatisticsManager, IStatisticsManager
{
    [Token(Token = "0x2001CE3")]
    [CompilerGenerated]
    private sealed class _003CCo_CalculateExperience_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400A9E4")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400A9E5")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400A9E6")]
        [FieldOffset(Offset = "0x20")]
        public BaseStatisticsManager _003C_003E4__this;

        [Token(Token = "0x17001C96")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600BEBB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEBB token=0x600BEBB RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001C97")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600BEBD")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEBD token=0x600BEBD RVA=0x765DD0"); }
        }

        [Token(Token = "0x600BEB8")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_CalculateExperience_003Ed__28(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEB8 token=0x600BEB8 RVA=0x6C2010");
        }

        [Token(Token = "0x600BEB9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEB9 token=0x600BEB9 RVA=0x6C2000");
        }

        [Token(Token = "0x600BEBA")]
        [Address(RVA = "0x931D70", Offset = "0x930770", VA = "0x180931D70", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEBA token=0x600BEBA RVA=0x931D70");
        }

        [Token(Token = "0x600BEBC")]
        [Address(RVA = "0x932180", Offset = "0x930B80", VA = "0x180932180", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEBC token=0x600BEBC RVA=0x932180");
        }
    }

    [Token(Token = "0x400A9CD")]
    private const int HEALTH_EXP_SHOW_VALUE = 10;

    [Token(Token = "0x400A9CE")]
    private const float CALL_DELAY = 1f;

    [Token(Token = "0x400A9CF")]
    private const string BEAR_GROUP = "Bear";

    [Token(Token = "0x400A9D0")]
    private const string USEC_GROUP = "Usec";

    [Token(Token = "0x400A9D1")]
    private const string ANY_PMC_GROUP = "AnyPmc";

    [Token(Token = "0x400A9D2")]
    private const string SCAV_GROUP = "Savage";

    [Token(Token = "0x400A9D3")]
    private const string ANY_GROUP = "Any";

    [Token(Token = "0x400A9D4")]
    private const string ENEMY_GROUP = "Enemy";

    [Token(Token = "0x400A9D5")]
    private const string BOT_GROUP = "Bot";

    [Token(Token = "0x400A9D6")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action m_OnUniqueLoot;

    [Token(Token = "0x400A9D7")]
    [FieldOffset(Offset = "0x60")]
    protected Player Player;

    [Token(Token = "0x400A9D8")]
    [FieldOffset(Offset = "0x68")]
    private readonly HashSet<string> _lootedItemsIds;

    [Token(Token = "0x400A9D9")]
    [FieldOffset(Offset = "0x70")]
    private readonly HashSet<string> _foundItemsIds;

    [Token(Token = "0x400A9DA")]
    [FieldOffset(Offset = "0x78")]
    private int _lastReachedFireIndex;

    [Token(Token = "0x400A9DB")]
    [FieldOffset(Offset = "0x7C")]
    private float _totalHealValue;

    [Token(Token = "0x400A9DC")]
    [FieldOffset(Offset = "0x80")]
    private float _totalEnergyValue;

    [Token(Token = "0x400A9DD")]
    [FieldOffset(Offset = "0x84")]
    private float _totalHydrationValue;

    [Token(Token = "0x400A9DE")]
    [FieldOffset(Offset = "0x88")]
    private DateTime _startTime;

    [Token(Token = "0x400A9DF")]
    [FieldOffset(Offset = "0x90")]
    private int _lootingExp;

    [Token(Token = "0x400A9E0")]
    [FieldOffset(Offset = "0x94")]
    private int _searchingExp;

    [Token(Token = "0x400A9E1")]
    [FieldOffset(Offset = "0x98")]
    protected Coroutine _calculateExpCoroutine;

    [Token(Token = "0x400A9E2")]
    [FieldOffset(Offset = "0xA0")]
    protected Dictionary<CountersCollection.Identifier, long> _stackableObjectsStartCount;

    [Token(Token = "0x400A9E3")]
    [FieldOffset(Offset = "0xA8")]
    protected Action _unsubFromStatisticsEvents;

    [Token(Token = "0x17001C95")]
    public TimeSpan CurrentSessionLength
    {
        [Token(Token = "0x600BE9F")]
        [Address(RVA = "0x929190", Offset = "0x927B90", VA = "0x180929190", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE9F token=0x600BE9F RVA=0x929190"); }
    }

    [Token(Token = "0x1400023B")]
    public event Action OnUniqueLoot
    {
        [Token(Token = "0x600BE9D")]
        [Address(RVA = "0x928FB0", Offset = "0x9279B0", VA = "0x180928FB0", Slot = "26")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE9D token=0x600BE9D RVA=0x928FB0"); }
        [Token(Token = "0x600BE9E")]
        [Address(RVA = "0x9290A0", Offset = "0x927AA0", VA = "0x1809290A0", Slot = "27")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE9E token=0x600BE9E RVA=0x9290A0"); }
    }

    [Token(Token = "0x600BEA0")]
    [Address(RVA = "0x929230", Offset = "0x927C30", VA = "0x180929230", Slot = "15")]
    public void Init(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEA0 token=0x600BEA0 RVA=0x929230");
    }

    [Token(Token = "0x600BEA1")]
    [Address(RVA = "0x9292B0", Offset = "0x927CB0", VA = "0x1809292B0")]
    [IteratorStateMachine(typeof(_003CCo_CalculateExperience_003Ed__28))]
    private IEnumerator Co_CalculateExperience()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEA1 token=0x600BEA1 RVA=0x9292B0");
    }

    [Token(Token = "0x600BEA2")]
    [Address(RVA = "0x929350", Offset = "0x927D50", VA = "0x180929350", Slot = "4")]
    public override void BeginStatisticsSession()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEA2 token=0x600BEA2 RVA=0x929350");
    }

    [Token(Token = "0x600BEA3")]
    [Address(RVA = "0x9299E0", Offset = "0x9283E0", VA = "0x1809299E0", Slot = "28")]
    public virtual void EndStatisticsSession(ExitStatus exitStatus, float pastTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEA3 token=0x600BEA3 RVA=0x9299E0");
    }

    [Token(Token = "0x600BEA4")]
    [Address(RVA = "0x92B1F0", Offset = "0x929BF0", VA = "0x18092B1F0")]
    protected void FillOverallCounters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEA4 token=0x600BEA4 RVA=0x92B1F0");
    }

    [Token(Token = "0x600BEA5")]
    [Address(RVA = "0x92B520", Offset = "0x929F20", VA = "0x18092B520")]
    public static void ForeachItems(Item item, Action<Item, bool> action, bool grab = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEA5 token=0x600BEA5 RVA=0x92B520");
    }

    [Token(Token = "0x600BEA6")]
    [Address(RVA = "0x92B720", Offset = "0x92A120", VA = "0x18092B720", Slot = "18")]
    public void OnGrabLoot(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEA6 token=0x600BEA6 RVA=0x92B720");
    }

    [Token(Token = "0x600BEA7")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "29")]
    protected virtual bool IsNeedWriteLootExperience()
    {
        // Reimplemented token=0x0600BEA7 nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x600BEA8")]
    [Address(RVA = "0x92B7B0", Offset = "0x92A1B0", VA = "0x18092B7B0")]
    private void OnLootItem(Item item, bool grab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEA8 token=0x600BEA8 RVA=0x92B7B0");
    }

    [Token(Token = "0x600BEA9")]
    [Address(RVA = "0x92C340", Offset = "0x92AD40", VA = "0x18092C340", Slot = "22")]
    public void OnInteractWithLootContainer(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEA9 token=0x600BEA9 RVA=0x92C340");
    }

    [Token(Token = "0x600BEAA")]
    [Address(RVA = "0x92C730", Offset = "0x92B130", VA = "0x18092C730")]
    protected void OnItemFound(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEAA token=0x600BEAA RVA=0x92C730");
    }

    [Token(Token = "0x600BEAB")]
    [Address(RVA = "0x92C740", Offset = "0x92B140", VA = "0x18092C740", Slot = "19")]
    public void AddDoorExperience(bool breached)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEAB token=0x600BEAB RVA=0x92C740");
    }

    [Token(Token = "0x600BEAC")]
    [Address(RVA = "0x92C8E0", Offset = "0x92B2E0", VA = "0x18092C8E0", Slot = "30")]
    public virtual void OnEnemyKill(
        DamageInfo damage,
        EDamageType lethalDamageType,
        EBodyPart bodyPart,
        EPlayerSide playerSide,
        WildSpawnType role,
        string playerAccountId,
        string playerProfileId,
        string playerName,
        string groupId,
        int level,
        int killExp,
        float distance,
        int hour,
        List<string> targetEquipment,
        HealthEffects enemyEffects,
        List<string> zoneIds,
        bool isFriendly,
        bool isAI,
        string[] enemyBuffs
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEAC token=0x600BEAC RVA=0x92C8E0");
    }

    [Token(Token = "0x600BEAD")]
    [Address(RVA = "0x92F2F0", Offset = "0x92DCF0", VA = "0x18092F2F0", Slot = "31")]
    public virtual void OnEnemyDamage(
        DamageInfo damage,
        EBodyPart bodyPart,
        string playerProfileId,
        EPlayerSide playerSide,
        WildSpawnType role,
        string groupId,
        float fullHealth,
        bool isHeavyDamage,
        float distance,
        int hour,
        List<string> targetEquipment,
        HealthEffects enemyEffects,
        List<string> zoneIds,
        string[] enemyBuffs
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEAD token=0x600BEAD RVA=0x92F2F0");
    }

    [Token(Token = "0x600BEAE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "32")]
    public virtual void AddSide(List<string> side, EPlayerSide playerSide, string playerProfileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEAE token=0x600BEAE RVA=0x6C2000");
    }

    [Token(Token = "0x600BEAF")]
    [Address(RVA = "0x930440", Offset = "0x92EE40", VA = "0x180930440", Slot = "23")]
    public void OnShot(Weapon weapon, Ammo ammo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEAF token=0x600BEAF RVA=0x930440");
    }

    [Token(Token = "0x600BEB0")]
    [Address(RVA = "0x930530", Offset = "0x92EF30", VA = "0x180930530")]
    private void OnShotCheckRSP(Weapon weapon, Ammo ammo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEB0 token=0x600BEB0 RVA=0x930530");
    }

    [Token(Token = "0x600BEB1")]
    [Address(RVA = "0x930870", Offset = "0x92F270", VA = "0x180930870")]
    protected void AddTriggerExperience(string id, int experience)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEB1 token=0x600BEB1 RVA=0x930870");
    }

    [Token(Token = "0x600BEB2")]
    [Address(RVA = "0x930F00", Offset = "0x92F900", VA = "0x180930F00", Slot = "33")]
    protected virtual void OnDeath(Player player, IPlayer lastAggressor, DamageInfo damage, EBodyPart part)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEB2 token=0x600BEB2 RVA=0x930F00");
    }

    [Token(Token = "0x600BEB3")]
    [Address(RVA = "0x9313D0", Offset = "0x92FDD0", VA = "0x1809313D0")]
    private void ShowLootingNotification(int exp, bool grab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEB3 token=0x600BEB3 RVA=0x9313D0");
    }

    [Token(Token = "0x600BEB4")]
    [Address(RVA = "0x9313F0", Offset = "0x92FDF0", VA = "0x1809313F0")]
    private Dictionary<CountersCollection.Identifier, long> GetStackableObjectsCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEB4 token=0x600BEB4 RVA=0x9313F0");
    }

    [Token(Token = "0x600BEB5")]
    [Address(RVA = "0x9319A0", Offset = "0x9303A0", VA = "0x1809319A0")]
    private void MarkItemsAsFoundedAndLooted(Inventory inventory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEB5 token=0x600BEB5 RVA=0x9319A0");
    }

    [Token(Token = "0x600BEB6")]
    [Address(RVA = "0x931C20", Offset = "0x930620", VA = "0x180931C20", Slot = "24")]
    public void OnGroupMemberConnected(Inventory inventory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEB6 token=0x600BEB6 RVA=0x931C20");
    }

    [Token(Token = "0x600BEB7")]
    [Address(RVA = "0x931C30", Offset = "0x930630", VA = "0x180931C30")]
    protected BaseStatisticsManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEB7 token=0x600BEB7 RVA=0x931C30");
    }
}

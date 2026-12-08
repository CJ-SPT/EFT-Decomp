// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001CE7")]
public sealed class DumbStatisticsManager : IStatisticsManager
{
    [Token(Token = "0x2001CE8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x400A9ED")]
        [FieldOffset(Offset = "0x10")]
        public DumbStatisticsManager _003C_003E4__this;

        [Token(Token = "0x400A9EE")]
        [FieldOffset(Offset = "0x18")]
        public Item item;

        [Token(Token = "0x600BEDD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEDD token=0x600BEDD RVA=0x6C2000");
        }

        [Token(Token = "0x600BEDE")]
        [Address(RVA = "0x9342D0", Offset = "0x932CD0", VA = "0x1809342D0")]
        internal void _003COnGrabLoot_003Eb__0(Item itemInternal, bool b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEDE token=0x600BEDE RVA=0x9342D0");
        }
    }

    [Token(Token = "0x400A9E9")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action m_OnUniqueLoot;

    [Token(Token = "0x400A9EA")]
    [FieldOffset(Offset = "0x18")]
    private Player _player;

    [Token(Token = "0x400A9EB")]
    [FieldOffset(Offset = "0x20")]
    private readonly HashSet<string> _lootedItemsIds;

    [Token(Token = "0x400A9EC")]
    [FieldOffset(Offset = "0x28")]
    private DateTime _startTime;

    [Token(Token = "0x17001C98")]
    public TimeSpan CurrentSessionLength
    {
        [Token(Token = "0x600BED1")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BED1 token=0x600BED1 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x1400023C")]
    public event Action OnUniqueLoot
    {
        [Token(Token = "0x600BECF")]
        [Address(RVA = "0x9338E0", Offset = "0x9322E0", VA = "0x1809338E0", Slot = "15")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BECF token=0x600BECF RVA=0x9338E0"); }
        [Token(Token = "0x600BED0")]
        [Address(RVA = "0x9339D0", Offset = "0x9323D0", VA = "0x1809339D0", Slot = "16")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BED0 token=0x600BED0 RVA=0x9339D0"); }
    }

    [Token(Token = "0x600BED2")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30", Slot = "4")]
    public void Init(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BED2 token=0x600BED2 RVA=0x759C30");
    }

    [Token(Token = "0x600BED3")]
    [Address(RVA = "0x933AC0", Offset = "0x9324C0", VA = "0x180933AC0", Slot = "5")]
    public void BeginStatisticsSession()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BED3 token=0x600BED3 RVA=0x933AC0");
    }

    [Token(Token = "0x600BED4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void EndStatisticsSession(ExitStatus exitStatus, float pastTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BED4 token=0x600BED4 RVA=0x6C2000");
    }

    [Token(Token = "0x600BED5")]
    [Address(RVA = "0x933E20", Offset = "0x932820", VA = "0x180933E20", Slot = "7")]
    public void OnGrabLoot(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BED5 token=0x600BED5 RVA=0x933E20");
    }

    [Token(Token = "0x600BED6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void AddDoorExperience(bool breached)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BED6 token=0x600BED6 RVA=0x6C2000");
    }

    [Token(Token = "0x600BED7")]
    [Address(RVA = "0x933F90", Offset = "0x932990", VA = "0x180933F90", Slot = "9")]
    public void OnEnemyKill(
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BED7 token=0x600BED7 RVA=0x933F90");
    }

    [Token(Token = "0x600BED8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public void OnEnemyDamage(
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BED8 token=0x600BED8 RVA=0x6C2000");
    }

    [Token(Token = "0x600BED9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public void OnShot(Weapon weapon, Ammo ammo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BED9 token=0x600BED9 RVA=0x6C2000");
    }

    [Token(Token = "0x600BEDA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public void OnInteractWithLootContainer(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEDA token=0x600BEDA RVA=0x6C2000");
    }

    [Token(Token = "0x600BEDB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    public void OnGroupMemberConnected(Inventory inventory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEDB token=0x600BEDB RVA=0x6C2000");
    }

    [Token(Token = "0x600BEDC")]
    [Address(RVA = "0x934210", Offset = "0x932C10", VA = "0x180934210")]
    public DumbStatisticsManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEDC token=0x600BEDC RVA=0x934210");
    }
}

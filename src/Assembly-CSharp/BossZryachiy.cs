// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002FC")]
public class BossZryachiy : ABossLogic
{
    [Token(Token = "0x4000F9C")]
    public const int MAX_RESPAWNS = 3;

    [Token(Token = "0x4000F9D")]
    private const float MAX_GRENADE_LAUNCHER = 600f;

    [Token(Token = "0x4000F9E")]
    [FieldOffset(Offset = "0x20")]
    private AIPlaceInfo _controllbalePlace;

    [Token(Token = "0x4000F9F")]
    [FieldOffset(Offset = "0x28")]
    private HashSet<IPlayer> _personsWithCard;

    [Token(Token = "0x4000FA0")]
    [FieldOffset(Offset = "0x30")]
    private int _respawnedSupports;

    [Token(Token = "0x4000FA1")]
    [FieldOffset(Offset = "0x38")]
    private readonly HashSet<int> _firstAttackers;

    [Token(Token = "0x4000FA2")]
    [FieldOffset(Offset = "0x40")]
    private float _nextPeriodCheck;

    [Token(Token = "0x4000FA3")]
    [FieldOffset(Offset = "0x44")]
    private readonly float BOSS_ZRYACHIY_ADD_TO_ENEMY_SQRT;

    [Token(Token = "0x4000FA4")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool IsManyEnemy__BackingField;

    [Token(Token = "0x1700045B")]
    public bool IsManyEnemy
    {
        [Token(Token = "0x60012BC")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060012BC nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsManyEnemy__BackingField;
        }
        [Token(Token = "0x60012BD")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060012BD nativeRVA=0x751BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsManyEnemy__BackingField = value;
        }
    }

    [Token(Token = "0x60012BE")]
    [Address(RVA = "0x751BD0", Offset = "0x7505D0", VA = "0x180751BD0")]
    public BossZryachiy(BotOwner owner, BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012BE token=0x60012BE RVA=0x751BD0");
    }

    [Token(Token = "0x60012BF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public override void SetPatrolMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012BF token=0x60012BF RVA=0x6C2000");
    }

    [Token(Token = "0x60012C0")]
    [Address(RVA = "0x751D60", Offset = "0x750760", VA = "0x180751D60", Slot = "5")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C0 token=0x60012C0 RVA=0x751D60");
    }

    [Token(Token = "0x60012C1")]
    [Address(RVA = "0x7525C0", Offset = "0x750FC0", VA = "0x1807525C0")]
    public void AddEnemy(IPlayer person)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C1 token=0x60012C1 RVA=0x7525C0");
    }

    [Token(Token = "0x60012C2")]
    [Address(RVA = "0x7528F0", Offset = "0x7512F0", VA = "0x1807528F0", Slot = "6")]
    public override void BossLogicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C2 token=0x60012C2 RVA=0x7528F0");
    }

    [Token(Token = "0x60012C3")]
    [Address(RVA = "0x752F50", Offset = "0x751950", VA = "0x180752F50")]
    public bool HaveHitFrom(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C3 token=0x60012C3 RVA=0x752F50");
    }

    [Token(Token = "0x60012C4")]
    [Address(RVA = "0x753010", Offset = "0x751A10", VA = "0x180753010")]
    public void MarkEnemyAsFirstAttacker(int personId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C4 token=0x60012C4 RVA=0x753010");
    }

    [Token(Token = "0x60012C5")]
    [Address(RVA = "0x753080", Offset = "0x751A80", VA = "0x180753080")]
    private void OnBeingHit(DamageInfo damageinfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C5 token=0x60012C5 RVA=0x753080");
    }

    [Token(Token = "0x60012C6")]
    [Address(RVA = "0x753650", Offset = "0x752050", VA = "0x180753650")]
    private void OnSoundPlayed(IPlayer player, Vector3 position, float power, AISoundType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C6 token=0x60012C6 RVA=0x753650");
    }

    [Token(Token = "0x60012C7")]
    [Address(RVA = "0x753A70", Offset = "0x752470", VA = "0x180753A70")]
    private void OnGetHit(DamageInfo damage, EBodyPart arg2, float arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C7 token=0x60012C7 RVA=0x753A70");
    }

    [Token(Token = "0x60012C8")]
    [Address(RVA = "0x753B10", Offset = "0x752510", VA = "0x180753B10")]
    private void AddEnemiesWithGroup(DamageInfo damageinfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C8 token=0x60012C8 RVA=0x753B10");
    }

    [Token(Token = "0x60012C9")]
    [Address(RVA = "0x753EA0", Offset = "0x7528A0", VA = "0x180753EA0")]
    private void OnFollowerGetHit(DamageInfo damage, EBodyPart part, float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012C9 token=0x60012C9 RVA=0x753EA0");
    }

    [Token(Token = "0x60012CA")]
    [Address(RVA = "0x7541A0", Offset = "0x752BA0", VA = "0x1807541A0")]
    private void OnFollowerStatusChange(IBotOwner follower, FollowerStatusChange st)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012CA token=0x60012CA RVA=0x7541A0");
    }

    [Token(Token = "0x60012CB")]
    [Address(RVA = "0x754480", Offset = "0x752E80", VA = "0x180754480")]
    private void SubscribeToHit(IBotOwner follower)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012CB token=0x60012CB RVA=0x754480");
    }

    [Token(Token = "0x60012CC")]
    [Address(RVA = "0x7545C0", Offset = "0x752FC0", VA = "0x1807545C0")]
    private void TryRespawnHelp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012CC token=0x60012CC RVA=0x7545C0");
    }

    [Token(Token = "0x60012CD")]
    [Address(RVA = "0x754770", Offset = "0x753170", VA = "0x180754770")]
    private void OnPlayerExit(Player obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012CD token=0x60012CD RVA=0x754770");
    }

    [Token(Token = "0x60012CE")]
    [Address(RVA = "0x754770", Offset = "0x753170", VA = "0x180754770")]
    private void OnPlayerEnter(Player obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012CE token=0x60012CE RVA=0x754770");
    }

    [Token(Token = "0x60012CF")]
    [Address(RVA = "0x7547C0", Offset = "0x7531C0", VA = "0x1807547C0")]
    private void RefreshAllEnemiesAtZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012CF token=0x60012CF RVA=0x7547C0");
    }

    [Token(Token = "0x60012D0")]
    [Address(RVA = "0x754890", Offset = "0x753290", VA = "0x180754890")]
    private void OnFollowerBeenKilledByAggressor(Player player, IPlayer lastaggressor, DamageInfo damageinfo, EBodyPart part)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012D0 token=0x60012D0 RVA=0x754890");
    }

    [Token(Token = "0x60012D1")]
    [Address(RVA = "0x754950", Offset = "0x753350", VA = "0x180754950")]
    private void KillSmb(Player player, IPlayer lastaggressor, DamageInfo damageinfo, EBodyPart part)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012D1 token=0x60012D1 RVA=0x754950");
    }

    [Token(Token = "0x60012D2")]
    [Address(RVA = "0x754890", Offset = "0x753290", VA = "0x180754890")]
    private void OnBeenKilledByAggressor(Player player, IPlayer lastaggressor, DamageInfo damageinfo, EBodyPart part)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012D2 token=0x60012D2 RVA=0x754890");
    }

    [Token(Token = "0x60012D3")]
    [Address(RVA = "0x754D70", Offset = "0x753770", VA = "0x180754D70", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012D3 token=0x60012D3 RVA=0x754D70");
    }

    [Token(Token = "0x60012D4")]
    [Address(RVA = "0x7554F0", Offset = "0x753EF0", VA = "0x1807554F0")]
    [CompilerGenerated]
    private void _003CBossLogicUpdate_003Eg__CheckIsEnemyClose_007C16_0(IPlayer info, BotOwner closestBot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012D4 token=0x60012D4 RVA=0x7554F0");
    }

    [Token(Token = "0x60012D5")]
    [Address(RVA = "0x755920", Offset = "0x754320", VA = "0x180755920")]
    [CompilerGenerated]
    private void _003CTryRespawnHelp_003Eb__26_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012D5 token=0x60012D5 RVA=0x755920");
    }

    [Token(Token = "0x60012D6")]
    [Address(RVA = "0x755B20", Offset = "0x754520", VA = "0x180755B20")]
    [CompilerGenerated]
    private bool _003CRefreshAllEnemiesAtZone_003Eb__29_0(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012D6 token=0x60012D6 RVA=0x755B20");
    }
}

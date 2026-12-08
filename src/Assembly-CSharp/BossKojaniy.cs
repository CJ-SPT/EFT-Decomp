// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x20002E1")]
public class BossKojaniy : BossWithStayFollowersPosition<FollowerKojaniyLayersStrategy, BossKojaniyLayersStrategy>, IBossKojaniy
{
    [Serializable]
    [Token(Token = "0x20002E2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000F11")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000F12")]
        [FieldOffset(Offset = "0x8")]
        public static Func<AIPlaceInfo, bool> _003C_003E9__39_0;

        [Token(Token = "0x4000F13")]
        [FieldOffset(Offset = "0x10")]
        public static Func<AIPlaceInfo, bool> _003C_003E9__39_2;

        [Token(Token = "0x4000F14")]
        [FieldOffset(Offset = "0x18")]
        public static Func<PatrolWay, bool> _003C_003E9__39_1;

        [Token(Token = "0x60011C0")]
        [Address(RVA = "0x73C6D0", Offset = "0x73B0D0", VA = "0x18073C6D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011C0 token=0x60011C0 RVA=0x73C6D0");
        }

        [Token(Token = "0x60011C1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011C1 token=0x60011C1 RVA=0x6C2000");
        }

        [Token(Token = "0x60011C2")]
        [Address(RVA = "0x73C770", Offset = "0x73B170", VA = "0x18073C770")]
        internal bool _003CSetPatrolMode_003Eb__39_0(AIPlaceInfo x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011C2 token=0x60011C2 RVA=0x73C770");
        }

        [Token(Token = "0x60011C3")]
        [Address(RVA = "0x73C800", Offset = "0x73B200", VA = "0x18073C800")]
        internal bool _003CSetPatrolMode_003Eb__39_2(AIPlaceInfo x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011C3 token=0x60011C3 RVA=0x73C800");
        }

        [Token(Token = "0x60011C4")]
        [Address(RVA = "0x73C890", Offset = "0x73B290", VA = "0x18073C890")]
        internal bool _003CSetPatrolMode_003Eb__39_1(PatrolWay x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011C4 token=0x60011C4 RVA=0x73C890");
        }
    }

    [Token(Token = "0x20002E3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass47_0
    {
        [Token(Token = "0x4000F15")]
        [FieldOffset(Offset = "0x10")]
        public KeyValuePair<IPlayer, EnemyInfo> enemyInfo;

        [Token(Token = "0x4000F16")]
        [FieldOffset(Offset = "0x20")]
        public BossKojaniy _003C_003E4__this;

        [Token(Token = "0x60011C5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass47_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011C5 token=0x60011C5 RVA=0x6C2000");
        }

        [Token(Token = "0x60011C6")]
        [Address(RVA = "0x73C8B0", Offset = "0x73B2B0", VA = "0x18073C8B0")]
        internal void _003COnPlayerEnter_003Eg__ReportTask_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011C6 token=0x60011C6 RVA=0x73C8B0");
        }
    }

    [Token(Token = "0x4000EFC")]
    private const float DIST_TO_C = 40f;

    [Token(Token = "0x4000EFD")]
    private const string LOOT_ID = "Lootable_kojaniy";

    [Token(Token = "0x4000EFE")]
    private const float SDIST_NEAR_LOOT = 225f;

    [Token(Token = "0x4000EFF")]
    private const float MIN_DIST_TO_ENEMY_SQRT = 100f;

    [Token(Token = "0x4000F00")]
    private const float RND_OFFST = 10f;

    [Token(Token = "0x4000F01")]
    private const float Y_OFFSET = 3f;

    [Token(Token = "0x4000F02")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action m_OnThrowRequest;

    [Token(Token = "0x4000F03")]
    [FieldOffset(Offset = "0x58")]
    private readonly List<Vector3> _controlPoins;

    [Token(Token = "0x4000F04")]
    [FieldOffset(Offset = "0x60")]
    private float _nextTimeCheckWannaFight;

    [Token(Token = "0x4000F05")]
    [FieldOffset(Offset = "0x64")]
    private float _nextTimeCheckWannaSupress;

    [Token(Token = "0x4000F06")]
    [FieldOffset(Offset = "0x68")]
    private Vector3 _tarketToLook;

    [Token(Token = "0x4000F07")]
    [FieldOffset(Offset = "0x74")]
    private Vector3 _lastCorerecalc;

    [Token(Token = "0x4000F08")]
    [FieldOffset(Offset = "0x80")]
    private Vector3 closestPosLeft;

    [Token(Token = "0x4000F09")]
    [FieldOffset(Offset = "0x8C")]
    private Vector3 closestPosRight;

    [Token(Token = "0x4000F0A")]
    [FieldOffset(Offset = "0x98")]
    private Vector3 posToTarget;

    [Token(Token = "0x4000F0B")]
    [FieldOffset(Offset = "0xA4")]
    private float _supressRequestTakenTime;

    [Token(Token = "0x4000F0C")]
    [FieldOffset(Offset = "0xA8")]
    private readonly Vector3 _offsetCorePosition;

    [Token(Token = "0x4000F0D")]
    [FieldOffset(Offset = "0xB8")]
    private AIPlaceInfo _cellWithLoot;

    [Token(Token = "0x4000F0E")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private new Action m_OnPositionsRecalculated;

    [Token(Token = "0x4000F0F")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private Vector3 LootPosition__BackingField;

    [Token(Token = "0x4000F10")]
    [FieldOffset(Offset = "0xD4")]
    [CompilerGenerated]
    private bool ShallAttack__BackingField;

    [Token(Token = "0x17000444")]
    public Vector3 LootPosition
    {
        [Token(Token = "0x60011A2")]
        [Address(RVA = "0x72C600", Offset = "0x72B000", VA = "0x18072C600", Slot = "34")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011A2 token=0x60011A2 RVA=0x72C600"); }
        [Token(Token = "0x60011A3")]
        [Address(RVA = "0x72C620", Offset = "0x72B020", VA = "0x18072C620")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011A3 token=0x60011A3 RVA=0x72C620"); }
    }

    [Token(Token = "0x17000445")]
    public bool ShallAttack
    {
        [Token(Token = "0x60011A4")]
        [Address(RVA = "0x1969BE0", Offset = "0x19685E0", VA = "0x181969BE0", Slot = "35")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060011A4 nativeRVA=0x1969BE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShallAttack__BackingField;
        }
        [Token(Token = "0x60011A5")]
        [Address(RVA = "0x1969BF0", Offset = "0x19685F0", VA = "0x181969BF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060011A5 nativeRVA=0x1969BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShallAttack__BackingField = value;
        }
    }

    [Token(Token = "0x1400001F")]
    public event Action OnThrowRequest
    {
        [Token(Token = "0x600119E")]
        [Address(RVA = "0x245B550", Offset = "0x2459F50", VA = "0x18245B550", Slot = "31")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600119E token=0x600119E RVA=0x245B550"); }
        [Token(Token = "0x600119F")]
        [Address(RVA = "0x245B640", Offset = "0x245A040", VA = "0x18245B640", Slot = "32")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600119F token=0x600119F RVA=0x245B640"); }
    }

    [Token(Token = "0x14000020")]
    public override event Action OnPositionsRecalculated
    {
        [Token(Token = "0x60011A0")]
        [Address(RVA = "0x245B730", Offset = "0x245A130", VA = "0x18245B730", Slot = "16")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011A0 token=0x60011A0 RVA=0x245B730"); }
        [Token(Token = "0x60011A1")]
        [Address(RVA = "0x245B830", Offset = "0x245A230", VA = "0x18245B830", Slot = "17")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011A1 token=0x60011A1 RVA=0x245B830"); }
    }

    [Token(Token = "0x600119C")]
    [Address(RVA = "0x245AC00", Offset = "0x2459600", VA = "0x18245AC00")]
    [CanBeNull]
    public static Dictionary<BotOwner, Vector3> CalcOptimalPositions2(List<Vector3> positions, List<BotOwner> bots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600119C token=0x600119C RVA=0x245AC00");
    }

    [Token(Token = "0x600119D")]
    [Address(RVA = "0x245B110", Offset = "0x2459B10", VA = "0x18245B110")]
    public static Dictionary<IBotOwner, Vector3> CalcOptimalPositions(List<Vector3> positions, List<IBotOwner> bots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600119D token=0x600119D RVA=0x245B110");
    }

    [Token(Token = "0x60011A6")]
    [Address(RVA = "0x245B930", Offset = "0x245A330", VA = "0x18245B930")]
    public BossKojaniy([NotNull] BotOwner owner, [NotNull] BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011A6 token=0x60011A6 RVA=0x245B930");
    }

    [Token(Token = "0x60011A7")]
    [Address(RVA = "0x245BBA0", Offset = "0x245A5A0", VA = "0x18245BBA0", Slot = "26")]
    public bool CanStartSuppress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011A7 token=0x60011A7 RVA=0x245BBA0");
    }

    [Token(Token = "0x60011A8")]
    [Address(RVA = "0x245BC30", Offset = "0x245A630", VA = "0x18245BC30", Slot = "28")]
    public bool ISeeEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011A8 token=0x60011A8 RVA=0x245BC30");
    }

    [Token(Token = "0x60011A9")]
    [Address(RVA = "0x1ADA6D0", Offset = "0x1AD90D0", VA = "0x181ADA6D0", Slot = "20")]
    public override Vector3 GetTargetToLook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011A9 token=0x60011A9 RVA=0x1ADA6D0");
    }

    [Token(Token = "0x60011AA")]
    [Address(RVA = "0x245BC80", Offset = "0x245A680", VA = "0x18245BC80", Slot = "38")]
    public void SetWannaFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011AA token=0x60011AA RVA=0x245BC80");
    }

    [Token(Token = "0x60011AB")]
    [Address(RVA = "0x245BD70", Offset = "0x245A770", VA = "0x18245BD70", Slot = "37")]
    public bool IsRunning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011AB token=0x60011AB RVA=0x245BD70");
    }

    [Token(Token = "0x60011AC")]
    [Address(RVA = "0x245BEA0", Offset = "0x245A8A0", VA = "0x18245BEA0", Slot = "4")]
    public override void SetPatrolMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011AC token=0x60011AC RVA=0x245BEA0");
    }

    [Token(Token = "0x60011AD")]
    [Address(RVA = "0x245CDB0", Offset = "0x245B7B0", VA = "0x18245CDB0", Slot = "30")]
    public bool TooManyEnemies()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011AD token=0x60011AD RVA=0x245CDB0");
    }

    [Token(Token = "0x60011AE")]
    [Address(RVA = "0x245CE10", Offset = "0x245B810", VA = "0x18245CE10", Slot = "5")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011AE token=0x60011AE RVA=0x245CE10");
    }

    [Token(Token = "0x60011AF")]
    [Address(RVA = "0x245CF40", Offset = "0x245B940", VA = "0x18245CF40", Slot = "6")]
    public override void BossLogicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011AF token=0x60011AF RVA=0x245CF40");
    }

    [Token(Token = "0x60011B0")]
    [Address(RVA = "0x245D060", Offset = "0x245BA60", VA = "0x18245D060", Slot = "25")]
    public void SupressRequestTaken()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B0 token=0x60011B0 RVA=0x245D060");
    }

    [Token(Token = "0x60011B1")]
    [Address(RVA = "0x245D0C0", Offset = "0x245BAC0", VA = "0x18245D0C0", Slot = "7")]
    public override void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B1 token=0x60011B1 RVA=0x245D0C0");
    }

    [Token(Token = "0x60011B2")]
    [Address(RVA = "0x245DDC0", Offset = "0x245C7C0", VA = "0x18245DDC0", Slot = "21")]
    protected override void SetLogicToFollower(FollowerKojaniyLayersStrategy followerLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B2 token=0x60011B2 RVA=0x245DDC0");
    }

    [Token(Token = "0x60011B3")]
    [Address(RVA = "0x245DEF0", Offset = "0x245C8F0", VA = "0x18245DEF0", Slot = "22")]
    protected override void FindPositionsForFollowers(bool anyway)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B3 token=0x60011B3 RVA=0x245DEF0");
    }

    [Token(Token = "0x60011B4")]
    [Address(RVA = "0x245EF30", Offset = "0x245D930", VA = "0x18245EF30")]
    private void OnPlayerEnter(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B4 token=0x60011B4 RVA=0x245EF30");
    }

    [Token(Token = "0x60011B5")]
    [Address(RVA = "0x245F3B0", Offset = "0x245DDB0", VA = "0x18245F3B0")]
    private void OnBulletNear(BotOwner bot, IPlayer source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B5 token=0x60011B5 RVA=0x245F3B0");
    }

    [Token(Token = "0x60011B6")]
    [Address(RVA = "0x245F3C0", Offset = "0x245DDC0", VA = "0x18245F3C0")]
    private void OnGoalEnemyChanged(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B6 token=0x60011B6 RVA=0x245F3C0");
    }

    [Token(Token = "0x60011B7")]
    [Address(RVA = "0x245F420", Offset = "0x245DE20", VA = "0x18245F420")]
    private void CheckWannaFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B7 token=0x60011B7 RVA=0x245F420");
    }

    [Token(Token = "0x60011B8")]
    [Address(RVA = "0x245FF50", Offset = "0x245E950", VA = "0x18245FF50")]
    private void CheckEndFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B8 token=0x60011B8 RVA=0x245FF50");
    }

    [Token(Token = "0x60011B9")]
    [Address(RVA = "0x2460180", Offset = "0x245EB80", VA = "0x182460180")]
    private void EndFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B9 token=0x60011B9 RVA=0x2460180");
    }

    [Token(Token = "0x60011BA")]
    [Address(RVA = "0x2460190", Offset = "0x245EB90", VA = "0x182460190")]
    private void UpdatePositions(bool anyway)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011BA token=0x60011BA RVA=0x2460190");
    }

    [Token(Token = "0x60011BB")]
    [Address(RVA = "0x2460200", Offset = "0x245EC00", VA = "0x182460200")]
    private List<Vector3> ClosestPoints(int count, List<Vector3> posiblePositions, Vector3 closestTo, Vector3 enemyPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011BB token=0x60011BB RVA=0x2460200");
    }

    [Token(Token = "0x60011BC")]
    [Address(RVA = "0x24606F0", Offset = "0x245F0F0", VA = "0x1824606F0")]
    private void CheckRecalcCore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011BC token=0x60011BC RVA=0x24606F0");
    }

    [Token(Token = "0x60011BD")]
    [Address(RVA = "0x2460750", Offset = "0x245F150", VA = "0x182460750")]
    private void CheckWannaAskSuppress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011BD token=0x60011BD RVA=0x2460750");
    }

    [Token(Token = "0x60011BE")]
    [Address(RVA = "0x2460950", Offset = "0x245F350", VA = "0x182460950", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011BE token=0x60011BE RVA=0x2460950");
    }

    [Token(Token = "0x60011BF")]
    [Address(RVA = "0x2460C60", Offset = "0x245F660", VA = "0x182460C60", Slot = "39")]
    public bool IsNearLoot(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011BF token=0x60011BF RVA=0x2460C60");
    }
}

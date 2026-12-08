// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002F1")]
public class BossSectantPriest : BossWithStayFollowersPosition<SectantWarriorLayersStrategy, BossKojaniyLayersStrategy>
{
    [Serializable]
    [Token(Token = "0x20002F2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000F69")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000F6A")]
        [FieldOffset(Offset = "0x8")]
        public static Func<IBotOwner, bool> _003C_003E9__45_0;

        [Token(Token = "0x6001260")]
        [Address(RVA = "0x749A60", Offset = "0x748460", VA = "0x180749A60")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001260 token=0x6001260 RVA=0x749A60");
        }

        [Token(Token = "0x6001261")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001261 token=0x6001261 RVA=0x6C2000");
        }

        [Token(Token = "0x6001262")]
        [Address(RVA = "0x749B00", Offset = "0x748500", VA = "0x180749B00")]
        internal bool _003CGetSecondClose_003Eb__45_0(IBotOwner x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001262 token=0x6001262 RVA=0x749B00");
        }
    }

    [Token(Token = "0x20002F3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass31_0
    {
        [Token(Token = "0x4000F6B")]
        [FieldOffset(Offset = "0x10")]
        public Player arg1Player;

        [Token(Token = "0x6001263")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass31_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001263 token=0x6001263 RVA=0x6C2000");
        }

        [Token(Token = "0x6001264")]
        [Address(RVA = "0x749B80", Offset = "0x748580", VA = "0x180749B80")]
        internal bool _003CHaveFollower_003Eb__0(IBotOwner x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001264 token=0x6001264 RVA=0x749B80");
        }
    }

    [Token(Token = "0x20002F4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass45_0
    {
        [Token(Token = "0x4000F6C")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 pos;

        [Token(Token = "0x6001265")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass45_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001265 token=0x6001265 RVA=0x6C2000");
        }

        [Token(Token = "0x6001266")]
        [Address(RVA = "0x749BF0", Offset = "0x7485F0", VA = "0x180749BF0")]
        internal float _003CGetSecondClose_003Eb__1(IBotOwner x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001266 token=0x6001266 RVA=0x749BF0");
        }
    }

    [Token(Token = "0x4000F5A")]
    private const float CENTER_OFFSET = 14f;

    [Token(Token = "0x4000F5B")]
    private const float DIST_TO_BOSS_PATROL = 33f;

    [Token(Token = "0x4000F5C")]
    private const float DIST_TO_TALK = 30f;

    [Token(Token = "0x4000F5D")]
    private const float GROUP_PERIOD_KNIFE = 8f;

    [Token(Token = "0x4000F5E")]
    private const float MAX_DELAY_TO_SUPPORT_SEC = 8f;

    [Token(Token = "0x4000F5F")]
    private const float MIN_DELAY_TO_SUPPORT_SEC = 1f;

    [Token(Token = "0x4000F60")]
    private const float PERIOD_CAN_CHNAGE_TO_MELEE = 15f;

    [Token(Token = "0x4000F61")]
    [FieldOffset(Offset = "0x50")]
    private float _nextTimeCheckWannaFight;

    [Token(Token = "0x4000F62")]
    [FieldOffset(Offset = "0x58")]
    private readonly Dictionary<int, float> _startHitTarget;

    [Token(Token = "0x4000F63")]
    [FieldOffset(Offset = "0x60")]
    private readonly Vector3 _centerOffset;

    [Token(Token = "0x4000F64")]
    [FieldOffset(Offset = "0x6C")]
    private bool _prevDistLess30;

    [Token(Token = "0x4000F65")]
    [FieldOffset(Offset = "0x70")]
    private float _checkByDistPeriod;

    [Token(Token = "0x4000F66")]
    [FieldOffset(Offset = "0x74")]
    private float _changeToMeleeFromSupport;

    [Token(Token = "0x4000F67")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private new Action m_OnPositionsRecalculated;

    [Token(Token = "0x4000F68")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action m_OnRemoveFollower;

    [Token(Token = "0x17000456")]
    public new BotOwner Owner
    {
        [Token(Token = "0x6001244")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001244 token=0x6001244 RVA=0x747140"); }
    }

    [Token(Token = "0x14000025")]
    public override event Action OnPositionsRecalculated
    {
        [Token(Token = "0x6001240")]
        [Address(RVA = "0x746D60", Offset = "0x745760", VA = "0x180746D60", Slot = "16")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001240 token=0x6001240 RVA=0x746D60"); }
        [Token(Token = "0x6001241")]
        [Address(RVA = "0x746E50", Offset = "0x745850", VA = "0x180746E50", Slot = "17")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001241 token=0x6001241 RVA=0x746E50"); }
    }

    [Token(Token = "0x14000026")]
    public event Action OnRemoveFollower
    {
        [Token(Token = "0x6001242")]
        [Address(RVA = "0x746F40", Offset = "0x745940", VA = "0x180746F40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001242 token=0x6001242 RVA=0x746F40"); }
        [Token(Token = "0x6001243")]
        [Address(RVA = "0x747040", Offset = "0x745A40", VA = "0x180747040")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001243 token=0x6001243 RVA=0x747040"); }
    }

    [Token(Token = "0x6001245")]
    [Address(RVA = "0x747150", Offset = "0x745B50", VA = "0x180747150")]
    public BossSectantPriest(BotOwner owner, BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001245 token=0x6001245 RVA=0x747150");
    }

    [Token(Token = "0x6001246")]
    [Address(RVA = "0x7472D0", Offset = "0x745CD0", VA = "0x1807472D0")]
    public void StartAttackWithKnife(BotOwner hitter, Vector3 enemyPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001246 token=0x6001246 RVA=0x7472D0");
    }

    [Token(Token = "0x6001247")]
    [Address(RVA = "0x7475F0", Offset = "0x745FF0", VA = "0x1807475F0")]
    public void StartRunAway()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001247 token=0x6001247 RVA=0x7475F0");
    }

    [Token(Token = "0x6001248")]
    [Address(RVA = "0x747620", Offset = "0x746020", VA = "0x180747620")]
    public void StartHitPLayer(Player trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001248 token=0x6001248 RVA=0x747620");
    }

    [Token(Token = "0x6001249")]
    [Address(RVA = "0x746CE0", Offset = "0x7456E0", VA = "0x180746CE0", Slot = "20")]
    public override Vector3 GetTargetToLook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001249 token=0x6001249 RVA=0x746CE0");
    }

    [Token(Token = "0x600124A")]
    [Address(RVA = "0x7477B0", Offset = "0x7461B0", VA = "0x1807477B0", Slot = "4")]
    public override void SetPatrolMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600124A token=0x600124A RVA=0x7477B0");
    }

    [Token(Token = "0x600124B")]
    [Address(RVA = "0x7478F0", Offset = "0x7462F0", VA = "0x1807478F0", Slot = "6")]
    public override void BossLogicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600124B token=0x600124B RVA=0x7478F0");
    }

    [Token(Token = "0x600124C")]
    [Address(RVA = "0x747A80", Offset = "0x746480", VA = "0x180747A80")]
    public void FollowerUnderAttack(BotOwner attackedWarriod)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600124C token=0x600124C RVA=0x747A80");
    }

    [Token(Token = "0x600124D")]
    [Address(RVA = "0x748020", Offset = "0x746A20", VA = "0x180748020")]
    public void TriggerPressedBy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600124D token=0x600124D RVA=0x748020");
    }

    [Token(Token = "0x600124E")]
    [Address(RVA = "0x748210", Offset = "0x746C10", VA = "0x180748210")]
    public void AllFollowersDoAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600124E token=0x600124E RVA=0x748210");
    }

    [Token(Token = "0x600124F")]
    [Address(RVA = "0x748400", Offset = "0x746E00", VA = "0x180748400")]
    public bool HaveFollower(Player arg1Player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600124F token=0x600124F RVA=0x748400");
    }

    [Token(Token = "0x6001250")]
    [Address(RVA = "0x748550", Offset = "0x746F50", VA = "0x180748550")]
    public bool ShallAttack(Player arg1Player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001250 token=0x6001250 RVA=0x748550");
    }

    [Token(Token = "0x6001251")]
    [Address(RVA = "0x7485C0", Offset = "0x746FC0", VA = "0x1807485C0")]
    public bool CanHit(Player trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001251 token=0x6001251 RVA=0x7485C0");
    }

    [Token(Token = "0x6001252")]
    [Address(RVA = "0x7486D0", Offset = "0x7470D0", VA = "0x1807486D0")]
    public void FollowerTalkCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001252 token=0x6001252 RVA=0x7486D0");
    }

    [Token(Token = "0x6001253")]
    [Address(RVA = "0x748750", Offset = "0x747150", VA = "0x180748750")]
    public void ChangeToMeleeFromSUpport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001253 token=0x6001253 RVA=0x748750");
    }

    [Token(Token = "0x6001254")]
    [Address(RVA = "0x7487B0", Offset = "0x7471B0", VA = "0x1807487B0")]
    public bool CanChangeToMeleeFromSupport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001254 token=0x6001254 RVA=0x7487B0");
    }

    [Token(Token = "0x6001255")]
    [Address(RVA = "0x748810", Offset = "0x747210", VA = "0x180748810", Slot = "21")]
    protected override void SetLogicToFollower(SectantWarriorLayersStrategy followerLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001255 token=0x6001255 RVA=0x748810");
    }

    [Token(Token = "0x6001256")]
    [Address(RVA = "0x748840", Offset = "0x747240", VA = "0x180748840", Slot = "24")]
    protected override void SubRemoveFollower(IBotOwner botOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001256 token=0x6001256 RVA=0x748840");
    }

    [Token(Token = "0x6001257")]
    [Address(RVA = "0x748920", Offset = "0x747320", VA = "0x180748920", Slot = "23")]
    protected override void SubAddFollower(IBotOwner botOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001257 token=0x6001257 RVA=0x748920");
    }

    [Token(Token = "0x6001258")]
    [Address(RVA = "0x748A70", Offset = "0x747470", VA = "0x180748A70", Slot = "22")]
    protected override void FindPositionsForFollowers(bool anyway)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001258 token=0x6001258 RVA=0x748A70");
    }

    [Token(Token = "0x6001259")]
    [Address(RVA = "0x7490F0", Offset = "0x747AF0", VA = "0x1807490F0")]
    private void FollowerDied(EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001259 token=0x6001259 RVA=0x7490F0");
    }

    [Token(Token = "0x600125A")]
    [Address(RVA = "0x749100", Offset = "0x747B00", VA = "0x180749100")]
    private void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600125A token=0x600125A RVA=0x749100");
    }

    [Token(Token = "0x600125B")]
    [Address(RVA = "0x749230", Offset = "0x747C30", VA = "0x180749230")]
    private void OnFollowerGrenadeThrowComplete(ThrowWeap obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600125B token=0x600125B RVA=0x749230");
    }

    [Token(Token = "0x600125C")]
    [Address(RVA = "0x749260", Offset = "0x747C60", VA = "0x180749260")]
    private void CheckEnemyDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600125C token=0x600125C RVA=0x749260");
    }

    [Token(Token = "0x600125D")]
    [Address(RVA = "0x749300", Offset = "0x747D00", VA = "0x180749300")]
    private IBotOwner GetSecondClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600125D token=0x600125D RVA=0x749300");
    }

    [Token(Token = "0x600125E")]
    [Address(RVA = "0x749700", Offset = "0x748100", VA = "0x180749700")]
    private void UpdatePositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600125E token=0x600125E RVA=0x749700");
    }

    [Token(Token = "0x600125F")]
    [Address(RVA = "0x749760", Offset = "0x748160", VA = "0x180749760")]
    private void CheckFollowersCoversNearMe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600125F token=0x600125F RVA=0x749760");
    }
}

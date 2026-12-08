// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;

[Token(Token = "0x2000302")]
public class BotFollower : BotData
{
    [Token(Token = "0x4000FB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private PatrolDataFollower _patrolDataFollower;

    [Token(Token = "0x4000FB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private BotFollowerFight _botFollowerFight;

    [Token(Token = "0x4000FB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<IBossToFollow> m_OnBossFinded;

    [Token(Token = "0x4000FB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<Player> m_OnBossDead;

    [Token(Token = "0x4000FB4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private IBossToFollow BossToFollow__BackingField;

    [Token(Token = "0x4000FB5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private int Index__BackingField;

    [Token(Token = "0x4000FB6")]
    private const float BLACK_DIVISION_SPAWN_GROUP_SEC = 10f;

    [Token(Token = "0x17000477")]
    public IBossToFollow BossToFollow
    {
        [Token(Token = "0x6001324")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001324 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BossToFollow__BackingField;
        }
        [Token(Token = "0x6001325")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001325 token=0x6001325 RVA=0x72C160"); }
    }

    [Token(Token = "0x17000478")]
    public PatrolDataFollower PatrolDataFollower
    {
        [Token(Token = "0x6001326")]
        [Address(RVA = "0x759B20", Offset = "0x758520", VA = "0x180759B20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001326 token=0x6001326 RVA=0x759B20"); }
        [Token(Token = "0x6001327")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001327 token=0x6001327 RVA=0x759C30"); }
    }

    [Token(Token = "0x17000479")]
    public BotFollowerFight BotFollowerFight
    {
        [Token(Token = "0x6001328")]
        [Address(RVA = "0x759C90", Offset = "0x758690", VA = "0x180759C90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001328 token=0x6001328 RVA=0x759C90"); }
        [Token(Token = "0x6001329")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001329 token=0x6001329 RVA=0x710A20"); }
    }

    [Token(Token = "0x1700047A")]
    public bool HaveBoss
    {
        [Token(Token = "0x600132A")]
        [Address(RVA = "0x759DA0", Offset = "0x7587A0", VA = "0x180759DA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600132A token=0x600132A RVA=0x759DA0"); }
    }

    [Token(Token = "0x1700047B")]
    public int Index
    {
        [Token(Token = "0x600132B")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600132B nativeRVA=0x759E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Index__BackingField;
        }
        [Token(Token = "0x600132C")]
        [Address(RVA = "0x759E10", Offset = "0x758810", VA = "0x180759E10")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x0600132C nativeRVA=0x759E10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Index__BackingField = value;
        }
    }

    [Token(Token = "0x1700047C")]
    public virtual bool NeedToProtectBoss
    {
        [Token(Token = "0x600132D")]
        [Address(RVA = "0x759E20", Offset = "0x758820", VA = "0x180759E20", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600132D token=0x600132D RVA=0x759E20"); }
    }

    [Token(Token = "0x1700047D")]
    public int FollowersTargetCount
    {
        [Token(Token = "0x600132E")]
        [Address(RVA = "0x759EC0", Offset = "0x7588C0", VA = "0x180759EC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600132E token=0x600132E RVA=0x759EC0"); }
    }

    [Token(Token = "0x1400002B")]
    public event Action<IBossToFollow> OnBossFinded
    {
        [Token(Token = "0x6001320")]
        [Address(RVA = "0x7596E0", Offset = "0x7580E0", VA = "0x1807596E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001320 token=0x6001320 RVA=0x7596E0"); }
        [Token(Token = "0x6001321")]
        [Address(RVA = "0x7597F0", Offset = "0x7581F0", VA = "0x1807597F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001321 token=0x6001321 RVA=0x7597F0"); }
    }

    [Token(Token = "0x1400002C")]
    public event Action<Player> OnBossDead
    {
        [Token(Token = "0x6001322")]
        [Address(RVA = "0x759900", Offset = "0x758300", VA = "0x180759900")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001322 token=0x6001322 RVA=0x759900"); }
        [Token(Token = "0x6001323")]
        [Address(RVA = "0x759A10", Offset = "0x758410", VA = "0x180759A10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001323 token=0x6001323 RVA=0x759A10"); }
    }

    [Token(Token = "0x600131F")]
    [Address(RVA = "0x7595B0", Offset = "0x757FB0", VA = "0x1807595B0")]
    public static BotFollower Create(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600131F token=0x600131F RVA=0x7595B0");
    }

    [Token(Token = "0x600132F")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotFollower(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600132F token=0x600132F RVA=0x700780");
    }

    [Token(Token = "0x6001330")]
    [Address(RVA = "0x759F10", Offset = "0x758910", VA = "0x180759F10")]
    private void OnStartLookToBody(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001330 token=0x6001330 RVA=0x759F10");
    }

    [Token(Token = "0x6001331")]
    [Address(RVA = "0x759FB0", Offset = "0x7589B0", VA = "0x180759FB0", Slot = "5")]
    public virtual void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001331 token=0x6001331 RVA=0x759FB0");
    }

    [Token(Token = "0x6001332")]
    [Address(RVA = "0x75A170", Offset = "0x758B70", VA = "0x18075A170")]
    public void TryFindBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001332 token=0x6001332 RVA=0x75A170");
    }

    [Token(Token = "0x6001333")]
    [Address(RVA = "0x75A270", Offset = "0x758C70", VA = "0x18075A270")]
    private void FindBossSecond()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001333 token=0x6001333 RVA=0x75A270");
    }

    [Token(Token = "0x6001334")]
    [Address(RVA = "0x75A280", Offset = "0x758C80", VA = "0x18075A280", Slot = "6")]
    public virtual void SetToFollow(IBossToFollow boss, int index, bool changeLogicMode = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001334 token=0x6001334 RVA=0x75A280");
    }

    [Token(Token = "0x6001335")]
    [Address(RVA = "0x75AF30", Offset = "0x759930", VA = "0x18075AF30")]
    public void DrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001335 token=0x6001335 RVA=0x75AF30");
    }

    [Token(Token = "0x6001336")]
    [Address(RVA = "0x75B230", Offset = "0x759C30", VA = "0x18075B230")]
    public void DrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001336 token=0x6001336 RVA=0x75B230");
    }

    [Token(Token = "0x6001337")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public virtual void Update(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001337 token=0x6001337 RVA=0x6C2000");
    }

    [Token(Token = "0x6001338")]
    [Address(RVA = "0x75B290", Offset = "0x759C90", VA = "0x18075B290")]
    private bool IsBlackDivisionSeasonSpawnBind(IBossToFollow boss, bool isFirstBind)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001338 token=0x6001338 RVA=0x75B290");
    }

    [Token(Token = "0x6001339")]
    [Address(RVA = "0x75B3C0", Offset = "0x759DC0", VA = "0x18075B3C0")]
    protected void BossFindAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001339 token=0x6001339 RVA=0x75B3C0");
    }

    [Token(Token = "0x600133A")]
    [Address(RVA = "0x75B520", Offset = "0x759F20", VA = "0x18075B520")]
    private void FindPlayerBoss([Optional] float? maxDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600133A token=0x600133A RVA=0x75B520");
    }

    [Token(Token = "0x600133B")]
    [Address(RVA = "0x75BAA0", Offset = "0x75A4A0", VA = "0x18075BAA0")]
    private bool TryFindAIBoss([Optional] float? maxDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600133B token=0x600133B RVA=0x75BAA0");
    }

    [Token(Token = "0x600133C")]
    [Address(RVA = "0x75C8C0", Offset = "0x75B2C0", VA = "0x18075C8C0")]
    private void OnPlayerDead(Player player, IPlayer lastAggressor, DamageInfo damageInfo, EBodyPart part)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600133C token=0x600133C RVA=0x75C8C0");
    }

    [Token(Token = "0x600133D")]
    [Address(RVA = "0x75C8E0", Offset = "0x75B2E0", VA = "0x18075C8E0")]
    private void PeacefulActions(BotsPairData pairData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600133D token=0x600133D RVA=0x75C8E0");
    }

    [Token(Token = "0x600133E")]
    [Address(RVA = "0x75C990", Offset = "0x75B390", VA = "0x18075C990", Slot = "8")]
    public virtual bool Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600133E token=0x600133E RVA=0x75C990");
    }
}

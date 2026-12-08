// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.SynchronizableObjects;
using Il2CppDummyDll;

[Token(Token = "0x20002E9")]
public class BossPartisan : ABossLogic
{
    [Serializable]
    [Token(Token = "0x20002EA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000F3E")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000F3F")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BodyPartCollider, bool> _003C_003E9__28_0;

        [Token(Token = "0x60011F2")]
        [Address(RVA = "0x742060", Offset = "0x740A60", VA = "0x180742060")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011F2 token=0x60011F2 RVA=0x742060");
        }

        [Token(Token = "0x60011F3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011F3 token=0x60011F3 RVA=0x6C2000");
        }

        [Token(Token = "0x60011F4")]
        [Address(RVA = "0x742100", Offset = "0x740B00", VA = "0x180742100")]
        internal bool _003CApplyShot_003Eb__28_0(BodyPartCollider x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011F4 token=0x60011F4 RVA=0x742100");
        }
    }

    [Token(Token = "0x4000F2B")]
    [FieldOffset(Offset = "0x20")]
    private float _lastMinesPlantComplete;

    [Token(Token = "0x4000F2C")]
    [FieldOffset(Offset = "0x28")]
    private AIPeriodAction _period;

    [Token(Token = "0x4000F2D")]
    [FieldOffset(Offset = "0x30")]
    private AIPlaceInfo _lastUsing;

    [Token(Token = "0x4000F2E")]
    [FieldOffset(Offset = "0x38")]
    private bool _willAttackZeroKarma;

    [Token(Token = "0x4000F2F")]
    [FieldOffset(Offset = "0x39")]
    private bool _isWorstFinded;

    [Token(Token = "0x4000F30")]
    [FieldOffset(Offset = "0x3A")]
    private bool _isFirstCheck;

    [Token(Token = "0x4000F31")]
    private const float SDIST_TO_PERSUIT_SAVAGE = 90000f;

    [Token(Token = "0x4000F32")]
    private const float CHANCE_TO_ATTACK_ZERO_KARMA = 120f;

    [Token(Token = "0x4000F33")]
    public const float SAVAGE_KARMA_TO_SEARCH = 0.5f;

    [Token(Token = "0x4000F34")]
    [FieldOffset(Offset = "0x3C")]
    private float SAVAGE_LOW_KARMA_TO_FIRST_KILL;

    [Token(Token = "0x4000F35")]
    [FieldOffset(Offset = "0x40")]
    private float _lastExtraDamage;

    [Token(Token = "0x4000F36")]
    [FieldOffset(Offset = "0x44")]
    private bool _isMinesPrewarmed;

    [Token(Token = "0x4000F37")]
    private const int DAMAGE_TO_HEAD = 20;

    [Token(Token = "0x4000F38")]
    private const int MAX_PREWARERPLANTED = 20;

    [Token(Token = "0x4000F39")]
    private const float SDIST_PREWARM = 2500f;

    [Token(Token = "0x4000F3A")]
    public const float SDIST_SAFE_PREWARM = 81f;

    [Token(Token = "0x4000F3B")]
    public const float MINES_RADIUS = 50f;

    [Token(Token = "0x4000F3C")]
    [FieldOffset(Offset = "0x48")]
    private List<AIMinePoint> _listOfPrewarms;

    [Token(Token = "0x4000F3D")]
    [FieldOffset(Offset = "0x50")]
    private EBossPartisanEnemyType _partisanEnemyType;

    [Token(Token = "0x1700044B")]
    public EBossPartisanEnemyType PartisanEnemyType
    {
        [Token(Token = "0x60011E4")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80")]
        get
        {
            // Reimplemented token=0x060011E4 nativeRVA=0x73EC80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._partisanEnemyType;
        }
    }

    [Token(Token = "0x60011E5")]
    [Address(RVA = "0x73EC90", Offset = "0x73D690", VA = "0x18073EC90")]
    public BossPartisan(BotOwner owner, BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E5 token=0x60011E5 RVA=0x73EC90");
    }

    [Token(Token = "0x60011E6")]
    [Address(RVA = "0x73F050", Offset = "0x73DA50", VA = "0x18073F050")]
    private void PeriodSetInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E6 token=0x60011E6 RVA=0x73F050");
    }

    [Token(Token = "0x60011E7")]
    [Address(RVA = "0x740430", Offset = "0x73EE30", VA = "0x180740430")]
    public static bool CanPersuit(IPlayer player, BotSettingsComponents bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E7 token=0x60011E7 RVA=0x740430");
    }

    [Token(Token = "0x60011E8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public override void SetPatrolMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E8 token=0x60011E8 RVA=0x6C2000");
    }

    [Token(Token = "0x60011E9")]
    [Address(RVA = "0x740520", Offset = "0x73EF20", VA = "0x180740520", Slot = "5")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E9 token=0x60011E9 RVA=0x740520");
    }

    [Token(Token = "0x60011EA")]
    [Address(RVA = "0x7407F0", Offset = "0x73F1F0", VA = "0x1807407F0")]
    private void CheckKnife()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011EA token=0x60011EA RVA=0x7407F0");
    }

    [Token(Token = "0x60011EB")]
    [Address(RVA = "0x7408F0", Offset = "0x73F2F0", VA = "0x1807408F0")]
    private void OnEnemyHitted(BotOwner arg1, Player target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011EB token=0x60011EB RVA=0x7408F0");
    }

    [Token(Token = "0x60011EC")]
    [Address(RVA = "0x740900", Offset = "0x73F300", VA = "0x180740900")]
    protected void ApplyShot(Player player, bool lethal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011EC token=0x60011EC RVA=0x740900");
    }

    [Token(Token = "0x60011ED")]
    [Address(RVA = "0x7411F0", Offset = "0x73FBF0", VA = "0x1807411F0")]
    private void OnTripwireChangeState(TripwireSynchronizableObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011ED token=0x60011ED RVA=0x7411F0");
    }

    [Token(Token = "0x60011EE")]
    [Address(RVA = "0x7412C0", Offset = "0x73FCC0", VA = "0x1807412C0")]
    private void PrewarmMines()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011EE token=0x60011EE RVA=0x7412C0");
    }

    [Token(Token = "0x60011EF")]
    [Address(RVA = "0x741B90", Offset = "0x740590", VA = "0x180741B90", Slot = "6")]
    public override void BossLogicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011EF token=0x60011EF RVA=0x741B90");
    }

    [Token(Token = "0x60011F0")]
    [Address(RVA = "0x741D00", Offset = "0x740700", VA = "0x180741D00", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011F0 token=0x60011F0 RVA=0x741D00");
    }

    [Token(Token = "0x60011F1")]
    [Address(RVA = "0x741F40", Offset = "0x740940", VA = "0x180741F40")]
    public int EnemiesAtClosestsZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011F1 token=0x60011F1 RVA=0x741F40");
    }
}

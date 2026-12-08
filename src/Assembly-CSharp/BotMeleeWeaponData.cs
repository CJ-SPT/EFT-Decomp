// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000370")]
public class BotMeleeWeaponData : BotData
{
    [Token(Token = "0x4001202")]
    private const float BIG_PERIOD = 10f;

    [Token(Token = "0x4001203")]
    private const float CHANCE_TO_SAY = 100f;

    [Token(Token = "0x4001204")]
    private const float SDIST_TOO_CLOSE = 4f;

    [Token(Token = "0x4001205")]
    private const float SMAPLE_DIST = 2.6f;

    [Token(Token = "0x4001206")]
    private const float TOOFAR_BASE_PATH_DIST = 2f;

    [Token(Token = "0x4001207")]
    [FieldOffset(Offset = "0x18")]
    private readonly float TRY_HIT_PERIOD_FALSE;

    [Token(Token = "0x4001208")]
    [FieldOffset(Offset = "0x1C")]
    private bool _debugComboEnabled;

    [Token(Token = "0x4001209")]
    [FieldOffset(Offset = "0x20")]
    private float FAR_DIST;

    [Token(Token = "0x400120A")]
    [FieldOffset(Offset = "0x24")]
    private float MID_DIST;

    [Token(Token = "0x400120B")]
    [FieldOffset(Offset = "0x28")]
    private float farRecalc;

    [Token(Token = "0x400120C")]
    [FieldOffset(Offset = "0x2C")]
    private float midRecalc;

    [Token(Token = "0x400120D")]
    [FieldOffset(Offset = "0x30")]
    private float closeRecalc;

    [Token(Token = "0x400120E")]
    [FieldOffset(Offset = "0x34")]
    private float midRecalcZZ;

    [Token(Token = "0x400120F")]
    [FieldOffset(Offset = "0x38")]
    private float closeRecalcZZ;

    [Token(Token = "0x4001210")]
    [FieldOffset(Offset = "0x3C")]
    private Vector3 _lastTarget;

    [Token(Token = "0x4001211")]
    private const float NO_RECAL_CAUSE_TOO_CLOSE = 0.09f;

    [Token(Token = "0x4001212")]
    [FieldOffset(Offset = "0x48")]
    private bool _lastCanHitResult;

    [Token(Token = "0x4001213")]
    [FieldOffset(Offset = "0x50")]
    private Vector3[] _pathToRun;

    [Token(Token = "0x4001214")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private bool MeleeWeaponEquipped__BackingField;

    [Token(Token = "0x4001215")]
    [FieldOffset(Offset = "0x59")]
    [CompilerGenerated]
    private bool HaveMelee__BackingField;

    [Token(Token = "0x4001216")]
    [FieldOffset(Offset = "0x5C")]
    private float _runPathCheck;

    [Token(Token = "0x4001217")]
    [FieldOffset(Offset = "0x60")]
    private float _nextTryHitTime;

    [Token(Token = "0x4001218")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private IKnifeController KnifeController__BackingField;

    [Token(Token = "0x4001219")]
    [FieldOffset(Offset = "0x70")]
    private Vector3[] _lastCalcPath;

    [Token(Token = "0x400121A")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action<BotOwner, Player> m_OnEnemyHitted;

    [Token(Token = "0x400121B")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action<BotOwner> m_OnTryHit;

    [Token(Token = "0x400121C")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private float LastTimeEnemyHit__BackingField;

    [Token(Token = "0x400121D")]
    [FieldOffset(Offset = "0x8C")]
    public bool Running;

    [Token(Token = "0x400121E")]
    [FieldOffset(Offset = "0x8D")]
    private bool _useZigZag;

    [Token(Token = "0x400121F")]
    [FieldOffset(Offset = "0x8E")]
    [CompilerGenerated]
    private bool ShallEndRun__BackingField;

    [Token(Token = "0x170004FE")]
    public bool MeleeWeaponEquipped
    {
        [Token(Token = "0x6001693")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001693 nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MeleeWeaponEquipped__BackingField;
        }
        [Token(Token = "0x6001694")]
        [Address(RVA = "0xC20920", Offset = "0xC1F320", VA = "0x180C20920")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001694 nativeRVA=0xC20920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MeleeWeaponEquipped__BackingField = value;
        }
    }

    [Token(Token = "0x170004FF")]
    public bool HaveMelee
    {
        [Token(Token = "0x6001695")]
        [Address(RVA = "0xBFC750", Offset = "0xBFB150", VA = "0x180BFC750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001695 nativeRVA=0xBFC750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveMelee__BackingField;
        }
        [Token(Token = "0x6001696")]
        [Address(RVA = "0xC20930", Offset = "0xC1F330", VA = "0x180C20930")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001696 nativeRVA=0xC20930.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveMelee__BackingField = value;
        }
    }

    [Token(Token = "0x17000500")]
    private bool UseMeleeCombos
    {
        [Token(Token = "0x6001697")]
        [Address(RVA = "0xC20940", Offset = "0xC1F340", VA = "0x180C20940")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001697 token=0x6001697 RVA=0xC20940"); }
    }

    [Token(Token = "0x17000501")]
    public IKnifeController KnifeController
    {
        [Token(Token = "0x6001698")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001698 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.KnifeController__BackingField;
        }
        [Token(Token = "0x6001699")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001699 token=0x6001699 RVA=0x722840"); }
    }

    [Token(Token = "0x17000502")]
    private float DIST_TO_HIT
    {
        [Token(Token = "0x600169E")]
        [Address(RVA = "0xC20DE0", Offset = "0xC1F7E0", VA = "0x180C20DE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600169E token=0x600169E RVA=0xC20DE0"); }
    }

    [Token(Token = "0x17000503")]
    private float DIST_TO_STOP_SPRINT
    {
        [Token(Token = "0x600169F")]
        [Address(RVA = "0xC20E20", Offset = "0xC1F820", VA = "0x180C20E20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600169F token=0x600169F RVA=0xC20E20"); }
    }

    [Token(Token = "0x17000504")]
    private float TRY_HIT_PERIOD
    {
        [Token(Token = "0x60016A0")]
        [Address(RVA = "0xC20E60", Offset = "0xC1F860", VA = "0x180C20E60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016A0 token=0x60016A0 RVA=0xC20E60"); }
    }

    [Token(Token = "0x17000505")]
    public bool meleeOptimize
    {
        [Token(Token = "0x60016A1")]
        [Address(RVA = "0xC20EA0", Offset = "0xC1F8A0", VA = "0x180C20EA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016A1 token=0x60016A1 RVA=0xC20EA0"); }
    }

    [Token(Token = "0x17000506")]
    public float LastTimeEnemyHit
    {
        [Token(Token = "0x60016A2")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060016A2 nativeRVA=0x8094C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastTimeEnemyHit__BackingField;
        }
        [Token(Token = "0x60016A3")]
        [Address(RVA = "0x8094D0", Offset = "0x807ED0", VA = "0x1808094D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060016A3 nativeRVA=0x8094D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastTimeEnemyHit__BackingField = value;
        }
    }

    [Token(Token = "0x17000507")]
    public bool ShallEndRun
    {
        [Token(Token = "0x60016A4")]
        [Address(RVA = "0xC20EE0", Offset = "0xC1F8E0", VA = "0x180C20EE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060016A4 nativeRVA=0xC20EE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShallEndRun__BackingField;
        }
        [Token(Token = "0x60016A5")]
        [Address(RVA = "0xC20EF0", Offset = "0xC1F8F0", VA = "0x180C20EF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060016A5 nativeRVA=0xC20EF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShallEndRun__BackingField = value;
        }
    }

    [Token(Token = "0x1400003A")]
    public event Action<BotOwner, Player> OnEnemyHitted
    {
        [Token(Token = "0x600169A")]
        [Address(RVA = "0xC20980", Offset = "0xC1F380", VA = "0x180C20980")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600169A token=0x600169A RVA=0xC20980"); }
        [Token(Token = "0x600169B")]
        [Address(RVA = "0xC20A90", Offset = "0xC1F490", VA = "0x180C20A90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600169B token=0x600169B RVA=0xC20A90"); }
    }

    [Token(Token = "0x1400003B")]
    public event Action<BotOwner> OnTryHit
    {
        [Token(Token = "0x600169C")]
        [Address(RVA = "0xC20BA0", Offset = "0xC1F5A0", VA = "0x180C20BA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600169C token=0x600169C RVA=0xC20BA0"); }
        [Token(Token = "0x600169D")]
        [Address(RVA = "0xC20CC0", Offset = "0xC1F6C0", VA = "0x180C20CC0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600169D token=0x600169D RVA=0xC20CC0"); }
    }

    [Token(Token = "0x60016A6")]
    [Address(RVA = "0xC20F00", Offset = "0xC1F900", VA = "0x180C20F00")]
    public BotMeleeWeaponData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016A6 token=0x60016A6 RVA=0xC20F00");
    }

    [Token(Token = "0x60016A7")]
    [Address(RVA = "0xC20FF0", Offset = "0xC1F9F0", VA = "0x180C20FF0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016A7 token=0x60016A7 RVA=0xC20FF0");
    }

    [Token(Token = "0x60016A8")]
    [Address(RVA = "0xC210C0", Offset = "0xC1FAC0", VA = "0x180C210C0")]
    private void ResetHitTime(float delay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016A8 token=0x60016A8 RVA=0xC210C0");
    }

    [Token(Token = "0x60016A9")]
    [Address(RVA = "0xC21130", Offset = "0xC1FB30", VA = "0x180C21130")]
    public bool RunToEnemyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016A9 token=0x60016A9 RVA=0xC21130");
    }

    [Token(Token = "0x60016AA")]
    [Address(RVA = "0xC21870", Offset = "0xC20270", VA = "0x180C21870")]
    public bool CanRunToEnemyToHit([NotNull] EnemyInfo enemy, out Vector3[] pathToRun)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016AA token=0x60016AA RVA=0xC21870");
    }

    [Token(Token = "0x60016AB")]
    [Address(RVA = "0xC21AF0", Offset = "0xC204F0", VA = "0x180C21AF0")]
    public void HitCurrentEnemy(DamageInfo damageInfo, float val, Player target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016AB token=0x60016AB RVA=0xC21AF0");
    }

    [Token(Token = "0x60016AC")]
    [Address(RVA = "0xC21B70", Offset = "0xC20570", VA = "0x180C21B70")]
    private bool CanHitToPoint(Vector3 targetPoint, out Vector3[] pathToRun)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016AC token=0x60016AC RVA=0xC21B70");
    }

    [Token(Token = "0x60016AD")]
    [Address(RVA = "0xC222D0", Offset = "0xC20CD0", VA = "0x180C222D0")]
    private bool TryHit(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016AD token=0x60016AD RVA=0xC222D0");
    }

    [Token(Token = "0x60016AE")]
    [Address(RVA = "0xC22620", Offset = "0xC21020", VA = "0x180C22620")]
    public void UpdateKnifeController(IKnifeController knifeHandsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016AE token=0x60016AE RVA=0xC22620");
    }

    [Token(Token = "0x60016AF")]
    [Address(RVA = "0x804E90", Offset = "0x803890", VA = "0x180804E90")]
    public void SetDebugCombo(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016AF token=0x60016AF RVA=0x804E90");
    }

    [Token(Token = "0x60016B0")]
    [Address(RVA = "0xC229F0", Offset = "0xC213F0", VA = "0x180C229F0")]
    private void OnComboPlanning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016B0 token=0x60016B0 RVA=0xC229F0");
    }

    [Token(Token = "0x60016B1")]
    [Address(RVA = "0xC22D10", Offset = "0xC21710", VA = "0x180C22D10")]
    private void OnAttackEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016B1 token=0x60016B1 RVA=0xC22D10");
    }

    [Token(Token = "0x60016B2")]
    [Address(RVA = "0xC22DB0", Offset = "0xC217B0", VA = "0x180C22DB0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016B2 token=0x60016B2 RVA=0xC22DB0");
    }
}

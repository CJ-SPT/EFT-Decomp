// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using EFT.GameRandoms;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B7F")]
public class Grenade : Throwable
{
    [Token(Token = "0x2001B80")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass61_0
    {
        [Token(Token = "0x400A010")]
        [FieldOffset(Offset = "0x10")]
        public Item originalWeaponItem;

        [Token(Token = "0x400A011")]
        [FieldOffset(Offset = "0x18")]
        public int playerRaidIDWhoThrew;

        [Token(Token = "0x400A012")]
        [FieldOffset(Offset = "0x1C")]
        public Vector3 grenadePosition;

        [Token(Token = "0x400A013")]
        [FieldOffset(Offset = "0x28")]
        public bool isPlanted;

        [Token(Token = "0x600B40B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass61_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B40B token=0x600B40B RVA=0x6C2000");
        }

        [Token(Token = "0x600B40C")]
        [Address(RVA = "0x85EBA0", Offset = "0x85D5A0", VA = "0x18085EBA0")]
        internal DamageInfo _003CExplosion_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B40C token=0x600B40C RVA=0x85EBA0");
        }
    }

    [Token(Token = "0x4009FFB")]
    public const float SHIFT_DISTANCE = 0.08f;

    [Token(Token = "0x4009FFC")]
    private const int PATH_DURATION = 300;

    [Token(Token = "0x4009FFD")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Vector3 _defaultShift;

    [Token(Token = "0x4009FFE")]
    [FieldOffset(Offset = "0x80")]
    public IBallisticsCalculator Calculator;

    [Token(Token = "0x4009FFF")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private IObserverToPlayerBridge Player__BackingField;

    [Token(Token = "0x400A000")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private int PlayerRaidId__BackingField;

    [Token(Token = "0x400A001")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private ThrowWeap WeaponSource__BackingField;

    [Token(Token = "0x400A002")]
    [FieldOffset(Offset = "0x10")]
    public static PrecalculatedRandoms GrenadeRandoms;

    [Token(Token = "0x400A003")]
    [FieldOffset(Offset = "0xA0")]
    protected GrenadeSettings _grenadeSettings;

    [Token(Token = "0x400A004")]
    [FieldOffset(Offset = "0xA8")]
    protected IEnumerator _behaviourTimerCoroutine;

    [Token(Token = "0x400A005")]
    [FieldOffset(Offset = "0xB0")]
    private bool _needExplodeByContact;

    [Token(Token = "0x400A006")]
    [FieldOffset(Offset = "0xB4")]
    private float _contactExplodeTimer;

    [Token(Token = "0x400A007")]
    [FieldOffset(Offset = "0xB8")]
    private float _timeSpent;

    [Token(Token = "0x400A008")]
    [FieldOffset(Offset = "0xC0")]
    private Collider _collider;

    [Token(Token = "0x400A009")]
    [FieldOffset(Offset = "0xC8")]
    private Transform _attached;

    [Token(Token = "0x400A00A")]
    [FieldOffset(Offset = "0x18")]
    private static int GlobalFragmentNumber;

    [Token(Token = "0x400A00B")]
    [FieldOffset(Offset = "0xD0")]
    protected bool _isPlantedItem;

    [Token(Token = "0x400A00C")]
    [FieldOffset(Offset = "0xD8")]
    private SoundBank _collisionSoundBank;

    [Token(Token = "0x400A00D")]
    [FieldOffset(Offset = "0xE0")]
    private readonly Vector3 _sourceShift;

    [Token(Token = "0x400A00E")]
    private const float MIN_COLLISION_THRESHOLD = 0.2f;

    [Token(Token = "0x400A00F")]
    private const float TRAVEL_THROUGH_GLASS_THRESHOLD = 0.5f;

    [Token(Token = "0x17001AD8")]
    public IObserverToPlayerBridge Player
    {
        [Token(Token = "0x600B3E6")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B3E6 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Player__BackingField;
        }
        [Token(Token = "0x600B3E7")]
        [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3E7 token=0x600B3E7 RVA=0x7229E0"); }
    }

    [Token(Token = "0x17001AD9")]
    public int PlayerRaidId
    {
        [Token(Token = "0x600B3E8")]
        [Address(RVA = "0x85C030", Offset = "0x85AA30", VA = "0x18085C030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B3E8 nativeRVA=0x85C030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidId__BackingField;
        }
        [Token(Token = "0x600B3E9")]
        [Address(RVA = "0x85C040", Offset = "0x85AA40", VA = "0x18085C040")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B3E9 nativeRVA=0x85C040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x17001ADA")]
    public ThrowWeap WeaponSource
    {
        [Token(Token = "0x600B3EA")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B3EA nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WeaponSource__BackingField;
        }
        [Token(Token = "0x600B3EB")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3EB token=0x600B3EB RVA=0x722AA0"); }
    }

    [Token(Token = "0x17001ADB")]
    public GrenadeSettings GrenadeSettings
    {
        [Token(Token = "0x600B3EC")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        get
        {
            // Reimplemented token=0x0600B3EC nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._grenadeSettings;
        }
    }

    [Token(Token = "0x17001ADC")]
    public Vector3 Offset
    {
        [Token(Token = "0x600B3ED")]
        [Address(RVA = "0x85C050", Offset = "0x85AA50", VA = "0x18085C050")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3ED token=0x600B3ED RVA=0x85C050"); }
    }

    [Token(Token = "0x17001ADD")]
    public override int Id
    {
        [Token(Token = "0x600B3EE")]
        [Address(RVA = "0x85C080", Offset = "0x85AA80", VA = "0x18085C080", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3EE token=0x600B3EE RVA=0x85C080"); }
    }

    [Token(Token = "0x17001ADE")]
    protected virtual float PhysicsQuality
    {
        [Token(Token = "0x600B3EF")]
        [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3EF token=0x600B3EF RVA=0x6C37D0"); }
    }

    [Token(Token = "0x17001ADF")]
    protected static float PhysicsQualityForObserved
    {
        [Token(Token = "0x600B3F0")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3F0 token=0x600B3F0 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17001AE0")]
    public override bool HasNetData
    {
        [Token(Token = "0x600B408")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "5")]
        get
        {
            // Reimplemented token=0x0600B408 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600B3F1")]
    [Address(RVA = "0x85C100", Offset = "0x85AB00", VA = "0x18085C100")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3F1 token=0x600B3F1 RVA=0x85C100");
    }

    [Token(Token = "0x600B3F2")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "14")]
    protected virtual ObjectVisibility GetVisibilityChecker()
    {
        // Reimplemented token=0x0600B3F2 nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x600B3F3")]
    [Address(RVA = "0x85C290", Offset = "0x85AC90", VA = "0x18085C290")]
    private void OnCollisionEnter(Collision collision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3F3 token=0x600B3F3 RVA=0x85C290");
    }

    [Token(Token = "0x600B3F4")]
    [Address(RVA = "0x85C500", Offset = "0x85AF00", VA = "0x18085C500", Slot = "15")]
    protected virtual void ProcessContactExplodeCollision(float impulse)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3F4 token=0x600B3F4 RVA=0x85C500");
    }

    [Token(Token = "0x600B3F5")]
    [Address(RVA = "0x85C660", Offset = "0x85B060", VA = "0x18085C660", Slot = "7")]
    public override void OnCollisionHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3F5 token=0x600B3F5 RVA=0x85C660");
    }

    [Token(Token = "0x600B3F6")]
    [Address(RVA = "0x85C6C0", Offset = "0x85B0C0", VA = "0x18085C6C0")]
    private void PlayCollisionSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3F6 token=0x600B3F6 RVA=0x85C6C0");
    }

    [Token(Token = "0x600B3F7")]
    [Address(RVA = "0x85CA20", Offset = "0x85B420", VA = "0x18085CA20")]
    private bool TryGlassCollision(Collision collision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3F7 token=0x600B3F7 RVA=0x85CA20");
    }

    [Token(Token = "0x600B3F8")]
    [Address(RVA = "0x85CDA0", Offset = "0x85B7A0", VA = "0x18085CDA0")]
    protected static ObjectVisibility GetVisibilityCheckerForObserved(Grenade grenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3F8 token=0x600B3F8 RVA=0x85CDA0");
    }

    [Token(Token = "0x600B3F9")]
    [Address(RVA = "0x85CF80", Offset = "0x85B980", VA = "0x18085CF80", Slot = "8")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3F9 token=0x600B3F9 RVA=0x85CF80");
    }

    [Token(Token = "0x600B3FA")]
    [Address(RVA = "0x85D090", Offset = "0x85BA90", VA = "0x18085D090")]
    public void SetRigidbodyMass(float mass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3FA token=0x600B3FA RVA=0x85D090");
    }

    [Token(Token = "0x600B3FB")]
    [Address(RVA = "0x85D0B0", Offset = "0x85BAB0", VA = "0x18085D0B0", Slot = "16")]
    public virtual void SetThrowForce(Vector3 force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3FB token=0x600B3FB RVA=0x85D0B0");
    }

    [Token(Token = "0x600B3FC")]
    [Address(RVA = "0x85D170", Offset = "0x85BB70", VA = "0x18085D170", Slot = "17")]
    public virtual void Init(
        GrenadeSettings settings,
        int playerRaidId,
        ThrowWeap throwWeap,
        float timeSpent,
        IBallisticsCalculator calculator,
        bool isBeingPlanted
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3FC token=0x600B3FC RVA=0x85D170");
    }

    [Token(Token = "0x600B3FD")]
    [Address(RVA = "0x85D5B0", Offset = "0x85BFB0", VA = "0x18085D5B0", Slot = "18")]
    protected virtual void StartTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3FD token=0x600B3FD RVA=0x85D5B0");
    }

    [Token(Token = "0x600B3FE")]
    [Address(RVA = "0x85D700", Offset = "0x85C100", VA = "0x18085D700")]
    protected void StopTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3FE token=0x600B3FE RVA=0x85D700");
    }

    [Token(Token = "0x600B3FF")]
    [Address(RVA = "0x85D780", Offset = "0x85C180", VA = "0x18085D780")]
    public void ExternalStartTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B3FF token=0x600B3FF RVA=0x85D780");
    }

    [Token(Token = "0x600B400")]
    [Address(RVA = "0x85D810", Offset = "0x85C210", VA = "0x18085D810")]
    public void ExternalInvokeBlowUpEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B400 token=0x600B400 RVA=0x85D810");
    }

    [Token(Token = "0x600B401")]
    [Address(RVA = "0x85D8B0", Offset = "0x85C2B0", VA = "0x18085D8B0")]
    protected void InvokeBlowUpEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B401 token=0x600B401 RVA=0x85D8B0");
    }

    [Token(Token = "0x600B402")]
    [Address(RVA = "0x85D8E0", Offset = "0x85C2E0", VA = "0x18085D8E0", Slot = "19")]
    public virtual void OnExplosion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B402 token=0x600B402 RVA=0x85D8E0");
    }

    [Token(Token = "0x600B403")]
    [Address(RVA = "0x722D20", Offset = "0x721720", VA = "0x180722D20")]
    public void Attach(Transform t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B403 token=0x600B403 RVA=0x722D20");
    }

    [Token(Token = "0x600B404")]
    [Address(RVA = "0x85D980", Offset = "0x85C380", VA = "0x18085D980", Slot = "20")]
    public virtual void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B404 token=0x600B404 RVA=0x85D980");
    }

    [Token(Token = "0x600B405")]
    [Address(RVA = "0x85DEB0", Offset = "0x85C8B0", VA = "0x18085DEB0")]
    private void Explosion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B405 token=0x600B405 RVA=0x85DEB0");
    }

    [Token(Token = "0x600B406")]
    [Address(RVA = "0x85E290", Offset = "0x85CC90", VA = "0x18085E290")]
    public static void Explosion(
        Grenade grenade,
        IExplosiveItem grenadeItem,
        Vector3 grenadePosition,
        int playerRaidIDWhoThrew,
        IBallisticsCalculator grenadeBallisticsCalculator,
        Item originalWeaponItem,
        Vector3 shift,
        bool isPlanted = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B406 token=0x600B406 RVA=0x85E290");
    }

    [Token(Token = "0x600B407")]
    [Address(RVA = "0x85E7A0", Offset = "0x85D1A0", VA = "0x18085E7A0")]
    private static DamageInfo GetDamageInfo(Item originalItemWeapon, int playerRaidIDWhoThrew, Vector3 explosionPosition, bool isPlanted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B407 token=0x600B407 RVA=0x85E7A0");
    }

    [Token(Token = "0x600B409")]
    [Address(RVA = "0x85EA90", Offset = "0x85D490", VA = "0x18085EA90")]
    public Grenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B409 token=0x600B409 RVA=0x85EA90");
    }

    [Token(Token = "0x600B40A")]
    [Address(RVA = "0x85EB40", Offset = "0x85D540", VA = "0x18085EB40")]
    static Grenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B40A token=0x600B40A RVA=0x85EB40");
    }
}

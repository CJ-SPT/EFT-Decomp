// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004E1")]
public class EnemyInfo
{
    [Token(Token = "0x4001AD7")]
    [FieldOffset(Offset = "0x10")]
    public BotGroupEnemyInfo GroupInfo;

    [Token(Token = "0x4001AD8")]
    [FieldOffset(Offset = "0x18")]
    public bool CanISearch;

    [Token(Token = "0x4001AD9")]
    [FieldOffset(Offset = "0x1C")]
    public Vector3 Direction;

    [Token(Token = "0x4001ADA")]
    [FieldOffset(Offset = "0x28")]
    public float LastChangeVisionTime;

    [Token(Token = "0x4001ADB")]
    [FieldOffset(Offset = "0x30")]
    private readonly EnemyVision _enemyVision;

    [Token(Token = "0x4001ADC")]
    [FieldOffset(Offset = "0x38")]
    private EEnemyPartVisibleType _visibleType;

    [Token(Token = "0x4001ADD")]
    [FieldOffset(Offset = "0x3C")]
    protected bool _canShoot;

    [Token(Token = "0x4001ADE")]
    [FieldOffset(Offset = "0x3D")]
    private readonly bool _forceHeadCheck;

    [Token(Token = "0x4001ADF")]
    [FieldOffset(Offset = "0x40")]
    private int _priorityIndex;

    [Token(Token = "0x4001AE0")]
    [FieldOffset(Offset = "0x44")]
    private float _nextPartRndTime;

    [Token(Token = "0x4001AE1")]
    [FieldOffset(Offset = "0x48")]
    private EEnemyPriority _priority;

    [Token(Token = "0x4001AE2")]
    [FieldOffset(Offset = "0x50")]
    private readonly Dictionary<BodyPartType, EnemyPart> _allParts;

    [Token(Token = "0x4001AE3")]
    [FieldOffset(Offset = "0x58")]
    private readonly Dictionary<BodyPartType, EnemyPartVision> _allPartsVision;

    [Token(Token = "0x4001AE4")]
    [FieldOffset(Offset = "0x60")]
    private HashSet<BodyPartType> _activeParts;

    [Token(Token = "0x4001AE5")]
    [FieldOffset(Offset = "0x68")]
    private readonly HashSet<BodyPartType> _maxparts;

    [Token(Token = "0x4001AE6")]
    [FieldOffset(Offset = "0x70")]
    private readonly HashSet<BodyPartType> _middleParts;

    [Token(Token = "0x4001AE7")]
    [FieldOffset(Offset = "0x78")]
    private readonly HashSet<BodyPartType> _farParts;

    [Token(Token = "0x4001AE8")]
    [FieldOffset(Offset = "0x80")]
    private readonly List<BodyPartType> _posiblePartsScratch;

    [Token(Token = "0x4001AE9")]
    [FieldOffset(Offset = "0x88")]
    private float _distance;

    [Token(Token = "0x4001AEA")]
    [FieldOffset(Offset = "0x8C")]
    private bool _lastCheckVision;

    [Token(Token = "0x4001AEB")]
    [FieldOffset(Offset = "0x90")]
    private float _visibilityLevel;

    [Token(Token = "0x4001AEC")]
    [FieldOffset(Offset = "0x0")]
    private static readonly StringBuilder _enemyBuilder;

    [Token(Token = "0x4001AED")]
    [FieldOffset(Offset = "0x8")]
    private static readonly StringBuilder _partBuilder;

    [Token(Token = "0x4001AEE")]
    [FieldOffset(Offset = "0x10")]
    private static readonly StringBuilder _visibilityKBuilder;

    [Token(Token = "0x4001AEF")]
    [FieldOffset(Offset = "0x94")]
    [CompilerGenerated]
    private bool HaveSeenPersonal__BackingField;

    [Token(Token = "0x4001AF0")]
    [FieldOffset(Offset = "0x95")]
    [CompilerGenerated]
    private bool IsVisible__BackingField;

    [Token(Token = "0x4001AF1")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private int SearchIndex__BackingField;

    [Token(Token = "0x4001AF2")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private readonly IPlayer Person__BackingField;

    [Token(Token = "0x4001AF3")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private readonly BotsGroup GroupOwner__BackingField;

    [Token(Token = "0x4001AF4")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private float LastChangeVisionTypeTime__BackingField;

    [Token(Token = "0x4001AF5")]
    [FieldOffset(Offset = "0xB4")]
    [CompilerGenerated]
    private float PersonalSeenTime__BackingField;

    [Token(Token = "0x4001AF6")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private float PersonalLastSeenTime__BackingField;

    [Token(Token = "0x4001AF7")]
    [FieldOffset(Offset = "0xBC")]
    [CompilerGenerated]
    private float PersonalPersuitDistance__BackingField;

    [Token(Token = "0x4001AF8")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private float PersonalLastShootTime__BackingField;

    [Token(Token = "0x4001AF9")]
    [FieldOffset(Offset = "0xC4")]
    public int PersonalShoot;

    [Token(Token = "0x4001AFA")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private Vector3 PersonalLastPos__BackingField;

    [Token(Token = "0x4001AFB")]
    [FieldOffset(Offset = "0xD4")]
    private float aiming_7_PeriodToBody;

    [Token(Token = "0x4001AFC")]
    [FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private float FirstTimeSeen__BackingField;

    [Token(Token = "0x4001AFD")]
    [FieldOffset(Offset = "0xDC")]
    [CompilerGenerated]
    private readonly float AddTime__BackingField;

    [Token(Token = "0x4001AFE")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private readonly string ProfileId__BackingField;

    [Token(Token = "0x4001AFF")]
    [FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private EnemyPart LastPartToShoot__BackingField;

    [Token(Token = "0x4001B00")]
    [FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private readonly BotOwner Owner__BackingField;

    [Token(Token = "0x4001B01")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private bool IgnoreUntilAggression__BackingField;

    [Token(Token = "0x4001B02")]
    [FieldOffset(Offset = "0xFC")]
    [CompilerGenerated]
    private float LastDoHitTime__BackingField;

    [Token(Token = "0x4001B03")]
    [FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private float LastGetHitTime__BackingField;

    [Token(Token = "0x4001B04")]
    [FieldOffset(Offset = "0x104")]
    [CompilerGenerated]
    private float FirstTimeShoot__BackingField;

    [Token(Token = "0x4001B05")]
    [FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private int MissRemain__BackingField;

    [Token(Token = "0x4001B06")]
    [FieldOffset(Offset = "0x10C")]
    private EEnemyPartVisibleType _previousVisibleType;

    [Token(Token = "0x4001B07")]
    [FieldOffset(Offset = "0x110")]
    private float _visibilityChangeSpeedK;

    [Token(Token = "0x170005A0")]
    public int EnemyPlayerId
    {
        [Token(Token = "0x60023F0")]
        [Address(RVA = "0x1A9A3A0", Offset = "0x1A98DA0", VA = "0x181A9A3A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023F0 token=0x60023F0 RVA=0x1A9A3A0"); }
    }

    [Token(Token = "0x170005A1")]
    protected virtual bool CheckPartCanShootOnlyIfVisible
    {
        [Token(Token = "0x60023F1")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x060023F1 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170005A2")]
    public bool HaveSeenPersonal
    {
        [Token(Token = "0x60023F2")]
        [Address(RVA = "0xDA8300", Offset = "0xDA6D00", VA = "0x180DA8300")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060023F2 nativeRVA=0xDA8300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveSeenPersonal__BackingField;
        }
        [Token(Token = "0x60023F3")]
        [Address(RVA = "0xDA8310", Offset = "0xDA6D10", VA = "0x180DA8310")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060023F3 nativeRVA=0xDA8310.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveSeenPersonal__BackingField = value;
        }
    }

    [Token(Token = "0x170005A3")]
    public virtual EEnemyPartVisibleType VisibleType
    {
        [Token(Token = "0x60023F4")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70", Slot = "5")]
        get
        {
            // Reimplemented token=0x060023F4 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._visibleType;
        }
    }

    [Token(Token = "0x170005A4")]
    public virtual bool CanShoot
    {
        [Token(Token = "0x60023F5")]
        [Address(RVA = "0xBD7B00", Offset = "0xBD6500", VA = "0x180BD7B00", Slot = "6")]
        get
        {
            // Reimplemented token=0x060023F5 nativeRVA=0xBD7B00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._canShoot;
        }
    }

    [Token(Token = "0x170005A5")]
    public virtual bool IsVisible
    {
        [Token(Token = "0x60023F6")]
        [Address(RVA = "0x1A9A440", Offset = "0x1A98E40", VA = "0x181A9A440", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060023F6 nativeRVA=0x1A9A440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsVisible__BackingField;
        }
        [Token(Token = "0x60023F7")]
        [Address(RVA = "0x1A9A450", Offset = "0x1A98E50", VA = "0x181A9A450")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060023F7 nativeRVA=0x1A9A450.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsVisible__BackingField = value;
        }
    }

    [Token(Token = "0x170005A6")]
    public int SearchIndex
    {
        [Token(Token = "0x60023F8")]
        [Address(RVA = "0xA3E400", Offset = "0xA3CE00", VA = "0x180A3E400")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060023F8 nativeRVA=0xA3E400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SearchIndex__BackingField;
        }
        [Token(Token = "0x60023F9")]
        [Address(RVA = "0xA3E410", Offset = "0xA3CE10", VA = "0x180A3E410")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060023F9 nativeRVA=0xA3E410.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SearchIndex__BackingField = value;
        }
    }

    [Token(Token = "0x170005A7")]
    public IPlayer Person
    {
        [Token(Token = "0x60023FA")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060023FA nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Person__BackingField;
        }
    }

    [Token(Token = "0x170005A8")]
    public HashSet<BodyPartType> AllActiveParts
    {
        [Token(Token = "0x60023FB")]
        [Address(RVA = "0x1A9A460", Offset = "0x1A98E60", VA = "0x181A9A460")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023FB token=0x60023FB RVA=0x1A9A460"); }
    }

    [Token(Token = "0x170005A9")]
    public BotsGroup GroupOwner
    {
        [Token(Token = "0x60023FC")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060023FC nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GroupOwner__BackingField;
        }
    }

    [Token(Token = "0x170005AA")]
    public float TimeLastSeen
    {
        [Token(Token = "0x60023FD")]
        [Address(RVA = "0x1A9A4B0", Offset = "0x1A98EB0", VA = "0x181A9A4B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023FD token=0x60023FD RVA=0x1A9A4B0"); }
    }

    [Token(Token = "0x170005AB")]
    public float TimeLastSeenReal
    {
        [Token(Token = "0x60023FE")]
        [Address(RVA = "0x1A9A4D0", Offset = "0x1A98ED0", VA = "0x181A9A4D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023FE token=0x60023FE RVA=0x1A9A4D0"); }
    }

    [Token(Token = "0x170005AC")]
    public float LastChangeVisionTypeTime
    {
        [Token(Token = "0x60023FF")]
        [Address(RVA = "0x71BCF0", Offset = "0x71A6F0", VA = "0x18071BCF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060023FF nativeRVA=0x71BCF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastChangeVisionTypeTime__BackingField;
        }
        [Token(Token = "0x6002400")]
        [Address(RVA = "0x194A660", Offset = "0x1949060", VA = "0x18194A660")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002400 nativeRVA=0x194A660.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastChangeVisionTypeTime__BackingField = value;
        }
    }

    [Token(Token = "0x170005AD")]
    public float PersonalSeenTime
    {
        [Token(Token = "0x6002401")]
        [Address(RVA = "0x8B3470", Offset = "0x8B1E70", VA = "0x1808B3470")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002401 nativeRVA=0x8B3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PersonalSeenTime__BackingField;
        }
        [Token(Token = "0x6002402")]
        [Address(RVA = "0x8B3480", Offset = "0x8B1E80", VA = "0x1808B3480")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002402 nativeRVA=0x8B3480.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PersonalSeenTime__BackingField = value;
        }
    }

    [Token(Token = "0x170005AE")]
    public float PersonalLastSeenTime
    {
        [Token(Token = "0x6002403")]
        [Address(RVA = "0x8614F0", Offset = "0x85FEF0", VA = "0x1808614F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002403 nativeRVA=0x8614F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PersonalLastSeenTime__BackingField;
        }
        [Token(Token = "0x6002404")]
        [Address(RVA = "0x8B3490", Offset = "0x8B1E90", VA = "0x1808B3490")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06002404 nativeRVA=0x8B3490.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PersonalLastSeenTime__BackingField = value;
        }
    }

    [Token(Token = "0x170005AF")]
    public float PersonalPersuitDistance
    {
        [Token(Token = "0x6002405")]
        [Address(RVA = "0x72C4D0", Offset = "0x72AED0", VA = "0x18072C4D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002405 nativeRVA=0x72C4D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PersonalPersuitDistance__BackingField;
        }
        [Token(Token = "0x6002406")]
        [Address(RVA = "0x72C4E0", Offset = "0x72AEE0", VA = "0x18072C4E0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06002406 nativeRVA=0x72C4E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PersonalPersuitDistance__BackingField = value;
        }
    }

    [Token(Token = "0x170005B0")]
    public float PersonalLastShootTime
    {
        [Token(Token = "0x6002407")]
        [Address(RVA = "0x72C4F0", Offset = "0x72AEF0", VA = "0x18072C4F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002407 nativeRVA=0x72C4F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PersonalLastShootTime__BackingField;
        }
        [Token(Token = "0x6002408")]
        [Address(RVA = "0x72C500", Offset = "0x72AF00", VA = "0x18072C500")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06002408 nativeRVA=0x72C500.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PersonalLastShootTime__BackingField = value;
        }
    }

    [Token(Token = "0x170005B1")]
    public Vector3 PersonalLastPos
    {
        [Token(Token = "0x6002409")]
        [Address(RVA = "0x72C600", Offset = "0x72B000", VA = "0x18072C600")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002409 token=0x6002409 RVA=0x72C600"); }
        [Token(Token = "0x600240A")]
        [Address(RVA = "0x72C620", Offset = "0x72B020", VA = "0x18072C620")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600240A token=0x600240A RVA=0x72C620"); }
    }

    [Token(Token = "0x170005B2")]
    public float FirstTimeSeen
    {
        [Token(Token = "0x600240B")]
        [Address(RVA = "0x12BED50", Offset = "0x12BD750", VA = "0x1812BED50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600240B nativeRVA=0x12BED50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FirstTimeSeen__BackingField;
        }
        [Token(Token = "0x600240C")]
        [Address(RVA = "0x12BED60", Offset = "0x12BD760", VA = "0x1812BED60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600240C nativeRVA=0x12BED60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FirstTimeSeen__BackingField = value;
        }
    }

    [Token(Token = "0x170005B3")]
    public float AddTime
    {
        [Token(Token = "0x600240D")]
        [Address(RVA = "0x1A9A4F0", Offset = "0x1A98EF0", VA = "0x181A9A4F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600240D nativeRVA=0x1A9A4F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AddTime__BackingField;
        }
    }

    [Token(Token = "0x170005B4")]
    public string ProfileId
    {
        [Token(Token = "0x600240E")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600240E nativeRVA=0x722E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProfileId__BackingField;
        }
    }

    [Token(Token = "0x170005B5")]
    public EnemyPart LastPartToShoot
    {
        [Token(Token = "0x600240F")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600240F nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastPartToShoot__BackingField;
        }
        [Token(Token = "0x6002410")]
        [Address(RVA = "0x722ED0", Offset = "0x7218D0", VA = "0x180722ED0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002410 token=0x6002410 RVA=0x722ED0"); }
    }

    [Token(Token = "0x170005B6")]
    public float Distance
    {
        [Token(Token = "0x6002411")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0")]
        get
        {
            // Reimplemented token=0x06002411 nativeRVA=0x8094C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._distance;
        }
        [Token(Token = "0x6002412")]
        [Address(RVA = "0x1A9A500", Offset = "0x1A98F00", VA = "0x181A9A500")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002412 token=0x6002412 RVA=0x1A9A500"); }
    }

    [Token(Token = "0x170005B7")]
    public Vector3 CurrPosition
    {
        [Token(Token = "0x6002413")]
        [Address(RVA = "0x1A9A540", Offset = "0x1A98F40", VA = "0x181A9A540")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002413 token=0x6002413 RVA=0x1A9A540"); }
    }

    [Token(Token = "0x170005B8")]
    public int PriorityIndex
    {
        [Token(Token = "0x6002414")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        get
        {
            // Reimplemented token=0x06002414 nativeRVA=0x759E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._priorityIndex;
        }
        [Token(Token = "0x6002415")]
        [Address(RVA = "0x1A9A5D0", Offset = "0x1A98FD0", VA = "0x181A9A5D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002415 token=0x6002415 RVA=0x1A9A5D0"); }
    }

    [Token(Token = "0x170005B9")]
    public BotOwner Owner
    {
        [Token(Token = "0x6002416")]
        [Address(RVA = "0x722F30", Offset = "0x721930", VA = "0x180722F30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002416 nativeRVA=0x722F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Owner__BackingField;
        }
    }

    [Token(Token = "0x170005BA")]
    public bool HaveSeen
    {
        [Token(Token = "0x6002417")]
        [Address(RVA = "0x1A9A660", Offset = "0x1A99060", VA = "0x181A9A660")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002417 token=0x6002417 RVA=0x1A9A660"); }
    }

    [Token(Token = "0x170005BB")]
    public Vector3 EnemyLastPosition
    {
        [Token(Token = "0x6002418")]
        [Address(RVA = "0x1A9A690", Offset = "0x1A99090", VA = "0x181A9A690")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002418 token=0x6002418 RVA=0x1A9A690"); }
    }

    [Token(Token = "0x170005BC")]
    public Vector3 EnemyLastPositionReal
    {
        [Token(Token = "0x6002419")]
        [Address(RVA = "0x1A9A6C0", Offset = "0x1A990C0", VA = "0x181A9A6C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002419 token=0x6002419 RVA=0x1A9A6C0"); }
    }

    [Token(Token = "0x170005BD")]
    public bool EnemyLastPositionCheck
    {
        [Token(Token = "0x600241A")]
        [Address(RVA = "0x1A9A6F0", Offset = "0x1A990F0", VA = "0x181A9A6F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600241A token=0x600241A RVA=0x1A9A6F0"); }
    }

    [Token(Token = "0x170005BE")]
    public bool IgnoreUntilAggression
    {
        [Token(Token = "0x600241B")]
        [Address(RVA = "0x777450", Offset = "0x775E50", VA = "0x180777450")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600241B nativeRVA=0x777450.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IgnoreUntilAggression__BackingField;
        }
        [Token(Token = "0x600241C")]
        [Address(RVA = "0x7C3D10", Offset = "0x7C2710", VA = "0x1807C3D10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600241C nativeRVA=0x7C3D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IgnoreUntilAggression__BackingField = value;
        }
    }

    [Token(Token = "0x170005BF")]
    public float LastDoHitTime
    {
        [Token(Token = "0x600241D")]
        [Address(RVA = "0x776870", Offset = "0x775270", VA = "0x180776870")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600241D nativeRVA=0x776870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastDoHitTime__BackingField;
        }
        [Token(Token = "0x600241E")]
        [Address(RVA = "0x77E260", Offset = "0x77CC60", VA = "0x18077E260")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600241E nativeRVA=0x77E260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastDoHitTime__BackingField = value;
        }
    }

    [Token(Token = "0x170005C0")]
    public float LastGetHitTime
    {
        [Token(Token = "0x600241F")]
        [Address(RVA = "0xBE6B40", Offset = "0xBE5540", VA = "0x180BE6B40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600241F nativeRVA=0xBE6B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastGetHitTime__BackingField;
        }
        [Token(Token = "0x6002420")]
        [Address(RVA = "0x16FE9D0", Offset = "0x16FD3D0", VA = "0x1816FE9D0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06002420 nativeRVA=0x16FE9D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastGetHitTime__BackingField = value;
        }
    }

    [Token(Token = "0x170005C1")]
    public float FirstTimeShoot
    {
        [Token(Token = "0x6002421")]
        [Address(RVA = "0x702D80", Offset = "0x701780", VA = "0x180702D80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002421 nativeRVA=0x702D80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FirstTimeShoot__BackingField;
        }
        [Token(Token = "0x6002422")]
        [Address(RVA = "0xE20280", Offset = "0xE1EC80", VA = "0x180E20280")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06002422 nativeRVA=0xE20280.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FirstTimeShoot__BackingField = value;
        }
    }

    [Token(Token = "0x170005C2")]
    public string Nickname
    {
        [Token(Token = "0x6002423")]
        [Address(RVA = "0x1A9A760", Offset = "0x1A99160", VA = "0x181A9A760")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002423 token=0x6002423 RVA=0x1A9A760"); }
    }

    [Token(Token = "0x170005C3")]
    public float VisibilityLevel
    {
        [Token(Token = "0x6002424")]
        [Address(RVA = "0x1A9A7D0", Offset = "0x1A991D0", VA = "0x181A9A7D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002424 token=0x6002424 RVA=0x1A9A7D0"); }
    }

    [Token(Token = "0x170005C4")]
    public int MissRemain
    {
        [Token(Token = "0x6002425")]
        [Address(RVA = "0x729BF0", Offset = "0x7285F0", VA = "0x180729BF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002425 nativeRVA=0x729BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MissRemain__BackingField;
        }
        [Token(Token = "0x6002426")]
        [Address(RVA = "0x729C00", Offset = "0x728600", VA = "0x180729C00")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06002426 nativeRVA=0x729C00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MissRemain__BackingField = value;
        }
    }

    [Token(Token = "0x6002427")]
    [Address(RVA = "0x1A9A7F0", Offset = "0x1A991F0", VA = "0x181A9A7F0")]
    public EnemyInfo(BotsGroup botsGroup, IPlayer enemy, BotOwner owner, BotGroupEnemyInfo groupInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002427 token=0x6002427 RVA=0x1A9A7F0");
    }

    [Token(Token = "0x6002428")]
    [Address(RVA = "0x7C3D10", Offset = "0x7C2710", VA = "0x1807C3D10")]
    public void SetIgnoreState(bool state = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002428 token=0x6002428 RVA=0x7C3D10");
    }

    [Token(Token = "0x6002429")]
    [Address(RVA = "0x1A9BA50", Offset = "0x1A9A450", VA = "0x181A9BA50")]
    public float AdditionalWeightCauseHit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002429 token=0x6002429 RVA=0x1A9BA50");
    }

    [Token(Token = "0x600242A")]
    [Address(RVA = "0x1A9BB10", Offset = "0x1A9A510", VA = "0x181A9BB10")]
    public void SetVisible(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600242A token=0x600242A RVA=0x1A9BB10");
    }

    [Token(Token = "0x600242B")]
    [Address(RVA = "0x1A9C530", Offset = "0x1A9AF30", VA = "0x181A9C530")]
    private bool IsFullDisappear(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600242B token=0x600242B RVA=0x1A9C530");
    }

    [Token(Token = "0x600242C")]
    [Address(RVA = "0x1A9C5D0", Offset = "0x1A9AFD0", VA = "0x181A9C5D0")]
    private bool IsFullDissapearGreen(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600242C token=0x600242C RVA=0x1A9C5D0");
    }

    [Token(Token = "0x600242D")]
    [Address(RVA = "0x1A9C670", Offset = "0x1A9B070", VA = "0x181A9C670")]
    public bool ShallKnowEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600242D token=0x600242D RVA=0x1A9C670");
    }

    [Token(Token = "0x600242E")]
    [Address(RVA = "0x1A9C710", Offset = "0x1A9B110", VA = "0x181A9C710")]
    public bool ShallKnowEnemyLate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600242E token=0x600242E RVA=0x1A9C710");
    }

    [Token(Token = "0x600242F")]
    [Address(RVA = "0x1A9C7D0", Offset = "0x1A9B1D0", VA = "0x181A9C7D0")]
    public void SetSuppressEndTime(float supressedEndTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600242F token=0x600242F RVA=0x1A9C7D0");
    }

    [Token(Token = "0x6002430")]
    [Address(RVA = "0x1A9C800", Offset = "0x1A9B200", VA = "0x181A9C800")]
    public bool IsSuppressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002430 token=0x6002430 RVA=0x1A9C800");
    }

    [Token(Token = "0x6002431")]
    [Address(RVA = "0x1A9C870", Offset = "0x1A9B270", VA = "0x181A9C870")]
    public bool ShallISuppress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002431 token=0x6002431 RVA=0x1A9C870");
    }

    [Token(Token = "0x6002432")]
    [Address(RVA = "0x1A9C980", Offset = "0x1A9B380", VA = "0x181A9C980")]
    private void SetFarParts()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002432 token=0x6002432 RVA=0x1A9C980");
    }

    [Token(Token = "0x6002433")]
    [Address(RVA = "0x1A9C9E0", Offset = "0x1A9B3E0", VA = "0x181A9C9E0")]
    private void SetMiddleParts()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002433 token=0x6002433 RVA=0x1A9C9E0");
    }

    [Token(Token = "0x6002434")]
    [Address(RVA = "0x1A9CA40", Offset = "0x1A9B440", VA = "0x181A9CA40")]
    private void SetCloseParts()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002434 token=0x6002434 RVA=0x1A9CA40");
    }

    [Token(Token = "0x6002435")]
    [Address(RVA = "0x1A9CAA0", Offset = "0x1A9B4A0", VA = "0x181A9CAA0")]
    public EnemyPartVision GetBodyPartVision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002435 token=0x6002435 RVA=0x1A9CAA0");
    }

    [Token(Token = "0x6002436")]
    [Address(RVA = "0x1A9CAD0", Offset = "0x1A9B4D0", VA = "0x181A9CAD0")]
    public Vector3 GetBodyPartPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002436 token=0x6002436 RVA=0x1A9CAD0");
    }

    [Token(Token = "0x6002437")]
    [Address(RVA = "0x1A9CB60", Offset = "0x1A9B560", VA = "0x181A9CB60")]
    public ELookObstacleType GetAimObstacleType()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002437 token=0x6002437 RVA=0x1A9CB60");
    }

    [Token(Token = "0x6002438")]
    [Address(RVA = "0x1A9CBF0", Offset = "0x1A9B5F0", VA = "0x181A9CBF0")]
    public Vector3 GetPartToShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002438 token=0x6002438 RVA=0x1A9CBF0");
    }

    [Token(Token = "0x6002439")]
    [Address(RVA = "0x1A9CDD0", Offset = "0x1A9B7D0", VA = "0x181A9CDD0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002439 token=0x6002439 RVA=0x1A9CDD0");
    }

    [Token(Token = "0x600243A")]
    [Address(RVA = "0x1A9CEB0", Offset = "0x1A9B8B0", VA = "0x181A9CEB0")]
    private void PrevIsVisible(bool p0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600243A token=0x600243A RVA=0x1A9CEB0");
    }

    [Token(Token = "0x600243B")]
    [Address(RVA = "0x1A9CF30", Offset = "0x1A9B930", VA = "0x181A9CF30")]
    public bool HaveNightVision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600243B token=0x600243B RVA=0x1A9CF30");
    }

    [Token(Token = "0x600243C")]
    [Address(RVA = "0xC1C790", Offset = "0xC1B190", VA = "0x180C1C790")]
    public void SetCanShoot(bool can)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600243C token=0x600243C RVA=0xC1C790");
    }

    [Token(Token = "0x600243D")]
    [Address(RVA = "0x1A9D0D0", Offset = "0x1A9BAD0", VA = "0x181A9D0D0", Slot = "8")]
    public virtual string GetDebugInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600243D token=0x600243D RVA=0x1A9D0D0");
    }

    [Token(Token = "0x600243E")]
    [Address(RVA = "0x1A9D210", Offset = "0x1A9BC10", VA = "0x181A9D210")]
    public void CheckLookEnemy(LookAllData lookAll, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600243E token=0x600243E RVA=0x1A9D210");
    }

    [Token(Token = "0x600243F")]
    [Address(RVA = "0x1A9E370", Offset = "0x1A9CD70", VA = "0x181A9E370")]
    private float GetAdditionalSensorDistance(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600243F token=0x600243F RVA=0x1A9E370");
    }

    [Token(Token = "0x6002440")]
    [Address(RVA = "0x1A9E480", Offset = "0x1A9CE80", VA = "0x181A9E480")]
    private void UpdatePartsLODSet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002440 token=0x6002440 RVA=0x1A9E480");
    }

    [Token(Token = "0x6002441")]
    [Address(RVA = "0x1A9E5A0", Offset = "0x1A9CFA0", VA = "0x181A9E5A0")]
    public float GetLastBodyHitDistance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002441 token=0x6002441 RVA=0x1A9E5A0");
    }

    [Token(Token = "0x6002442")]
    [Address(RVA = "0x1A9E5F0", Offset = "0x1A9CFF0", VA = "0x181A9E5F0")]
    public void SetLastShootTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002442 token=0x6002442 RVA=0x1A9E5F0");
    }

    [Token(Token = "0x6002443")]
    [Address(RVA = "0x1A9E6A0", Offset = "0x1A9D0A0", VA = "0x181A9E6A0")]
    private void SetVisibleType(EEnemyPartVisibleType totalCheckOnlySense)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002443 token=0x6002443 RVA=0x1A9E6A0");
    }

    [Token(Token = "0x6002444")]
    [Address(RVA = "0x1A9E700", Offset = "0x1A9D100", VA = "0x181A9E700")]
    private static void AddIfHave(Dictionary<BodyPartType, EnemyPart> from, HashSet<BodyPartType> to, BodyPartType partType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002444 token=0x6002444 RVA=0x1A9E700");
    }

    [Token(Token = "0x6002445")]
    [Address(RVA = "0x1A9E7C0", Offset = "0x1A9D1C0", VA = "0x181A9E7C0")]
    private Vector3 GetPointBySence()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002445 token=0x6002445 RVA=0x1A9E7C0");
    }

    [Token(Token = "0x6002446")]
    [Address(RVA = "0x1A9E8F0", Offset = "0x1A9D2F0", VA = "0x181A9E8F0")]
    private Vector3 GetVisiblePartToShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002446 token=0x6002446 RVA=0x1A9E8F0");
    }

    [Token(Token = "0x6002447")]
    [Address(RVA = "0x1A9F260", Offset = "0x1A9DC60", VA = "0x181A9F260")]
    private bool TryGetEnemyPart(BodyPartType partType, out EnemyPart enemyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002447 token=0x6002447 RVA=0x1A9F260");
    }

    [Token(Token = "0x6002448")]
    [Address(RVA = "0x1A9F520", Offset = "0x1A9DF20", VA = "0x181A9F520")]
    private bool TryGetEnemyPartVision(BodyPartType partType, out EnemyPartVision partVision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002448 token=0x6002448 RVA=0x1A9F520");
    }

    [Token(Token = "0x6002449")]
    [Address(RVA = "0x1A9F7E0", Offset = "0x1A9E1E0", VA = "0x181A9F7E0")]
    private static void ApplyVisionCheck(EnemyPartVision partVision, bool partCanShoot, EnemyVision enemyVision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002449 token=0x6002449 RVA=0x1A9F7E0");
    }

    [Token(Token = "0x600244A")]
    [Address(RVA = "0x1A9F820", Offset = "0x1A9E220", VA = "0x181A9F820")]
    private float GetVisibilityChangeSpeedK(
        BotSettings settings,
        IAIData enemyAiData,
        float personalLastSeenTime,
        Vector3 personalLastSeenPos,
        float distanceToEnemyNormalized,
        float clampedDistance,
        float deltaTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600244A token=0x600244A RVA=0x1A9F820");
    }

    [Token(Token = "0x600244B")]
    [Address(RVA = "0x1AA0780", Offset = "0x1A9F180", VA = "0x181AA0780")]
    private float GetInsideFoliageK(out float foliageIntersectionPercent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600244B token=0x600244B RVA=0x1AA0780");
    }

    [Token(Token = "0x600244C")]
    [Address(RVA = "0x1AA08D0", Offset = "0x1A9F2D0", VA = "0x181AA08D0")]
    private float GetWeatherK(bool enemyIsInside, float enemyDistance, Vector3 directionToEnemy, out float rainK, out float fogK)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600244C token=0x600244C RVA=0x1AA08D0");
    }

    [Token(Token = "0x600244D")]
    [Address(RVA = "0x1AA0AD0", Offset = "0x1A9F4D0", VA = "0x181AA0AD0")]
    private float GetInfectedK()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600244D token=0x600244D RVA=0x1AA0AD0");
    }

    [Token(Token = "0x600244E")]
    [Address(RVA = "0x1AA0BF0", Offset = "0x1A9F5F0", VA = "0x181AA0BF0")]
    private float GetDistanceK(float distanceToEnemyNormalized)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600244E token=0x600244E RVA=0x1AA0BF0");
    }

    [Token(Token = "0x600244F")]
    [Address(RVA = "0x1AA0CA0", Offset = "0x1A9F6A0", VA = "0x181AA0CA0")]
    private float GetAngleK(BotSettings settings, float distanceToEnemyNormalized, out float angleToEnemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600244F token=0x600244F RVA=0x1AA0CA0");
    }

    [Token(Token = "0x6002450")]
    [Address(RVA = "0x1AA0E90", Offset = "0x1A9F890", VA = "0x181AA0E90")]
    private float GetRepeatedSeenK(float personalLastSeenTime, Vector3 personalLastSeenPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002450 token=0x6002450 RVA=0x1AA0E90");
    }

    [Token(Token = "0x6002451")]
    [Address(RVA = "0x1AA1060", Offset = "0x1A9FA60", VA = "0x181AA1060")]
    private void FindLastPartRnd(bool withLegs, bool canBeHead)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002451 token=0x6002451 RVA=0x1AA1060");
    }

    [Token(Token = "0x6002452")]
    [Address(RVA = "0x1AA1800", Offset = "0x1AA0200", VA = "0x181AA1800")]
    private void LogVision(HashSet<BodyPartType> activePartsTypes, bool startSeeing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002452 token=0x6002452 RVA=0x1AA1800");
    }

    [Token(Token = "0x6002453")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002453 token=0x6002453 RVA=0x6C2000");
    }

    [Token(Token = "0x6002454")]
    [Address(RVA = "0x1AA2180", Offset = "0x1AA0B80", VA = "0x181AA2180")]
    static EnemyInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002454 token=0x6002454 RVA=0x1AA2180");
    }

    [Token(Token = "0x6002455")]
    [Address(RVA = "0x1AA2360", Offset = "0x1AA0D60", VA = "0x181AA2360")]
    [CompilerGenerated]
    private void _003CSetVisible_003Eg__MissOneShotWithChanceIfLookAtSameDirection_007C144_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002455 token=0x6002455 RVA=0x1AA2360");
    }

    [Token(Token = "0x6002456")]
    [Address(RVA = "0x1AA2550", Offset = "0x1AA0F50", VA = "0x181AA2550")]
    [CompilerGenerated]
    private bool _003CSetVisible_003Eg__MissTwoShotsIfRealPlayerFirstTimeHardToSee_007C144_1(bool haveSeenPersonal, out bool missShots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002456 token=0x6002456 RVA=0x1AA2550");
    }

    [Token(Token = "0x6002457")]
    [Address(RVA = "0x1AA3010", Offset = "0x1AA1A10", VA = "0x181AA3010")]
    [CompilerGenerated]
    private string _003CLogVision_003Eb__184_0(BodyPartType partType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002457 token=0x6002457 RVA=0x1AA3010");
    }

    [Token(Token = "0x6002458")]
    [Address(RVA = "0x1AA3290", Offset = "0x1AA1C90", VA = "0x181AA3290")]
    [CompilerGenerated]
    private string _003CLogVision_003Eb__184_1(BodyPartType partType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002458 token=0x6002458 RVA=0x1AA3290");
    }
}

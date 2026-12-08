// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.EnvironmentEffect;
using EFT.HealthSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x20005DE")]
public class AIData : IAIData
{
    [Token(Token = "0x4001FF5")]
    public const float TILT_VALUE = 5f;

    [Token(Token = "0x4001FF6")]
    [FieldOffset(Offset = "0x10")]
    private float _nextShootTime;

    [Token(Token = "0x4001FF7")]
    [FieldOffset(Offset = "0x14")]
    private float _endFlareTime;

    [Token(Token = "0x4001FF8")]
    [FieldOffset(Offset = "0x18")]
    private float _endMoveTime;

    [Token(Token = "0x4001FF9")]
    [FieldOffset(Offset = "0x1C")]
    private bool useMove;

    [Token(Token = "0x4001FFA")]
    [FieldOffset(Offset = "0x20")]
    private readonly MovementContext _movementContext;

    [Token(Token = "0x4001FFB")]
    [FieldOffset(Offset = "0x28")]
    private BotOwner _botOwner;

    [Token(Token = "0x4001FFC")]
    [FieldOffset(Offset = "0x30")]
    private TreeInteractive _treeInteractive;

    [Token(Token = "0x4001FFD")]
    [FieldOffset(Offset = "0x38")]
    private int _kills;

    [Token(Token = "0x4001FFE")]
    [FieldOffset(Offset = "0x40")]
    private AIDataRoomLogic _roomLogicLogic;

    [Token(Token = "0x4001FFF")]
    [FieldOffset(Offset = "0x48")]
    private float _lastTiltTime;

    [Token(Token = "0x4002000")]
    [FieldOffset(Offset = "0x4C")]
    private float _lastTiltSide;

    [Token(Token = "0x4002001")]
    [FieldOffset(Offset = "0x50")]
    private readonly HashSet<AIPlaceInfo> _currentZones;

    [Token(Token = "0x4002002")]
    [FieldOffset(Offset = "0x58")]
    private Vector3 _oldPos;

    [Token(Token = "0x4002003")]
    [FieldOffset(Offset = "0x64")]
    private float _nextCheckTime;

    [Token(Token = "0x4002004")]
    [FieldOffset(Offset = "0x68")]
    private IVoxelChecker _voxelChecker;

    [Token(Token = "0x4002005")]
    [FieldOffset(Offset = "0x70")]
    private bool _cachedHaveArmoredGroup;

    [Token(Token = "0x4002006")]
    [FieldOffset(Offset = "0x71")]
    private bool _isDrunk;

    [Token(Token = "0x4002007")]
    [FieldOffset(Offset = "0x74")]
    private float _prevArmoredGroupCalc;

    [Token(Token = "0x4002008")]
    private const float ARMORED_GROUP_RECALC_PERIOD = 25f;

    [Token(Token = "0x4002009")]
    [FieldOffset(Offset = "0x78")]
    private float _scavAttackerEndPeriod;

    [Token(Token = "0x400200A")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private readonly AIVisitedThrowGrenadePlace VisitedThrowGrenadePlace__BackingField;

    [Token(Token = "0x400200B")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Action<Weapon> m_OnStationaryTaken;

    [Token(Token = "0x400200C")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Action<AIData> m_OnBecomeScavAttacker;

    [Token(Token = "0x400200D")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Action<AIData> m_OnBecomeDrunk;

    [Token(Token = "0x400200E")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private Action<AIData> m_OnTiltDone;

    [Token(Token = "0x400200F")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Action<AIPlaceInfo> m_OnComeToPlace;

    [Token(Token = "0x4002010")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Action<AIPlaceInfo> m_OnLeavePlace;

    [Token(Token = "0x4002011")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private bool IsAxe__BackingField;

    [Token(Token = "0x4002012")]
    [FieldOffset(Offset = "0xBC")]
    [CompilerGenerated]
    private int EnvironmentId__BackingField;

    [Token(Token = "0x4002013")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private float LastShotTime__BackingField;

    [Token(Token = "0x4002014")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private DateTime DrinkTimestamp__BackingField;

    [Token(Token = "0x4002015")]
    [FieldOffset(Offset = "0xD0")]
    private int _drinks;

    [Token(Token = "0x4002016")]
    private const int BUHOI_PMC = 8;

    [Token(Token = "0x4002017")]
    private const int BUHOI_SAVAGE = 2;

    [Token(Token = "0x4002018")]
    private const string VODKDA = "5d40407c86f774318526545a";

    [Token(Token = "0x4002019")]
    private const string JACK = "5d403f9186f7743cac3f229b";

    [Token(Token = "0x400201A")]
    private const string MOONSHINE = "5d1b376e86f774252519444e";

    [Token(Token = "0x400201B")]
    [FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private AIPlaceInfo PlaceInfo__BackingField;

    [Token(Token = "0x400201C")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private readonly AIDataRequestController AskRequests__BackingField;

    [Token(Token = "0x400201D")]
    [FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private readonly AIBossPlayer AIBossPlayer__BackingField;

    [Token(Token = "0x400201E")]
    [FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private bool GetFlare__BackingField;

    [Token(Token = "0x400201F")]
    [FieldOffset(Offset = "0xF1")]
    [CompilerGenerated]
    private bool UsingLight__BackingField;

    [Token(Token = "0x4002020")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private readonly Player Player__BackingField;

    [Token(Token = "0x4002021")]
    [FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private float PowerOfEquipment__BackingField;

    [Token(Token = "0x4002022")]
    [FieldOffset(Offset = "0x104")]
    [CompilerGenerated]
    private float LastResetPlaceInfo__BackingField;

    [Token(Token = "0x4002023")]
    [FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private bool IsAI__BackingField;

    [Token(Token = "0x4002024")]
    [FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private PlayerHostilityData PlayerHostilityData__BackingField;

    [Token(Token = "0x4002025")]
    [FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private BotHostilityData BotHostilityData__BackingField;

    [Token(Token = "0x4002026")]
    [FieldOffset(Offset = "0x120")]
    private bool _haveHelmet;

    [Token(Token = "0x4002027")]
    [FieldOffset(Offset = "0x121")]
    [CompilerGenerated]
    private bool IsNoOffsetShooting__BackingField;

    [Token(Token = "0x4002028")]
    [FieldOffset(Offset = "0x128")]
    private readonly FoliageIntersectionSystem _foliageIntersectionSystem;

    [Token(Token = "0x170006E0")]
    public HashSet<AIPlaceInfo> CurrentZones
    {
        [Token(Token = "0x6002BCF")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "8")]
        get
        {
            // Reimplemented token=0x06002BCF nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentZones;
        }
    }

    [Token(Token = "0x170006E1")]
    public AIVisitedThrowGrenadePlace VisitedThrowGrenadePlace
    {
        [Token(Token = "0x6002BD0")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BD0 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VisitedThrowGrenadePlace__BackingField;
        }
    }

    [Token(Token = "0x170006E2")]
    public IAIDataRoomLogic roomLogicLogic
    {
        [Token(Token = "0x6002BD1")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BD1 token=0x6002BD1 RVA=0x7397A0"); }
    }

    [Token(Token = "0x170006E3")]
    public bool ShallPursuit
    {
        [Token(Token = "0x6002BDE")]
        [Address(RVA = "0x1B71E50", Offset = "0x1B70850", VA = "0x181B71E50", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BDE token=0x6002BDE RVA=0x1B71E50"); }
    }

    [Token(Token = "0x170006E4")]
    public bool IsAxe
    {
        [Token(Token = "0x6002BDF")]
        [Address(RVA = "0x72C300", Offset = "0x72AD00", VA = "0x18072C300", Slot = "17")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BDF nativeRVA=0x72C300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsAxe__BackingField;
        }
        [Token(Token = "0x6002BE0")]
        [Address(RVA = "0x72C310", Offset = "0x72AD10", VA = "0x18072C310")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002BE0 nativeRVA=0x72C310.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsAxe__BackingField = value;
        }
    }

    [Token(Token = "0x170006E5")]
    public bool IsInside
    {
        [Token(Token = "0x6002BE1")]
        [Address(RVA = "0x1B71ED0", Offset = "0x1B708D0", VA = "0x181B71ED0", Slot = "34")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BE1 token=0x6002BE1 RVA=0x1B71ED0"); }
    }

    [Token(Token = "0x170006E6")]
    public bool IsScavAttacker
    {
        [Token(Token = "0x6002BE2")]
        [Address(RVA = "0x1B71EE0", Offset = "0x1B708E0", VA = "0x181B71EE0", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BE2 token=0x6002BE2 RVA=0x1B71EE0"); }
    }

    [Token(Token = "0x170006E7")]
    public int EnvironmentId
    {
        [Token(Token = "0x6002BE3")]
        [Address(RVA = "0x729990", Offset = "0x728390", VA = "0x180729990", Slot = "14")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BE3 nativeRVA=0x729990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnvironmentId__BackingField;
        }
        [Token(Token = "0x6002BE4")]
        [Address(RVA = "0x7299A0", Offset = "0x7283A0", VA = "0x1807299A0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002BE4 nativeRVA=0x7299A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EnvironmentId__BackingField = value;
        }
    }

    [Token(Token = "0x170006E8")]
    public float LastShotTime
    {
        [Token(Token = "0x6002BE5")]
        [Address(RVA = "0x72C4F0", Offset = "0x72AEF0", VA = "0x18072C4F0", Slot = "24")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BE5 nativeRVA=0x72C4F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastShotTime__BackingField;
        }
        [Token(Token = "0x6002BE6")]
        [Address(RVA = "0x72C500", Offset = "0x72AF00", VA = "0x18072C500")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002BE6 nativeRVA=0x72C500.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastShotTime__BackingField = value;
        }
    }

    [Token(Token = "0x170006E9")]
    public DateTime DrinkTimestamp
    {
        [Token(Token = "0x6002BE7")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10", Slot = "41")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BE7 token=0x6002BE7 RVA=0x722D10"); }
        [Token(Token = "0x6002BE8")]
        [Address(RVA = "0x1969BD0", Offset = "0x19685D0", VA = "0x181969BD0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BE8 token=0x6002BE8 RVA=0x1969BD0"); }
    }

    [Token(Token = "0x170006EA")]
    public bool IsMute
    {
        [Token(Token = "0x6002BE9")]
        [Address(RVA = "0x1B71F40", Offset = "0x1B70940", VA = "0x181B71F40", Slot = "42")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BE9 token=0x6002BE9 RVA=0x1B71F40"); }
    }

    [Token(Token = "0x170006EB")]
    public AIPlaceInfo PlaceInfo
    {
        [Token(Token = "0x6002BEA")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0", Slot = "15")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BEA nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlaceInfo__BackingField;
        }
        [Token(Token = "0x6002BEB")]
        [Address(RVA = "0x722DF0", Offset = "0x7217F0", VA = "0x180722DF0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BEB token=0x6002BEB RVA=0x722DF0"); }
    }

    [Token(Token = "0x170006EC")]
    public AIDataRequestController AskRequests
    {
        [Token(Token = "0x6002BEC")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50", Slot = "13")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BEC nativeRVA=0x722E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AskRequests__BackingField;
        }
    }

    [Token(Token = "0x170006ED")]
    public AIBossPlayer AIBossPlayer
    {
        [Token(Token = "0x6002BED")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0", Slot = "38")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BED nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AIBossPlayer__BackingField;
        }
    }

    [Token(Token = "0x170006EE")]
    public bool GetFlare
    {
        [Token(Token = "0x6002BEE")]
        [Address(RVA = "0xCAB080", Offset = "0xCA9A80", VA = "0x180CAB080", Slot = "36")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BEE nativeRVA=0xCAB080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GetFlare__BackingField;
        }
        [Token(Token = "0x6002BEF")]
        [Address(RVA = "0xFAF380", Offset = "0xFADD80", VA = "0x180FAF380")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002BEF nativeRVA=0xFAF380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GetFlare__BackingField = value;
        }
    }

    [Token(Token = "0x170006EF")]
    public bool IAmBoss
    {
        [Token(Token = "0x6002BF0")]
        [Address(RVA = "0x1B72030", Offset = "0x1B70A30", VA = "0x181B72030", Slot = "26")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BF0 token=0x6002BF0 RVA=0x1B72030"); }
    }

    [Token(Token = "0x170006F0")]
    public bool UsingLight
    {
        [Token(Token = "0x6002BF1")]
        [Address(RVA = "0x1B72050", Offset = "0x1B70A50", VA = "0x181B72050", Slot = "35")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BF1 nativeRVA=0x1B72050.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UsingLight__BackingField;
        }
        [Token(Token = "0x6002BF2")]
        [Address(RVA = "0x1B72060", Offset = "0x1B70A60", VA = "0x181B72060")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002BF2 nativeRVA=0x1B72060.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UsingLight__BackingField = value;
        }
    }

    [Token(Token = "0x170006F1")]
    public Player Player
    {
        [Token(Token = "0x6002BF3")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0", Slot = "32")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BF3 nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Player__BackingField;
        }
    }

    [Token(Token = "0x170006F2")]
    public float PowerOfEquipment
    {
        [Token(Token = "0x6002BF4")]
        [Address(RVA = "0xBE6B40", Offset = "0xBE5540", VA = "0x180BE6B40", Slot = "23")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BF4 nativeRVA=0xBE6B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PowerOfEquipment__BackingField;
        }
        [Token(Token = "0x6002BF5")]
        [Address(RVA = "0x16FE9D0", Offset = "0x16FD3D0", VA = "0x1816FE9D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002BF5 nativeRVA=0x16FE9D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PowerOfEquipment__BackingField = value;
        }
    }

    [Token(Token = "0x170006F3")]
    public float LastResetPlaceInfo
    {
        [Token(Token = "0x6002BF6")]
        [Address(RVA = "0x702D80", Offset = "0x701780", VA = "0x180702D80", Slot = "39")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BF6 nativeRVA=0x702D80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastResetPlaceInfo__BackingField;
        }
        [Token(Token = "0x6002BF7")]
        [Address(RVA = "0xE20280", Offset = "0xE1EC80", VA = "0x180E20280")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002BF7 nativeRVA=0xE20280.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastResetPlaceInfo__BackingField = value;
        }
    }

    [Token(Token = "0x170006F4")]
    public bool IsDrunk
    {
        [Token(Token = "0x6002BF8")]
        [Address(RVA = "0x16D2BA0", Offset = "0x16D15A0", VA = "0x1816D2BA0", Slot = "40")]
        get
        {
            // Reimplemented token=0x06002BF8 nativeRVA=0x16D2BA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isDrunk;
        }
    }

    [Token(Token = "0x170006F5")]
    public float FlarePower
    {
        [Token(Token = "0x6002BF9")]
        [Address(RVA = "0x1B72070", Offset = "0x1B70A70", VA = "0x181B72070", Slot = "33")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BF9 token=0x6002BF9 RVA=0x1B72070"); }
    }

    [Token(Token = "0x170006F6")]
    public bool IsAI
    {
        [Token(Token = "0x6002BFA")]
        [Address(RVA = "0x8D8CE0", Offset = "0x8D76E0", VA = "0x1808D8CE0", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BFA nativeRVA=0x8D8CE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsAI__BackingField;
        }
        [Token(Token = "0x6002BFB")]
        [Address(RVA = "0xD07BD0", Offset = "0xD065D0", VA = "0x180D07BD0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002BFB nativeRVA=0xD07BD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsAI__BackingField = value;
        }
    }

    [Token(Token = "0x170006F7")]
    public bool UseZombieSimpleAnimator
    {
        [Token(Token = "0x6002BFC")]
        [Address(RVA = "0x1B721F0", Offset = "0x1B70BF0", VA = "0x181B721F0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BFC token=0x6002BFC RVA=0x1B721F0"); }
    }

    [Token(Token = "0x170006F8")]
    public PlayerHostilityData PlayerHostilityData
    {
        [Token(Token = "0x6002BFD")]
        [Address(RVA = "0x702DA0", Offset = "0x7017A0", VA = "0x180702DA0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BFD nativeRVA=0x702DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerHostilityData__BackingField;
        }
        [Token(Token = "0x6002BFE")]
        [Address(RVA = "0x7230F0", Offset = "0x721AF0", VA = "0x1807230F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BFE token=0x6002BFE RVA=0x7230F0"); }
    }

    [Token(Token = "0x170006F9")]
    public BotHostilityData BotHostilityData
    {
        [Token(Token = "0x6002BFF")]
        [Address(RVA = "0x702DB0", Offset = "0x7017B0", VA = "0x180702DB0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BFF nativeRVA=0x702DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotHostilityData__BackingField;
        }
        [Token(Token = "0x6002C00")]
        [Address(RVA = "0x723150", Offset = "0x721B50", VA = "0x180723150")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C00 token=0x6002C00 RVA=0x723150"); }
    }

    [Token(Token = "0x170006FA")]
    public BotOwner BotOwner
    {
        [Token(Token = "0x6002C01")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "11")]
        get
        {
            // Reimplemented token=0x06002C01 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._botOwner;
        }
        [Token(Token = "0x6002C02")]
        [Address(RVA = "0x1B72240", Offset = "0x1B70C40", VA = "0x181B72240", Slot = "12")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C02 token=0x6002C02 RVA=0x1B72240"); }
    }

    [Token(Token = "0x170006FB")]
    public float PoseVisibilityCoef
    {
        [Token(Token = "0x6002C03")]
        [Address(RVA = "0x1B72960", Offset = "0x1B71360", VA = "0x181B72960", Slot = "37")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C03 token=0x6002C03 RVA=0x1B72960"); }
    }

    [Token(Token = "0x170006FC")]
    private bool UseFlare
    {
        [Token(Token = "0x6002C04")]
        [Address(RVA = "0x1B72A70", Offset = "0x1B71470", VA = "0x181B72A70")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C04 token=0x6002C04 RVA=0x1B72A70"); }
    }

    [Token(Token = "0x170006FD")]
    public bool HaveHelmet
    {
        [Token(Token = "0x6002C05")]
        [Address(RVA = "0x702E20", Offset = "0x701820", VA = "0x180702E20", Slot = "16")]
        get
        {
            // Reimplemented token=0x06002C05 nativeRVA=0x702E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._haveHelmet;
        }
    }

    [Token(Token = "0x170006FE")]
    public bool IsInTree
    {
        [Token(Token = "0x6002C06")]
        [Address(RVA = "0x1B72B40", Offset = "0x1B71540", VA = "0x181B72B40", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C06 token=0x6002C06 RVA=0x1B72B40"); }
    }

    [Token(Token = "0x170006FF")]
    public float FoliageIntersectionPercent
    {
        [Token(Token = "0x6002C07")]
        [Address(RVA = "0x1B72C10", Offset = "0x1B71610", VA = "0x181B72C10", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C07 token=0x6002C07 RVA=0x1B72C10"); }
    }

    [Token(Token = "0x17000700")]
    public Transform CurrentFoliageRoot
    {
        [Token(Token = "0x6002C08")]
        [Address(RVA = "0x1B72C30", Offset = "0x1B71630", VA = "0x181B72C30", Slot = "21")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C08 token=0x6002C08 RVA=0x1B72C30"); }
    }

    [Token(Token = "0x17000701")]
    public Collider CurrentFoliageTrigger
    {
        [Token(Token = "0x6002C09")]
        [Address(RVA = "0x1B72C50", Offset = "0x1B71650", VA = "0x181B72C50", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C09 token=0x6002C09 RVA=0x1B72C50"); }
    }

    [Token(Token = "0x17000702")]
    public bool IsNoOffsetShooting
    {
        [Token(Token = "0x6002C0A")]
        [Address(RVA = "0xFD49F0", Offset = "0xFD33F0", VA = "0x180FD49F0", Slot = "27")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002C0A nativeRVA=0xFD49F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsNoOffsetShooting__BackingField;
        }
        [Token(Token = "0x6002C0B")]
        [Address(RVA = "0x1B72C70", Offset = "0x1B71670", VA = "0x181B72C70")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06002C0B nativeRVA=0x1B72C70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsNoOffsetShooting__BackingField = value;
        }
    }

    [Token(Token = "0x17000703")]
    public bool PlayerLoyaltyIsAggressor
    {
        [Token(Token = "0x6002C0C")]
        [Address(RVA = "0x1B72C80", Offset = "0x1B71680", VA = "0x181B72C80", Slot = "28")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C0C token=0x6002C0C RVA=0x1B72C80"); }
    }

    [Token(Token = "0x17000704")]
    public bool PlayerLoyaltyBossNoAttack
    {
        [Token(Token = "0x6002C0D")]
        [Address(RVA = "0x1B72CB0", Offset = "0x1B716B0", VA = "0x181B72CB0", Slot = "29")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C0D token=0x6002C0D RVA=0x1B72CB0"); }
    }

    [Token(Token = "0x17000705")]
    public bool PlayerLoyaltyCanBeFreeKilled
    {
        [Token(Token = "0x6002C0E")]
        [Address(RVA = "0x1B72CF0", Offset = "0x1B716F0", VA = "0x181B72CF0", Slot = "30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C0E token=0x6002C0E RVA=0x1B72CF0"); }
    }

    [Token(Token = "0x17000706")]
    public string PlayerProfileNickname
    {
        [Token(Token = "0x6002C0F")]
        [Address(RVA = "0x1B72D20", Offset = "0x1B71720", VA = "0x181B72D20", Slot = "31")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C0F token=0x6002C0F RVA=0x1B72D20"); }
    }

    [Token(Token = "0x14000057")]
    public event Action<Weapon> OnStationaryTaken
    {
        [Token(Token = "0x6002BD2")]
        [Address(RVA = "0x1B710D0", Offset = "0x1B6FAD0", VA = "0x181B710D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BD2 token=0x6002BD2 RVA=0x1B710D0"); }
        [Token(Token = "0x6002BD3")]
        [Address(RVA = "0x1B711F0", Offset = "0x1B6FBF0", VA = "0x181B711F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BD3 token=0x6002BD3 RVA=0x1B711F0"); }
    }

    [Token(Token = "0x14000058")]
    public event Action<AIData> OnBecomeScavAttacker
    {
        [Token(Token = "0x6002BD4")]
        [Address(RVA = "0x1B71310", Offset = "0x1B6FD10", VA = "0x181B71310", Slot = "49")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BD4 token=0x6002BD4 RVA=0x1B71310"); }
        [Token(Token = "0x6002BD5")]
        [Address(RVA = "0x1B71430", Offset = "0x1B6FE30", VA = "0x181B71430", Slot = "50")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BD5 token=0x6002BD5 RVA=0x1B71430"); }
    }

    [Token(Token = "0x14000059")]
    public event Action<AIData> OnBecomeDrunk
    {
        [Token(Token = "0x6002BD6")]
        [Address(RVA = "0x1B71550", Offset = "0x1B6FF50", VA = "0x181B71550")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BD6 token=0x6002BD6 RVA=0x1B71550"); }
        [Token(Token = "0x6002BD7")]
        [Address(RVA = "0x1B71670", Offset = "0x1B70070", VA = "0x181B71670")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BD7 token=0x6002BD7 RVA=0x1B71670"); }
    }

    [Token(Token = "0x1400005A")]
    public event Action<AIData> OnTiltDone
    {
        [Token(Token = "0x6002BD8")]
        [Address(RVA = "0x1B71790", Offset = "0x1B70190", VA = "0x181B71790")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BD8 token=0x6002BD8 RVA=0x1B71790"); }
        [Token(Token = "0x6002BD9")]
        [Address(RVA = "0x1B718B0", Offset = "0x1B702B0", VA = "0x181B718B0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BD9 token=0x6002BD9 RVA=0x1B718B0"); }
    }

    [Token(Token = "0x1400005B")]
    public event Action<AIPlaceInfo> OnComeToPlace
    {
        [Token(Token = "0x6002BDA")]
        [Address(RVA = "0x1B719D0", Offset = "0x1B703D0", VA = "0x181B719D0", Slot = "57")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BDA token=0x6002BDA RVA=0x1B719D0"); }
        [Token(Token = "0x6002BDB")]
        [Address(RVA = "0x1B71AF0", Offset = "0x1B704F0", VA = "0x181B71AF0", Slot = "58")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BDB token=0x6002BDB RVA=0x1B71AF0"); }
    }

    [Token(Token = "0x1400005C")]
    public event Action<AIPlaceInfo> OnLeavePlace
    {
        [Token(Token = "0x6002BDC")]
        [Address(RVA = "0x1B71C10", Offset = "0x1B70610", VA = "0x181B71C10", Slot = "59")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BDC token=0x6002BDC RVA=0x1B71C10"); }
        [Token(Token = "0x6002BDD")]
        [Address(RVA = "0x1B71D30", Offset = "0x1B70730", VA = "0x181B71D30", Slot = "60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BDD token=0x6002BDD RVA=0x1B71D30"); }
    }

    [Token(Token = "0x6002C10")]
    [Address(RVA = "0x1B72D60", Offset = "0x1B71760", VA = "0x181B72D60")]
    public AIData(BotOwner owner, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C10 token=0x6002C10 RVA=0x1B72D60");
    }

    [Token(Token = "0x6002C11")]
    [Address(RVA = "0x1B73E20", Offset = "0x1B72820", VA = "0x181B73E20")]
    private void OnPlayerPoseChanged(int poseToInt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C11 token=0x6002C11 RVA=0x1B73E20");
    }

    [Token(Token = "0x6002C12")]
    [Address(RVA = "0x1B73E50", Offset = "0x1B72850", VA = "0x181B73E50")]
    private void EffectStartedEvent(IHealthEffect obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C12 token=0x6002C12 RVA=0x1B73E50");
    }

    [Token(Token = "0x6002C13")]
    [Address(RVA = "0x1B743A0", Offset = "0x1B72DA0", VA = "0x181B743A0", Slot = "51")]
    public bool IsBossOrFollowerRequireRevenge()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C13 token=0x6002C13 RVA=0x1B743A0");
    }

    [Token(Token = "0x6002C14")]
    [Address(RVA = "0x1B74590", Offset = "0x1B72F90", VA = "0x181B74590", Slot = "44")]
    public void KillEnemy(Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C14 token=0x6002C14 RVA=0x1B74590");
    }

    [Token(Token = "0x6002C15")]
    [Address(RVA = "0x1B74790", Offset = "0x1B73190", VA = "0x181B74790")]
    public void DoMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C15 token=0x6002C15 RVA=0x1B74790");
    }

    [Token(Token = "0x6002C16")]
    [Address(RVA = "0x1B747F0", Offset = "0x1B731F0", VA = "0x181B747F0", Slot = "55")]
    public void BecomeDrunk()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C16 token=0x6002C16 RVA=0x1B747F0");
    }

    [Token(Token = "0x6002C17")]
    [Address(RVA = "0x1B74930", Offset = "0x1B73330", VA = "0x181B74930", Slot = "56")]
    public void SetAttackByLoyalityScav()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C17 token=0x6002C17 RVA=0x1B74930");
    }

    [Token(Token = "0x6002C18")]
    [Address(RVA = "0x1B74B10", Offset = "0x1B73510", VA = "0x181B74B10", Slot = "52")]
    public void LeavePlace([NotNull] AIPlaceInfo place)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C18 token=0x6002C18 RVA=0x1B74B10");
    }

    [Token(Token = "0x6002C19")]
    [Address(RVA = "0x1B74DA0", Offset = "0x1B737A0", VA = "0x181B74DA0", Slot = "43")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C19 token=0x6002C19 RVA=0x1B74DA0");
    }

    [Token(Token = "0x6002C1A")]
    [Address(RVA = "0x1B74DB0", Offset = "0x1B737B0", VA = "0x181B74DB0", Slot = "53")]
    public void AddPlaceInfo([NotNull] AIPlaceInfo place)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C1A token=0x6002C1A RVA=0x1B74DB0");
    }

    [Token(Token = "0x6002C1B")]
    [Address(RVA = "0x1B75050", Offset = "0x1B73A50", VA = "0x181B75050", Slot = "62")]
    public void CalcPower()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C1B token=0x6002C1B RVA=0x1B75050");
    }

    [Token(Token = "0x6002C1C")]
    [Address(RVA = "0x1B75650", Offset = "0x1B74050", VA = "0x181B75650", Slot = "45")]
    public void TryPlayShootSound(Player getPlayer, Vector3 position, AISoundType soundType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C1C token=0x6002C1C RVA=0x1B75650");
    }

    [Token(Token = "0x6002C1D")]
    [Address(RVA = "0x1B72060", Offset = "0x1B70A60", VA = "0x181B72060", Slot = "47")]
    public void TacticalModeChange(bool siActive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C1D token=0x6002C1D RVA=0x1B72060");
    }

    [Token(Token = "0x6002C1E")]
    [Address(RVA = "0x1B759C0", Offset = "0x1B743C0", VA = "0x181B759C0", Slot = "46")]
    public void SetStationaryWeapon(Weapon stationaryWeaponItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C1E token=0x6002C1E RVA=0x1B759C0");
    }

    [Token(Token = "0x6002C1F")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0", Slot = "63")]
    public void EnterTree(TreeInteractive treeInteractive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C1F token=0x6002C1F RVA=0x7D5EE0");
    }

    [Token(Token = "0x6002C20")]
    [Address(RVA = "0x1B759F0", Offset = "0x1B743F0", VA = "0x181B759F0", Slot = "64")]
    public void StayInTree(TreeInteractive treeInteractive, Collider enteredCollider, Collider triggerCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C20 token=0x6002C20 RVA=0x1B759F0");
    }

    [Token(Token = "0x6002C21")]
    [Address(RVA = "0x1B75A90", Offset = "0x1B74490", VA = "0x181B75A90", Slot = "67")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C21 token=0x6002C21 RVA=0x1B75A90");
    }

    [Token(Token = "0x6002C22")]
    [Address(RVA = "0x1B75BB0", Offset = "0x1B745B0", VA = "0x181B75BB0", Slot = "68")]
    public void DrawGizmosFoliageIntersection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C22 token=0x6002C22 RVA=0x1B75BB0");
    }

    [Token(Token = "0x6002C23")]
    [Address(RVA = "0x1B75BD0", Offset = "0x1B745D0", VA = "0x181B75BD0", Slot = "65")]
    public void ExitTree(TreeInteractive treeInteractive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C23 token=0x6002C23 RVA=0x1B75BD0");
    }

    [Token(Token = "0x6002C24")]
    [Address(RVA = "0x1B75D40", Offset = "0x1B74740", VA = "0x181B75D40")]
    public void SetAim(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C24 token=0x6002C24 RVA=0x1B75D40");
    }

    [Token(Token = "0x6002C25")]
    [Address(RVA = "0x1B75E20", Offset = "0x1B74820", VA = "0x181B75E20", Slot = "66")]
    public void SetPosToVoxel(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C25 token=0x6002C25 RVA=0x1B75E20");
    }

    [Token(Token = "0x6002C26")]
    [Address(RVA = "0x1B75F00", Offset = "0x1B74900", VA = "0x181B75F00", Slot = "61")]
    public void DrawGizmosSelectedVoxel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C26 token=0x6002C26 RVA=0x1B75F00");
    }

    [Token(Token = "0x6002C27")]
    [Address(RVA = "0x1B75F60", Offset = "0x1B74960", VA = "0x181B75F60")]
    private void OnMotionApplied(CollisionFlags obj, Vector3 motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C27 token=0x6002C27 RVA=0x1B75F60");
    }

    [Token(Token = "0x6002C28")]
    [Address(RVA = "0x1B760C0", Offset = "0x1B74AC0", VA = "0x181B760C0")]
    private void CheckVoxel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C28 token=0x6002C28 RVA=0x1B760C0");
    }

    [Token(Token = "0x6002C29")]
    [Address(RVA = "0x1B761F0", Offset = "0x1B74BF0", VA = "0x181B761F0")]
    private void OnTiltChanged(float tiltSide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C29 token=0x6002C29 RVA=0x1B761F0");
    }

    [Token(Token = "0x6002C2A")]
    [Address(RVA = "0x1B76430", Offset = "0x1B74E30", VA = "0x181B76430")]
    private void TiltDone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C2A token=0x6002C2A RVA=0x1B76430");
    }

    [Token(Token = "0x6002C2B")]
    [Address(RVA = "0x1B76510", Offset = "0x1B74F10", VA = "0x181B76510")]
    private void ResetZones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C2B token=0x6002C2B RVA=0x1B76510");
    }

    [Token(Token = "0x6002C2C")]
    [Address(RVA = "0x1B76AD0", Offset = "0x1B754D0", VA = "0x181B76AD0")]
    private bool HaveArmoredGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C2C token=0x6002C2C RVA=0x1B76AD0");
    }

    [Token(Token = "0x6002C2D")]
    [Address(RVA = "0x1B76F00", Offset = "0x1B75900", VA = "0x181B76F00")]
    private bool CalcAxe(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C2D token=0x6002C2D RVA=0x1B76F00");
    }

    [Token(Token = "0x6002C2E")]
    [Address(RVA = "0x1B77320", Offset = "0x1B75D20", VA = "0x181B77320")]
    private float CalcTotalArmors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C2E token=0x6002C2E RVA=0x1B77320");
    }

    [Token(Token = "0x6002C2F")]
    [Address(RVA = "0x1B77610", Offset = "0x1B76010", VA = "0x181B77610", Slot = "54")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C2F token=0x6002C2F RVA=0x1B77610");
    }

    [Token(Token = "0x6002C30")]
    [Address(RVA = "0x1B77820", Offset = "0x1B76220", VA = "0x181B77820", Slot = "48")]
    public void SetEnvironment(IndoorTrigger trigger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C30 token=0x6002C30 RVA=0x1B77820");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.GlobalEvents;
using EFT.HealthSystem;
using EFT.NextObservedPlayer;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000929")]
public class PhysicalBase
{
    [Token(Token = "0x200092A")]
    protected interface IObserverToPlayerBridge
    {
        [Token(Token = "0x17000A6F")]
        IPlayer iPlayer
        {
            [Token(Token = "0x600425E")]
            get;
        }

        [Token(Token = "0x17000A70")]
        SkillManager Skills
        {
            [Token(Token = "0x600425F")]
            get;
        }

        [Token(Token = "0x17000A71")]
        float TotalWeight
        {
            [Token(Token = "0x6004260")]
            get;
        }

        [Token(Token = "0x140000BF")]
        event Action OnTotalWeightUpdated;

        [Token(Token = "0x140000C0")]
        event Action<EPhysicalCondition, EPhysicalCondition> OnPhysicalConditionChanged;

        [Token(Token = "0x6004265")]
        bool PhysicalConditionContainsAny(EPhysicalCondition c);
    }

    [Token(Token = "0x200092B")]
    protected class PlayerBridge : IObserverToPlayerBridge
    {
        [Token(Token = "0x40035F1")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Action m_OnTotalWeightUpdated;

        [Token(Token = "0x40035F2")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private Action<EPhysicalCondition, EPhysicalCondition> m_OnPhysicalConditionChanged;

        [Token(Token = "0x40035F3")]
        [FieldOffset(Offset = "0x20")]
        private Player _player;

        [Token(Token = "0x17000A72")]
        public IPlayer iPlayer
        {
            [Token(Token = "0x6004266")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004266 token=0x6004266 RVA=0x710A10"); }
        }

        [Token(Token = "0x17000A73")]
        public SkillManager Skills
        {
            [Token(Token = "0x6004267")]
            [Address(RVA = "0x1D62710", Offset = "0x1D61110", VA = "0x181D62710", Slot = "5")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004267 token=0x6004267 RVA=0x1D62710"); }
        }

        [Token(Token = "0x17000A74")]
        public float TotalWeight
        {
            [Token(Token = "0x6004268")]
            [Address(RVA = "0x1D62740", Offset = "0x1D61140", VA = "0x181D62740", Slot = "6")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004268 token=0x6004268 RVA=0x1D62740"); }
        }

        [Token(Token = "0x140000C1")]
        public event Action OnTotalWeightUpdated
        {
            [Token(Token = "0x6004269")]
            [Address(RVA = "0x1D62810", Offset = "0x1D61210", VA = "0x181D62810", Slot = "7")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004269 token=0x6004269 RVA=0x1D62810"); }
            [Token(Token = "0x600426A")]
            [Address(RVA = "0x1D62900", Offset = "0x1D61300", VA = "0x181D62900", Slot = "8")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600426A token=0x600426A RVA=0x1D62900"); }
        }

        [Token(Token = "0x140000C2")]
        public event Action<EPhysicalCondition, EPhysicalCondition> OnPhysicalConditionChanged
        {
            [Token(Token = "0x600426B")]
            [Address(RVA = "0x1D629F0", Offset = "0x1D613F0", VA = "0x181D629F0", Slot = "9")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600426B token=0x600426B RVA=0x1D629F0"); }
            [Token(Token = "0x600426C")]
            [Address(RVA = "0x1D62B00", Offset = "0x1D61500", VA = "0x181D62B00", Slot = "10")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600426C token=0x600426C RVA=0x1D62B00"); }
        }

        [Token(Token = "0x600426D")]
        [Address(RVA = "0x1D62C10", Offset = "0x1D61610", VA = "0x181D62C10", Slot = "11")]
        public bool PhysicalConditionContainsAny(EPhysicalCondition c)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600426D token=0x600426D RVA=0x1D62C10");
        }

        [Token(Token = "0x600426E")]
        [Address(RVA = "0x1D62C40", Offset = "0x1D61640", VA = "0x181D62C40")]
        public PlayerBridge(Player player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600426E token=0x600426E RVA=0x1D62C40");
        }

        [Token(Token = "0x600426F")]
        [Address(RVA = "0x8F63A0", Offset = "0x8F4DA0", VA = "0x1808F63A0")]
        private void CallOnTotalWeightUpdated()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600426F token=0x600426F RVA=0x8F63A0");
        }

        [Token(Token = "0x6004270")]
        [Address(RVA = "0xCCE790", Offset = "0xCCD190", VA = "0x180CCE790")]
        private void CallOnPhysicalConditionChanged(EPhysicalCondition adddedOrRemoved, EPhysicalCondition result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004270 token=0x6004270 RVA=0xCCE790");
        }
    }

    [Token(Token = "0x200092C")]
    protected class ObserverBridge : IObserverToPlayerBridge
    {
        [Token(Token = "0x40035F4")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Action m_OnTotalWeightUpdated;

        [Token(Token = "0x40035F5")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private Action<EPhysicalCondition, EPhysicalCondition> m_OnPhysicalConditionChanged;

        [Token(Token = "0x40035F6")]
        [FieldOffset(Offset = "0x20")]
        private ObservedPlayerView _observedPlayer;

        [Token(Token = "0x17000A75")]
        public IPlayer iPlayer
        {
            [Token(Token = "0x6004271")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004271 token=0x6004271 RVA=0x710A10"); }
        }

        [Token(Token = "0x17000A76")]
        public SkillManager Skills
        {
            [Token(Token = "0x6004272")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "5")]
            get
            {
                // Reimplemented token=0x06004272 nativeRVA=0x6C36F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return null;
            }
        }

        [Token(Token = "0x17000A77")]
        public float TotalWeight
        {
            [Token(Token = "0x6004273")]
            [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "6")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004273 token=0x6004273 RVA=0x7D5FC0"); }
        }

        [Token(Token = "0x140000C3")]
        public event Action OnTotalWeightUpdated
        {
            [Token(Token = "0x6004274")]
            [Address(RVA = "0x1D62E90", Offset = "0x1D61890", VA = "0x181D62E90", Slot = "7")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004274 token=0x6004274 RVA=0x1D62E90"); }
            [Token(Token = "0x6004275")]
            [Address(RVA = "0x1D62F80", Offset = "0x1D61980", VA = "0x181D62F80", Slot = "8")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004275 token=0x6004275 RVA=0x1D62F80"); }
        }

        [Token(Token = "0x140000C4")]
        public event Action<EPhysicalCondition, EPhysicalCondition> OnPhysicalConditionChanged
        {
            [Token(Token = "0x6004276")]
            [Address(RVA = "0x1D63070", Offset = "0x1D61A70", VA = "0x181D63070", Slot = "9")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004276 token=0x6004276 RVA=0x1D63070"); }
            [Token(Token = "0x6004277")]
            [Address(RVA = "0x1D63180", Offset = "0x1D61B80", VA = "0x181D63180", Slot = "10")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004277 token=0x6004277 RVA=0x1D63180"); }
        }

        [Token(Token = "0x6004278")]
        [Address(RVA = "0x1D63290", Offset = "0x1D61C90", VA = "0x181D63290", Slot = "11")]
        public bool PhysicalConditionContainsAny(EPhysicalCondition c)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004278 token=0x6004278 RVA=0x1D63290");
        }

        [Token(Token = "0x6004279")]
        [Address(RVA = "0x1D632D0", Offset = "0x1D61CD0", VA = "0x181D632D0")]
        public ObserverBridge(ObservedPlayerView player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004279 token=0x6004279 RVA=0x1D632D0");
        }

        [Token(Token = "0x600427A")]
        [Address(RVA = "0x8F63A0", Offset = "0x8F4DA0", VA = "0x1808F63A0")]
        private void CallOnTotalWeightUpdated()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600427A token=0x600427A RVA=0x8F63A0");
        }

        [Token(Token = "0x600427B")]
        [Address(RVA = "0xCCE790", Offset = "0xCCD190", VA = "0x180CCE790")]
        private void CallOnPhysicalConditionChanged(EPhysicalCondition adddedOrRemoved, EPhysicalCondition result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600427B token=0x600427B RVA=0xCCE790");
        }
    }

    [Token(Token = "0x200092D")]
    public struct StaminaStruct
    {
        [Token(Token = "0x40035F7")]
        [FieldOffset(Offset = "0x0")]
        public bool StaminaExhausted;

        [Token(Token = "0x40035F8")]
        [FieldOffset(Offset = "0x1")]
        public bool OxygenExhausted;

        [Token(Token = "0x40035F9")]
        [FieldOffset(Offset = "0x2")]
        public bool HandsExhausted;

        [Token(Token = "0x600427C")]
        [Address(RVA = "0x1D635A0", Offset = "0x1D61FA0", VA = "0x181D635A0")]
        public bool Equals(StaminaStruct other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600427C token=0x600427C RVA=0x1D635A0");
        }
    }

    [Token(Token = "0x200092E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass123_0
    {
        [Token(Token = "0x40035FA")]
        [FieldOffset(Offset = "0x10")]
        public PhysicalBase _003C_003E4__this;

        [Token(Token = "0x40035FB")]
        [FieldOffset(Offset = "0x18")]
        public Action unsub;

        [Token(Token = "0x600427D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass123_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600427D token=0x600427D RVA=0x6C2000");
        }

        [Token(Token = "0x600427E")]
        [Address(RVA = "0x1D635C0", Offset = "0x1D61FC0", VA = "0x181D635C0")]
        internal float _003CInit_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600427E token=0x600427E RVA=0x1D635C0");
        }

        [Token(Token = "0x600427F")]
        [Address(RVA = "0x1D63660", Offset = "0x1D62060", VA = "0x181D63660")]
        internal float _003CInit_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600427F token=0x600427F RVA=0x1D63660");
        }

        [Token(Token = "0x6004280")]
        [Address(RVA = "0x1D63700", Offset = "0x1D62100", VA = "0x181D63700")]
        internal void _003CInit_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004280 token=0x6004280 RVA=0x1D63700");
        }

        [Token(Token = "0x6004281")]
        [Address(RVA = "0x1D63B00", Offset = "0x1D62500", VA = "0x181D63B00")]
        internal float _003CInit_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004281 token=0x6004281 RVA=0x1D63B00");
        }

        [Token(Token = "0x6004282")]
        [Address(RVA = "0x1D63B90", Offset = "0x1D62590", VA = "0x181D63B90")]
        internal float _003CInit_003Eb__4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004282 token=0x6004282 RVA=0x1D63B90");
        }

        [Token(Token = "0x6004283")]
        [Address(RVA = "0x1D63C30", Offset = "0x1D62630", VA = "0x181D63C30")]
        internal void _003CInit_003Eb__5(ClientPlayerEffectsPauseEvent calledEvent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004283 token=0x6004283 RVA=0x1D63C30");
        }
    }

    [Token(Token = "0x200092F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass157_0
    {
        [Token(Token = "0x40035FC")]
        [FieldOffset(Offset = "0x10")]
        public PhysicalBase _003C_003E4__this;

        [Token(Token = "0x40035FD")]
        [FieldOffset(Offset = "0x18")]
        public Action updateBreathStatus;

        [Token(Token = "0x6004284")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass157_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004284 token=0x6004284 RVA=0x6C2000");
        }

        [Token(Token = "0x6004285")]
        [Address(RVA = "0x1D63D10", Offset = "0x1D62710", VA = "0x181D63D10")]
        internal void _003CSubscribeToAudibleEffects_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004285 token=0x6004285 RVA=0x1D63D10");
        }

        [Token(Token = "0x6004286")]
        [Address(RVA = "0x1D63E50", Offset = "0x1D62850", VA = "0x181D63E50")]
        internal void _003CSubscribeToAudibleEffects_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004286 token=0x6004286 RVA=0x1D63E50");
        }
    }

    [Token(Token = "0x40035BC")]
    private const float MIN_STEP_SOUND = 0.6f;

    [Token(Token = "0x40035BD")]
    [FieldOffset(Offset = "0x10")]
    protected IObserverToPlayerBridge _playerBridge;

    [Token(Token = "0x40035BE")]
    [FieldOffset(Offset = "0x18")]
    public float MaxPoseLevel;

    [Token(Token = "0x40035BF")]
    [FieldOffset(Offset = "0x1C")]
    public float Overweight;

    [Token(Token = "0x40035C0")]
    [FieldOffset(Offset = "0x20")]
    public float WalkOverweight;

    [Token(Token = "0x40035C1")]
    [FieldOffset(Offset = "0x24")]
    public float WalkSpeedLimit;

    [Token(Token = "0x40035C2")]
    [FieldOffset(Offset = "0x28")]
    public float Inertia;

    [Token(Token = "0x40035C3")]
    [FieldOffset(Offset = "0x2C")]
    public float MoveSideInertia;

    [Token(Token = "0x40035C4")]
    [FieldOffset(Offset = "0x30")]
    public float MoveDiagonalInertia;

    [Token(Token = "0x40035C5")]
    [FieldOffset(Offset = "0x38")]
    public Deferred<float> MinStepSound;

    [Token(Token = "0x40035C6")]
    [FieldOffset(Offset = "0x40")]
    public Deferred<float> TransitionSpeed;

    [Token(Token = "0x40035C7")]
    [FieldOffset(Offset = "0x48")]
    public Deferred<float> PoseLevelIncreaseSpeed;

    [Token(Token = "0x40035C8")]
    [FieldOffset(Offset = "0x50")]
    public Deferred<float> PoseLevelDecreaseSpeed;

    [Token(Token = "0x40035C9")]
    [FieldOffset(Offset = "0x58")]
    public float SoundRadius;

    [Token(Token = "0x40035CA")]
    [FieldOffset(Offset = "0x5C")]
    private bool _droppedBelowFatigueThreshold;

    [Token(Token = "0x40035CB")]
    [FieldOffset(Offset = "0x60")]
    private float _fatigueTimer;

    [Token(Token = "0x40035CC")]
    [FieldOffset(Offset = "0x64")]
    public float Fatigue;

    [Token(Token = "0x40035CD")]
    [FieldOffset(Offset = "0x68")]
    public Stamina Stamina;

    [Token(Token = "0x40035CE")]
    [FieldOffset(Offset = "0x70")]
    public Stamina HandsStamina;

    [Token(Token = "0x40035CF")]
    [FieldOffset(Offset = "0x78")]
    public Stamina Oxygen;

    [Token(Token = "0x40035D0")]
    [FieldOffset(Offset = "0x80")]
    private float _capacityBuff;

    [Token(Token = "0x40035D1")]
    [FieldOffset(Offset = "0x84")]
    private float _restoreRateBuff;

    [Token(Token = "0x40035D2")]
    [FieldOffset(Offset = "0x88")]
    public float FallDamageMultiplier;

    [Token(Token = "0x40035D3")]
    [FieldOffset(Offset = "0x8C")]
    public float StaminaCapacity;

    [Token(Token = "0x40035D4")]
    [FieldOffset(Offset = "0x90")]
    public float StaminaRestoreRate;

    [Token(Token = "0x40035D5")]
    [FieldOffset(Offset = "0x94")]
    public float HandsCapacity;

    [Token(Token = "0x40035D6")]
    [FieldOffset(Offset = "0x98")]
    public float HandsRestoreRate;

    [Token(Token = "0x40035D7")]
    [FieldOffset(Offset = "0x9C")]
    public float OxygenCapacity;

    [Token(Token = "0x40035D8")]
    [FieldOffset(Offset = "0xA0")]
    public float OxygenRestoreRate;

    [Token(Token = "0x40035D9")]
    [FieldOffset(Offset = "0xA4")]
    public Vector2 WalkOverweightLimits;

    [Token(Token = "0x40035DA")]
    [FieldOffset(Offset = "0xAC")]
    public Vector2 BaseOverweightLimits;

    [Token(Token = "0x40035DB")]
    [FieldOffset(Offset = "0xB4")]
    public Vector3 BaseInertiaLimits;

    [Token(Token = "0x40035DC")]
    [FieldOffset(Offset = "0xC0")]
    public Vector2 SprintOverweightLimits;

    [Token(Token = "0x40035DD")]
    [FieldOffset(Offset = "0xC8")]
    public Vector2 WalkSpeedOverweightLimits;

    [Token(Token = "0x40035DE")]
    [FieldOffset(Offset = "0xD0")]
    protected float SprintOverweight;

    [Token(Token = "0x40035DF")]
    [FieldOffset(Offset = "0xD4")]
    public float PreviousWeight;

    [Token(Token = "0x40035E0")]
    [FieldOffset(Offset = "0xD8")]
    private bool _weightIsOutOfDate;

    [Token(Token = "0x40035E1")]
    [FieldOffset(Offset = "0xD9")]
    private bool _sprinting;

    [Token(Token = "0x40035E2")]
    [FieldOffset(Offset = "0xDA")]
    private StaminaStruct _serializationStruct;

    [Token(Token = "0x40035E3")]
    [FieldOffset(Offset = "0xDD")]
    private bool _canFatigue;

    [Token(Token = "0x40035E4")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private Action<bool> m_OnSprintStateChangedEvent;

    [Token(Token = "0x40035E5")]
    [FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private Action m_WeightRelatedValuesUpdated;

    [Token(Token = "0x40035E6")]
    [FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private Action m_OverweightIncreased;

    [Token(Token = "0x40035E7")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private Action<bool> m_EncumberedChanged;

    [Token(Token = "0x40035E8")]
    [FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private Action<bool> m_OverEncumberedChanged;

    [Token(Token = "0x40035E9")]
    [FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private Action m_HoldBreathChanged;

    [Token(Token = "0x40035EA")]
    [FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private bool BerserkRestorationFactor__BackingField;

    [Token(Token = "0x40035EB")]
    [FieldOffset(Offset = "0x114")]
    public float SprintAcceleration;

    [Token(Token = "0x40035EC")]
    [FieldOffset(Offset = "0x118")]
    public float PreSprintAcceleration;

    [Token(Token = "0x40035ED")]
    [FieldOffset(Offset = "0x11C")]
    private bool _encumbered;

    [Token(Token = "0x40035EE")]
    [FieldOffset(Offset = "0x11D")]
    private bool _overEncumbered;

    [Token(Token = "0x40035EF")]
    [FieldOffset(Offset = "0x120")]
    protected Action UnsubscribeAction;

    [Token(Token = "0x40035F0")]
    [FieldOffset(Offset = "0x128")]
    private bool _encumberDisabled;

    [Token(Token = "0x17000A5A")]
    public float CapacityBuff
    {
        [Token(Token = "0x600420C")]
        [Address(RVA = "0xBE6B00", Offset = "0xBE5500", VA = "0x180BE6B00")]
        get
        {
            // Reimplemented token=0x0600420C nativeRVA=0xBE6B00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._capacityBuff;
        }
        [Token(Token = "0x600420D")]
        [Address(RVA = "0x1D5ECC0", Offset = "0x1D5D6C0", VA = "0x181D5ECC0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600420D token=0x600420D RVA=0x1D5ECC0"); }
    }

    [Token(Token = "0x17000A5B")]
    public float RestoreRateBuff
    {
        [Token(Token = "0x600420E")]
        [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0")]
        get
        {
            // Reimplemented token=0x0600420E nativeRVA=0x8612B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._restoreRateBuff;
        }
        [Token(Token = "0x600420F")]
        [Address(RVA = "0x1D5ED50", Offset = "0x1D5D750", VA = "0x181D5ED50")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600420F token=0x600420F RVA=0x1D5ED50"); }
    }

    [Token(Token = "0x17000A5C")]
    public virtual bool Exhausted
    {
        [Token(Token = "0x600421D")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600421D nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000A5D")]
    public virtual bool CanSprint
    {
        [Token(Token = "0x600421E")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "5")]
        get
        {
            // Reimplemented token=0x0600421E nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17000A5E")]
    public virtual bool Sprinting
    {
        [Token(Token = "0x600421F")]
        [Address(RVA = "0xAF52C0", Offset = "0xAF3CC0", VA = "0x180AF52C0", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600421F nativeRVA=0xAF52C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sprinting;
        }
    }

    [Token(Token = "0x17000A5F")]
    public virtual bool HoldingBreath
    {
        [Token(Token = "0x6004220")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x06004220 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000A60")]
    public virtual bool CanJump
    {
        [Token(Token = "0x6004221")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "8")]
        get
        {
            // Reimplemented token=0x06004221 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17000A61")]
    public virtual bool CanVault
    {
        [Token(Token = "0x6004222")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "9")]
        get
        {
            // Reimplemented token=0x06004222 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17000A62")]
    public virtual bool CanClimb
    {
        [Token(Token = "0x6004223")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "10")]
        get
        {
            // Reimplemented token=0x06004223 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17000A63")]
    public virtual bool CanMeleeHit
    {
        [Token(Token = "0x6004224")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "11")]
        get
        {
            // Reimplemented token=0x06004224 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17000A64")]
    public virtual float FastWeaponSwitchStaminaLack
    {
        [Token(Token = "0x6004225")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004225 token=0x6004225 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17000A65")]
    public bool CanFatigue
    {
        [Token(Token = "0x6004226")]
        [Address(RVA = "0x1D5FE80", Offset = "0x1D5E880", VA = "0x181D5FE80")]
        get
        {
            // Reimplemented token=0x06004226 nativeRVA=0x1D5FE80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._canFatigue;
        }
    }

    [Token(Token = "0x17000A66")]
    public GlobalConfiguration.StaminaParameters StaminaParameters
    {
        [Token(Token = "0x6004227")]
        [Address(RVA = "0x1D5FE90", Offset = "0x1D5E890", VA = "0x181D5FE90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004227 token=0x6004227 RVA=0x1D5FE90"); }
    }

    [Token(Token = "0x17000A67")]
    public virtual bool BerserkRestorationFactor
    {
        [Token(Token = "0x6004228")]
        [Address(RVA = "0x1B88730", Offset = "0x1B87130", VA = "0x181B88730", Slot = "13")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004228 nativeRVA=0x1B88730.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BerserkRestorationFactor__BackingField;
        }
        [Token(Token = "0x6004229")]
        [Address(RVA = "0x1B88740", Offset = "0x1B87140", VA = "0x181B88740", Slot = "14")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06004229 nativeRVA=0x1B88740.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BerserkRestorationFactor__BackingField = value;
        }
    }

    [Token(Token = "0x17000A68")]
    public float SprintSpeed
    {
        [Token(Token = "0x600422A")]
        [Address(RVA = "0x1D5FF00", Offset = "0x1D5E900", VA = "0x181D5FF00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600422A token=0x600422A RVA=0x1D5FF00"); }
    }

    [Token(Token = "0x17000A69")]
    public float SprintSensitivity
    {
        [Token(Token = "0x600422B")]
        [Address(RVA = "0x1D5FF60", Offset = "0x1D5E960", VA = "0x181D5FF60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600422B token=0x600422B RVA=0x1D5FF60"); }
    }

    [Token(Token = "0x17000A6A")]
    public float MeleeSpeed
    {
        [Token(Token = "0x600422C")]
        [Address(RVA = "0x1D5FFC0", Offset = "0x1D5E9C0", VA = "0x181D5FFC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600422C token=0x600422C RVA=0x1D5FFC0"); }
    }

    [Token(Token = "0x17000A6B")]
    public StaminaStruct SerializationStruct
    {
        [Token(Token = "0x600422D")]
        [Address(RVA = "0x1D60010", Offset = "0x1D5EA10", VA = "0x181D60010")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600422D token=0x600422D RVA=0x1D60010"); }
        [Token(Token = "0x600422E")]
        [Address(RVA = "0x1D60080", Offset = "0x1D5EA80", VA = "0x181D60080")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600422E token=0x600422E RVA=0x1D60080"); }
    }

    [Token(Token = "0x17000A6C")]
    public bool EncumberDisabled
    {
        [Token(Token = "0x600422F")]
        [Address(RVA = "0x16A35A0", Offset = "0x16A1FA0", VA = "0x1816A35A0")]
        get
        {
            // Reimplemented token=0x0600422F nativeRVA=0x16A35A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._encumberDisabled;
        }
        [Token(Token = "0x6004230")]
        [Address(RVA = "0x1D601B0", Offset = "0x1D5EBB0", VA = "0x181D601B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004230 token=0x6004230 RVA=0x1D601B0"); }
    }

    [Token(Token = "0x17000A6D")]
    private bool IsEncumbered
    {
        [Token(Token = "0x6004237")]
        [Address(RVA = "0x1D601F0", Offset = "0x1D5EBF0", VA = "0x181D601F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004237 token=0x6004237 RVA=0x1D601F0"); }
    }

    [Token(Token = "0x17000A6E")]
    public bool BreathIsAudible
    {
        [Token(Token = "0x6004238")]
        [Address(RVA = "0x1D60230", Offset = "0x1D5EC30", VA = "0x181D60230")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004238 token=0x6004238 RVA=0x1D60230"); }
    }

    [Token(Token = "0x140000B9")]
    public event Action<bool> OnSprintStateChangedEvent
    {
        [Token(Token = "0x6004211")]
        [Address(RVA = "0x1D5F1C0", Offset = "0x1D5DBC0", VA = "0x181D5F1C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004211 token=0x6004211 RVA=0x1D5F1C0"); }
        [Token(Token = "0x6004212")]
        [Address(RVA = "0x1D5F2E0", Offset = "0x1D5DCE0", VA = "0x181D5F2E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004212 token=0x6004212 RVA=0x1D5F2E0"); }
    }

    [Token(Token = "0x140000BA")]
    public event Action WeightRelatedValuesUpdated
    {
        [Token(Token = "0x6004213")]
        [Address(RVA = "0x1D5F400", Offset = "0x1D5DE00", VA = "0x181D5F400")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004213 token=0x6004213 RVA=0x1D5F400"); }
        [Token(Token = "0x6004214")]
        [Address(RVA = "0x1D5F500", Offset = "0x1D5DF00", VA = "0x181D5F500")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004214 token=0x6004214 RVA=0x1D5F500"); }
    }

    [Token(Token = "0x140000BB")]
    public event Action OverweightIncreased
    {
        [Token(Token = "0x6004215")]
        [Address(RVA = "0x1D5F600", Offset = "0x1D5E000", VA = "0x181D5F600")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004215 token=0x6004215 RVA=0x1D5F600"); }
        [Token(Token = "0x6004216")]
        [Address(RVA = "0x1D5F700", Offset = "0x1D5E100", VA = "0x181D5F700")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004216 token=0x6004216 RVA=0x1D5F700"); }
    }

    [Token(Token = "0x140000BC")]
    public event Action<bool> EncumberedChanged
    {
        [Token(Token = "0x6004217")]
        [Address(RVA = "0x1D5F800", Offset = "0x1D5E200", VA = "0x181D5F800")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004217 token=0x6004217 RVA=0x1D5F800"); }
        [Token(Token = "0x6004218")]
        [Address(RVA = "0x1D5F920", Offset = "0x1D5E320", VA = "0x181D5F920")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004218 token=0x6004218 RVA=0x1D5F920"); }
    }

    [Token(Token = "0x140000BD")]
    public event Action<bool> OverEncumberedChanged
    {
        [Token(Token = "0x6004219")]
        [Address(RVA = "0x1D5FA40", Offset = "0x1D5E440", VA = "0x181D5FA40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004219 token=0x6004219 RVA=0x1D5FA40"); }
        [Token(Token = "0x600421A")]
        [Address(RVA = "0x1D5FB60", Offset = "0x1D5E560", VA = "0x181D5FB60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600421A token=0x600421A RVA=0x1D5FB60"); }
    }

    [Token(Token = "0x140000BE")]
    public event Action HoldBreathChanged
    {
        [Token(Token = "0x600421B")]
        [Address(RVA = "0x1D5FC80", Offset = "0x1D5E680", VA = "0x181D5FC80")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600421B token=0x600421B RVA=0x1D5FC80"); }
        [Token(Token = "0x600421C")]
        [Address(RVA = "0x1D5FD80", Offset = "0x1D5E780", VA = "0x181D5FD80")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600421C token=0x600421C RVA=0x1D5FD80"); }
    }

    [Token(Token = "0x6004210")]
    [Address(RVA = "0x1D5EDA0", Offset = "0x1D5D7A0", VA = "0x181D5EDA0")]
    protected void RefreshStaminaBuffs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004210 token=0x6004210 RVA=0x1D5EDA0");
    }

    [Token(Token = "0x6004231")]
    [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "15")]
    protected virtual float GetOxygenRestorationFunc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004231 token=0x6004231 RVA=0x7D5FC0");
    }

    [Token(Token = "0x6004232")]
    [Address(RVA = "0x1CE72E0", Offset = "0x1CE5CE0", VA = "0x181CE72E0", Slot = "16")]
    protected virtual float GetOxygenCapacityFunc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004232 token=0x6004232 RVA=0x1CE72E0");
    }

    [Token(Token = "0x6004233")]
    [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "17")]
    protected virtual float GetStaminaRestorationFunc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004233 token=0x6004233 RVA=0x7D5FC0");
    }

    [Token(Token = "0x6004234")]
    [Address(RVA = "0x1CE72E0", Offset = "0x1CE5CE0", VA = "0x181CE72E0", Slot = "18")]
    protected virtual float GetStaminaCapacityFunc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004234 token=0x6004234 RVA=0x1CE72E0");
    }

    [Token(Token = "0x6004235")]
    [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "19")]
    protected virtual float GetHandsRestorationFunc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004235 token=0x6004235 RVA=0x7D5FC0");
    }

    [Token(Token = "0x6004236")]
    [Address(RVA = "0x1CE72E0", Offset = "0x1CE5CE0", VA = "0x181CE72E0", Slot = "20")]
    protected virtual float GetHandsCapacityFunc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004236 token=0x6004236 RVA=0x1CE72E0");
    }

    [Token(Token = "0x6004239")]
    [Address(RVA = "0x1D602B0", Offset = "0x1D5ECB0", VA = "0x181D602B0", Slot = "21")]
    public virtual void Init(IPlayer iPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004239 token=0x6004239 RVA=0x1D602B0");
    }

    [Token(Token = "0x600423A")]
    [Address(RVA = "0x1D60F90", Offset = "0x1D5F990", VA = "0x181D60F90")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600423A token=0x600423A RVA=0x1D60F90");
    }

    [Token(Token = "0x600423B")]
    [Address(RVA = "0x1D611B0", Offset = "0x1D5FBB0", VA = "0x181D611B0")]
    public void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600423B token=0x600423B RVA=0x1D611B0");
    }

    [Token(Token = "0x600423C")]
    [Address(RVA = "0x1D61240", Offset = "0x1D5FC40", VA = "0x181D61240")]
    private void OnPlayerEffectsPaused(ClientPlayerEffectsPauseEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600423C token=0x600423C RVA=0x1D61240");
    }

    [Token(Token = "0x600423D")]
    [Address(RVA = "0x146C650", Offset = "0x146B050", VA = "0x18146C650")]
    private void MarkWeightAsDirty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600423D token=0x600423D RVA=0x146C650");
    }

    [Token(Token = "0x600423E")]
    [Address(RVA = "0x1D61310", Offset = "0x1D5FD10", VA = "0x181D61310", Slot = "22")]
    protected virtual void PhysicalConditionChanged(EPhysicalCondition diff, EPhysicalCondition full)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600423E token=0x600423E RVA=0x1D61310");
    }

    [Token(Token = "0x600423F")]
    [Address(RVA = "0x1D61350", Offset = "0x1D5FD50", VA = "0x181D61350")]
    protected void InvokeEnergyExpenseEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600423F token=0x600423F RVA=0x1D61350");
    }

    [Token(Token = "0x6004240")]
    [Address(RVA = "0x1D613A0", Offset = "0x1D5FDA0", VA = "0x181D613A0", Slot = "23")]
    public virtual void InvokeInsufficient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004240 token=0x6004240 RVA=0x1D613A0");
    }

    [Token(Token = "0x6004241")]
    [Address(RVA = "0x1CA3A40", Offset = "0x1CA2440", VA = "0x181CA3A40")]
    protected void InvokeWeightRelatedValuesUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004241 token=0x6004241 RVA=0x1CA3A40");
    }

    [Token(Token = "0x6004242")]
    [Address(RVA = "0x1D613C0", Offset = "0x1D5FDC0", VA = "0x181D613C0")]
    protected void InvokeOverweightIncreased()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004242 token=0x6004242 RVA=0x1D613C0");
    }

    [Token(Token = "0x6004243")]
    [Address(RVA = "0x18534E0", Offset = "0x1851EE0", VA = "0x1818534E0")]
    protected void InvokeHoldBreathChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004243 token=0x6004243 RVA=0x18534E0");
    }

    [Token(Token = "0x6004244")]
    [Address(RVA = "0x1D613E0", Offset = "0x1D5FDE0", VA = "0x181D613E0")]
    private void OnHealthEffectChanged(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004244 token=0x6004244 RVA=0x1D613E0");
    }

    [Token(Token = "0x6004245")]
    [Address(RVA = "0x1D61450", Offset = "0x1D5FE50", VA = "0x181D61450")]
    public void OnWeightLimitsUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004245 token=0x6004245 RVA=0x1D61450");
    }

    [Token(Token = "0x6004246")]
    [Address(RVA = "0x1D61480", Offset = "0x1D5FE80", VA = "0x181D61480")]
    public void UpdateWeightLimits()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004246 token=0x6004246 RVA=0x1D61480");
    }

    [Token(Token = "0x6004247")]
    [Address(RVA = "0x1D61940", Offset = "0x1D60340", VA = "0x181D61940")]
    public float CalculateValue(Vector3 dependency, float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004247 token=0x6004247 RVA=0x1D61940");
    }

    [Token(Token = "0x6004248")]
    [Address(RVA = "0x1D619C0", Offset = "0x1D603C0", VA = "0x181D619C0", Slot = "24")]
    public virtual void OnWeightUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004248 token=0x6004248 RVA=0x1D619C0");
    }

    [Token(Token = "0x6004249")]
    [Address(RVA = "0x1D62000", Offset = "0x1D60A00", VA = "0x181D62000")]
    protected void UpdateInternalParameters(float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004249 token=0x6004249 RVA=0x1D62000");
    }

    [Token(Token = "0x600424A")]
    [Address(RVA = "0xAF52D0", Offset = "0xAF3CD0", VA = "0x180AF52D0", Slot = "25")]
    public virtual void Sprint(bool target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600424A token=0x600424A RVA=0xAF52D0");
    }

    [Token(Token = "0x600424B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "26")]
    public virtual void Aim(float mass = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600424B token=0x600424B RVA=0x6C2000");
    }

    [Token(Token = "0x600424C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "27")]
    public virtual void HoldBreath(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600424C token=0x600424C RVA=0x6C2000");
    }

    [Token(Token = "0x600424D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "28")]
    public virtual void Update(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600424D token=0x600424D RVA=0x6C2000");
    }

    [Token(Token = "0x600424E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "29")]
    public virtual void OnBreach()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600424E token=0x600424E RVA=0x6C2000");
    }

    [Token(Token = "0x600424F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "30")]
    public virtual void OnThrow(bool lowThrow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600424F token=0x600424F RVA=0x6C2000");
    }

    [Token(Token = "0x6004250")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "31")]
    public virtual void ConsumeAsMelee(float expense)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004250 token=0x6004250 RVA=0x6C2000");
    }

    [Token(Token = "0x6004251")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "32")]
    public virtual void AddTearGasStaminaDrain(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004251 token=0x6004251 RVA=0x6C2000");
    }

    [Token(Token = "0x6004252")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "33")]
    public virtual void RemoveTearGasStaminaDrain(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004252 token=0x6004252 RVA=0x6C2000");
    }

    [Token(Token = "0x6004253")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "34")]
    public virtual void OnJump(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004253 token=0x6004253 RVA=0x6C2000");
    }

    [Token(Token = "0x6004254")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "35")]
    public virtual void BulletHit(float staminaBurnRate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004254 token=0x6004254 RVA=0x6C2000");
    }

    [Token(Token = "0x6004255")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "36")]
    public virtual void StandUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004255 token=0x6004255 RVA=0x6C2000");
    }

    [Token(Token = "0x6004256")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "37")]
    public virtual void SetStaminaPose(int poseIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004256 token=0x6004256 RVA=0x6C2000");
    }

    [Token(Token = "0x6004257")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "38")]
    public virtual void ConsumePoseLevelChange(float notches)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004257 token=0x6004257 RVA=0x6C2000");
    }

    [Token(Token = "0x6004258")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "39")]
    public virtual void OnWeaponSwitchFast(int weaponTypeMasteringLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004258 token=0x6004258 RVA=0x6C2000");
    }

    [Token(Token = "0x6004259")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "40")]
    public virtual void OnVault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004259 token=0x6004259 RVA=0x6C2000");
    }

    [Token(Token = "0x600425A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "41")]
    public virtual void OnClimb()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600425A token=0x600425A RVA=0x6C2000");
    }

    [Token(Token = "0x600425B")]
    [Address(RVA = "0x1D621A0", Offset = "0x1D60BA0", VA = "0x181D621A0")]
    public Action SubscribeToAudibleEffects(Action updateBreathStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600425B token=0x600425B RVA=0x1D621A0");
    }

    [Token(Token = "0x600425C")]
    [Address(RVA = "0x1D624A0", Offset = "0x1D60EA0", VA = "0x181D624A0")]
    private void OnStaminaOnThresholdPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600425C token=0x600425C RVA=0x1D624A0");
    }

    [Token(Token = "0x600425D")]
    [Address(RVA = "0x1D624D0", Offset = "0x1D60ED0", VA = "0x181D624D0")]
    public PhysicalBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600425D token=0x600425D RVA=0x1D624D0");
    }
}

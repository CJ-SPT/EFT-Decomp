// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.HealthSystem;
using Il2CppDummyDll;

[Token(Token = "0x2000920")]
public class Physical : PhysicalBase
{
    [Token(Token = "0x2000921")]
    public enum EConsumptionType
    {
        [Token(Token = "0x4003580")]
        OverweightIdle,

        [Token(Token = "0x4003581")]
        Sprint,

        [Token(Token = "0x4003582")]
        Walk,

        [Token(Token = "0x4003583")]
        Jump,

        [Token(Token = "0x4003584")]
        Aim,

        [Token(Token = "0x4003585")]
        Melee,

        [Token(Token = "0x4003586")]
        HoldBreath,

        [Token(Token = "0x4003587")]
        Wound,

        [Token(Token = "0x4003588")]
        TearGas,

        [Token(Token = "0x4003589")]
        StandUp,

        [Token(Token = "0x400358A")]
        Prone,

        [Token(Token = "0x400358B")]
        SitToStand,

        [Token(Token = "0x400358C")]
        FastWeaponSwitch,

        [Token(Token = "0x400358D")]
        VaultLegs,

        [Token(Token = "0x400358E")]
        ClimbLegs,

        [Token(Token = "0x400358F")]
        VaultHands,

        [Token(Token = "0x4003590")]
        ClimbHands,
    }

    [Token(Token = "0x2000922")]
    public enum EPose
    {
        [Token(Token = "0x4003592")]
        Prone,

        [Token(Token = "0x4003593")]
        Sit,

        [Token(Token = "0x4003594")]
        Stand,
    }

    [Token(Token = "0x2000923")]
    [Flags]
    public enum EConsumptionTarget
    {
        [Token(Token = "0x4003596")]
        Base = 1,

        [Token(Token = "0x4003597")]
        Hands = 2,

        [Token(Token = "0x4003598")]
        Oxygen = 4,

        [Token(Token = "0x4003599")]
        None = 8,
    }

    [Token(Token = "0x2000924")]
    public sealed class Consumption
    {
        [Token(Token = "0x2000925")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass13_0
        {
            [Token(Token = "0x40035A4")]
            [FieldOffset(Offset = "0x10")]
            public Consumption _003C_003E4__this;

            [Token(Token = "0x40035A5")]
            [FieldOffset(Offset = "0x18")]
            public PhysicalBase physical;

            [Token(Token = "0x60041D3")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass13_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041D3 token=0x60041D3 RVA=0x6C2000");
            }

            [Token(Token = "0x60041D4")]
            [Address(RVA = "0x1D5B3C0", Offset = "0x1D59DC0", VA = "0x181D5B3C0")]
            internal void _003CApplyTo_003Eg__Fallback_007C0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041D4 token=0x60041D4 RVA=0x1D5B3C0");
            }

            [Token(Token = "0x60041D5")]
            [Address(RVA = "0x1D5B5F0", Offset = "0x1D59FF0", VA = "0x181D5B5F0")]
            internal void _003CApplyTo_003Eb__1()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041D5 token=0x60041D5 RVA=0x1D5B5F0");
            }
        }

        [Token(Token = "0x400359A")]
        [FieldOffset(Offset = "0x10")]
        public readonly EConsumptionType ConsumptionType;

        [Token(Token = "0x400359B")]
        [FieldOffset(Offset = "0x18")]
        public Compute<float> Delta;

        [Token(Token = "0x400359C")]
        [FieldOffset(Offset = "0x20")]
        public Compute<bool> Availability;

        [Token(Token = "0x400359D")]
        [FieldOffset(Offset = "0x28")]
        public float StartThreshold;

        [Token(Token = "0x400359E")]
        [FieldOffset(Offset = "0x2C")]
        public EConsumptionTarget Requires;

        [Token(Token = "0x400359F")]
        [FieldOffset(Offset = "0x30")]
        public float Downtime;

        [Token(Token = "0x40035A0")]
        [FieldOffset(Offset = "0x34")]
        public bool AllowsRestoration;

        [Token(Token = "0x40035A1")]
        [FieldOffset(Offset = "0x35")]
        public bool IgnoresConsumptionMultiplier;

        [Token(Token = "0x40035A2")]
        [FieldOffset(Offset = "0x38")]
        public EConsumptionTarget PrimaryTarget;

        [Token(Token = "0x40035A3")]
        [FieldOffset(Offset = "0x40")]
        private Action _stopConsumption;

        [Token(Token = "0x60041CF")]
        [Address(RVA = "0x1D5AD40", Offset = "0x1D59740", VA = "0x181D5AD40")]
        public Consumption(EConsumptionType consumptionType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041CF token=0x60041CF RVA=0x1D5AD40");
        }

        [Token(Token = "0x60041D0")]
        [Address(RVA = "0x1D5AD50", Offset = "0x1D59750", VA = "0x181D5AD50")]
        public void SetActive(PhysicalBase physical, bool isActive)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041D0 token=0x60041D0 RVA=0x1D5AD50");
        }

        [Token(Token = "0x60041D1")]
        [Address(RVA = "0x1D5ADE0", Offset = "0x1D597E0", VA = "0x181D5ADE0")]
        public void Consume(PhysicalBase physical, bool fromHit = false)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041D1 token=0x60041D1 RVA=0x1D5ADE0");
        }

        [Token(Token = "0x60041D2")]
        [Address(RVA = "0x1D5AEA0", Offset = "0x1D598A0", VA = "0x181D5AEA0")]
        private void ApplyTo(PhysicalBase physical)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041D2 token=0x60041D2 RVA=0x1D5AEA0");
        }
    }

    [Token(Token = "0x2000926")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass60_0
    {
        [Token(Token = "0x40035A6")]
        [FieldOffset(Offset = "0x10")]
        public Physical _003C_003E4__this;

        [Token(Token = "0x40035A7")]
        [FieldOffset(Offset = "0x18")]
        public Action unsub;

        [Token(Token = "0x60041D6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass60_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041D6 token=0x60041D6 RVA=0x6C2000");
        }

        [Token(Token = "0x60041D7")]
        [Address(RVA = "0x1D5B690", Offset = "0x1D5A090", VA = "0x181D5B690")]
        internal void _003CInit_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041D7 token=0x60041D7 RVA=0x1D5B690");
        }

        [Token(Token = "0x60041D8")]
        [Address(RVA = "0x1D5BCD0", Offset = "0x1D5A6D0", VA = "0x181D5BCD0")]
        internal float _003CInit_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041D8 token=0x60041D8 RVA=0x1D5BCD0");
        }

        [Token(Token = "0x60041D9")]
        [Address(RVA = "0x1D5BE60", Offset = "0x1D5A860", VA = "0x181D5BE60")]
        internal bool _003CInit_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041D9 token=0x60041D9 RVA=0x1D5BE60");
        }

        [Token(Token = "0x60041DA")]
        [Address(RVA = "0x1D5C120", Offset = "0x1D5AB20", VA = "0x181D5C120")]
        internal float _003CInit_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041DA token=0x60041DA RVA=0x1D5C120");
        }

        [Token(Token = "0x60041DB")]
        [Address(RVA = "0x1D5C310", Offset = "0x1D5AD10", VA = "0x181D5C310")]
        internal float _003CInit_003Eb__4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041DB token=0x60041DB RVA=0x1D5C310");
        }

        [Token(Token = "0x60041DC")]
        [Address(RVA = "0x1D5C340", Offset = "0x1D5AD40", VA = "0x181D5C340")]
        internal float _003CInit_003Eb__5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041DC token=0x60041DC RVA=0x1D5C340");
        }

        [Token(Token = "0x60041DD")]
        [Address(RVA = "0x1D5C360", Offset = "0x1D5AD60", VA = "0x181D5C360")]
        internal float _003CInit_003Eb__6()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041DD token=0x60041DD RVA=0x1D5C360");
        }

        [Token(Token = "0x60041DE")]
        [Address(RVA = "0x1D5C380", Offset = "0x1D5AD80", VA = "0x181D5C380")]
        internal float _003CInit_003Eb__7()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041DE token=0x60041DE RVA=0x1D5C380");
        }

        [Token(Token = "0x60041DF")]
        [Address(RVA = "0x1D5C440", Offset = "0x1D5AE40", VA = "0x181D5C440")]
        internal float _003CInit_003Eb__8()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041DF token=0x60041DF RVA=0x1D5C440");
        }

        [Token(Token = "0x60041E0")]
        [Address(RVA = "0x1D5C650", Offset = "0x1D5B050", VA = "0x181D5C650")]
        internal bool _003CInit_003Eb__9()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041E0 token=0x60041E0 RVA=0x1D5C650");
        }

        [Token(Token = "0x60041E1")]
        [Address(RVA = "0x1D5C720", Offset = "0x1D5B120", VA = "0x181D5C720")]
        internal float _003CInit_003Eb__10()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041E1 token=0x60041E1 RVA=0x1D5C720");
        }

        [Token(Token = "0x60041E2")]
        [Address(RVA = "0x1D5C880", Offset = "0x1D5B280", VA = "0x181D5C880")]
        internal float _003CInit_003Eb__11()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041E2 token=0x60041E2 RVA=0x1D5C880");
        }

        [Token(Token = "0x60041E3")]
        [Address(RVA = "0x1D5CC50", Offset = "0x1D5B650", VA = "0x181D5CC50")]
        internal float _003CInit_003Eb__12()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041E3 token=0x60041E3 RVA=0x1D5CC50");
        }

        [Token(Token = "0x60041E4")]
        [Address(RVA = "0x1D5CCF0", Offset = "0x1D5B6F0", VA = "0x181D5CCF0")]
        internal float _003CInit_003Eb__13()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041E4 token=0x60041E4 RVA=0x1D5CCF0");
        }

        [Token(Token = "0x60041E5")]
        [Address(RVA = "0x1D5CDA0", Offset = "0x1D5B7A0", VA = "0x181D5CDA0")]
        internal float _003CInit_003Eb__14()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041E5 token=0x60041E5 RVA=0x1D5CDA0");
        }

        [Token(Token = "0x60041E6")]
        [Address(RVA = "0x1D5CDD0", Offset = "0x1D5B7D0", VA = "0x181D5CDD0")]
        internal float _003CInit_003Eb__15()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041E6 token=0x60041E6 RVA=0x1D5CDD0");
        }

        [Token(Token = "0x60041E7")]
        [Address(RVA = "0x1D5CE40", Offset = "0x1D5B840", VA = "0x181D5CE40")]
        internal float _003CInit_003Eb__16()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041E7 token=0x60041E7 RVA=0x1D5CE40");
        }

        [Token(Token = "0x60041E8")]
        [Address(RVA = "0x1D5CED0", Offset = "0x1D5B8D0", VA = "0x181D5CED0")]
        internal float _003CInit_003Eb__17()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041E8 token=0x60041E8 RVA=0x1D5CED0");
        }

        [Token(Token = "0x60041E9")]
        [Address(RVA = "0x1D5CFE0", Offset = "0x1D5B9E0", VA = "0x181D5CFE0")]
        internal float _003CInit_003Eb__18()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041E9 token=0x60041E9 RVA=0x1D5CFE0");
        }

        [Token(Token = "0x60041EA")]
        [Address(RVA = "0x1D5D0B0", Offset = "0x1D5BAB0", VA = "0x181D5D0B0")]
        internal float _003CInit_003Eb__19()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041EA token=0x60041EA RVA=0x1D5D0B0");
        }

        [Token(Token = "0x60041EB")]
        [Address(RVA = "0x1D5D260", Offset = "0x1D5BC60", VA = "0x181D5D260")]
        internal float _003CInit_003Eb__20()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041EB token=0x60041EB RVA=0x1D5D260");
        }
    }

    [Token(Token = "0x400356C")]
    private const float OVERWEIGHT_STANCE = 0.9f;

    [Token(Token = "0x400356D")]
    [FieldOffset(Offset = "0x130")]
    public readonly Dictionary<EConsumptionType, Consumption> Consumptions;

    [Token(Token = "0x400356E")]
    [FieldOffset(Offset = "0x138")]
    public float BaseHoldBreathConsumption;

    [Token(Token = "0x400356F")]
    [FieldOffset(Offset = "0x13C")]
    private bool _sprinting;

    [Token(Token = "0x4003570")]
    [FieldOffset(Offset = "0x140")]
    private EPose _pose;

    [Token(Token = "0x4003571")]
    [FieldOffset(Offset = "0x144")]
    private float _aimMass;

    [Token(Token = "0x4003572")]
    [FieldOffset(Offset = "0x148")]
    private readonly float[] _aimMultiplierByPose;

    [Token(Token = "0x4003573")]
    [FieldOffset(Offset = "0x150")]
    private readonly float[] _restorationMultiplierByPose;

    [Token(Token = "0x4003574")]
    [FieldOffset(Offset = "0x158")]
    private readonly float[] _overweightConsumptionByPose;

    [Token(Token = "0x4003575")]
    [FieldOffset(Offset = "0x160")]
    private float _meleeConsumedRef;

    [Token(Token = "0x4003576")]
    [FieldOffset(Offset = "0x164")]
    private float _woundConsumedRef;

    [Token(Token = "0x4003577")]
    [FieldOffset(Offset = "0x168")]
    private float _tearGasDrain;

    [Token(Token = "0x4003578")]
    [FieldOffset(Offset = "0x16C")]
    private float _notchesUpdated;

    [Token(Token = "0x4003579")]
    [FieldOffset(Offset = "0x170")]
    private float _sprintSpamSize;

    [Token(Token = "0x400357A")]
    [FieldOffset(Offset = "0x174")]
    private float _sprintSpamTimer;

    [Token(Token = "0x400357B")]
    [FieldOffset(Offset = "0x178")]
    private float _fastWeaponSwitchStaminaLack;

    [Token(Token = "0x400357C")]
    [FieldOffset(Offset = "0x17C")]
    private int _weaponTypeMasteringLevel;

    [Token(Token = "0x400357D")]
    [FieldOffset(Offset = "0x180")]
    private readonly Consumption _sprintSpam;

    [Token(Token = "0x400357E")]
    [FieldOffset(Offset = "0x188")]
    private Player _player;

    [Token(Token = "0x17000A41")]
    public override bool Exhausted
    {
        [Token(Token = "0x600418F")]
        [Address(RVA = "0x1D54960", Offset = "0x1D53360", VA = "0x181D54960", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600418F token=0x600418F RVA=0x1D54960"); }
    }

    [Token(Token = "0x17000A42")]
    public override bool CanSprint
    {
        [Token(Token = "0x6004190")]
        [Address(RVA = "0x1D549A0", Offset = "0x1D533A0", VA = "0x181D549A0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004190 token=0x6004190 RVA=0x1D549A0"); }
    }

    [Token(Token = "0x17000A43")]
    public override bool Sprinting
    {
        [Token(Token = "0x6004191")]
        [Address(RVA = "0x1D54A80", Offset = "0x1D53480", VA = "0x181D54A80", Slot = "6")]
        get
        {
            // Reimplemented token=0x06004191 nativeRVA=0x1D54A80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sprinting;
        }
    }

    [Token(Token = "0x17000A44")]
    public override bool HoldingBreath
    {
        [Token(Token = "0x6004192")]
        [Address(RVA = "0x1D54A90", Offset = "0x1D53490", VA = "0x181D54A90", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004192 token=0x6004192 RVA=0x1D54A90"); }
    }

    [Token(Token = "0x17000A45")]
    public override bool CanJump
    {
        [Token(Token = "0x6004193")]
        [Address(RVA = "0x1D54B30", Offset = "0x1D53530", VA = "0x181D54B30", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004193 token=0x6004193 RVA=0x1D54B30"); }
    }

    [Token(Token = "0x17000A46")]
    public override bool CanVault
    {
        [Token(Token = "0x6004194")]
        [Address(RVA = "0x1D54C10", Offset = "0x1D53610", VA = "0x181D54C10", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004194 token=0x6004194 RVA=0x1D54C10"); }
    }

    [Token(Token = "0x17000A47")]
    public override bool CanClimb
    {
        [Token(Token = "0x6004195")]
        [Address(RVA = "0x1D54E80", Offset = "0x1D53880", VA = "0x181D54E80", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004195 token=0x6004195 RVA=0x1D54E80"); }
    }

    [Token(Token = "0x17000A48")]
    public override bool CanMeleeHit
    {
        [Token(Token = "0x6004196")]
        [Address(RVA = "0x1D550F0", Offset = "0x1D53AF0", VA = "0x181D550F0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004196 token=0x6004196 RVA=0x1D550F0"); }
    }

    [Token(Token = "0x17000A49")]
    public override bool BerserkRestorationFactor
    {
        [Token(Token = "0x6004197")]
        [Address(RVA = "0x1D55280", Offset = "0x1D53C80", VA = "0x181D55280", Slot = "14")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004197 token=0x6004197 RVA=0x1D55280"); }
    }

    [Token(Token = "0x17000A4A")]
    public override float FastWeaponSwitchStaminaLack
    {
        [Token(Token = "0x6004198")]
        [Address(RVA = "0x1D552D0", Offset = "0x1D53CD0", VA = "0x181D552D0", Slot = "12")]
        get
        {
            // Reimplemented token=0x06004198 nativeRVA=0x1D552D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fastWeaponSwitchStaminaLack;
        }
    }

    [Token(Token = "0x17000A4B")]
    private float HydrationFactor
    {
        [Token(Token = "0x6004199")]
        [Address(RVA = "0x1D552E0", Offset = "0x1D53CE0", VA = "0x181D552E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004199 token=0x6004199 RVA=0x1D552E0"); }
    }

    [Token(Token = "0x17000A4C")]
    private float PerkStaminaConsumptionMultiplier
    {
        [Token(Token = "0x600419A")]
        [Address(RVA = "0x1D553B0", Offset = "0x1D53DB0", VA = "0x181D553B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600419A token=0x600419A RVA=0x1D553B0"); }
    }

    [Token(Token = "0x17000A4D")]
    private float PerkHandsStaminaConsumptionMultiplier
    {
        [Token(Token = "0x600419B")]
        [Address(RVA = "0x1D55470", Offset = "0x1D53E70", VA = "0x181D55470")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600419B token=0x600419B RVA=0x1D55470"); }
    }

    [Token(Token = "0x17000A4E")]
    private float PerkStaminaRestorationMultiplier
    {
        [Token(Token = "0x600419C")]
        [Address(RVA = "0x1D55530", Offset = "0x1D53F30", VA = "0x181D55530")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600419C token=0x600419C RVA=0x1D55530"); }
    }

    [Token(Token = "0x17000A4F")]
    private float PerkHandsStaminaRestorationMultiplier
    {
        [Token(Token = "0x600419D")]
        [Address(RVA = "0x1D555F0", Offset = "0x1D53FF0", VA = "0x181D555F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600419D token=0x600419D RVA=0x1D555F0"); }
    }

    [Token(Token = "0x17000A50")]
    private float PerkStaminaCapacityOffset
    {
        [Token(Token = "0x600419E")]
        [Address(RVA = "0x1D556B0", Offset = "0x1D540B0", VA = "0x181D556B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600419E token=0x600419E RVA=0x1D556B0"); }
    }

    [Token(Token = "0x17000A51")]
    private float PerkHandsStaminaCapacityOffset
    {
        [Token(Token = "0x600419F")]
        [Address(RVA = "0x1D55770", Offset = "0x1D54170", VA = "0x181D55770")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600419F token=0x600419F RVA=0x1D55770"); }
    }

    [Token(Token = "0x17000A52")]
    private float PerkFallDamageMultiplier
    {
        [Token(Token = "0x60041A0")]
        [Address(RVA = "0x1D55830", Offset = "0x1D54230", VA = "0x181D55830")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041A0 token=0x60041A0 RVA=0x1D55830"); }
    }

    [Token(Token = "0x60041A1")]
    [Address(RVA = "0x1D558F0", Offset = "0x1D542F0", VA = "0x181D558F0")]
    public Physical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041A1 token=0x60041A1 RVA=0x1D558F0");
    }

    [Token(Token = "0x60041A2")]
    [Address(RVA = "0x1D55DC0", Offset = "0x1D547C0", VA = "0x181D55DC0", Slot = "21")]
    public override void Init(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041A2 token=0x60041A2 RVA=0x1D55DC0");
    }

    [Token(Token = "0x60041A3")]
    [Address(RVA = "0x1D57770", Offset = "0x1D56170", VA = "0x181D57770")]
    private void OnStaminaThresholdPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041A3 token=0x60041A3 RVA=0x1D57770");
    }

    [Token(Token = "0x60041A4")]
    [Address(RVA = "0x1D577C0", Offset = "0x1D561C0", VA = "0x181D577C0")]
    private void OnStrLevelUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041A4 token=0x60041A4 RVA=0x1D577C0");
    }

    [Token(Token = "0x60041A5")]
    [Address(RVA = "0x1D57840", Offset = "0x1D56240", VA = "0x181D57840")]
    private void HandsStaminaExpired()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041A5 token=0x60041A5 RVA=0x1D57840");
    }

    [Token(Token = "0x60041A6")]
    [Address(RVA = "0x1D57950", Offset = "0x1D56350", VA = "0x181D57950")]
    private void StaminaExpired()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041A6 token=0x60041A6 RVA=0x1D57950");
    }

    [Token(Token = "0x60041A7")]
    [Address(RVA = "0x1D57A60", Offset = "0x1D56460", VA = "0x181D57A60")]
    private void OxygenExpired()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041A7 token=0x60041A7 RVA=0x1D57A60");
    }

    [Token(Token = "0x60041A8")]
    [Address(RVA = "0x1D57B70", Offset = "0x1D56570", VA = "0x181D57B70")]
    private void OnStaminaValueChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041A8 token=0x60041A8 RVA=0x1D57B70");
    }

    [Token(Token = "0x60041A9")]
    [Address(RVA = "0x1D57BF0", Offset = "0x1D565F0", VA = "0x181D57BF0", Slot = "36")]
    public override void StandUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041A9 token=0x60041A9 RVA=0x1D57BF0");
    }

    [Token(Token = "0x60041AA")]
    [Address(RVA = "0x1D57CE0", Offset = "0x1D566E0", VA = "0x181D57CE0")]
    private void StaminaConsumptionChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041AA token=0x60041AA RVA=0x1D57CE0");
    }

    [Token(Token = "0x60041AB")]
    [Address(RVA = "0x1D57DB0", Offset = "0x1D567B0", VA = "0x181D57DB0")]
    private void MovementContextOnStateChanged(EPlayerState previousState, EPlayerState nextState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041AB token=0x60041AB RVA=0x1D57DB0");
    }

    [Token(Token = "0x60041AC")]
    [Address(RVA = "0x1D57FD0", Offset = "0x1D569D0", VA = "0x181D57FD0", Slot = "22")]
    protected override void PhysicalConditionChanged(EPhysicalCondition diff, EPhysicalCondition full)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041AC token=0x60041AC RVA=0x1D57FD0");
    }

    [Token(Token = "0x60041AD")]
    [Address(RVA = "0x1D58070", Offset = "0x1D56A70", VA = "0x181D58070", Slot = "37")]
    public override void SetStaminaPose(int poseIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041AD token=0x60041AD RVA=0x1D58070");
    }

    [Token(Token = "0x60041AE")]
    [Address(RVA = "0x1D58080", Offset = "0x1D56A80", VA = "0x181D58080")]
    private void UpdatePose(int i)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041AE token=0x60041AE RVA=0x1D58080");
    }

    [Token(Token = "0x60041AF")]
    [Address(RVA = "0x1D58200", Offset = "0x1D56C00", VA = "0x181D58200")]
    private float GetCrouchPoseMultiplier()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041AF token=0x60041AF RVA=0x1D58200");
    }

    [Token(Token = "0x60041B0")]
    [Address(RVA = "0x1D58310", Offset = "0x1D56D10", VA = "0x181D58310", Slot = "24")]
    public override void OnWeightUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041B0 token=0x60041B0 RVA=0x1D58310");
    }

    [Token(Token = "0x60041B1")]
    [Address(RVA = "0x1D58DF0", Offset = "0x1D577F0", VA = "0x181D58DF0")]
    private void OnEnduranceLevelUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041B1 token=0x60041B1 RVA=0x1D58DF0");
    }

    [Token(Token = "0x60041B2")]
    [Address(RVA = "0x1D58F40", Offset = "0x1D57940", VA = "0x181D58F40")]
    private void OnPerksChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041B2 token=0x60041B2 RVA=0x1D58F40");
    }

    [Token(Token = "0x60041B3")]
    [Address(RVA = "0x1D59020", Offset = "0x1D57A20", VA = "0x181D59020")]
    private void RefreshPerkStaminaConsumptionMultipliers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041B3 token=0x60041B3 RVA=0x1D59020");
    }

    [Token(Token = "0x60041B4")]
    [Address(RVA = "0x1D591C0", Offset = "0x1D57BC0", VA = "0x181D591C0")]
    private void OnEnergyChanged(float delta, IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041B4 token=0x60041B4 RVA=0x1D591C0");
    }

    [Token(Token = "0x60041B5")]
    [Address(RVA = "0x1D592B0", Offset = "0x1D57CB0", VA = "0x181D592B0")]
    private void OnHydrationChanged(float delta, IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041B5 token=0x60041B5 RVA=0x1D592B0");
    }

    [Token(Token = "0x60041B6")]
    [Address(RVA = "0x1D593C0", Offset = "0x1D57DC0", VA = "0x181D593C0", Slot = "17")]
    protected override float GetStaminaRestorationFunc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041B6 token=0x60041B6 RVA=0x1D593C0");
    }

    [Token(Token = "0x60041B7")]
    [Address(RVA = "0x1D594A0", Offset = "0x1D57EA0", VA = "0x181D594A0", Slot = "19")]
    protected override float GetHandsRestorationFunc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041B7 token=0x60041B7 RVA=0x1D594A0");
    }

    [Token(Token = "0x60041B8")]
    [Address(RVA = "0x1D59580", Offset = "0x1D57F80", VA = "0x181D59580")]
    private float BaseStaminaRestorationFunc(float baseValue, float perkMultiplier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041B8 token=0x60041B8 RVA=0x1D59580");
    }

    [Token(Token = "0x60041B9")]
    [Address(RVA = "0x1D59730", Offset = "0x1D58130", VA = "0x181D59730", Slot = "18")]
    protected override float GetStaminaCapacityFunc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041B9 token=0x60041B9 RVA=0x1D59730");
    }

    [Token(Token = "0x60041BA")]
    [Address(RVA = "0x1D59860", Offset = "0x1D58260", VA = "0x181D59860", Slot = "20")]
    protected override float GetHandsCapacityFunc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041BA token=0x60041BA RVA=0x1D59860");
    }

    [Token(Token = "0x60041BB")]
    [Address(RVA = "0x1D599B0", Offset = "0x1D583B0", VA = "0x181D599B0")]
    private float BaseStaminaFunction(float baseValue, float perkCapacityOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041BB token=0x60041BB RVA=0x1D599B0");
    }

    [Token(Token = "0x60041BC")]
    [Address(RVA = "0x1D59A40", Offset = "0x1D58440", VA = "0x181D59A40")]
    private float HandsStaminaFunction(float baseValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041BC token=0x60041BC RVA=0x1D59A40");
    }

    [Token(Token = "0x60041BD")]
    [Address(RVA = "0x1D59B90", Offset = "0x1D58590", VA = "0x181D59B90", Slot = "15")]
    protected override float GetOxygenRestorationFunc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041BD token=0x60041BD RVA=0x1D59B90");
    }

    [Token(Token = "0x60041BE")]
    [Address(RVA = "0x1D59C10", Offset = "0x1D58610", VA = "0x181D59C10", Slot = "16")]
    protected override float GetOxygenCapacityFunc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041BE token=0x60041BE RVA=0x1D59C10");
    }

    [Token(Token = "0x60041BF")]
    [Address(RVA = "0x1D59D80", Offset = "0x1D58780", VA = "0x181D59D80", Slot = "25")]
    public override void Sprint(bool target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041BF token=0x60041BF RVA=0x1D59D80");
    }

    [Token(Token = "0x60041C0")]
    [Address(RVA = "0x1D59E90", Offset = "0x1D58890", VA = "0x181D59E90")]
    private void ResetOveruse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041C0 token=0x60041C0 RVA=0x1D59E90");
    }

    [Token(Token = "0x60041C1")]
    [Address(RVA = "0x1D59ED0", Offset = "0x1D588D0", VA = "0x181D59ED0", Slot = "26")]
    public override void Aim(float mass = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041C1 token=0x60041C1 RVA=0x1D59ED0");
    }

    [Token(Token = "0x60041C2")]
    [Address(RVA = "0x1D5A030", Offset = "0x1D58A30", VA = "0x181D5A030", Slot = "27")]
    public override void HoldBreath(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041C2 token=0x60041C2 RVA=0x1D5A030");
    }

    [Token(Token = "0x60041C3")]
    [Address(RVA = "0x1D5A140", Offset = "0x1D58B40", VA = "0x181D5A140", Slot = "28")]
    public override void Update(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041C3 token=0x60041C3 RVA=0x1D5A140");
    }

    [Token(Token = "0x60041C4")]
    [Address(RVA = "0x1D5A1A0", Offset = "0x1D58BA0", VA = "0x181D5A1A0", Slot = "29")]
    public override void OnBreach()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041C4 token=0x60041C4 RVA=0x1D5A1A0");
    }

    [Token(Token = "0x60041C5")]
    [Address(RVA = "0x1D5A1C0", Offset = "0x1D58BC0", VA = "0x181D5A1C0", Slot = "30")]
    public override void OnThrow(bool lowThrow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041C5 token=0x60041C5 RVA=0x1D5A1C0");
    }

    [Token(Token = "0x60041C6")]
    [Address(RVA = "0x1D5A290", Offset = "0x1D58C90", VA = "0x181D5A290", Slot = "38")]
    public override void ConsumePoseLevelChange(float notches)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041C6 token=0x60041C6 RVA=0x1D5A290");
    }

    [Token(Token = "0x60041C7")]
    [Address(RVA = "0x1D5A390", Offset = "0x1D58D90", VA = "0x181D5A390", Slot = "31")]
    public override void ConsumeAsMelee(float expense)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041C7 token=0x60041C7 RVA=0x1D5A390");
    }

    [Token(Token = "0x60041C8")]
    [Address(RVA = "0x1D5A4A0", Offset = "0x1D58EA0", VA = "0x181D5A4A0", Slot = "34")]
    public override void OnJump(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041C8 token=0x60041C8 RVA=0x1D5A4A0");
    }

    [Token(Token = "0x60041C9")]
    [Address(RVA = "0x1D5A590", Offset = "0x1D58F90", VA = "0x181D5A590", Slot = "40")]
    public override void OnVault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041C9 token=0x60041C9 RVA=0x1D5A590");
    }

    [Token(Token = "0x60041CA")]
    [Address(RVA = "0x1D5A7D0", Offset = "0x1D591D0", VA = "0x181D5A7D0", Slot = "41")]
    public override void OnClimb()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041CA token=0x60041CA RVA=0x1D5A7D0");
    }

    [Token(Token = "0x60041CB")]
    [Address(RVA = "0x1D5AA10", Offset = "0x1D59410", VA = "0x181D5AA10", Slot = "35")]
    public override void BulletHit(float staminaBurnRate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041CB token=0x60041CB RVA=0x1D5AA10");
    }

    [Token(Token = "0x60041CC")]
    [Address(RVA = "0x1D5AB10", Offset = "0x1D59510", VA = "0x181D5AB10", Slot = "32")]
    public override void AddTearGasStaminaDrain(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041CC token=0x60041CC RVA=0x1D5AB10");
    }

    [Token(Token = "0x60041CD")]
    [Address(RVA = "0x1D5ABA0", Offset = "0x1D595A0", VA = "0x181D5ABA0", Slot = "33")]
    public override void RemoveTearGasStaminaDrain(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041CD token=0x60041CD RVA=0x1D5ABA0");
    }

    [Token(Token = "0x60041CE")]
    [Address(RVA = "0x1D5AC50", Offset = "0x1D59650", VA = "0x181D5AC50", Slot = "39")]
    public override void OnWeaponSwitchFast(int level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060041CE token=0x60041CE RVA=0x1D5AC50");
    }
}

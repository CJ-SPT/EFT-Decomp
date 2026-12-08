// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using EFT.HealthSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.NetworkPackets;
using EFT.NextObservedPlayer;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000BCB")]
public sealed class ObservedPlayerHealthController : IHealthController, IBaseHealthController
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000BCC")]
    [CompilerGenerated]
    private struct _003CCreateCorpseWithDelay_003Ed__57 : IAsyncStateMachine
    {
        [Token(Token = "0x40046D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40046D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40046D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObservedPlayerHealthController _003C_003E4__this;

        [Token(Token = "0x40046D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CreateCorpsePacket deathPacket;

        [Token(Token = "0x40046D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool dropWeapon;

        [Token(Token = "0x40046D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60053DA")]
        [Address(RVA = "0x1EC0120", Offset = "0x1EBEB20", VA = "0x181EC0120", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053DA token=0x60053DA RVA=0x1EC0120");
        }

        [Token(Token = "0x60053DB")]
        [Address(RVA = "0x1EC0B80", Offset = "0x1EBF580", VA = "0x181EC0B80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053DB token=0x60053DB RVA=0x1EC0B80");
        }
    }

    [Token(Token = "0x40046A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public ETagStatus HealthStatus;

    [Token(Token = "0x40046A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private bool IsAlive__BackingField;

    [Token(Token = "0x40046A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<int, EffectOnPlayerStatusCommandMessage.EHealthEffectType, bool> m_OnEffectOnPlayerStatusChangedEvent;

    [Token(Token = "0x40046A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<int, bool, EffectOnPlayerStatusCommandMessage.EHealthEffectType, int> m_OnHealthEffectDisplayChangedEvent;

    [Token(Token = "0x40046A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action m_OnSpectatorBlindnessChangedEvent;

    [Token(Token = "0x40046A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action m_OnSpectatorFaceShieldCrackingChangedEvent;

    [Token(Token = "0x40046A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly SpectatorBlindnessState SpectatorBlindnessState__BackingField;

    [Token(Token = "0x40046A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private ObservedPlayerView _player;

    [Token(Token = "0x40046AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private ObservedCorpse _playerCorpse;

    [Token(Token = "0x40046AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private Player.Garbage _inHandOnDeadGarbage;

    [Token(Token = "0x40046AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private EPhysicalCondition _physicalCondition;

    [Token(Token = "0x40046AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private HashSet<string> _currentMedEffectsIDs;

    [Token(Token = "0x40046AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private bool _gotDeathPacket;

    [Token(Token = "0x40046AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private Dictionary<EBodyPart, float> _spectatorHealthValues;

    [Token(Token = "0x40046B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private Dictionary<EffectOnPlayerStatusCommandMessage.EHealthEffectType, int> _cachedSpectatorHealthEffects;

    [Token(Token = "0x40046B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action<EPhysicalCondition, EPhysicalCondition> m_OnPhysicalConditionChanged;

    [Token(Token = "0x40046B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Action<IHealthEffect> m_EffectAddedEvent;

    [Token(Token = "0x40046B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Action<IHealthEffect> m_EffectStartedEvent;

    [Token(Token = "0x40046B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Action<IHealthEffect> m_EffectUpdatedEvent;

    [Token(Token = "0x40046B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private Action<IHealthEffect> m_EffectResidualEvent;

    [Token(Token = "0x40046B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Action<IHealthEffect> m_EffectRemovedEvent;

    [Token(Token = "0x40046B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Action<IHealthEffect> m_EffectStatusUpdateEvent;

    [Token(Token = "0x40046B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private Action<EBodyPart, float, DamageInfo> m_ApplyDamageEvent;

    [Token(Token = "0x40046B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private Action<EBodyPart, float, DamageInfo> m_HealthChangedEvent;

    [Token(Token = "0x40046BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private Action<float, IHealthEffect> m_EnergyChangedEvent;

    [Token(Token = "0x40046BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private Action<float, IHealthEffect> m_HydrationChangedEvent;

    [Token(Token = "0x40046BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private Action<float> m_TemperatureChangedEvent;

    [Token(Token = "0x40046BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private Action<EBodyPart, EDamageType> m_BodyPartDestroyedEvent;

    [Token(Token = "0x40046BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private Action<EBodyPart, ValueStruct> m_BodyPartRestoredEvent;

    [Token(Token = "0x40046BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private Action<EDamageType> m_DiedEvent;

    [Token(Token = "0x40046C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private Action<IHealthEffect> m_HealerDoneEvent;

    [Token(Token = "0x40046C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private Action<Vector3, float, float> m_BurnEyesEvent;

    [Token(Token = "0x40046C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private Action<IStimulatorBuff> m_StimulatorBuffEvent;

    [Token(Token = "0x40046C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private Action<IStimulatorBuff> m_StimulatorBuffActivationEvent;

    [Token(Token = "0x40046C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private float FallSafeHeight__BackingField;

    [Token(Token = "0x40046C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x11C")]
    [CompilerGenerated]
    private readonly ValueStruct Energy__BackingField;

    [Token(Token = "0x40046C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private readonly ValueStruct Hydration__BackingField;

    [Token(Token = "0x40046C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x144")]
    [CompilerGenerated]
    private readonly ValueStruct Temperature__BackingField;

    [Token(Token = "0x40046C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private readonly ValueStruct Poison__BackingField;

    [Token(Token = "0x40046C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x16C")]
    [CompilerGenerated]
    private readonly float HealthRate__BackingField;

    [Token(Token = "0x40046CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [CompilerGenerated]
    private readonly float EnergyRate__BackingField;

    [Token(Token = "0x40046CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x174")]
    [CompilerGenerated]
    private readonly float HydrationRate__BackingField;

    [Token(Token = "0x40046CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    [CompilerGenerated]
    private readonly float TemperatureRate__BackingField;

    [Token(Token = "0x40046CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x17C")]
    [CompilerGenerated]
    private readonly float DamageCoeff__BackingField;

    [Token(Token = "0x40046CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    [CompilerGenerated]
    private readonly float StaminaCoeff__BackingField;

    [Token(Token = "0x40046CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x184")]
    [CompilerGenerated]
    private readonly int UpdateTime__BackingField;

    [Token(Token = "0x40046D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    [CompilerGenerated]
    private readonly Player Player__BackingField;

    [Token(Token = "0x40046D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    [CompilerGenerated]
    private readonly HealthEffects BodyPartEffects__BackingField;

    [Token(Token = "0x40046D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    [CompilerGenerated]
    private readonly float CarryingWeightAbsoluteModifier__BackingField;

    [Token(Token = "0x40046D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x19C")]
    [CompilerGenerated]
    private readonly float CarryingWeightRelativeModifier__BackingField;

    [Token(Token = "0x17000CDC")]
    public bool IsAlive
    {
        [Token(Token = "0x600534C")]
        [Address(RVA = "0xBFB2E0", Offset = "0xBF9CE0", VA = "0x180BFB2E0", Slot = "41")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600534C nativeRVA=0xBFB2E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsAlive__BackingField;
        }
        [Token(Token = "0x600534D")]
        [Address(RVA = "0xBFB2F0", Offset = "0xBF9CF0", VA = "0x180BFB2F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600534D nativeRVA=0xBFB2F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsAlive__BackingField = value;
        }
    }

    [Token(Token = "0x17000CDD")]
    public ObservedCorpse PlayerCorpse
    {
        [Token(Token = "0x600534E")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x0600534E nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._playerCorpse;
        }
    }

    [Token(Token = "0x17000CDE")]
    public SpectatorBlindnessState SpectatorBlindnessState
    {
        [Token(Token = "0x6005357")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005357 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpectatorBlindnessState__BackingField;
        }
    }

    [Token(Token = "0x17000CDF")]
    public IReadOnlyDictionary<EffectOnPlayerStatusCommandMessage.EHealthEffectType, int> CachedSpectatorHealthEffects
    {
        [Token(Token = "0x6005358")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005358 token=0x6005358 RVA=0x722900"); }
    }

    [Token(Token = "0x17000CE0")]
    public float FallSafeHeight
    {
        [Token(Token = "0x600539A")]
        [Address(RVA = "0x17873A0", Offset = "0x1785DA0", VA = "0x1817873A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600539A nativeRVA=0x17873A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FallSafeHeight__BackingField;
        }
        [Token(Token = "0x600539B")]
        [Address(RVA = "0x17873B0", Offset = "0x1785DB0", VA = "0x1817873B0", Slot = "40")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600539B nativeRVA=0x17873B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FallSafeHeight__BackingField = value;
        }
    }

    [Token(Token = "0x17000CE1")]
    public ValueStruct Energy
    {
        [Token(Token = "0x600539C")]
        [Address(RVA = "0x1EBFA50", Offset = "0x1EBE450", VA = "0x181EBFA50", Slot = "79")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600539C token=0x600539C RVA=0x1EBFA50"); }
    }

    [Token(Token = "0x17000CE2")]
    public ValueStruct Hydration
    {
        [Token(Token = "0x600539D")]
        [Address(RVA = "0x1EBFA70", Offset = "0x1EBE470", VA = "0x181EBFA70", Slot = "78")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600539D token=0x600539D RVA=0x1EBFA70"); }
    }

    [Token(Token = "0x17000CE3")]
    public ValueStruct Temperature
    {
        [Token(Token = "0x600539E")]
        [Address(RVA = "0x1EBFA90", Offset = "0x1EBE490", VA = "0x181EBFA90", Slot = "80")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600539E token=0x600539E RVA=0x1EBFA90"); }
    }

    [Token(Token = "0x17000CE4")]
    public ValueStruct Poison
    {
        [Token(Token = "0x600539F")]
        [Address(RVA = "0x1EBFAB0", Offset = "0x1EBE4B0", VA = "0x181EBFAB0", Slot = "81")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600539F token=0x600539F RVA=0x1EBFAB0"); }
    }

    [Token(Token = "0x17000CE5")]
    public float HealthRate
    {
        [Token(Token = "0x60053A0")]
        [Address(RVA = "0x1AC3D60", Offset = "0x1AC2760", VA = "0x181AC3D60", Slot = "42")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060053A0 nativeRVA=0x1AC3D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HealthRate__BackingField;
        }
    }

    [Token(Token = "0x17000CE6")]
    public float EnergyRate
    {
        [Token(Token = "0x60053A1")]
        [Address(RVA = "0x879120", Offset = "0x877B20", VA = "0x180879120", Slot = "43")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060053A1 nativeRVA=0x879120.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnergyRate__BackingField;
        }
    }

    [Token(Token = "0x17000CE7")]
    public float HydrationRate
    {
        [Token(Token = "0x60053A2")]
        [Address(RVA = "0x10DD5C0", Offset = "0x10DBFC0", VA = "0x1810DD5C0", Slot = "44")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060053A2 nativeRVA=0x10DD5C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HydrationRate__BackingField;
        }
    }

    [Token(Token = "0x17000CE8")]
    public float TemperatureRate
    {
        [Token(Token = "0x60053A3")]
        [Address(RVA = "0x1D552D0", Offset = "0x1D53CD0", VA = "0x181D552D0", Slot = "45")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060053A3 nativeRVA=0x1D552D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TemperatureRate__BackingField;
        }
    }

    [Token(Token = "0x17000CE9")]
    public float DamageCoeff
    {
        [Token(Token = "0x60053A4")]
        [Address(RVA = "0x1EBFAD0", Offset = "0x1EBE4D0", VA = "0x181EBFAD0", Slot = "46")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060053A4 nativeRVA=0x1EBFAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DamageCoeff__BackingField;
        }
    }

    [Token(Token = "0x17000CEA")]
    public float StaminaCoeff
    {
        [Token(Token = "0x60053A5")]
        [Address(RVA = "0x10DD5E0", Offset = "0x10DBFE0", VA = "0x1810DD5E0", Slot = "47")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060053A5 nativeRVA=0x10DD5E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StaminaCoeff__BackingField;
        }
    }

    [Token(Token = "0x17000CEB")]
    public int UpdateTime
    {
        [Token(Token = "0x60053A6")]
        [Address(RVA = "0x109BED0", Offset = "0x109A8D0", VA = "0x18109BED0", Slot = "48")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060053A6 nativeRVA=0x109BED0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UpdateTime__BackingField;
        }
    }

    [Token(Token = "0x17000CEC")]
    public Player Player
    {
        [Token(Token = "0x60053A7")]
        [Address(RVA = "0x809920", Offset = "0x808320", VA = "0x180809920")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060053A7 nativeRVA=0x809920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Player__BackingField;
        }
    }

    [Token(Token = "0x17000CED")]
    public HealthEffects BodyPartEffects
    {
        [Token(Token = "0x60053B7")]
        [Address(RVA = "0x809990", Offset = "0x808390", VA = "0x180809990", Slot = "63")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060053B7 nativeRVA=0x809990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BodyPartEffects__BackingField;
        }
    }

    [Token(Token = "0x17000CEE")]
    public float CarryingWeightAbsoluteModifier
    {
        [Token(Token = "0x60053C4")]
        [Address(RVA = "0x1102140", Offset = "0x1100B40", VA = "0x181102140", Slot = "75")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060053C4 nativeRVA=0x1102140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CarryingWeightAbsoluteModifier__BackingField;
        }
    }

    [Token(Token = "0x17000CEF")]
    public float CarryingWeightRelativeModifier
    {
        [Token(Token = "0x60053C5")]
        [Address(RVA = "0x109BF30", Offset = "0x109A930", VA = "0x18109BF30", Slot = "76")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060053C5 nativeRVA=0x109BF30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CarryingWeightRelativeModifier__BackingField;
        }
    }

    [Token(Token = "0x140000F3")]
    public event Action<int, EffectOnPlayerStatusCommandMessage.EHealthEffectType, bool> OnEffectOnPlayerStatusChangedEvent
    {
        [Token(Token = "0x600534F")]
        [Address(RVA = "0x1EB9240", Offset = "0x1EB7C40", VA = "0x181EB9240")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600534F token=0x600534F RVA=0x1EB9240"); }
        [Token(Token = "0x6005350")]
        [Address(RVA = "0x1EB9350", Offset = "0x1EB7D50", VA = "0x181EB9350")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005350 token=0x6005350 RVA=0x1EB9350"); }
    }

    [Token(Token = "0x140000F4")]
    public event Action<int, bool, EffectOnPlayerStatusCommandMessage.EHealthEffectType, int> OnHealthEffectDisplayChangedEvent
    {
        [Token(Token = "0x6005351")]
        [Address(RVA = "0x1EB9460", Offset = "0x1EB7E60", VA = "0x181EB9460")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005351 token=0x6005351 RVA=0x1EB9460"); }
        [Token(Token = "0x6005352")]
        [Address(RVA = "0x1EB9570", Offset = "0x1EB7F70", VA = "0x181EB9570")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005352 token=0x6005352 RVA=0x1EB9570"); }
    }

    [Token(Token = "0x140000F5")]
    public event Action OnSpectatorBlindnessChangedEvent
    {
        [Token(Token = "0x6005353")]
        [Address(RVA = "0x1EB9680", Offset = "0x1EB8080", VA = "0x181EB9680")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005353 token=0x6005353 RVA=0x1EB9680"); }
        [Token(Token = "0x6005354")]
        [Address(RVA = "0x1EB9770", Offset = "0x1EB8170", VA = "0x181EB9770")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005354 token=0x6005354 RVA=0x1EB9770"); }
    }

    [Token(Token = "0x140000F6")]
    public event Action OnSpectatorFaceShieldCrackingChangedEvent
    {
        [Token(Token = "0x6005355")]
        [Address(RVA = "0x1EB9860", Offset = "0x1EB8260", VA = "0x181EB9860")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005355 token=0x6005355 RVA=0x1EB9860"); }
        [Token(Token = "0x6005356")]
        [Address(RVA = "0x1EB9950", Offset = "0x1EB8350", VA = "0x181EB9950")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005356 token=0x6005356 RVA=0x1EB9950"); }
    }

    [Token(Token = "0x140000F7")]
    public event Action<EPhysicalCondition, EPhysicalCondition> OnPhysicalConditionChanged
    {
        [Token(Token = "0x6005359")]
        [Address(RVA = "0x1EB9A40", Offset = "0x1EB8440", VA = "0x181EB9A40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005359 token=0x6005359 RVA=0x1EB9A40"); }
        [Token(Token = "0x600535A")]
        [Address(RVA = "0x1EB9B60", Offset = "0x1EB8560", VA = "0x181EB9B60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600535A token=0x600535A RVA=0x1EB9B60"); }
    }

    [Token(Token = "0x140000F8")]
    public event Action<IHealthEffect> EffectAddedEvent
    {
        [Token(Token = "0x6005376")]
        [Address(RVA = "0x1EBD1D0", Offset = "0x1EBBBD0", VA = "0x181EBD1D0", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005376 token=0x6005376 RVA=0x1EBD1D0"); }
        [Token(Token = "0x6005377")]
        [Address(RVA = "0x1EBD2F0", Offset = "0x1EBBCF0", VA = "0x181EBD2F0", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005377 token=0x6005377 RVA=0x1EBD2F0"); }
    }

    [Token(Token = "0x140000F9")]
    public event Action<IHealthEffect> EffectStartedEvent
    {
        [Token(Token = "0x6005378")]
        [Address(RVA = "0x1EBD410", Offset = "0x1EBBE10", VA = "0x181EBD410", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005378 token=0x6005378 RVA=0x1EBD410"); }
        [Token(Token = "0x6005379")]
        [Address(RVA = "0x1EBD530", Offset = "0x1EBBF30", VA = "0x181EBD530", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005379 token=0x6005379 RVA=0x1EBD530"); }
    }

    [Token(Token = "0x140000FA")]
    public event Action<IHealthEffect> EffectUpdatedEvent
    {
        [Token(Token = "0x600537A")]
        [Address(RVA = "0x1EBD650", Offset = "0x1EBC050", VA = "0x181EBD650", Slot = "8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600537A token=0x600537A RVA=0x1EBD650"); }
        [Token(Token = "0x600537B")]
        [Address(RVA = "0x1EBD770", Offset = "0x1EBC170", VA = "0x181EBD770", Slot = "9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600537B token=0x600537B RVA=0x1EBD770"); }
    }

    [Token(Token = "0x140000FB")]
    public event Action<IHealthEffect> EffectResidualEvent
    {
        [Token(Token = "0x600537C")]
        [Address(RVA = "0x1EBD890", Offset = "0x1EBC290", VA = "0x181EBD890", Slot = "10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600537C token=0x600537C RVA=0x1EBD890"); }
        [Token(Token = "0x600537D")]
        [Address(RVA = "0x1EBD9B0", Offset = "0x1EBC3B0", VA = "0x181EBD9B0", Slot = "11")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600537D token=0x600537D RVA=0x1EBD9B0"); }
    }

    [Token(Token = "0x140000FC")]
    public event Action<IHealthEffect> EffectRemovedEvent
    {
        [Token(Token = "0x600537E")]
        [Address(RVA = "0x1EBDAD0", Offset = "0x1EBC4D0", VA = "0x181EBDAD0", Slot = "12")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600537E token=0x600537E RVA=0x1EBDAD0"); }
        [Token(Token = "0x600537F")]
        [Address(RVA = "0x1EBDBF0", Offset = "0x1EBC5F0", VA = "0x181EBDBF0", Slot = "13")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600537F token=0x600537F RVA=0x1EBDBF0"); }
    }

    [Token(Token = "0x140000FD")]
    public event Action<IHealthEffect> EffectStatusUpdateEvent
    {
        [Token(Token = "0x6005380")]
        [Address(RVA = "0x1EBDD10", Offset = "0x1EBC710", VA = "0x181EBDD10", Slot = "14")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005380 token=0x6005380 RVA=0x1EBDD10"); }
        [Token(Token = "0x6005381")]
        [Address(RVA = "0x1EBDE30", Offset = "0x1EBC830", VA = "0x181EBDE30", Slot = "15")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005381 token=0x6005381 RVA=0x1EBDE30"); }
    }

    [Token(Token = "0x140000FE")]
    public event Action<EBodyPart, float, DamageInfo> ApplyDamageEvent
    {
        [Token(Token = "0x6005382")]
        [Address(RVA = "0x1EBDF50", Offset = "0x1EBC950", VA = "0x181EBDF50", Slot = "16")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005382 token=0x6005382 RVA=0x1EBDF50"); }
        [Token(Token = "0x6005383")]
        [Address(RVA = "0x1EBE070", Offset = "0x1EBCA70", VA = "0x181EBE070", Slot = "17")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005383 token=0x6005383 RVA=0x1EBE070"); }
    }

    [Token(Token = "0x140000FF")]
    public event Action<EBodyPart, float, DamageInfo> HealthChangedEvent
    {
        [Token(Token = "0x6005384")]
        [Address(RVA = "0x1EBE190", Offset = "0x1EBCB90", VA = "0x181EBE190", Slot = "18")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005384 token=0x6005384 RVA=0x1EBE190"); }
        [Token(Token = "0x6005385")]
        [Address(RVA = "0x1EBE2B0", Offset = "0x1EBCCB0", VA = "0x181EBE2B0", Slot = "19")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005385 token=0x6005385 RVA=0x1EBE2B0"); }
    }

    [Token(Token = "0x14000100")]
    public event Action<float, IHealthEffect> EnergyChangedEvent
    {
        [Token(Token = "0x6005386")]
        [Address(RVA = "0x1EBE3D0", Offset = "0x1EBCDD0", VA = "0x181EBE3D0", Slot = "20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005386 token=0x6005386 RVA=0x1EBE3D0"); }
        [Token(Token = "0x6005387")]
        [Address(RVA = "0x1EBE4F0", Offset = "0x1EBCEF0", VA = "0x181EBE4F0", Slot = "21")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005387 token=0x6005387 RVA=0x1EBE4F0"); }
    }

    [Token(Token = "0x14000101")]
    public event Action<float, IHealthEffect> HydrationChangedEvent
    {
        [Token(Token = "0x6005388")]
        [Address(RVA = "0x1EBE610", Offset = "0x1EBD010", VA = "0x181EBE610", Slot = "22")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005388 token=0x6005388 RVA=0x1EBE610"); }
        [Token(Token = "0x6005389")]
        [Address(RVA = "0x1EBE730", Offset = "0x1EBD130", VA = "0x181EBE730", Slot = "23")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005389 token=0x6005389 RVA=0x1EBE730"); }
    }

    [Token(Token = "0x14000102")]
    public event Action<float> TemperatureChangedEvent
    {
        [Token(Token = "0x600538A")]
        [Address(RVA = "0x1EBE850", Offset = "0x1EBD250", VA = "0x181EBE850", Slot = "24")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600538A token=0x600538A RVA=0x1EBE850"); }
        [Token(Token = "0x600538B")]
        [Address(RVA = "0x1EBE970", Offset = "0x1EBD370", VA = "0x181EBE970", Slot = "25")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600538B token=0x600538B RVA=0x1EBE970"); }
    }

    [Token(Token = "0x14000103")]
    public event Action<EBodyPart, EDamageType> BodyPartDestroyedEvent
    {
        [Token(Token = "0x600538C")]
        [Address(RVA = "0x1EBEA90", Offset = "0x1EBD490", VA = "0x181EBEA90", Slot = "26")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600538C token=0x600538C RVA=0x1EBEA90"); }
        [Token(Token = "0x600538D")]
        [Address(RVA = "0x1EBEBB0", Offset = "0x1EBD5B0", VA = "0x181EBEBB0", Slot = "27")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600538D token=0x600538D RVA=0x1EBEBB0"); }
    }

    [Token(Token = "0x14000104")]
    public event Action<EBodyPart, ValueStruct> BodyPartRestoredEvent
    {
        [Token(Token = "0x600538E")]
        [Address(RVA = "0x1EBECD0", Offset = "0x1EBD6D0", VA = "0x181EBECD0", Slot = "28")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600538E token=0x600538E RVA=0x1EBECD0"); }
        [Token(Token = "0x600538F")]
        [Address(RVA = "0x1EBEDF0", Offset = "0x1EBD7F0", VA = "0x181EBEDF0", Slot = "29")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600538F token=0x600538F RVA=0x1EBEDF0"); }
    }

    [Token(Token = "0x14000105")]
    public event Action<EDamageType> DiedEvent
    {
        [Token(Token = "0x6005390")]
        [Address(RVA = "0x1EBEF10", Offset = "0x1EBD910", VA = "0x181EBEF10", Slot = "30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005390 token=0x6005390 RVA=0x1EBEF10"); }
        [Token(Token = "0x6005391")]
        [Address(RVA = "0x1EBF030", Offset = "0x1EBDA30", VA = "0x181EBF030", Slot = "31")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005391 token=0x6005391 RVA=0x1EBF030"); }
    }

    [Token(Token = "0x14000106")]
    public event Action<IHealthEffect> HealerDoneEvent
    {
        [Token(Token = "0x6005392")]
        [Address(RVA = "0x1EBF150", Offset = "0x1EBDB50", VA = "0x181EBF150", Slot = "32")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005392 token=0x6005392 RVA=0x1EBF150"); }
        [Token(Token = "0x6005393")]
        [Address(RVA = "0x1EBF270", Offset = "0x1EBDC70", VA = "0x181EBF270", Slot = "33")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005393 token=0x6005393 RVA=0x1EBF270"); }
    }

    [Token(Token = "0x14000107")]
    public event Action<Vector3, float, float> BurnEyesEvent
    {
        [Token(Token = "0x6005394")]
        [Address(RVA = "0x1EBF390", Offset = "0x1EBDD90", VA = "0x181EBF390", Slot = "34")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005394 token=0x6005394 RVA=0x1EBF390"); }
        [Token(Token = "0x6005395")]
        [Address(RVA = "0x1EBF4B0", Offset = "0x1EBDEB0", VA = "0x181EBF4B0", Slot = "35")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005395 token=0x6005395 RVA=0x1EBF4B0"); }
    }

    [Token(Token = "0x14000108")]
    public event Action<IStimulatorBuff> StimulatorBuffEvent
    {
        [Token(Token = "0x6005396")]
        [Address(RVA = "0x1EBF5D0", Offset = "0x1EBDFD0", VA = "0x181EBF5D0", Slot = "36")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005396 token=0x6005396 RVA=0x1EBF5D0"); }
        [Token(Token = "0x6005397")]
        [Address(RVA = "0x1EBF6F0", Offset = "0x1EBE0F0", VA = "0x181EBF6F0", Slot = "37")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005397 token=0x6005397 RVA=0x1EBF6F0"); }
    }

    [Token(Token = "0x14000109")]
    public event Action<IStimulatorBuff> StimulatorBuffActivationEvent
    {
        [Token(Token = "0x6005398")]
        [Address(RVA = "0x1EBF810", Offset = "0x1EBE210", VA = "0x181EBF810", Slot = "38")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005398 token=0x6005398 RVA=0x1EBF810"); }
        [Token(Token = "0x6005399")]
        [Address(RVA = "0x1EBF930", Offset = "0x1EBE330", VA = "0x181EBF930", Slot = "39")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005399 token=0x6005399 RVA=0x1EBF930"); }
    }

    [Token(Token = "0x600534B")]
    [Address(RVA = "0x1EB8E60", Offset = "0x1EB7860", VA = "0x181EB8E60")]
    public ObservedPlayerHealthController(ObservedPlayerView player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600534B token=0x600534B RVA=0x1EB8E60");
    }

    [Token(Token = "0x600535B")]
    [Address(RVA = "0x1EB9C80", Offset = "0x1EB8680", VA = "0x181EB9C80")]
    public bool PhysicalConditionContainsAny(EPhysicalCondition c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600535B token=0x600535B RVA=0x1EB9C80");
    }

    [Token(Token = "0x600535C")]
    [Address(RVA = "0x1EB9C90", Offset = "0x1EB8690", VA = "0x181EB9C90")]
    public bool PhysicalConditionIs(EPhysicalCondition c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600535C token=0x600535C RVA=0x1EB9C90");
    }

    [Token(Token = "0x600535D")]
    [Address(RVA = "0xCC40B0", Offset = "0xCC2AB0", VA = "0x180CC40B0")]
    private void SetPhysicalCondition(EPhysicalCondition c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600535D token=0x600535D RVA=0xCC40B0");
    }

    [Token(Token = "0x600535E")]
    [Address(RVA = "0x1EB9CA0", Offset = "0x1EB86A0", VA = "0x181EB9CA0")]
    public bool HaveMedEffectWithID(string ID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600535E token=0x600535E RVA=0x1EB9CA0");
    }

    [Token(Token = "0x600535F")]
    [Address(RVA = "0x1EB9D00", Offset = "0x1EB8700", VA = "0x181EB9D00")]
    public float GetSpectatorHealth(EBodyPart part)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600535F token=0x600535F RVA=0x1EB9D00");
    }

    [Token(Token = "0x6005360")]
    [Address(RVA = "0x1EB9DA0", Offset = "0x1EB87A0", VA = "0x181EB9DA0")]
    public void SetSpectatorHealth(EBodyPart part, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005360 token=0x6005360 RVA=0x1EB9DA0");
    }

    [Token(Token = "0x6005361")]
    [Address(RVA = "0x1EB9E30", Offset = "0x1EB8830", VA = "0x181EB9E30")]
    public void Apply(ObservedPlayerMovementModel model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005361 token=0x6005361 RVA=0x1EB9E30");
    }

    [Token(Token = "0x6005362")]
    [Address(RVA = "0x1EB9E40", Offset = "0x1EB8840", VA = "0x181EB9E40")]
    public void Execute(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005362 token=0x6005362 RVA=0x1EB9E40");
    }

    [Token(Token = "0x6005363")]
    [Address(RVA = "0x1EBA270", Offset = "0x1EB8C70", VA = "0x181EBA270")]
    public void ExecuteSpectator(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005363 token=0x6005363 RVA=0x1EBA270");
    }

    [Token(Token = "0x6005364")]
    [Address(RVA = "0x1EBA650", Offset = "0x1EB9050", VA = "0x181EBA650")]
    private void OnHealthEffectDisplayChanged(SpectatorHealthEffectDisplayCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005364 token=0x6005364 RVA=0x1EBA650");
    }

    [Token(Token = "0x6005365")]
    [Address(RVA = "0x1EBA740", Offset = "0x1EB9140", VA = "0x181EBA740")]
    private void OnEffectOnPlayerStatusChanged(EffectOnPlayerStatusCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005365 token=0x6005365 RVA=0x1EBA740");
    }

    [Token(Token = "0x6005366")]
    [Address(RVA = "0x1EBA790", Offset = "0x1EB9190", VA = "0x181EBA790")]
    private void OnSpectatorBlindnessChanged(SpectatorBlindnessCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005366 token=0x6005366 RVA=0x1EBA790");
    }

    [Token(Token = "0x6005367")]
    [Address(RVA = "0x1EBA7E0", Offset = "0x1EB91E0", VA = "0x181EBA7E0")]
    private void OnSpectatorFaceShieldCrackingChanged(SpectatorFaceshieldCrackingCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005367 token=0x6005367 RVA=0x1EBA7E0");
    }

    [Token(Token = "0x6005368")]
    [Address(RVA = "0x1EBA930", Offset = "0x1EB9330", VA = "0x181EBA930")]
    private FaceShieldComponent ResolveSpectatorFaceShieldComponent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005368 token=0x6005368 RVA=0x1EBA930");
    }

    [Token(Token = "0x6005369")]
    [Address(RVA = "0x1EBA9C0", Offset = "0x1EB93C0", VA = "0x181EBA9C0")]
    private static FaceShieldComponent GetFaceShieldFromSlot(InventoryEquipment equipment, EquipmentSlot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005369 token=0x6005369 RVA=0x1EBA9C0");
    }

    [Token(Token = "0x600536A")]
    [Address(RVA = "0x1EBAA80", Offset = "0x1EB9480", VA = "0x181EBAA80")]
    private void ApplyChangeEquipCommand(ChangeEquipCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600536A token=0x600536A RVA=0x1EBAA80");
    }

    [Token(Token = "0x600536B")]
    [Address(RVA = "0x1EBAD60", Offset = "0x1EB9760", VA = "0x181EBAD60")]
    private void ApplyMedEffectUpdateStatus(MedEffectStatusCommandMessage medEffectStatusCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600536B token=0x600536B RVA=0x1EBAD60");
    }

    [Token(Token = "0x600536C")]
    [Address(RVA = "0x1EBAE10", Offset = "0x1EB9810", VA = "0x181EBAE10")]
    private void ApplyTemperatureCommand(TemperatureCommandMessage temperatureCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600536C token=0x600536C RVA=0x1EBAE10");
    }

    [Token(Token = "0x600536D")]
    [Address(RVA = "0x1EBAE50", Offset = "0x1EB9850", VA = "0x181EBAE50")]
    private void ApplyEffectOnPlayerCommand(EffectOnPlayerStatusCommandMessage effectOnPlayerStatusCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600536D token=0x600536D RVA=0x1EBAE50");
    }

    [Token(Token = "0x600536E")]
    [Address(RVA = "0x1EBAF90", Offset = "0x1EB9990", VA = "0x181EBAF90")]
    private void ApplyHealthStatusCommand(HealthStatusCommandMessage healthStatusCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600536E token=0x600536E RVA=0x1EBAF90");
    }

    [Token(Token = "0x600536F")]
    [Address(RVA = "0x1EBAFC0", Offset = "0x1EB99C0", VA = "0x181EBAFC0")]
    public void ApplyDeath(CreateCorpsePacket deathPacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600536F token=0x600536F RVA=0x1EBAFC0");
    }

    [Token(Token = "0x6005370")]
    [Address(RVA = "0x1EBB7B0", Offset = "0x1EBA1B0", VA = "0x181EBB7B0")]
    [AsyncStateMachine(typeof(_003CCreateCorpseWithDelay_003Ed__57))]
    private Task CreateCorpseWithDelay(CreateCorpsePacket deathPacket, bool dropWeapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005370 token=0x6005370 RVA=0x1EBB7B0");
    }

    [Token(Token = "0x6005371")]
    [Address(RVA = "0x1EBB9D0", Offset = "0x1EBA3D0", VA = "0x181EBB9D0")]
    private ObservedCorpse CreateCorpse(Vector3 overallVelocity, bool simulateCorpse)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005371 token=0x6005371 RVA=0x1EBB9D0");
    }

    [Token(Token = "0x6005372")]
    [Address(RVA = "0x1EBBCA0", Offset = "0x1EBA6A0", VA = "0x181EBBCA0")]
    private void DropInHandItemOnDead(Item item, GameObject prefab, Vector3 velocity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005372 token=0x6005372 RVA=0x1EBBCA0");
    }

    [Token(Token = "0x6005373")]
    [Address(RVA = "0x1EBCD80", Offset = "0x1EBB780", VA = "0x181EBCD80")]
    private void RemoveAttachment(RigidbodySpawner spawner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005373 token=0x6005373 RVA=0x1EBCD80");
    }

    [Token(Token = "0x6005374")]
    [Address(RVA = "0x1EBCED0", Offset = "0x1EBB8D0", VA = "0x181EBCED0")]
    private void ReleaseHand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005374 token=0x6005374 RVA=0x1EBCED0");
    }

    [Token(Token = "0x6005375")]
    [Address(RVA = "0x1EBD030", Offset = "0x1EBBA30", VA = "0x181EBD030")]
    private void ApplyCorpseImpulse(EBodyPartColliderType bodyPartColliderType, Vector3 direction, Vector3 point, float force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005375 token=0x6005375 RVA=0x1EBD030");
    }

    [Token(Token = "0x60053A8")]
    [Address(RVA = "0x1EBFAE0", Offset = "0x1EBE4E0", VA = "0x181EBFAE0", Slot = "82")]
    public ValueStruct GetBodyPartHealth(EBodyPart bodyPart, bool rounded = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053A8 token=0x60053A8 RVA=0x1EBFAE0");
    }

    [Token(Token = "0x60053A9")]
    [Address(RVA = "0x1EBFB20", Offset = "0x1EBE520", VA = "0x181EBFB20", Slot = "49")]
    public bool IsBodyPartBroken(EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053A9 token=0x60053A9 RVA=0x1EBFB20");
    }

    [Token(Token = "0x60053AA")]
    [Address(RVA = "0x1EBFB60", Offset = "0x1EBE560", VA = "0x181EBFB60", Slot = "50")]
    public bool IsBodyPartDestroyed(EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053AA token=0x60053AA RVA=0x1EBFB60");
    }

    [Token(Token = "0x60053AB")]
    [Address(RVA = "0x1EBFBA0", Offset = "0x1EBE5A0", VA = "0x181EBFBA0", Slot = "51")]
    public void GetBodyPartsInCriticalCondition(float threshold, out int all, out int vital)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053AB token=0x60053AB RVA=0x1EBFBA0");
    }

    [Token(Token = "0x60053AC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "52")]
    public void SetEncumbered(bool encumbered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053AC token=0x60053AC RVA=0x6C2000");
    }

    [Token(Token = "0x60053AD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "53")]
    public void SetOverEncumbered(bool encumbered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053AD token=0x60053AD RVA=0x6C2000");
    }

    [Token(Token = "0x60053AE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "54")]
    public void AddFatigue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053AE token=0x60053AE RVA=0x6C2000");
    }

    [Token(Token = "0x60053AF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "55")]
    public void AddImmunityNotificationEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053AF token=0x60053AF RVA=0x6C2000");
    }

    [Token(Token = "0x60053B0")]
    public TEffect FindExistingEffect<TEffect>([Optional] [MetadataOffset(Offset = "0x106369")] EBodyPart bodyPart)
        where TEffect : IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053B0 token=0x60053B0 RVA=unavailable");
    }

    [Token(Token = "0x60053B1")]
    public TEffect FindActiveEffect<TEffect>([Optional] [MetadataOffset(Offset = "0x10636A")] EBodyPart bodyPart)
        where TEffect : IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053B1 token=0x60053B1 RVA=unavailable");
    }

    [Token(Token = "0x60053B2")]
    public IEnumerable<TEffect> FindActiveEffects<TEffect>([Optional] [MetadataOffset(Offset = "0x10636B")] EBodyPart bodyPart)
        where TEffect : IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053B2 token=0x60053B2 RVA=unavailable");
    }

    [Token(Token = "0x60053B3")]
    [Address(RVA = "0x1EBFBE0", Offset = "0x1EBE5E0", VA = "0x181EBFBE0", Slot = "59")]
    public IEnumerable<IHealthEffect> GetAllActiveEffects([Optional] [MetadataOffset(Offset = "0x10636C")] EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053B3 token=0x60053B3 RVA=0x1EBFBE0");
    }

    [Token(Token = "0x60053B4")]
    [Address(RVA = "0x1EBFC20", Offset = "0x1EBE620", VA = "0x181EBFC20", Slot = "60")]
    public IEnumerable<IHealthEffect> GetAllEffects([Optional] [MetadataOffset(Offset = "0x10636D")] EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053B4 token=0x60053B4 RVA=0x1EBFC20");
    }

    [Token(Token = "0x60053B5")]
    [Address(RVA = "0x1EBFC60", Offset = "0x1EBE660", VA = "0x181EBFC60", Slot = "61")]
    public IEnumerable<IHealthEffect> GetAllResidualEffects([Optional] [MetadataOffset(Offset = "0x10636E")] EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053B5 token=0x60053B5 RVA=0x1EBFC60");
    }

    [Token(Token = "0x60053B6")]
    [Address(RVA = "0x1EBFCA0", Offset = "0x1EBE6A0", VA = "0x181EBFCA0", Slot = "62")]
    public OneAndList<EBodyPart> BodyPartsPriority(Item item, bool continuousHealEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053B6 token=0x60053B6 RVA=0x1EBFCA0");
    }

    [Token(Token = "0x60053B8")]
    [Address(RVA = "0x1EBFCE0", Offset = "0x1EBE6E0", VA = "0x181EBFCE0", Slot = "64")]
    public bool IsItemForHealing(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053B8 token=0x60053B8 RVA=0x1EBFCE0");
    }

    [Token(Token = "0x60053B9")]
    [Address(RVA = "0x1EBFD20", Offset = "0x1EBE720", VA = "0x181EBFD20", Slot = "65")]
    public IResult HasPartsToApply(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053B9 token=0x60053B9 RVA=0x1EBFD20");
    }

    [Token(Token = "0x60053BA")]
    [Address(RVA = "0x1EBFD60", Offset = "0x1EBE760", VA = "0x181EBFD60", Slot = "66")]
    public bool CanApplyItem(Item item, EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053BA token=0x60053BA RVA=0x1EBFD60");
    }

    [Token(Token = "0x60053BB")]
    [Address(RVA = "0x1EBFDA0", Offset = "0x1EBE7A0", VA = "0x181EBFDA0", Slot = "67")]
    public bool ApplyItem(Item item, OneAndList<EBodyPart> bodyPart, [Optional] float? amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053BB token=0x60053BB RVA=0x1EBFDA0");
    }

    [Token(Token = "0x60053BC")]
    [Address(RVA = "0x1EBFDE0", Offset = "0x1EBE7E0", VA = "0x181EBFDE0", Slot = "68")]
    public bool ApplyItem(Item item, EBodyPart bodyPart, [Optional] float? amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053BC token=0x60053BC RVA=0x1EBFDE0");
    }

    [Token(Token = "0x60053BD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "69")]
    public void CancelApplyingItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053BD token=0x60053BD RVA=0x6C2000");
    }

    [Token(Token = "0x60053BE")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "70")]
    public bool TryTriggerTearGasCoughIfNeeded(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053BE token=0x60053BE RVA=0x6C3680");
    }

    [Token(Token = "0x60053BF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "71")]
    public void ManualUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053BF token=0x60053BF RVA=0x6C2000");
    }

    [Token(Token = "0x60053C0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "73")]
    public void PropagateAllEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053C0 token=0x60053C0 RVA=0x6C2000");
    }

    [Token(Token = "0x60053C1")]
    [Address(RVA = "0x1EBFE20", Offset = "0x1EBE820", VA = "0x181EBFE20", Slot = "74")]
    public string[] ActiveBuffsNames()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053C1 token=0x60053C1 RVA=0x1EBFE20");
    }

    [Token(Token = "0x60053C2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void PauseAllEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053C2 token=0x60053C2 RVA=0x6C2000");
    }

    [Token(Token = "0x60053C3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void UnpauseAllEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053C3 token=0x60053C3 RVA=0x6C2000");
    }

    [Token(Token = "0x60053C6")]
    [Address(RVA = "0x159B3C0", Offset = "0x1599DC0", VA = "0x18159B3C0")]
    private void InvokeEffectAddedEvent(IHealthEffect iHealthEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053C6 token=0x60053C6 RVA=0x159B3C0");
    }

    [Token(Token = "0x60053C7")]
    [Address(RVA = "0x1EBFE60", Offset = "0x1EBE860", VA = "0x181EBFE60")]
    private void InvokeEffectStartedEvent(IHealthEffect iHealthEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053C7 token=0x60053C7 RVA=0x1EBFE60");
    }

    [Token(Token = "0x60053C8")]
    [Address(RVA = "0xDD0260", Offset = "0xDCEC60", VA = "0x180DD0260")]
    private void InvokeEffectUpdatedEvent(IHealthEffect iHealthEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053C8 token=0x60053C8 RVA=0xDD0260");
    }

    [Token(Token = "0x60053C9")]
    [Address(RVA = "0x194A750", Offset = "0x1949150", VA = "0x18194A750")]
    private void InvokeEffectResidualEvent(IHealthEffect iHealthEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053C9 token=0x60053C9 RVA=0x194A750");
    }

    [Token(Token = "0x60053CA")]
    [Address(RVA = "0x1EBFE80", Offset = "0x1EBE880", VA = "0x181EBFE80")]
    private void InvokeEffectRemovedEvent(IHealthEffect iHealthEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053CA token=0x60053CA RVA=0x1EBFE80");
    }

    [Token(Token = "0x60053CB")]
    [Address(RVA = "0x17FE470", Offset = "0x17FCE70", VA = "0x1817FE470")]
    private void InvokeEffectStatusUpdateEvent(IHealthEffect iHealthEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053CB token=0x60053CB RVA=0x17FE470");
    }

    [Token(Token = "0x60053CC")]
    [Address(RVA = "0x1EBFEA0", Offset = "0x1EBE8A0", VA = "0x181EBFEA0")]
    private void InvokeApplyDamageEvent(EBodyPart eBodyPart, float damage, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053CC token=0x60053CC RVA=0x1EBFEA0");
    }

    [Token(Token = "0x60053CD")]
    [Address(RVA = "0x1EBFF60", Offset = "0x1EBE960", VA = "0x181EBFF60")]
    private void InvokeHealthChangedEvent(EBodyPart eBodyPart, float damage, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053CD token=0x60053CD RVA=0x1EBFF60");
    }

    [Token(Token = "0x60053CE")]
    [Address(RVA = "0x1EC0020", Offset = "0x1EBEA20", VA = "0x181EC0020")]
    private void InvokeEnergyChangedEvent(float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053CE token=0x60053CE RVA=0x1EC0020");
    }

    [Token(Token = "0x60053CF")]
    [Address(RVA = "0x1EC0040", Offset = "0x1EBEA40", VA = "0x181EC0040")]
    private void InvokeHydrationChangedEvent(float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053CF token=0x60053CF RVA=0x1EC0040");
    }

    [Token(Token = "0x60053D0")]
    [Address(RVA = "0x1CA3AA0", Offset = "0x1CA24A0", VA = "0x181CA3AA0")]
    private void InvokeTemperatureChangedEvent(float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053D0 token=0x60053D0 RVA=0x1CA3AA0");
    }

    [Token(Token = "0x60053D1")]
    [Address(RVA = "0x1EC0060", Offset = "0x1EBEA60", VA = "0x181EC0060")]
    private void InvokeBodyPartDestroyedEvent(EBodyPart eBodyPart, EDamageType eDamageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053D1 token=0x60053D1 RVA=0x1EC0060");
    }

    [Token(Token = "0x60053D2")]
    [Address(RVA = "0x1EC0080", Offset = "0x1EBEA80", VA = "0x181EC0080")]
    private void InvokeBodyPartRestoredEvent(EBodyPart eBodyPart, ValueStruct value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053D2 token=0x60053D2 RVA=0x1EC0080");
    }

    [Token(Token = "0x60053D3")]
    [Address(RVA = "0x1CA39E0", Offset = "0x1CA23E0", VA = "0x181CA39E0")]
    private void InvokeDiedEvent(EDamageType eDamageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053D3 token=0x60053D3 RVA=0x1CA39E0");
    }

    [Token(Token = "0x60053D4")]
    [Address(RVA = "0x1CA3A00", Offset = "0x1CA2400", VA = "0x181CA3A00")]
    private void InvokeHealerDoneEvent(IHealthEffect iHealthEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053D4 token=0x60053D4 RVA=0x1CA3A00");
    }

    [Token(Token = "0x60053D5")]
    [Address(RVA = "0x1EC00C0", Offset = "0x1EBEAC0", VA = "0x181EC00C0")]
    private void InvokeBurnEyesEvent(Vector3 position, float str, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053D5 token=0x60053D5 RVA=0x1EC00C0");
    }

    [Token(Token = "0x60053D6")]
    [Address(RVA = "0x1EC0100", Offset = "0x1EBEB00", VA = "0x181EC0100")]
    private void InvokeStimulatorBuffEvent(IStimulatorBuff stimulatorBuff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053D6 token=0x60053D6 RVA=0x1EC0100");
    }

    [Token(Token = "0x60053D7")]
    [Address(RVA = "0x12C8DC0", Offset = "0x12C77C0", VA = "0x1812C8DC0")]
    private void InvokeStimulatorBuffActivationEvent(IStimulatorBuff stimulatorBuff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053D7 token=0x60053D7 RVA=0x12C8DC0");
    }

    [Token(Token = "0x60053D8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "77")]
    public void DisableMetabolism()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053D8 token=0x60053D8 RVA=0x6C2000");
    }

    [Token(Token = "0x60053D9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "72")]
    public void SyncEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060053D9 token=0x60053D9 RVA=0x6C2000");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using Il2CppDummyDll;

namespace EFT.UI.HealthTreatment;

[Token(Token = "0x2003D2D")]
public sealed class HealthEffectObserver : IHealthObserver, IDisposable
{
    [Token(Token = "0x2003D2E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass36_0
    {
        [Token(Token = "0x4013BD9")]
        [FieldOffset(Offset = "0x10")]
        public HealthEffectObserver _003C_003E4__this;

        [Token(Token = "0x4013BDA")]
        [FieldOffset(Offset = "0x18")]
        public Action handler;

        [Token(Token = "0x60173EA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass36_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173EA token=0x60173EA RVA=0x6C2000");
        }

        [Token(Token = "0x60173EB")]
        [Address(RVA = "0x178F300", Offset = "0x178DD00", VA = "0x18178F300")]
        internal void _003CSubscribe_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173EB token=0x60173EB RVA=0x178F300");
        }
    }

    [Token(Token = "0x4013BD0")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly Type EffectType__BackingField;

    [Token(Token = "0x4013BD1")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly string TreatmentName__BackingField;

    [Token(Token = "0x4013BD2")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float TreatmentCost__BackingField;

    [Token(Token = "0x4013BD3")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private List<IQuickHealHealthEffect> Effects__BackingField;

    [Token(Token = "0x4013BD4")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly Profile.TraderInfo TraderInfo__BackingField;

    [Token(Token = "0x4013BD5")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly Profile Profile__BackingField;

    [Token(Token = "0x4013BD6")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly OfflineHealthController HealthController__BackingField;

    [Token(Token = "0x4013BD7")]
    [FieldOffset(Offset = "0x48")]
    private float _healPrice;

    [Token(Token = "0x4013BD8")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action m__onChange;

    [Token(Token = "0x17003AE3")]
    private static GlobalConfiguration.HealthSettings.HealPriceSettings PriceSettings
    {
        [Token(Token = "0x60173D3")]
        [Address(RVA = "0x178E040", Offset = "0x178CA40", VA = "0x18178E040")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173D3 token=0x60173D3 RVA=0x178E040"); }
    }

    [Token(Token = "0x17003AE4")]
    public EHealthFactorType FactorType
    {
        [Token(Token = "0x60173D4")]
        [Address(RVA = "0xF14630", Offset = "0xF13030", VA = "0x180F14630", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173D4 token=0x60173D4 RVA=0xF14630"); }
    }

    [Token(Token = "0x17003AE5")]
    public Type EffectType
    {
        [Token(Token = "0x60173D5")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060173D5 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EffectType__BackingField;
        }
    }

    [Token(Token = "0x17003AE6")]
    public string TreatmentName
    {
        [Token(Token = "0x60173D6")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060173D6 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TreatmentName__BackingField;
        }
    }

    [Token(Token = "0x17003AE7")]
    public float TreatmentCost
    {
        [Token(Token = "0x60173D7")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060173D7 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TreatmentCost__BackingField;
        }
        [Token(Token = "0x60173D8")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060173D8 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TreatmentCost__BackingField = value;
        }
    }

    [Token(Token = "0x17003AE8")]
    public List<IQuickHealHealthEffect> Effects
    {
        [Token(Token = "0x60173D9")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060173D9 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Effects__BackingField;
        }
        [Token(Token = "0x60173DA")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173DA token=0x60173DA RVA=0x7246B0"); }
    }

    [Token(Token = "0x17003AE9")]
    private Profile.TraderInfo TraderInfo
    {
        [Token(Token = "0x60173DB")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060173DB nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TraderInfo__BackingField;
        }
    }

    [Token(Token = "0x17003AEA")]
    private Profile Profile
    {
        [Token(Token = "0x60173DC")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060173DC nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17003AEB")]
    private OfflineHealthController HealthController
    {
        [Token(Token = "0x60173DD")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060173DD nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HealthController__BackingField;
        }
    }

    [Token(Token = "0x17003AEC")]
    public bool Active
    {
        [Token(Token = "0x60173DE")]
        [Address(RVA = "0x178E0C0", Offset = "0x178CAC0", VA = "0x18178E0C0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173DE token=0x60173DE RVA=0x178E0C0"); }
    }

    [Token(Token = "0x140004A9")]
    private event Action _onChange
    {
        [Token(Token = "0x60173DF")]
        [Address(RVA = "0x178E100", Offset = "0x178CB00", VA = "0x18178E100")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173DF token=0x60173DF RVA=0x178E100"); }
        [Token(Token = "0x60173E0")]
        [Address(RVA = "0x178E1F0", Offset = "0x178CBF0", VA = "0x18178E1F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173E0 token=0x60173E0 RVA=0x178E1F0"); }
    }

    [Token(Token = "0x60173E1")]
    [Address(RVA = "0x178E2E0", Offset = "0x178CCE0", VA = "0x18178E2E0")]
    public HealthEffectObserver(Type effectType, Profile profile, OfflineHealthController healthController, Profile.TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173E1 token=0x60173E1 RVA=0x178E2E0");
    }

    [Token(Token = "0x60173E2")]
    [Address(RVA = "0x178E5F0", Offset = "0x178CFF0", VA = "0x18178E5F0", Slot = "9")]
    public void Store(HealthTreatmentData treatmentData, out float cost)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173E2 token=0x60173E2 RVA=0x178E5F0");
    }

    [Token(Token = "0x60173E3")]
    [Address(RVA = "0x178E960", Offset = "0x178D360", VA = "0x18178E960", Slot = "8")]
    public void ApplyTreatment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173E3 token=0x60173E3 RVA=0x178E960");
    }

    [Token(Token = "0x60173E4")]
    [Address(RVA = "0x178E990", Offset = "0x178D390", VA = "0x18178E990", Slot = "10")]
    public Action Subscribe(Action handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173E4 token=0x60173E4 RVA=0x178E990");
    }

    [Token(Token = "0x60173E5")]
    [Address(RVA = "0x178E1F0", Offset = "0x178CBF0", VA = "0x18178E1F0", Slot = "11")]
    public void Unsubscribe(Action handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173E5 token=0x60173E5 RVA=0x178E1F0");
    }

    [Token(Token = "0x60173E6")]
    [Address(RVA = "0x178EBC0", Offset = "0x178D5C0", VA = "0x18178EBC0", Slot = "12")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173E6 token=0x60173E6 RVA=0x178EBC0");
    }

    [Token(Token = "0x60173E7")]
    [Address(RVA = "0x178ED00", Offset = "0x178D700", VA = "0x18178ED00")]
    private void OnEffectChanged(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173E7 token=0x60173E7 RVA=0x178ED00");
    }

    [Token(Token = "0x60173E8")]
    [Address(RVA = "0x178EE00", Offset = "0x178D800", VA = "0x18178EE00")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173E8 token=0x60173E8 RVA=0x178EE00");
    }

    [Token(Token = "0x60173E9")]
    [Address(RVA = "0x178F200", Offset = "0x178DC00", VA = "0x18178F200")]
    private bool CheckEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173E9 token=0x60173E9 RVA=0x178F200");
    }
}

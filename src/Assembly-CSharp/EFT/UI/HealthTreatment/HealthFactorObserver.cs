// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using Il2CppDummyDll;

namespace EFT.UI.HealthTreatment;

[Token(Token = "0x2003D28")]
public abstract class HealthFactorObserver : IHealthFactorObserver, IHealthObserver, IDisposable
{
    [Token(Token = "0x2003D29")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass31_0
    {
        [Token(Token = "0x4013BCD")]
        [FieldOffset(Offset = "0x10")]
        public HealthFactorObserver _003C_003E4__this;

        [Token(Token = "0x4013BCE")]
        [FieldOffset(Offset = "0x18")]
        public Action handler;

        [Token(Token = "0x60173B9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass31_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173B9 token=0x60173B9 RVA=0x6C2000");
        }

        [Token(Token = "0x60173BA")]
        [Address(RVA = "0x178D3C0", Offset = "0x178BDC0", VA = "0x18178D3C0")]
        internal void _003CSubscribe_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173BA token=0x60173BA RVA=0x178D3C0");
        }
    }

    [Token(Token = "0x4013BC6")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action m__onChange;

    [Token(Token = "0x4013BC7")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string TreatmentName__BackingField;

    [Token(Token = "0x4013BC8")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float ValueToHeal__BackingField;

    [Token(Token = "0x4013BC9")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float TreatmentCost__BackingField;

    [Token(Token = "0x4013BCA")]
    [FieldOffset(Offset = "0x28")]
    protected OfflineHealthController HealthController;

    [Token(Token = "0x4013BCB")]
    [FieldOffset(Offset = "0x30")]
    private Profile _profile;

    [Token(Token = "0x4013BCC")]
    [FieldOffset(Offset = "0x38")]
    private Profile.TraderInfo _traderInfo;

    [Token(Token = "0x17003AD6")]
    protected static GlobalConfiguration.HealthSettings.HealPriceSettings PriceSettings
    {
        [Token(Token = "0x60173A3")]
        [Address(RVA = "0x178CBA0", Offset = "0x178B5A0", VA = "0x18178CBA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173A3 token=0x60173A3 RVA=0x178CBA0"); }
    }

    [Token(Token = "0x17003AD7")]
    public string TreatmentName
    {
        [Token(Token = "0x60173A4")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060173A4 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TreatmentName__BackingField;
        }
        [Token(Token = "0x60173A5")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173A5 token=0x60173A5 RVA=0x759C30"); }
    }

    [Token(Token = "0x17003AD8")]
    public float ValueToHeal
    {
        [Token(Token = "0x60173A6")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060173A6 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ValueToHeal__BackingField;
        }
        [Token(Token = "0x60173A7")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060173A7 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ValueToHeal__BackingField = value;
        }
    }

    [Token(Token = "0x17003AD9")]
    public float TreatmentCost
    {
        [Token(Token = "0x60173A8")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060173A8 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TreatmentCost__BackingField;
        }
        [Token(Token = "0x60173A9")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060173A9 nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TreatmentCost__BackingField = value;
        }
    }

    [Token(Token = "0x17003ADA")]
    public abstract EHealthFactorType FactorType
    {
        [Token(Token = "0x60173AA")]
        get;
    }

    [Token(Token = "0x17003ADB")]
    protected abstract float HealPrice
    {
        [Token(Token = "0x60173AB")]
        get;
    }

    [Token(Token = "0x17003ADC")]
    public bool Active
    {
        [Token(Token = "0x60173AC")]
        [Address(RVA = "0x178CC20", Offset = "0x178B620", VA = "0x18178CC20", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173AC token=0x60173AC RVA=0x178CC20"); }
    }

    [Token(Token = "0x140004A8")]
    private event Action _onChange
    {
        [Token(Token = "0x60173A1")]
        [Address(RVA = "0x178C9C0", Offset = "0x178B3C0", VA = "0x18178C9C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173A1 token=0x60173A1 RVA=0x178C9C0"); }
        [Token(Token = "0x60173A2")]
        [Address(RVA = "0x178CAB0", Offset = "0x178B4B0", VA = "0x18178CAB0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173A2 token=0x60173A2 RVA=0x178CAB0"); }
    }

    [Token(Token = "0x60173AD")]
    protected abstract float GetValueToHeal();

    [Token(Token = "0x60173AE")]
    public abstract void Dispose();

    [Token(Token = "0x60173AF")]
    protected abstract void Init();

    [Token(Token = "0x60173B0")]
    public abstract void Store(HealthTreatmentData treatmentData, out float cost);

    [Token(Token = "0x60173B1")]
    [Address(RVA = "0x178CC90", Offset = "0x178B690", VA = "0x18178CC90", Slot = "10")]
    public void ApplyTreatment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173B1 token=0x60173B1 RVA=0x178CC90");
    }

    [Token(Token = "0x60173B2")]
    [Address(RVA = "0x178CCC0", Offset = "0x178B6C0", VA = "0x18178CCC0", Slot = "12")]
    public Action Subscribe(Action handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173B2 token=0x60173B2 RVA=0x178CCC0");
    }

    [Token(Token = "0x60173B3")]
    [Address(RVA = "0x178CAB0", Offset = "0x178B4B0", VA = "0x18178CAB0", Slot = "13")]
    public void Unsubscribe(Action handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173B3 token=0x60173B3 RVA=0x178CAB0");
    }

    [Token(Token = "0x60173B4")]
    [Address(RVA = "0x178CEF0", Offset = "0x178B8F0", VA = "0x18178CEF0", Slot = "5")]
    public IHealthFactorObserver Clone(Profile profile, OfflineHealthController healthController, Profile.TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173B4 token=0x60173B4 RVA=0x178CEF0");
    }

    [Token(Token = "0x60173B5")]
    [Address(RVA = "0x178D060", Offset = "0x178BA60", VA = "0x18178D060")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173B5 token=0x60173B5 RVA=0x178D060");
    }

    [Token(Token = "0x60173B6")]
    [Address(RVA = "0x178D180", Offset = "0x178BB80", VA = "0x18178D180")]
    protected void ChangeHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173B6 token=0x60173B6 RVA=0x178D180");
    }

    [Token(Token = "0x60173B7")]
    [Address(RVA = "0x178D1C0", Offset = "0x178BBC0", VA = "0x18178D1C0")]
    private void Init(Profile profile, OfflineHealthController healthController, Profile.TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173B7 token=0x60173B7 RVA=0x178D1C0");
    }

    [Token(Token = "0x60173B8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected HealthFactorObserver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173B8 token=0x60173B8 RVA=0x6C2000");
    }
}

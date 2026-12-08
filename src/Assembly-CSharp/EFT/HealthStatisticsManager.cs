// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using EFT.HealthSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001CE9")]
public abstract class HealthStatisticsManager
{
    [Token(Token = "0x400A9EF")]
    [FieldOffset(Offset = "0x10")]
    private float _totalHealValue;

    [Token(Token = "0x400A9F0")]
    [FieldOffset(Offset = "0x14")]
    private float _totalEnergyValue;

    [Token(Token = "0x400A9F1")]
    [FieldOffset(Offset = "0x18")]
    private float _totalHydrationValue;

    [Token(Token = "0x400A9F2")]
    [FieldOffset(Offset = "0x20")]
    private DamageStats _lastDamage;

    [Token(Token = "0x400A9F3")]
    [FieldOffset(Offset = "0x28")]
    private EBodyPart _lastDamagedPart;

    [Token(Token = "0x400A9F4")]
    [FieldOffset(Offset = "0x30")]
    protected DamageHistory DamageHistory;

    [Token(Token = "0x400A9F5")]
    [FieldOffset(Offset = "0x38")]
    protected float HealingExp;

    [Token(Token = "0x400A9F6")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private GlobalConfiguration.ExperienceSettings GlobalExpConfig__BackingField;

    [Token(Token = "0x400A9F7")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Profile Profile__BackingField;

    [Token(Token = "0x400A9F8")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private IHealthController HealthController__BackingField;

    [Token(Token = "0x17001C99")]
    protected GlobalConfiguration.ExperienceSettings GlobalExpConfig
    {
        [Token(Token = "0x600BEDF")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BEDF nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GlobalExpConfig__BackingField;
        }
        [Token(Token = "0x600BEE0")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEE0 token=0x600BEE0 RVA=0x7397B0"); }
    }

    [Token(Token = "0x17001C9A")]
    protected Profile Profile
    {
        [Token(Token = "0x600BEE1")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BEE1 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
        [Token(Token = "0x600BEE2")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEE2 token=0x600BEE2 RVA=0x718790"); }
    }

    [Token(Token = "0x17001C9B")]
    protected IHealthController HealthController
    {
        [Token(Token = "0x600BEE3")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BEE3 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HealthController__BackingField;
        }
        [Token(Token = "0x600BEE4")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEE4 token=0x600BEE4 RVA=0x7226F0"); }
    }

    [Token(Token = "0x600BEE5")]
    [Address(RVA = "0x934410", Offset = "0x932E10", VA = "0x180934410")]
    public void Init(Profile profile, IHealthController healthController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEE5 token=0x600BEE5 RVA=0x934410");
    }

    [Token(Token = "0x600BEE6")]
    [Address(RVA = "0x9345A0", Offset = "0x932FA0", VA = "0x1809345A0", Slot = "4")]
    public virtual void BeginStatisticsSession()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEE6 token=0x600BEE6 RVA=0x9345A0");
    }

    [Token(Token = "0x600BEE7")]
    [Address(RVA = "0x934C70", Offset = "0x933670", VA = "0x180934C70", Slot = "5")]
    protected virtual void StartDamageHistory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEE7 token=0x600BEE7 RVA=0x934C70");
    }

    [Token(Token = "0x600BEE8")]
    [Address(RVA = "0x935180", Offset = "0x933B80", VA = "0x180935180")]
    protected void EndStatisticsSession()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEE8 token=0x600BEE8 RVA=0x935180");
    }

    [Token(Token = "0x600BEE9")]
    [Address(RVA = "0x9355A0", Offset = "0x933FA0", VA = "0x1809355A0", Slot = "6")]
    protected virtual void OnPlayerDied(EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEE9 token=0x600BEE9 RVA=0x9355A0");
    }

    [Token(Token = "0x600BEEA")]
    [Address(RVA = "0x935620", Offset = "0x934020", VA = "0x180935620", Slot = "7")]
    protected virtual void OnBodyPartRestored(EBodyPart bodyPart, ValueStruct oldHealth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEEA token=0x600BEEA RVA=0x935620");
    }

    [Token(Token = "0x600BEEB")]
    [Address(RVA = "0x9356A0", Offset = "0x9340A0", VA = "0x1809356A0", Slot = "8")]
    protected virtual void OnHealthChanged(EBodyPart bodyPart, float diff, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEEB token=0x600BEEB RVA=0x9356A0");
    }

    [Token(Token = "0x600BEEC")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "9")]
    protected virtual bool IsRestoreHealsByHealing(DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEEC token=0x600BEEC RVA=0x746A10");
    }

    [Token(Token = "0x600BEED")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    protected virtual void ExperienceGained(float experience)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEED token=0x600BEED RVA=0x6C2000");
    }

    [Token(Token = "0x600BEEE")]
    [Address(RVA = "0x935B90", Offset = "0x934590", VA = "0x180935B90", Slot = "11")]
    protected virtual void LogDamage(EBodyPart bodyPart, float damage, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEEE token=0x600BEEE RVA=0x935B90");
    }

    [Token(Token = "0x600BEEF")]
    [Address(RVA = "0x935FC0", Offset = "0x9349C0", VA = "0x180935FC0", Slot = "12")]
    protected virtual void RemoveOldDamage(EBodyPart bodyPart, float healthDiff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEEF token=0x600BEEF RVA=0x935FC0");
    }

    [Token(Token = "0x600BEF0")]
    [Address(RVA = "0x936130", Offset = "0x934B30", VA = "0x180936130")]
    public void ConsumeExperience()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEF0 token=0x600BEF0 RVA=0x936130");
    }

    [Token(Token = "0x600BEF1")]
    [Address(RVA = "0x9363E0", Offset = "0x934DE0", VA = "0x1809363E0")]
    private void ConsumeHealExperience()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEF1 token=0x600BEF1 RVA=0x9363E0");
    }

    [Token(Token = "0x600BEF2")]
    [Address(RVA = "0x9364E0", Offset = "0x934EE0", VA = "0x1809364E0")]
    private void OnEnergyChanged(float diff, IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEF2 token=0x600BEF2 RVA=0x9364E0");
    }

    [Token(Token = "0x600BEF3")]
    [Address(RVA = "0x936500", Offset = "0x934F00", VA = "0x180936500")]
    private void ConsumeEnergyExperience()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEF3 token=0x600BEF3 RVA=0x936500");
    }

    [Token(Token = "0x600BEF4")]
    [Address(RVA = "0x936600", Offset = "0x935000", VA = "0x180936600")]
    private void OnHydrationChanged(float diff, IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEF4 token=0x600BEF4 RVA=0x936600");
    }

    [Token(Token = "0x600BEF5")]
    [Address(RVA = "0x936620", Offset = "0x935020", VA = "0x180936620")]
    private void ConsumeHydrationExperience()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEF5 token=0x600BEF5 RVA=0x936620");
    }

    [Token(Token = "0x600BEF6")]
    [Address(RVA = "0x936720", Offset = "0x935120", VA = "0x180936720")]
    private void OnHealerDone(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEF6 token=0x600BEF6 RVA=0x936720");
    }

    [Token(Token = "0x600BEF7")]
    [Address(RVA = "0x936880", Offset = "0x935280", VA = "0x180936880")]
    private void OnApplyDamage(EBodyPart bodyPart, float damage, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEF7 token=0x600BEF7 RVA=0x936880");
    }

    [Token(Token = "0x600BEF8")]
    [Address(RVA = "0x936D20", Offset = "0x935720", VA = "0x180936D20")]
    private void OnBodyPartDestroyed(EBodyPart bodyPart, EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEF8 token=0x600BEF8 RVA=0x936D20");
    }

    [Token(Token = "0x600BEF9")]
    [Address(RVA = "0x936DD0", Offset = "0x9357D0", VA = "0x180936DD0")]
    private void OnEffectAdded(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEF9 token=0x600BEF9 RVA=0x936DD0");
    }

    [Token(Token = "0x600BEFA")]
    [Address(RVA = "0x937030", Offset = "0x935A30", VA = "0x180937030")]
    private void OnEffectRemoved(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEFA token=0x600BEFA RVA=0x937030");
    }

    [Token(Token = "0x600BEFB")]
    [Address(RVA = "0x9372F0", Offset = "0x935CF0", VA = "0x1809372F0", Slot = "13")]
    protected virtual void ShowHealingNotification(float exp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEFB token=0x600BEFB RVA=0x9372F0");
    }

    [Token(Token = "0x600BEFC")]
    protected abstract void ShowStatNotification(LocalizationKey localizationKey1, LocalizationKey localizationKey2, int value);

    [Token(Token = "0x600BEFD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected HealthStatisticsManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BEFD token=0x600BEFD RVA=0x6C2000");
    }
}

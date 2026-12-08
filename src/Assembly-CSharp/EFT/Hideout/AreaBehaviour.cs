// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.Communications;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x20025A5")]
public abstract class AreaBehaviour
{
    [Serializable]
    [Token(Token = "0x20025A6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D3E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D3E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Improvement, bool> _003C_003E9__49_0;

        [Token(Token = "0x400D3E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Improvement, Bonus[]> _003C_003E9__49_1;

        [Token(Token = "0x600ECFC")]
        [Address(RVA = "0xD51000", Offset = "0xD4FA00", VA = "0x180D51000")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECFC token=0x600ECFC RVA=0xD51000");
        }

        [Token(Token = "0x600ECFD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECFD token=0x600ECFD RVA=0x6C2000");
        }

        [Token(Token = "0x600ECFE")]
        [Address(RVA = "0xD510A0", Offset = "0xD4FAA0", VA = "0x180D510A0")]
        internal bool _003CCalculateBonuses_003Eb__49_0(Improvement improvement)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECFE token=0x600ECFE RVA=0xD510A0");
        }

        [Token(Token = "0x600ECFF")]
        [Address(RVA = "0x9C74B0", Offset = "0x9C5EB0", VA = "0x1809C74B0")]
        internal Bonus[] _003CCalculateBonuses_003Eb__49_1(Improvement improvement)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECFF token=0x600ECFF RVA=0x9C74B0");
        }
    }

    [Token(Token = "0x20025A7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass50_0
    {
        [Token(Token = "0x400D3E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Bonus oldBonus;

        [Token(Token = "0x600ED00")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass50_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED00 token=0x600ED00 RVA=0x6C2000");
        }

        [Token(Token = "0x600ED01")]
        [Address(RVA = "0xD510C0", Offset = "0xD4FAC0", VA = "0x180D510C0")]
        internal bool _003CReplaceTrackedBonus_003Eb__0(Bonus bonus)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED01 token=0x600ED01 RVA=0xD510C0");
        }
    }

    [Token(Token = "0x400D3DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static bool CanShowReadyNotifications;

    [Token(Token = "0x400D3DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    protected BonusController BonusController;

    [Token(Token = "0x400D3DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    protected IEftSession Session;

    [Token(Token = "0x400D3DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private SkillManager _skillManager;

    [Token(Token = "0x400D3DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private List<Bonus> _bonuses;

    [Token(Token = "0x400D3DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private HideoutArea _hideoutArea;

    [Token(Token = "0x400D3E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private HideoutAreaNotification _areaNotification;

    [Token(Token = "0x400D3E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private AreaDetailsGroup _detailsGroup;

    [Token(Token = "0x400D3E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private InventoryController InventoryController__BackingField;

    [Token(Token = "0x400D3E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private AdditionalSlotsBonus Slots__BackingField;

    [Token(Token = "0x400D3E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private HideoutController Controller__BackingField;

    [Token(Token = "0x400D3E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private AreaData Data__BackingField;

    [Token(Token = "0x17002245")]
    protected InventoryController InventoryController
    {
        [Token(Token = "0x600ECDA")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600ECDA nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InventoryController__BackingField;
        }
        [Token(Token = "0x600ECDB")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECDB token=0x600ECDB RVA=0x718790"); }
    }

    [Token(Token = "0x17002246")]
    public AdditionalSlotsBonus Slots
    {
        [Token(Token = "0x600ECDC")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600ECDC nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Slots__BackingField;
        }
        [Token(Token = "0x600ECDD")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECDD token=0x600ECDD RVA=0x7226F0"); }
    }

    [Token(Token = "0x17002247")]
    public HideoutController Controller
    {
        [Token(Token = "0x600ECDE")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600ECDE nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Controller__BackingField;
        }
        [Token(Token = "0x600ECDF")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECDF token=0x600ECDF RVA=0x722760"); }
    }

    [Token(Token = "0x17002248")]
    public AreaDetailsGroup DetailsGroup
    {
        [Token(Token = "0x600ECE0")]
        [Address(RVA = "0xD4E6F0", Offset = "0xD4D0F0", VA = "0x180D4E6F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECE0 token=0x600ECE0 RVA=0xD4E6F0"); }
    }

    [Token(Token = "0x17002249")]
    public AreaData Data
    {
        [Token(Token = "0x600ECE1")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600ECE1 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Data__BackingField;
        }
        [Token(Token = "0x600ECE2")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECE2 token=0x600ECE2 RVA=0x7227D0"); }
    }

    [Token(Token = "0x1700224A")]
    protected HideoutArea HideoutArea
    {
        [Token(Token = "0x600ECE3")]
        [Address(RVA = "0xD4E850", Offset = "0xD4D250", VA = "0x180D4E850")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECE3 token=0x600ECE3 RVA=0xD4E850"); }
    }

    [Token(Token = "0x1700224B")]
    public virtual bool HasError
    {
        [Token(Token = "0x600ECE4")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "5")]
        get
        {
            // Reimplemented token=0x0600ECE4 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600ECE5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public virtual void OnEnterLocation(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECE5 token=0x600ECE5 RVA=0x6C2000");
    }

    [Token(Token = "0x600ECE6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public virtual void BehaviourUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECE6 token=0x600ECE6 RVA=0x6C2000");
    }

    [Token(Token = "0x600ECE7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public virtual void OnExitLocation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECE7 token=0x600ECE7 RVA=0x6C2000");
    }

    [Token(Token = "0x600ECE8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public virtual void ConfigureBonusesCustom(ref RelatedBonuses relatedBonuses, ELevelType levelType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECE8 token=0x600ECE8 RVA=0x6C2000");
    }

    [Token(Token = "0x600ECE9")]
    [Address(RVA = "0xD4EA80", Offset = "0xD4D480", VA = "0x180D4EA80", Slot = "10")]
    public virtual void Init(AreaData area, AreaInfo profileInfo, InventoryController inventoryController, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECE9 token=0x600ECE9 RVA=0xD4EA80");
    }

    [Token(Token = "0x600ECEA")]
    [Address(RVA = "0xD4EC80", Offset = "0xD4D680", VA = "0x180D4EC80", Slot = "11")]
    public virtual void ReleaseSubscriptions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECEA token=0x600ECEA RVA=0xD4EC80");
    }

    [Token(Token = "0x600ECEB")]
    [Address(RVA = "0xD4ED20", Offset = "0xD4D720", VA = "0x180D4ED20")]
    public void ShowNotification(EHideoutNotificationType eventType, [Optional] Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECEB token=0x600ECEB RVA=0xD4ED20");
    }

    [Token(Token = "0x600ECEC")]
    [Address(RVA = "0xD4F1B0", Offset = "0xD4DBB0", VA = "0x180D4F1B0")]
    public void PlaySound(EAreaActivityType soundType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECEC token=0x600ECEC RVA=0xD4F1B0");
    }

    [Token(Token = "0x600ECED")]
    [Address(RVA = "0xD4F760", Offset = "0xD4E160", VA = "0x180D4F760", Slot = "12")]
    protected virtual void Init(AreaData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECED token=0x600ECED RVA=0xD4F760");
    }

    [Token(Token = "0x600ECEE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    protected virtual void LevelUpdatedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECEE token=0x600ECEE RVA=0x6C2000");
    }

    [Token(Token = "0x600ECEF")]
    [Address(RVA = "0xD4FB90", Offset = "0xD4E590", VA = "0x180D4FB90")]
    private void AreaStatusUpdatedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECEF token=0x600ECEF RVA=0xD4FB90");
    }

    [Token(Token = "0x600ECF0")]
    [Address(RVA = "0xD4FC60", Offset = "0xD4E660", VA = "0x180D4FC60")]
    private void ShowAreaNotification(EHideoutNotificationType eventType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECF0 token=0x600ECF0 RVA=0xD4FC60");
    }

    [Token(Token = "0x600ECF1")]
    [Address(RVA = "0xD4FEE0", Offset = "0xD4E8E0", VA = "0x180D4FEE0")]
    private void DisplayNotification(HideoutNotification notification, EHideoutNotificationType eventType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECF1 token=0x600ECF1 RVA=0xD4FEE0");
    }

    [Token(Token = "0x600ECF2")]
    [Address(RVA = "0xD4FF60", Offset = "0xD4E960", VA = "0x180D4FF60")]
    protected void NotificationClickHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECF2 token=0x600ECF2 RVA=0xD4FF60");
    }

    [Token(Token = "0x600ECF3")]
    [Address(RVA = "0xD50060", Offset = "0xD4EA60", VA = "0x180D50060")]
    private void ProductionStateChangedHandler(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECF3 token=0x600ECF3 RVA=0xD50060");
    }

    [Token(Token = "0x600ECF4")]
    [Address(RVA = "0xD50060", Offset = "0xD4EA60", VA = "0x180D50060")]
    private void LightStatusChangedHandler(ELightStatus lightStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECF4 token=0x600ECF4 RVA=0xD50060");
    }

    [Token(Token = "0x600ECF5")]
    [Address(RVA = "0xD50060", Offset = "0xD4EA60", VA = "0x180D50060")]
    private void ImprovementsUpdatedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECF5 token=0x600ECF5 RVA=0xD50060");
    }

    [Token(Token = "0x600ECF6")]
    [Address(RVA = "0xD50070", Offset = "0xD4EA70", VA = "0x180D50070")]
    private void LevelUpdatedSealedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECF6 token=0x600ECF6 RVA=0xD50070");
    }

    [Token(Token = "0x600ECF7")]
    [Address(RVA = "0xD500A0", Offset = "0xD4EAA0", VA = "0x180D500A0")]
    private void SkillLevelChangedHandler(BaseSkill skill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECF7 token=0x600ECF7 RVA=0xD500A0");
    }

    [Token(Token = "0x600ECF8")]
    [Address(RVA = "0xD500D0", Offset = "0xD4EAD0", VA = "0x180D500D0")]
    private void CalculateBonuses()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECF8 token=0x600ECF8 RVA=0xD500D0");
    }

    [Token(Token = "0x600ECF9")]
    [Address(RVA = "0xD50E20", Offset = "0xD4F820", VA = "0x180D50E20")]
    protected void ReplaceTrackedBonus(Bonus oldBonus, Bonus newBonus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECF9 token=0x600ECF9 RVA=0xD50E20");
    }

    [Token(Token = "0x600ECFA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected AreaBehaviour()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECFA token=0x600ECFA RVA=0x6C2000");
    }

    [Token(Token = "0x600ECFB")]
    [Address(RVA = "0xD50070", Offset = "0xD4EA70", VA = "0x180D50070")]
    [CompilerGenerated]
    private void _003CInit_003Eb__38_0(bool silent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECFB token=0x600ECFB RVA=0xD50070");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x2000392")]
public class BotWeaponSelector : BotData
{
    [Serializable]
    [Token(Token = "0x2000393")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40012C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40012C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<string, Slot, string> _003C_003E9__60_0;

        [Token(Token = "0x60017CC")]
        [Address(RVA = "0xDAF770", Offset = "0xDAE170", VA = "0x180DAF770")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017CC token=0x60017CC RVA=0xDAF770");
        }

        [Token(Token = "0x60017CD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017CD token=0x60017CD RVA=0x6C2000");
        }

        [Token(Token = "0x60017CE")]
        [Address(RVA = "0xDAF810", Offset = "0xDAE210", VA = "0x180DAF810")]
        internal string _003CSetSlotItem_003Eb__60_0(string current, Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017CE token=0x60017CE RVA=0xDAF810");
        }
    }

    [Token(Token = "0x2000394")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass58_0
    {
        [Token(Token = "0x40012CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotWeaponSelector _003C_003E4__this;

        [Token(Token = "0x40012CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EquipmentSlot slot;

        [Token(Token = "0x40012CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action<Result<IHandsController>> callback;

        [Token(Token = "0x60017CF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass58_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017CF token=0x60017CF RVA=0x6C2000");
        }

        [Token(Token = "0x60017D0")]
        [Address(RVA = "0xDAF980", Offset = "0xDAE380", VA = "0x180DAF980")]
        internal void _003CTryChangeToSlot_003Eb__0(Result<IHandsController> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017D0 token=0x60017D0 RVA=0xDAF980");
        }
    }

    [Token(Token = "0x40012B1")]
    private const int MAX_ERRORS = 20;

    [Token(Token = "0x40012B2")]
    private const float CHANGE_WEAPON_PERIOD = 25f;

    [Token(Token = "0x40012B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    protected Item _firstPrimaryWeaponItem;

    [Token(Token = "0x40012B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    protected Item _secondPrimaryWeaponItem;

    [Token(Token = "0x40012B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    protected EquipmentSlot _lastEquipmentSlot;

    [Token(Token = "0x40012B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    protected bool _canChangeToSecondWeapons;

    [Token(Token = "0x40012B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Item _holsterItem;

    [Token(Token = "0x40012B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    protected Item _melee;

    [Token(Token = "0x40012B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    protected EquipmentSlot _mainWeapon;

    [Token(Token = "0x40012BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private EquipmentSlot _secondWeapon;

    [Token(Token = "0x40012BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly EquipmentSlot _meleeWeapon;

    [Token(Token = "0x40012BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private EquipmentSlot _supportWeapon;

    [Token(Token = "0x40012BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private bool CanChangeToMeleeWeapons__BackingField;

    [Token(Token = "0x40012BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x51")]
    private bool _errorStuckLog;

    [Token(Token = "0x40012BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x52")]
    private bool _isFound;

    [Token(Token = "0x40012C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x53")]
    protected bool _canChangeToSupportWeapons;

    [Token(Token = "0x40012C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private float _nextChangeTime;

    [Token(Token = "0x40012C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private int _errorCounter;

    [Token(Token = "0x40012C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    private float _prevChangeWeaponTime;

    [Token(Token = "0x40012C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private float _startChangeTime;

    [Token(Token = "0x40012C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    [CompilerGenerated]
    private bool IsWeaponReady__BackingField;

    [Token(Token = "0x40012C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x65")]
    [CompilerGenerated]
    private bool IsChanging__BackingField;

    [Token(Token = "0x40012C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public Action<EquipmentSlot> OnActiveEquipmentSlotChanged;

    [Token(Token = "0x17000534")]
    public Item FirstPrimaryWeaponItem
    {
        [Token(Token = "0x60017AA")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060017AA nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._firstPrimaryWeaponItem;
        }
    }

    [Token(Token = "0x17000535")]
    public Item SecondPrimaryWeaponItem
    {
        [Token(Token = "0x60017AB")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060017AB nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._secondPrimaryWeaponItem;
        }
    }

    [Token(Token = "0x17000536")]
    public EquipmentSlot LastEquipmentSlot
    {
        [Token(Token = "0x60017AC")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get
        {
            // Reimplemented token=0x060017AC nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lastEquipmentSlot;
        }
    }

    [Token(Token = "0x17000537")]
    public EquipmentSlot EquipmentSlot
    {
        [Token(Token = "0x60017AD")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get
        {
            // Reimplemented token=0x060017AD nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lastEquipmentSlot;
        }
    }

    [Token(Token = "0x17000538")]
    public bool CanChangeToMeleeWeapons
    {
        [Token(Token = "0x60017AE")]
        [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060017AE nativeRVA=0x7187F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanChangeToMeleeWeapons__BackingField;
        }
        [Token(Token = "0x60017AF")]
        [Address(RVA = "0x718800", Offset = "0x717200", VA = "0x180718800")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x060017AF nativeRVA=0x718800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanChangeToMeleeWeapons__BackingField = value;
        }
    }

    [Token(Token = "0x17000539")]
    public bool IsWeaponReady
    {
        [Token(Token = "0x60017B0")]
        [Address(RVA = "0xD004F0", Offset = "0xCFEEF0", VA = "0x180D004F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060017B0 nativeRVA=0xD004F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsWeaponReady__BackingField;
        }
        [Token(Token = "0x60017B1")]
        [Address(RVA = "0xDACE60", Offset = "0xDAB860", VA = "0x180DACE60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060017B1 nativeRVA=0xDACE60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsWeaponReady__BackingField = value;
        }
    }

    [Token(Token = "0x1700053A")]
    public bool IsChanging
    {
        [Token(Token = "0x60017B2")]
        [Address(RVA = "0xDACE70", Offset = "0xDAB870", VA = "0x180DACE70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060017B2 nativeRVA=0xDACE70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsChanging__BackingField;
        }
        [Token(Token = "0x60017B3")]
        [Address(RVA = "0xDACE80", Offset = "0xDAB880", VA = "0x180DACE80")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x060017B3 nativeRVA=0xDACE80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsChanging__BackingField = value;
        }
    }

    [Token(Token = "0x1700053B")]
    private float ChangeWeaponPeriod
    {
        [Token(Token = "0x60017B4")]
        [Address(RVA = "0xDACE90", Offset = "0xDAB890", VA = "0x180DACE90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017B4 token=0x60017B4 RVA=0xDACE90"); }
    }

    [Token(Token = "0x1700053C")]
    public bool CanChangeToSecondWeapons
    {
        [Token(Token = "0x60017B5")]
        [Address(RVA = "0xDACED0", Offset = "0xDAB8D0", VA = "0x180DACED0")]
        get
        {
            // Reimplemented token=0x060017B5 nativeRVA=0xDACED0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._canChangeToSecondWeapons;
        }
    }

    [Token(Token = "0x1700053D")]
    public virtual bool ShouldChnageFromMeleeOnHold
    {
        [Token(Token = "0x60017B6")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x060017B6 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x60017B7")]
    [Address(RVA = "0xC1F4E0", Offset = "0xC1DEE0", VA = "0x180C1F4E0")]
    public BotWeaponSelector(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017B7 token=0x60017B7 RVA=0xC1F4E0");
    }

    [Token(Token = "0x60017B8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public virtual void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017B8 token=0x60017B8 RVA=0x6C2000");
    }

    [Token(Token = "0x60017B9")]
    [Address(RVA = "0xDACEE0", Offset = "0xDAB8E0", VA = "0x180DACEE0")]
    public bool TakePrevWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017B9 token=0x60017B9 RVA=0xDACEE0");
    }

    [Token(Token = "0x60017BA")]
    [Address(RVA = "0xDACFB0", Offset = "0xDAB9B0", VA = "0x180DACFB0")]
    public bool CanChangeWeaponCauseEnemyDistance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017BA token=0x60017BA RVA=0xDACFB0");
    }

    [Token(Token = "0x60017BB")]
    [Address(RVA = "0xDAD050", Offset = "0xDABA50", VA = "0x180DAD050")]
    public void TakeMainWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017BB token=0x60017BB RVA=0xDAD050");
    }

    [Token(Token = "0x60017BC")]
    [Address(RVA = "0xDAD280", Offset = "0xDABC80", VA = "0x180DAD280")]
    public bool TryChangeWeapon(bool ignoreDistance = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017BC token=0x60017BC RVA=0xDAD280");
    }

    [Token(Token = "0x60017BD")]
    [Address(RVA = "0xDAD3A0", Offset = "0xDABDA0", VA = "0x180DAD3A0")]
    public bool TryChangeToMain()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017BD token=0x60017BD RVA=0xDAD3A0");
    }

    [Token(Token = "0x60017BE")]
    [Address(RVA = "0xDAD440", Offset = "0xDABE40", VA = "0x180DAD440")]
    public void TrySwitchToLauncherOrChangeWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017BE token=0x60017BE RVA=0xDAD440");
    }

    [Token(Token = "0x60017BF")]
    [Address(RVA = "0xDAD570", Offset = "0xDABF70", VA = "0x180DAD570")]
    private bool ChangeToSupport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017BF token=0x60017BF RVA=0xDAD570");
    }

    [Token(Token = "0x60017C0")]
    [Address(RVA = "0xDAD5B0", Offset = "0xDABFB0", VA = "0x180DAD5B0")]
    public void ChangeToMelee()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C0 token=0x60017C0 RVA=0xDAD5B0");
    }

    [Token(Token = "0x60017C1")]
    [Address(RVA = "0xDAD5E0", Offset = "0xDABFE0", VA = "0x180DAD5E0")]
    public bool ChangeToMain()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C1 token=0x60017C1 RVA=0xDAD5E0");
    }

    [Token(Token = "0x60017C2")]
    [Address(RVA = "0xDAD610", Offset = "0xDAC010", VA = "0x180DAD610")]
    public bool ChangeToSecond([Optional] Action<Result<IHandsController>> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C2 token=0x60017C2 RVA=0xDAD610");
    }

    [Token(Token = "0x60017C3")]
    [Address(RVA = "0xDAD640", Offset = "0xDAC040", VA = "0x180DAD640", Slot = "6")]
    protected virtual bool TryChangeToSlot(EquipmentSlot slot, bool changeToMain, [Optional] Action<Result<IHandsController>> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C3 token=0x60017C3 RVA=0xDAD640");
    }

    [Token(Token = "0x60017C4")]
    [Address(RVA = "0xDADCF0", Offset = "0xDAC6F0", VA = "0x180DADCF0", Slot = "7")]
    protected virtual void OnWeaponTaken(Result<IHandsController> x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C4 token=0x60017C4 RVA=0xDADCF0");
    }

    [Token(Token = "0x60017C5")]
    [Address(RVA = "0xDAE4A0", Offset = "0xDACEA0", VA = "0x180DAE4A0", Slot = "8")]
    protected virtual void SetSlotItem(Callback<IHandsController> onSpawn, bool order)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C5 token=0x60017C5 RVA=0xDAE4A0");
    }

    [Token(Token = "0x60017C6")]
    [Address(RVA = "0xDAED80", Offset = "0xDAD780", VA = "0x180DAED80")]
    public void UpdateWeaponsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C6 token=0x60017C6 RVA=0xDAED80");
    }

    [Token(Token = "0x60017C7")]
    [Address(RVA = "0xDAEDA0", Offset = "0xDAD7A0", VA = "0x180DAEDA0", Slot = "9")]
    protected virtual void FindItemsInSlots(bool anyway)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C7 token=0x60017C7 RVA=0xDAEDA0");
    }

    [Token(Token = "0x60017C8")]
    [Address(RVA = "0xDAF180", Offset = "0xDADB80", VA = "0x180DAF180")]
    public void TryChangeWeaponCauseNoAmmo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C8 token=0x60017C8 RVA=0xDAF180");
    }

    [Token(Token = "0x60017C9")]
    [Address(RVA = "0xDAF1F0", Offset = "0xDADBF0", VA = "0x180DAF1F0")]
    public bool ShallChangeIfNoAmmo(EnemyInfo goalEnemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C9 token=0x60017C9 RVA=0xDAF1F0");
    }

    [Token(Token = "0x60017CA")]
    [Address(RVA = "0xDAF550", Offset = "0xDADF50", VA = "0x180DAF550", Slot = "10")]
    public virtual void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017CA token=0x60017CA RVA=0xDAF550");
    }

    [Token(Token = "0x60017CB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017CB token=0x60017CB RVA=0x6C2000");
    }
}

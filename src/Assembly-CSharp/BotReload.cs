// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x2000371")]
public abstract class BotReload : BotData
{
    [Token(Token = "0x2000372")]
    protected enum EReloadType
    {
        [Token(Token = "0x4001231")]
        MagReload,

        [Token(Token = "0x4001232")]
        AmmoReload,
    }

    [Serializable]
    [Token(Token = "0x2000373")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001233")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001234")]
        [FieldOffset(Offset = "0x8")]
        public static Func<GridItemAddress, bool> _003C_003E9__37_1;

        [Token(Token = "0x60016D2")]
        [Address(RVA = "0xC28330", Offset = "0xC26D30", VA = "0x180C28330")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D2 token=0x60016D2 RVA=0xC28330");
        }

        [Token(Token = "0x60016D3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D3 token=0x60016D3 RVA=0x6C2000");
        }

        [Token(Token = "0x60016D4")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CReloadMagazine_003Eb__37_1(GridItemAddress x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D4 token=0x60016D4 RVA=0x76A2A0");
        }
    }

    [Token(Token = "0x2000374")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass37_0
    {
        [Token(Token = "0x4001235")]
        [FieldOffset(Offset = "0x10")]
        public Magazine magModInWeapon;

        [Token(Token = "0x4001236")]
        [FieldOffset(Offset = "0x18")]
        public BotReload _003C_003E4__this;

        [Token(Token = "0x60016D5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass37_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D5 token=0x60016D5 RVA=0x6C2000");
        }

        [Token(Token = "0x60016D6")]
        [Address(RVA = "0x76C310", Offset = "0x76AD10", VA = "0x18076C310")]
        internal GridItemAddress _003CReloadMagazine_003Eb__0(Grid grid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D6 token=0x60016D6 RVA=0x76C310");
        }

        [Token(Token = "0x60016D7")]
        [Address(RVA = "0xC283D0", Offset = "0xC26DD0", VA = "0x180C283D0")]
        internal void _003CReloadMagazine_003Eb__2(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D7 token=0x60016D7 RVA=0xC283D0");
        }
    }

    [Token(Token = "0x2000375")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass38_0
    {
        [Token(Token = "0x4001237")]
        [FieldOffset(Offset = "0x10")]
        public BotReload _003C_003E4__this;

        [Token(Token = "0x4001238")]
        [FieldOffset(Offset = "0x18")]
        public int stockCount;

        [Token(Token = "0x4001239")]
        [FieldOffset(Offset = "0x20")]
        public MongoID ammoToAdd;

        [Token(Token = "0x60016D8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass38_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D8 token=0x60016D8 RVA=0x6C2000");
        }

        [Token(Token = "0x60016D9")]
        [Address(RVA = "0xC285D0", Offset = "0xC26FD0", VA = "0x180C285D0")]
        internal void _003CReloadAmmo_003Eb__0(IResult s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D9 token=0x60016D9 RVA=0xC285D0");
        }

        [Token(Token = "0x60016DA")]
        [Address(RVA = "0xC28870", Offset = "0xC27270", VA = "0x180C28870")]
        internal void _003CReloadAmmo_003Eb__1(IResult s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016DA token=0x60016DA RVA=0xC28870");
        }

        [Token(Token = "0x60016DB")]
        [Address(RVA = "0xC28B10", Offset = "0xC27510", VA = "0x180C28B10")]
        internal void _003CReloadAmmo_003Eb__2(IResult s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016DB token=0x60016DB RVA=0xC28B10");
        }
    }

    [Token(Token = "0x2000376")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass44_0
    {
        [Token(Token = "0x400123A")]
        [FieldOffset(Offset = "0x10")]
        public string templateId;

        [Token(Token = "0x400123B")]
        [FieldOffset(Offset = "0x18")]
        public Func<Item, bool> _003C_003E9__2;

        [Token(Token = "0x60016DC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass44_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016DC token=0x60016DC RVA=0x6C2000");
        }

        [Token(Token = "0x60016DD")]
        [Address(RVA = "0xC28DB0", Offset = "0xC277B0", VA = "0x180C28DB0")]
        internal bool _003CAddAmmoToPockets_003Eb__0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016DD token=0x60016DD RVA=0xC28DB0");
        }

        [Token(Token = "0x60016DE")]
        [Address(RVA = "0xC28ED0", Offset = "0xC278D0", VA = "0x180C28ED0")]
        internal bool _003CAddAmmoToPockets_003Eb__1(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016DE token=0x60016DE RVA=0xC28ED0");
        }

        [Token(Token = "0x60016DF")]
        [Address(RVA = "0xC29020", Offset = "0xC27A20", VA = "0x180C29020")]
        internal bool _003CAddAmmoToPockets_003Eb__2(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016DF token=0x60016DF RVA=0xC29020");
        }
    }

    [Token(Token = "0x2000377")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass45_0
    {
        [Token(Token = "0x400123C")]
        [FieldOffset(Offset = "0x10")]
        public Slot magazineSlot;

        [Token(Token = "0x60016E0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass45_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016E0 token=0x60016E0 RVA=0x6C2000");
        }

        [Token(Token = "0x60016E1")]
        [Address(RVA = "0xC29140", Offset = "0xC27B40", VA = "0x180C29140")]
        internal bool _003CAddAmmoToMagazines_003Eb__0(Magazine mag)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016E1 token=0x60016E1 RVA=0xC29140");
        }
    }

    [Token(Token = "0x2000378")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass46_0
    {
        [Token(Token = "0x400123D")]
        [FieldOffset(Offset = "0x10")]
        public Magazine foundMag;

        [Token(Token = "0x60016E2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass46_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016E2 token=0x60016E2 RVA=0x6C2000");
        }

        [Token(Token = "0x60016E3")]
        [Address(RVA = "0xC291A0", Offset = "0xC27BA0", VA = "0x180C291A0")]
        internal void _003CAddAmmoToMag_003Eg__NetworkTransactionCallback_007C0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016E3 token=0x60016E3 RVA=0xC291A0");
        }
    }

    [Token(Token = "0x4001220")]
    protected const int AMMO_RELOAD_MAX_TIME = 40;

    [Token(Token = "0x4001221")]
    protected const int MAG_RELOAD_MAX_TIME = 16;

    [Token(Token = "0x4001222")]
    protected const float PAUSE_BETWEEN_TRY_TO_RELOAD = 0.5f;

    [Token(Token = "0x4001223")]
    [FieldOffset(Offset = "0x0")]
    protected static readonly EquipmentSlot[] _availableEquipmentSlots;

    [Token(Token = "0x4001224")]
    [FieldOffset(Offset = "0x8")]
    protected static readonly List<Magazine> _preallocatedMagazineList;

    [Token(Token = "0x4001225")]
    [FieldOffset(Offset = "0x10")]
    protected static readonly List<Ammo> _preallocatedAmmoList;

    [Token(Token = "0x4001226")]
    [FieldOffset(Offset = "0x18")]
    protected readonly Player _player;

    [Token(Token = "0x4001227")]
    [FieldOffset(Offset = "0x20")]
    protected float _reloadStartTime;

    [Token(Token = "0x4001228")]
    [FieldOffset(Offset = "0x24")]
    protected bool _reloading;

    [Token(Token = "0x4001229")]
    [FieldOffset(Offset = "0x28")]
    protected float _nextReloadTime;

    [Token(Token = "0x400122A")]
    [FieldOffset(Offset = "0x2C")]
    protected bool _reloadFailDebug;

    [Token(Token = "0x400122B")]
    [FieldOffset(Offset = "0x30")]
    protected EReloadType _reloadType;

    [Token(Token = "0x400122C")]
    [FieldOffset(Offset = "0x34")]
    protected float _nextCanExtraLoadAmmo;

    [Token(Token = "0x400122D")]
    [FieldOffset(Offset = "0x38")]
    protected float _nextPossibleTryStopReload;

    [Token(Token = "0x400122E")]
    [FieldOffset(Offset = "0x40")]
    protected Weapon _weapon;

    [Token(Token = "0x400122F")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool NoAmmoForReloadCached__BackingField;

    [Token(Token = "0x17000508")]
    protected IFirearmHandsController ShootController
    {
        [Token(Token = "0x60016B3")]
        [Address(RVA = "0xC22EB0", Offset = "0xC218B0", VA = "0x180C22EB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016B3 token=0x60016B3 RVA=0xC22EB0"); }
    }

    [Token(Token = "0x17000509")]
    public bool NoAmmoForReloadCached
    {
        [Token(Token = "0x60016B4")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060016B4 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NoAmmoForReloadCached__BackingField;
        }
        [Token(Token = "0x60016B5")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x060016B5 nativeRVA=0x751BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.NoAmmoForReloadCached__BackingField = value;
        }
    }

    [Token(Token = "0x1700050A")]
    public int MaxBulletCount
    {
        [Token(Token = "0x60016B6")]
        [Address(RVA = "0xC22EE0", Offset = "0xC218E0", VA = "0x180C22EE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016B6 token=0x60016B6 RVA=0xC22EE0"); }
    }

    [Token(Token = "0x1700050B")]
    public int BulletCount
    {
        [Token(Token = "0x60016B7")]
        [Address(RVA = "0xC22FC0", Offset = "0xC219C0", VA = "0x180C22FC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016B7 token=0x60016B7 RVA=0xC22FC0"); }
    }

    [Token(Token = "0x1700050C")]
    public bool Reloading
    {
        [Token(Token = "0x60016B8")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560")]
        get
        {
            // Reimplemented token=0x060016B8 nativeRVA=0x6C3560.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._reloading;
        }
        [Token(Token = "0x60016B9")]
        [Address(RVA = "0xC23110", Offset = "0xC21B10", VA = "0x180C23110")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016B9 token=0x60016B9 RVA=0xC23110"); }
    }

    [Token(Token = "0x60016BA")]
    [Address(RVA = "0xC23190", Offset = "0xC21B90", VA = "0x180C23190")]
    protected BotReload(BotOwner owner, Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016BA token=0x60016BA RVA=0xC23190");
    }

    [Token(Token = "0x60016BB")]
    [Address(RVA = "0xC23430", Offset = "0xC21E30", VA = "0x180C23430")]
    public static BotReload Create(BotOwner owner, Weapon weapon, EquipmentSlot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016BB token=0x60016BB RVA=0xC23430");
    }

    [Token(Token = "0x60016BC")]
    [Address(RVA = "0xC23860", Offset = "0xC22260", VA = "0x180C23860", Slot = "4")]
    public virtual bool FightShallReload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016BC token=0x60016BC RVA=0xC23860");
    }

    [Token(Token = "0x60016BD")]
    [Address(RVA = "0xC23C20", Offset = "0xC22620", VA = "0x180C23C20")]
    public void CheckReloadLongTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016BD token=0x60016BD RVA=0xC23C20");
    }

    [Token(Token = "0x60016BE")]
    [Address(RVA = "0xC24160", Offset = "0xC22B60", VA = "0x180C24160")]
    public bool CanReload(bool withCheckByPeriod)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016BE token=0x60016BE RVA=0xC24160");
    }

    [Token(Token = "0x60016BF")]
    public abstract bool CanReload(bool withCheckByPeriod, out Magazine foundMag, out List<Ammo> ammoForInternalReload);

    [Token(Token = "0x60016C0")]
    [Address(RVA = "0xC241A0", Offset = "0xC22BA0", VA = "0x180C241A0")]
    protected bool CanReloadPreCheck(bool withCheckByPeriod, out Magazine currentMagazine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016C0 token=0x60016C0 RVA=0xC241A0");
    }

    [Token(Token = "0x60016C1")]
    [Address(RVA = "0xC24BC0", Offset = "0xC235C0", VA = "0x180C24BC0", Slot = "6")]
    public virtual void Reload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016C1 token=0x60016C1 RVA=0xC24BC0");
    }

    [Token(Token = "0x60016C2")]
    [Address(RVA = "0xC25010", Offset = "0xC23A10", VA = "0x180C25010", Slot = "7")]
    protected virtual void ReloadMagazine(Magazine foundMag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016C2 token=0x60016C2 RVA=0xC25010");
    }

    [Token(Token = "0x60016C3")]
    [Address(RVA = "0xC255D0", Offset = "0xC23FD0", VA = "0x180C255D0", Slot = "8")]
    protected virtual void ReloadAmmo(List<Ammo> foundAmmo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016C3 token=0x60016C3 RVA=0xC255D0");
    }

    [Token(Token = "0x60016C4")]
    [Address(RVA = "0xC25E20", Offset = "0xC24820", VA = "0x180C25E20")]
    public void TryStopReload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016C4 token=0x60016C4 RVA=0xC25E20");
    }

    [Token(Token = "0x60016C5")]
    [Address(RVA = "0xC25EF0", Offset = "0xC248F0", VA = "0x180C25EF0")]
    public bool TryReload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016C5 token=0x60016C5 RVA=0xC25EF0");
    }

    [Token(Token = "0x60016C6")]
    [Address(RVA = "0xC25FB0", Offset = "0xC249B0", VA = "0x180C25FB0")]
    private bool AcceptableMagInventorySearchDelegate(Ammo ammo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016C6 token=0x60016C6 RVA=0xC25FB0");
    }

    [Token(Token = "0x60016C7")]
    [Address(RVA = "0xC260E0", Offset = "0xC24AE0", VA = "0x180C260E0")]
    protected void TryUploadMagazine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016C7 token=0x60016C7 RVA=0xC260E0");
    }

    [Token(Token = "0x60016C8")]
    [Address(RVA = "0xC261A0", Offset = "0xC24BA0", VA = "0x180C261A0")]
    protected Magazine GetMagazineForReload(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016C8 token=0x60016C8 RVA=0xC261A0");
    }

    [Token(Token = "0x60016C9")]
    [Address(RVA = "0xC265C0", Offset = "0xC24FC0", VA = "0x180C265C0", Slot = "9")]
    protected virtual void AddAmmoToPockets(string templateId, int targetCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016C9 token=0x60016C9 RVA=0xC265C0");
    }

    [Token(Token = "0x60016CA")]
    [Address(RVA = "0xC26D40", Offset = "0xC25740", VA = "0x180C26D40")]
    private void AddAmmoToMagazines()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016CA token=0x60016CA RVA=0xC26D40");
    }

    [Token(Token = "0x60016CB")]
    [Address(RVA = "0xC275D0", Offset = "0xC25FD0", VA = "0x180C275D0")]
    private void AddAmmoToMag(Weapon weapon, Magazine foundMag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016CB token=0x60016CB RVA=0xC275D0");
    }

    [Token(Token = "0x60016CC")]
    [Address(RVA = "0xC27B10", Offset = "0xC26510", VA = "0x180C27B10")]
    private Ammo FindAmmoToReloadMag(Weapon weapon, Magazine foundMag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016CC token=0x60016CC RVA=0xC27B10");
    }

    [Token(Token = "0x60016CD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public virtual void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016CD token=0x60016CD RVA=0x6C2000");
    }

    [Token(Token = "0x60016CE")]
    [Address(RVA = "0xC27EC0", Offset = "0xC268C0", VA = "0x180C27EC0")]
    public void TryFillMagazines()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016CE token=0x60016CE RVA=0xC27EC0");
    }

    [Token(Token = "0x60016CF")]
    [Address(RVA = "0xC27ED0", Offset = "0xC268D0", VA = "0x180C27ED0")]
    private void OnUnderbarrelLauncherReloadStatusChanged(bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016CF token=0x60016CF RVA=0xC27ED0");
    }

    [Token(Token = "0x60016D0")]
    [Address(RVA = "0xC27EE0", Offset = "0xC268E0", VA = "0x180C27EE0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D0 token=0x60016D0 RVA=0xC27EE0");
    }

    [Token(Token = "0x60016D1")]
    [Address(RVA = "0xC28080", Offset = "0xC26A80", VA = "0x180C28080")]
    static BotReload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D1 token=0x60016D1 RVA=0xC28080");
    }
}

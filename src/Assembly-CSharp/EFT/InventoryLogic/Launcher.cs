// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002ECB")]
public class Launcher : GearMod, IWeapon
{
    [Serializable]
    [Token(Token = "0x2002ECC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F87C")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F87D")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Slot, Item> _003C_003E9__42_0;

        [Token(Token = "0x400F87E")]
        [FieldOffset(Offset = "0x10")]
        public static Func<Mod, float> _003C_003E9__44_0;

        [Token(Token = "0x400F87F")]
        [FieldOffset(Offset = "0x18")]
        public static Func<Mod, int> _003C_003E9__68_0;

        [Token(Token = "0x400F880")]
        [FieldOffset(Offset = "0x20")]
        public static Func<Mod, float> _003C_003E9__78_0;

        [Token(Token = "0x6011FB8")]
        [Address(RVA = "0x10DFCE0", Offset = "0x10DE6E0", VA = "0x1810DFCE0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FB8 token=0x6011FB8 RVA=0x10DFCE0");
        }

        [Token(Token = "0x6011FB9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FB9 token=0x6011FB9 RVA=0x6C2000");
        }

        [Token(Token = "0x6011FBA")]
        [Address(RVA = "0x7BF060", Offset = "0x7BDA60", VA = "0x1807BF060")]
        internal Item _003Cget_Mods_003Eb__42_0(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FBA token=0x6011FBA RVA=0x7BF060");
        }

        [Token(Token = "0x6011FBB")]
        [Address(RVA = "0x10DFD80", Offset = "0x10DE780", VA = "0x1810DFD80")]
        internal float _003Cget_VelocityDelta_003Eb__44_0(Mod mod)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FBB token=0x6011FBB RVA=0x10DFD80");
        }

        [Token(Token = "0x6011FBC")]
        [Address(RVA = "0x10DFDE0", Offset = "0x10DE7E0", VA = "0x1810DFDE0")]
        internal int _003Cget_CenterOfImpactDelta_003Eb__68_0(Mod mod)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FBC token=0x6011FBC RVA=0x10DFDE0");
        }

        [Token(Token = "0x6011FBD")]
        [Address(RVA = "0x10DFE40", Offset = "0x10DE840", VA = "0x1810DFE40")]
        internal float _003Cget_RecoilDelta_003Eb__78_0(Mod mod)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FBD token=0x6011FBD RVA=0x10DFE40");
        }
    }

    [Token(Token = "0x2002ECD")]
    [CompilerGenerated]
    private sealed class _003Cget_Containers_003Ed__58
        : IEnumerable<IContainer>,
            IEnumerable,
            IEnumerator<IContainer>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400F881")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F882")]
        [FieldOffset(Offset = "0x18")]
        private IContainer _003C_003E2__current;

        [Token(Token = "0x400F883")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400F884")]
        [FieldOffset(Offset = "0x28")]
        public Launcher _003C_003E4__this;

        [Token(Token = "0x400F885")]
        [FieldOffset(Offset = "0x30")]
        private IEnumerator<IContainer> _003C_003E7__wrap1;

        [Token(Token = "0x400F886")]
        [FieldOffset(Offset = "0x38")]
        private Slot[] _003C_003E7__wrap2;

        [Token(Token = "0x400F887")]
        [FieldOffset(Offset = "0x40")]
        private int _003C_003E7__wrap3;

        [Token(Token = "0x17002D66")]
        private IContainer System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EIContainer_003E_002ECurrent
        {
            [Token(Token = "0x6011FC2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FC2 token=0x6011FC2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002D67")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6011FC4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FC4 token=0x6011FC4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6011FBE")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_Containers_003Ed__58(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FBE token=0x6011FBE RVA=0x76B320");
        }

        [Token(Token = "0x6011FBF")]
        [Address(RVA = "0x10DFEA0", Offset = "0x10DE8A0", VA = "0x1810DFEA0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FBF token=0x6011FBF RVA=0x10DFEA0");
        }

        [Token(Token = "0x6011FC0")]
        [Address(RVA = "0x10DFF70", Offset = "0x10DE970", VA = "0x1810DFF70", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FC0 token=0x6011FC0 RVA=0x10DFF70");
        }

        [Token(Token = "0x6011FC1")]
        [Address(RVA = "0x10E0410", Offset = "0x10DEE10", VA = "0x1810E0410")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FC1 token=0x6011FC1 RVA=0x10E0410");
        }

        [Token(Token = "0x6011FC3")]
        [Address(RVA = "0x10E0470", Offset = "0x10DEE70", VA = "0x1810E0470", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FC3 token=0x6011FC3 RVA=0x10E0470");
        }

        [Token(Token = "0x6011FC5")]
        [Address(RVA = "0x10E04B0", Offset = "0x10DEEB0", VA = "0x1810E04B0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<IContainer> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EIContainer_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FC5 token=0x6011FC5 RVA=0x10E04B0");
        }

        [Token(Token = "0x6011FC6")]
        [Address(RVA = "0x10E04B0", Offset = "0x10DEEB0", VA = "0x1810E04B0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FC6 token=0x6011FC6 RVA=0x10E04B0");
        }
    }

    [Token(Token = "0x400F86D")]
    private const float DEFAULT_DURABILITY = 100f;

    [Token(Token = "0x400F86E")]
    private const float COI = 0.001f;

    [Token(Token = "0x400F86F")]
    [FieldOffset(Offset = "0x90")]
    public new int[] SightingRange;

    [Token(Token = "0x400F870")]
    [FieldOffset(Offset = "0x98")]
    private int _rangeIndex;

    [Token(Token = "0x400F871")]
    [FieldOffset(Offset = "0x9C")]
    private int _rangeValue;

    [Token(Token = "0x400F872")]
    [FieldOffset(Offset = "0xA0")]
    public AmmoTemplate[] _shellsInChambers;

    [Token(Token = "0x400F873")]
    [FieldOffset(Offset = "0xA8")]
    public int SelectedSight;

    [Token(Token = "0x400F874")]
    [FieldOffset(Offset = "0xAC")]
    public int SightModesCount;

    [Token(Token = "0x400F875")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Slot[] Chambers__BackingField;

    [Token(Token = "0x400F876")]
    [FieldOffset(Offset = "0xB8")]
    public LauncherTemplate LauncherTemplate;

    [Token(Token = "0x400F877")]
    [FieldOffset(Offset = "0xC0")]
    public bool UseAmmoWithoutShell;

    [Token(Token = "0x400F878")]
    [FieldOffset(Offset = "0xC4")]
    public int LastRangeValue;

    [Token(Token = "0x400F879")]
    public const int RANGE_UP_SPEED = 400;

    [Token(Token = "0x400F87A")]
    private const int DEFAULT_RANGE_VALUE = 100;

    [Token(Token = "0x400F87B")]
    [FieldOffset(Offset = "0xC8")]
    public Weapon.MalfunctionState LauncherMalfState;

    [Token(Token = "0x17002D4D")]
    public Slot[] Chambers
    {
        [Token(Token = "0x6011F8E")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0", Slot = "53")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011F8E nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Chambers__BackingField;
        }
        [Token(Token = "0x6011F8F")]
        [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F8F token=0x6011F8F RVA=0x722BD0"); }
    }

    [Token(Token = "0x17002D4E")]
    public WeaponTemplate WeaponTemplate
    {
        [Token(Token = "0x6011F90")]
        [Address(RVA = "0x10DE330", Offset = "0x10DCD30", VA = "0x1810DE330", Slot = "52")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F90 token=0x6011F90 RVA=0x10DE330"); }
    }

    [Token(Token = "0x17002D4F")]
    public bool IsUnderbarrelWeapon
    {
        [Token(Token = "0x6011F91")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "47")]
        get
        {
            // Reimplemented token=0x06011F91 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17002D50")]
    protected override float Weight
    {
        [Token(Token = "0x6011F92")]
        [Address(RVA = "0x10DE360", Offset = "0x10DCD60", VA = "0x1810DE360", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F92 token=0x6011F92 RVA=0x10DE360"); }
    }

    [Token(Token = "0x17002D51")]
    public float RecoilForceBack
    {
        [Token(Token = "0x6011F93")]
        [Address(RVA = "0x10DE390", Offset = "0x10DCD90", VA = "0x1810DE390", Slot = "44")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F93 token=0x6011F93 RVA=0x10DE390"); }
    }

    [Token(Token = "0x17002D52")]
    public float RecoilBase
    {
        [Token(Token = "0x6011F94")]
        [Address(RVA = "0x10DE3C0", Offset = "0x10DCDC0", VA = "0x1810DE3C0", Slot = "45")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F94 token=0x6011F94 RVA=0x10DE3C0"); }
    }

    [Token(Token = "0x17002D53")]
    public Weapon.MalfunctionState MalfState
    {
        [Token(Token = "0x6011F95")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10", Slot = "49")]
        get
        {
            // Reimplemented token=0x06011F95 nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LauncherMalfState;
        }
    }

    [Token(Token = "0x17002D54")]
    public Item Item
    {
        [Token(Token = "0x6011F96")]
        [Address(RVA = "0xCE87D0", Offset = "0xCE71D0", VA = "0x180CE87D0", Slot = "51")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F96 token=0x6011F96 RVA=0xCE87D0"); }
    }

    [Token(Token = "0x17002D55")]
    public int RangeIndex
    {
        [Token(Token = "0x6011F97")]
        [Address(RVA = "0xA3E400", Offset = "0xA3CE00", VA = "0x180A3E400")]
        get
        {
            // Reimplemented token=0x06011F97 nativeRVA=0xA3E400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rangeIndex;
        }
        [Token(Token = "0x6011F98")]
        [Address(RVA = "0x10DE430", Offset = "0x10DCE30", VA = "0x1810DE430")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F98 token=0x6011F98 RVA=0x10DE430"); }
    }

    [Token(Token = "0x17002D56")]
    public int RangeValue
    {
        [Token(Token = "0x6011F99")]
        [Address(RVA = "0x906230", Offset = "0x904C30", VA = "0x180906230")]
        get
        {
            // Reimplemented token=0x06011F99 nativeRVA=0x906230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rangeValue;
        }
    }

    [Token(Token = "0x17002D57")]
    public float CenterOfImpact
    {
        [Token(Token = "0x6011F9A")]
        [Address(RVA = "0x10DE470", Offset = "0x10DCE70", VA = "0x1810DE470")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F9A token=0x6011F9A RVA=0x10DE470"); }
    }

    [Token(Token = "0x17002D58")]
    public Slot Chamber
    {
        [Token(Token = "0x6011F9B")]
        [Address(RVA = "0x10DE4A0", Offset = "0x10DCEA0", VA = "0x1810DE4A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F9B token=0x6011F9B RVA=0x10DE4A0"); }
    }

    [Token(Token = "0x17002D59")]
    public Mod[] Mods
    {
        [Token(Token = "0x6011F9C")]
        [Address(RVA = "0x10DE4D0", Offset = "0x10DCED0", VA = "0x1810DE4D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F9C token=0x6011F9C RVA=0x10DE4D0"); }
    }

    [Token(Token = "0x17002D5A")]
    public float VelocityDelta
    {
        [Token(Token = "0x6011F9D")]
        [Address(RVA = "0x10DE700", Offset = "0x10DD100", VA = "0x1810DE700")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F9D token=0x6011F9D RVA=0x10DE700"); }
    }

    [Token(Token = "0x17002D5B")]
    public float SpeedFactor
    {
        [Token(Token = "0x6011F9E")]
        [Address(RVA = "0x10DE8E0", Offset = "0x10DD2E0", VA = "0x1810DE8E0", Slot = "46")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F9E token=0x6011F9E RVA=0x10DE8E0"); }
    }

    [Token(Token = "0x17002D5C")]
    public AmmoTemplate[] ShellsInChambers
    {
        [Token(Token = "0x6011F9F")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        get
        {
            // Reimplemented token=0x06011F9F nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._shellsInChambers;
        }
        [Token(Token = "0x6011FA0")]
        [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FA0 token=0x6011FA0 RVA=0x722B00"); }
    }

    [Token(Token = "0x17002D5D")]
    public int ShellsInLauncherCount
    {
        [Token(Token = "0x6011FA1")]
        [Address(RVA = "0x10DE900", Offset = "0x10DD300", VA = "0x1810DE900")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FA1 token=0x6011FA1 RVA=0x10DE900"); }
    }

    [Token(Token = "0x17002D5E")]
    public int ChamberAmmoCount
    {
        [Token(Token = "0x6011FA3")]
        [Address(RVA = "0x10DE970", Offset = "0x10DD370", VA = "0x1810DE970")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FA3 token=0x6011FA3 RVA=0x10DE970"); }
    }

    [Token(Token = "0x17002D5F")]
    public override IEnumerable<Slot> AllSlots
    {
        [Token(Token = "0x6011FA4")]
        [Address(RVA = "0x10DEA90", Offset = "0x10DD490", VA = "0x1810DEA90", Slot = "34")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FA4 token=0x6011FA4 RVA=0x10DEA90"); }
    }

    [Token(Token = "0x17002D60")]
    public override IEnumerable<IContainer> Containers
    {
        [Token(Token = "0x6011FA5")]
        [Address(RVA = "0x10DEB80", Offset = "0x10DD580", VA = "0x1810DEB80", Slot = "29")]
        [IteratorStateMachine(typeof(_003Cget_Containers_003Ed__58))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FA5 token=0x6011FA5 RVA=0x10DEB80"); }
    }

    [Token(Token = "0x17002D61")]
    public float CenterOfImpactDelta
    {
        [Token(Token = "0x6011FAE")]
        [Address(RVA = "0x10DF410", Offset = "0x10DDE10", VA = "0x1810DF410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FAE token=0x6011FAE RVA=0x10DF410"); }
    }

    [Token(Token = "0x17002D62")]
    public float ShotgunDispersionBase
    {
        [Token(Token = "0x6011FAF")]
        [Address(RVA = "0x10DF5C0", Offset = "0x10DDFC0", VA = "0x1810DF5C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FAF token=0x6011FAF RVA=0x10DF5C0"); }
    }

    [Token(Token = "0x17002D63")]
    public float TotalShotgunDispersion
    {
        [Token(Token = "0x6011FB0")]
        [Address(RVA = "0x10DF680", Offset = "0x10DE080", VA = "0x1810DF680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FB0 token=0x6011FB0 RVA=0x10DF680"); }
    }

    [Token(Token = "0x17002D64")]
    private float DeviationMax
    {
        [Token(Token = "0x6011FB3")]
        [Address(RVA = "0x10DF950", Offset = "0x10DE350", VA = "0x1810DF950")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FB3 token=0x6011FB3 RVA=0x10DF950"); }
    }

    [Token(Token = "0x17002D65")]
    public float RecoilDelta
    {
        [Token(Token = "0x6011FB4")]
        [Address(RVA = "0x10DFA30", Offset = "0x10DE430", VA = "0x1810DFA30", Slot = "48")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FB4 token=0x6011FB4 RVA=0x10DFA30"); }
    }

    [Token(Token = "0x6011FA2")]
    [Address(RVA = "0x10DE960", Offset = "0x10DD360", VA = "0x1810DE960", Slot = "50")]
    public int GetCurrentMagazineCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FA2 token=0x6011FA2 RVA=0x10DE960");
    }

    [Token(Token = "0x6011FA6")]
    [Address(RVA = "0x10DEC30", Offset = "0x10DD630", VA = "0x1810DEC30")]
    public Launcher(string id, LauncherTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FA6 token=0x6011FA6 RVA=0x10DEC30");
    }

    [Token(Token = "0x6011FA7")]
    [Address(RVA = "0x10DEFE0", Offset = "0x10DD9E0", VA = "0x1810DEFE0", Slot = "31")]
    public override bool TryFindItem(string itemId, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FA7 token=0x6011FA7 RVA=0x10DEFE0");
    }

    [Token(Token = "0x6011FA8")]
    [Address(RVA = "0x10DF0B0", Offset = "0x10DDAB0", VA = "0x1810DF0B0", Slot = "30")]
    public override IContainer GetContainer(string containerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FA8 token=0x6011FA8 RVA=0x10DF0B0");
    }

    [Token(Token = "0x6011FA9")]
    [Address(RVA = "0x10DF1C0", Offset = "0x10DDBC0", VA = "0x1810DF1C0")]
    public void NextMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FA9 token=0x6011FA9 RVA=0x10DF1C0");
    }

    [Token(Token = "0x6011FAA")]
    [Address(RVA = "0x10DF1E0", Offset = "0x10DDBE0", VA = "0x1810DF1E0")]
    public void SightingRangeUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FAA token=0x6011FAA RVA=0x10DF1E0");
    }

    [Token(Token = "0x6011FAB")]
    [Address(RVA = "0x10DF240", Offset = "0x10DDC40", VA = "0x1810DF240")]
    public void SightingRangeDown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FAB token=0x6011FAB RVA=0x10DF240");
    }

    [Token(Token = "0x6011FAC")]
    [Address(RVA = "0x10DE430", Offset = "0x10DCE30", VA = "0x1810DE430")]
    public void ForceSetSightRangeIndex(int rangeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FAC token=0x6011FAC RVA=0x10DE430");
    }

    [Token(Token = "0x6011FAD")]
    [Address(RVA = "0x10DF290", Offset = "0x10DDC90", VA = "0x1810DF290")]
    public float GetCenterOfImpact(bool includeAmmo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FAD token=0x6011FAD RVA=0x10DF290");
    }

    [Token(Token = "0x6011FB1")]
    [Address(RVA = "0x10DF760", Offset = "0x10DE160", VA = "0x1810DF760")]
    public float GetBarrelDeviation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FB1 token=0x6011FB1 RVA=0x10DF760");
    }

    [Token(Token = "0x6011FB2")]
    [Address(RVA = "0x10DF770", Offset = "0x10DE170", VA = "0x1810DF770")]
    private float GetBarrelDeviation(float durability)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FB2 token=0x6011FB2 RVA=0x10DF770");
    }

    [Token(Token = "0x6011FB5")]
    [Address(RVA = "0x10DFBD0", Offset = "0x10DE5D0", VA = "0x1810DFBD0")]
    public void ResetRangeValueToDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FB5 token=0x6011FB5 RVA=0x10DFBD0");
    }

    [Token(Token = "0x6011FB6")]
    [Address(RVA = "0x10DFBF0", Offset = "0x10DE5F0", VA = "0x1810DFBF0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private IEnumerable<IContainer> _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FB6 token=0x6011FB6 RVA=0x10DFBF0");
    }

    [Token(Token = "0x6011FB7")]
    [Address(RVA = "0x10DFC00", Offset = "0x10DE600", VA = "0x1810DFC00")]
    [CompilerGenerated]
    private Slot _003C_002Ector_003Eb__59_0(Slot x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FB7 token=0x6011FB7 RVA=0x10DFC00");
    }
}

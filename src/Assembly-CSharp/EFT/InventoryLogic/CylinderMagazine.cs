// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x200300F")]
public class CylinderMagazine : Magazine
{
    [Serializable]
    [Token(Token = "0x2003010")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400FC60")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400FC61")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Slot, bool> _003C_003E9__7_0;

        [Token(Token = "0x6012584")]
        [Address(RVA = "0x1121260", Offset = "0x111FC60", VA = "0x181121260")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012584 token=0x6012584 RVA=0x1121260");
        }

        [Token(Token = "0x6012585")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012585 token=0x6012585 RVA=0x6C2000");
        }

        [Token(Token = "0x6012586")]
        [Address(RVA = "0x1121300", Offset = "0x111FD00", VA = "0x181121300")]
        internal bool _003C_002Ector_003Eb__7_0(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012586 token=0x6012586 RVA=0x1121300");
        }
    }

    [Token(Token = "0x2003011")]
    [CompilerGenerated]
    private sealed class _003Cget_Containers_003Ed__14
        : IEnumerable<IContainer>,
            IEnumerable,
            IEnumerator<IContainer>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400FC62")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FC63")]
        [FieldOffset(Offset = "0x18")]
        private IContainer _003C_003E2__current;

        [Token(Token = "0x400FC64")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FC65")]
        [FieldOffset(Offset = "0x28")]
        public CylinderMagazine _003C_003E4__this;

        [Token(Token = "0x400FC66")]
        [FieldOffset(Offset = "0x30")]
        private IEnumerator<IContainer> _003C_003E7__wrap1;

        [Token(Token = "0x400FC67")]
        [FieldOffset(Offset = "0x38")]
        private Slot[] _003C_003E7__wrap2;

        [Token(Token = "0x400FC68")]
        [FieldOffset(Offset = "0x40")]
        private int _003C_003E7__wrap3;

        [Token(Token = "0x17002F26")]
        private IContainer System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EIContainer_003E_002ECurrent
        {
            [Token(Token = "0x601258B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601258B token=0x601258B RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F27")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601258D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601258D token=0x601258D RVA=0x765DD0"); }
        }

        [Token(Token = "0x6012587")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_Containers_003Ed__14(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012587 token=0x6012587 RVA=0x76B320");
        }

        [Token(Token = "0x6012588")]
        [Address(RVA = "0x1121360", Offset = "0x111FD60", VA = "0x181121360", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012588 token=0x6012588 RVA=0x1121360");
        }

        [Token(Token = "0x6012589")]
        [Address(RVA = "0x1121430", Offset = "0x111FE30", VA = "0x181121430", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012589 token=0x6012589 RVA=0x1121430");
        }

        [Token(Token = "0x601258A")]
        [Address(RVA = "0x1121960", Offset = "0x1120360", VA = "0x181121960")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601258A token=0x601258A RVA=0x1121960");
        }

        [Token(Token = "0x601258C")]
        [Address(RVA = "0x11219C0", Offset = "0x11203C0", VA = "0x1811219C0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601258C token=0x601258C RVA=0x11219C0");
        }

        [Token(Token = "0x601258E")]
        [Address(RVA = "0x1121A00", Offset = "0x1120400", VA = "0x181121A00", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<IContainer> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EIContainer_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601258E token=0x601258E RVA=0x1121A00");
        }

        [Token(Token = "0x601258F")]
        [Address(RVA = "0x1121A00", Offset = "0x1120400", VA = "0x181121A00", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601258F token=0x601258F RVA=0x1121A00");
        }
    }

    [Token(Token = "0x400FC5D")]
    [FieldOffset(Offset = "0xB0")]
    private bool _inDryFireRolling;

    [Token(Token = "0x400FC5E")]
    [FieldOffset(Offset = "0xB4")]
    protected int _currentCamoraIndex;

    [Token(Token = "0x400FC5F")]
    [FieldOffset(Offset = "0xB8")]
    protected Slot[] _camoras;

    [Token(Token = "0x17002F21")]
    public int CurrentCamoraIndex
    {
        [Token(Token = "0x6012566")]
        [Address(RVA = "0x729950", Offset = "0x728350", VA = "0x180729950")]
        get
        {
            // Reimplemented token=0x06012566 nativeRVA=0x729950.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentCamoraIndex;
        }
    }

    [Token(Token = "0x17002F22")]
    public Slot[] Camoras
    {
        [Token(Token = "0x6012567")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        get
        {
            // Reimplemented token=0x06012567 nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._camoras;
        }
    }

    [Token(Token = "0x17002F23")]
    public override int Count
    {
        [Token(Token = "0x6012569")]
        [Address(RVA = "0x111F640", Offset = "0x111E040", VA = "0x18111F640", Slot = "49")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012569 token=0x6012569 RVA=0x111F640"); }
    }

    [Token(Token = "0x17002F24")]
    public override int MaxCount
    {
        [Token(Token = "0x601256A")]
        [Address(RVA = "0x111F790", Offset = "0x111E190", VA = "0x18111F790", Slot = "48")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601256A token=0x601256A RVA=0x111F790"); }
    }

    [Token(Token = "0x17002F25")]
    public override IEnumerable<IContainer> Containers
    {
        [Token(Token = "0x601256C")]
        [Address(RVA = "0x111F850", Offset = "0x111E250", VA = "0x18111F850", Slot = "29")]
        [IteratorStateMachine(typeof(_003Cget_Containers_003Ed__14))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601256C token=0x601256C RVA=0x111F850"); }
    }

    [Token(Token = "0x6012568")]
    [Address(RVA = "0x111F390", Offset = "0x111DD90", VA = "0x18111F390")]
    public CylinderMagazine(string id, CylinderMagazineTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012568 token=0x6012568 RVA=0x111F390");
    }

    [Token(Token = "0x601256B")]
    [Address(RVA = "0x111F7B0", Offset = "0x111E1B0", VA = "0x18111F7B0", Slot = "50")]
    public override Item FirstRealAmmo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601256B token=0x601256B RVA=0x111F7B0");
    }

    [Token(Token = "0x601256D")]
    [Address(RVA = "0x111F900", Offset = "0x111E300", VA = "0x18111F900", Slot = "30")]
    public override IContainer GetContainer(string containerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601256D token=0x601256D RVA=0x111F900");
    }

    [Token(Token = "0x601256E")]
    [Address(RVA = "0x111FA60", Offset = "0x111E460", VA = "0x18111FA60", Slot = "31")]
    public override bool TryFindItem(string itemId, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601256E token=0x601256E RVA=0x111FA60");
    }

    [Token(Token = "0x601256F")]
    [Address(RVA = "0x111FB90", Offset = "0x111E590", VA = "0x18111FB90")]
    public Slot GetCamoraForFire(bool singleFireMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601256F token=0x601256F RVA=0x111FB90");
    }

    [Token(Token = "0x6012570")]
    [Address(RVA = "0x111FBF0", Offset = "0x111E5F0", VA = "0x18111FBF0", Slot = "37")]
    public override OperationResult Apply([NotNull] ItemController itemController, [NotNull] Item item, int count, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012570 token=0x6012570 RVA=0x111FBF0");
    }

    [Token(Token = "0x6012571")]
    [Address(RVA = "0x111FDC0", Offset = "0x111E7C0", VA = "0x18111FDC0", Slot = "52")]
    public override OperationResult ApplyWithoutRestrictions(
        [NotNull] ItemController itemController,
        [NotNull] Ammo ammo,
        int count,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012571 token=0x6012571 RVA=0x111FDC0");
    }

    [Token(Token = "0x6012572")]
    [Address(RVA = "0x1120350", Offset = "0x111ED50", VA = "0x181120350", Slot = "53")]
    public override bool CheckCompatibility(Ammo ammo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012572 token=0x6012572 RVA=0x1120350");
    }

    [Token(Token = "0x6012573")]
    [Address(RVA = "0x1120400", Offset = "0x111EE00", VA = "0x181120400")]
    public Ammo GetAmmoByCamoraIndex(int camoraIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012573 token=0x6012573 RVA=0x1120400");
    }

    [Token(Token = "0x6012574")]
    [Address(RVA = "0x11204C0", Offset = "0x111EEC0", VA = "0x1811204C0")]
    public Ammo GetFirstAmmo(bool singleFireMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012574 token=0x6012574 RVA=0x11204C0");
    }

    [Token(Token = "0x6012575")]
    [Address(RVA = "0x11205B0", Offset = "0x111EFB0", VA = "0x1811205B0")]
    public int GetCamoraFireOrLoadStartIndex(bool singleFireMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012575 token=0x6012575 RVA=0x11205B0");
    }

    [Token(Token = "0x6012576")]
    [Address(RVA = "0x11205D0", Offset = "0x111EFD0", VA = "0x1811205D0", Slot = "54")]
    protected virtual int CamoraIndexForDoubleActionFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012576 token=0x6012576 RVA=0x11205D0");
    }

    [Token(Token = "0x6012577")]
    [Address(RVA = "0x1120610", Offset = "0x111F010", VA = "0x181120610")]
    public List<int> GetCamorasIndexesList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012577 token=0x6012577 RVA=0x1120610");
    }

    [Token(Token = "0x6012578")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "55")]
    public virtual void ResetCamoraIndex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012578 token=0x6012578 RVA=0x6C2000");
    }

    [Token(Token = "0x6012579")]
    [Address(RVA = "0x1120720", Offset = "0x111F120", VA = "0x181120720", Slot = "56")]
    public virtual List<int> GetFreeCamorasIndexesFromCurrentActiveIndex(bool quickReload, bool singleAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012579 token=0x6012579 RVA=0x1120720");
    }

    [Token(Token = "0x601257A")]
    [Address(RVA = "0x1120A40", Offset = "0x111F440", VA = "0x181120A40")]
    public OperationResult<IItemOperationResult> RemoveAmmoInCamora(Item item, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601257A token=0x601257A RVA=0x1120A40");
    }

    [Token(Token = "0x601257B")]
    [Address(RVA = "0x729960", Offset = "0x728360", VA = "0x180729960")]
    public void SetCurrentCamoraIndex(int camoraIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601257B token=0x601257B RVA=0x729960");
    }

    [Token(Token = "0x601257C")]
    [Address(RVA = "0x1120D70", Offset = "0x111F770", VA = "0x181120D70", Slot = "57")]
    public virtual void SetNotEmptyCamoraAsActive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601257C token=0x601257C RVA=0x1120D70");
    }

    [Token(Token = "0x601257D")]
    [Address(RVA = "0x1120FA0", Offset = "0x111F9A0", VA = "0x181120FA0", Slot = "58")]
    public virtual void IncrementCamoraIndex(bool rollToZeroCamora = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601257D token=0x601257D RVA=0x1120FA0");
    }

    [Token(Token = "0x601257E")]
    [Address(RVA = "0x1120FE0", Offset = "0x111F9E0", VA = "0x181120FE0", Slot = "59")]
    public virtual void DryFireIncrementCamoraIndex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601257E token=0x601257E RVA=0x1120FE0");
    }

    [Token(Token = "0x601257F")]
    [Address(RVA = "0x1121000", Offset = "0x111FA00", VA = "0x181121000", Slot = "26")]
    public override bool Compare(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601257F token=0x601257F RVA=0x1121000");
    }

    [Token(Token = "0x6012580")]
    [Address(RVA = "0x111F640", Offset = "0x111E040", VA = "0x18111F640")]
    private int GetCurrentAmmoCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012580 token=0x6012580 RVA=0x111F640");
    }

    [Token(Token = "0x6012581")]
    [Address(RVA = "0x1121210", Offset = "0x111FC10", VA = "0x181121210")]
    public Slot GetActiveCamoraSlot(bool inRaid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012581 token=0x6012581 RVA=0x1121210");
    }

    [Token(Token = "0x6012582")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "60")]
    public virtual bool CanRollCylinderInsteadOfReload()
    {
        // Reimplemented token=0x06012582 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6012583")]
    [Address(RVA = "0x10E3360", Offset = "0x10E1D60", VA = "0x1810E3360")]
    [CompilerGenerated]
    [DebuggerHidden]
    private IEnumerable<IContainer> _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012583 token=0x6012583 RVA=0x10E3360");
    }
}

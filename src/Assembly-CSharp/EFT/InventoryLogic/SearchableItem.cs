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

[Token(Token = "0x2002F40")]
public class SearchableItem : CompoundItem, IItemInfoContainer
{
    [Serializable]
    [Token(Token = "0x2002F41")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F957")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F958")]
        [FieldOffset(Offset = "0x8")]
        public static Func<IContainer, bool> _003C_003E9__8_0;

        [Token(Token = "0x601217B")]
        [Address(RVA = "0x10EFE50", Offset = "0x10EE850", VA = "0x1810EFE50")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601217B token=0x601217B RVA=0x10EFE50");
        }

        [Token(Token = "0x601217C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601217C token=0x601217C RVA=0x6C2000");
        }

        [Token(Token = "0x601217D")]
        [Address(RVA = "0x10EFEF0", Offset = "0x10EE8F0", VA = "0x1810EFEF0")]
        internal bool _003CGetContainersHashSum_003Eb__8_0(IContainer container)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601217D token=0x601217D RVA=0x10EFEF0");
        }
    }

    [Token(Token = "0x2002F42")]
    [CompilerGenerated]
    private sealed class _003Cget_ItemInteractionButtons_003Ed__19
        : IEnumerable<EItemInfoButton>,
            IEnumerable,
            IEnumerator<EItemInfoButton>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400F959")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F95A")]
        [FieldOffset(Offset = "0x14")]
        private EItemInfoButton _003C_003E2__current;

        [Token(Token = "0x400F95B")]
        [FieldOffset(Offset = "0x18")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400F95C")]
        [FieldOffset(Offset = "0x20")]
        public SearchableItem _003C_003E4__this;

        [Token(Token = "0x400F95D")]
        [FieldOffset(Offset = "0x28")]
        private IEnumerator<EItemInfoButton> _003C_003E7__wrap1;

        [Token(Token = "0x17002DFF")]
        private EItemInfoButton System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002ECurrent
        {
            [Token(Token = "0x6012182")]
            [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012182 token=0x6012182 RVA=0x871A20"); }
        }

        [Token(Token = "0x17002E00")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012184")]
            [Address(RVA = "0x10F0350", Offset = "0x10EED50", VA = "0x1810F0350", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012184 token=0x6012184 RVA=0x10F0350"); }
        }

        [Token(Token = "0x601217E")]
        [Address(RVA = "0x1060EB0", Offset = "0x105F8B0", VA = "0x181060EB0")]
        [DebuggerHidden]
        public _003Cget_ItemInteractionButtons_003Ed__19(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601217E token=0x601217E RVA=0x1060EB0");
        }

        [Token(Token = "0x601217F")]
        [Address(RVA = "0x10EFF40", Offset = "0x10EE940", VA = "0x1810EFF40", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601217F token=0x601217F RVA=0x10EFF40");
        }

        [Token(Token = "0x6012180")]
        [Address(RVA = "0x10F0010", Offset = "0x10EEA10", VA = "0x1810F0010", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012180 token=0x6012180 RVA=0x10F0010");
        }

        [Token(Token = "0x6012181")]
        [Address(RVA = "0x10F02B0", Offset = "0x10EECB0", VA = "0x1810F02B0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012181 token=0x6012181 RVA=0x10F02B0");
        }

        [Token(Token = "0x6012183")]
        [Address(RVA = "0x10F0310", Offset = "0x10EED10", VA = "0x1810F0310", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012183 token=0x6012183 RVA=0x10F0310");
        }

        [Token(Token = "0x6012185")]
        [Address(RVA = "0x10F03A0", Offset = "0x10EEDA0", VA = "0x1810F03A0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<EItemInfoButton> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012185 token=0x6012185 RVA=0x10F03A0");
        }

        [Token(Token = "0x6012186")]
        [Address(RVA = "0x10F03A0", Offset = "0x10EEDA0", VA = "0x1810F03A0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012186 token=0x6012186 RVA=0x10F03A0");
        }
    }

    [Token(Token = "0x400F955")]
    [FieldOffset(Offset = "0x90")]
    private SearchableItemTemplate _searchableTemplate;

    [Token(Token = "0x400F956")]
    [FieldOffset(Offset = "0x98")]
    private ItemInfo _itemInfo;

    [Token(Token = "0x17002DF8")]
    public string SearchSound
    {
        [Token(Token = "0x601216D")]
        [Address(RVA = "0x10EF130", Offset = "0x10EDB30", VA = "0x1810EF130")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601216D token=0x601216D RVA=0x10EF130"); }
    }

    [Token(Token = "0x17002DF9")]
    public override bool IsContainer
    {
        [Token(Token = "0x601216E")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "16")]
        get
        {
            // Reimplemented token=0x0601216E nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17002DFA")]
    public override int Width
    {
        [Token(Token = "0x6012173")]
        [Address(RVA = "0x10EFB90", Offset = "0x10EE590", VA = "0x1810EFB90", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012173 token=0x6012173 RVA=0x10EFB90"); }
    }

    [Token(Token = "0x17002DFB")]
    public override int Height
    {
        [Token(Token = "0x6012174")]
        [Address(RVA = "0x10EFBD0", Offset = "0x10EE5D0", VA = "0x1810EFBD0", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012174 token=0x6012174 RVA=0x10EFBD0"); }
    }

    [Token(Token = "0x17002DFC")]
    public override float TotalWeight
    {
        [Token(Token = "0x6012175")]
        [Address(RVA = "0x10EFC10", Offset = "0x10EE610", VA = "0x1810EFC10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012175 token=0x6012175 RVA=0x10EFC10"); }
    }

    [Token(Token = "0x17002DFD")]
    public bool IsSearched
    {
        [Token(Token = "0x6012176")]
        [Address(RVA = "0x10EFC30", Offset = "0x10EE630", VA = "0x1810EFC30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012176 token=0x6012176 RVA=0x10EFC30"); }
    }

    [Token(Token = "0x17002DFE")]
    public override IEnumerable<EItemInfoButton> ItemInteractionButtons
    {
        [Token(Token = "0x6012177")]
        [Address(RVA = "0x10EFC50", Offset = "0x10EE650", VA = "0x1810EFC50", Slot = "27")]
        [IteratorStateMachine(typeof(_003Cget_ItemInteractionButtons_003Ed__19))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012177 token=0x6012177 RVA=0x10EFC50"); }
    }

    [Token(Token = "0x601216F")]
    [Address(RVA = "0x10EF160", Offset = "0x10EDB60", VA = "0x1810EF160")]
    public SearchableItem(string id, SearchableItemTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601216F token=0x601216F RVA=0x10EF160");
    }

    [Token(Token = "0x6012170")]
    [Address(RVA = "0x10EF380", Offset = "0x10EDD80", VA = "0x1810EF380")]
    public ItemInfo GetSearchableInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012170 token=0x6012170 RVA=0x10EF380");
    }

    [Token(Token = "0x6012171")]
    [Address(RVA = "0x10EF4C0", Offset = "0x10EDEC0", VA = "0x1810EF4C0")]
    private int GetSearchableHashSum()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012171 token=0x6012171 RVA=0x10EF4C0");
    }

    [Token(Token = "0x6012172")]
    [Address(RVA = "0x10EF780", Offset = "0x10EE180", VA = "0x1810EF780", Slot = "36")]
    protected override int GetContainersHashSum()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012172 token=0x6012172 RVA=0x10EF780");
    }

    [Token(Token = "0x6012178")]
    [Address(RVA = "0x10EFD00", Offset = "0x10EE700", VA = "0x1810EFD00", Slot = "38")]
    private void EFT_002EIItemInfoContainer_002ESetItemInfo(ItemInfo itemInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012178 token=0x6012178 RVA=0x10EFD00");
    }

    [Token(Token = "0x6012179")]
    [Address(RVA = "0x10EFD70", Offset = "0x10EE770", VA = "0x1810EFD70")]
    [CompilerGenerated]
    private SearchableGrid _003C_002Ector_003Eb__5_0(Grid x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012179 token=0x6012179 RVA=0x10EFD70");
    }

    [Token(Token = "0x601217A")]
    [Address(RVA = "0x10C02F0", Offset = "0x10BECF0", VA = "0x1810C02F0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private IEnumerable<EItemInfoButton> _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601217A token=0x601217A RVA=0x10C02F0");
    }
}

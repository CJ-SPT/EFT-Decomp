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

[Serializable]
[Token(Token = "0x2003004")]
public class AmmoBox : ContainerCollection, IAmmoContainer
{
    [Token(Token = "0x2003005")]
    [CompilerGenerated]
    private sealed class _003Cget_Containers_003Ed__13
        : IEnumerable<IContainer>,
            IEnumerable,
            IEnumerator<IContainer>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400FBDD")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FBDE")]
        [FieldOffset(Offset = "0x18")]
        private IContainer _003C_003E2__current;

        [Token(Token = "0x400FBDF")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FBE0")]
        [FieldOffset(Offset = "0x28")]
        public AmmoBox _003C_003E4__this;

        [Token(Token = "0x17002F1D")]
        private IContainer System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EIContainer_003E_002ECurrent
        {
            [Token(Token = "0x6012549")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012549 token=0x6012549 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F1E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601254B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601254B token=0x601254B RVA=0x765DD0"); }
        }

        [Token(Token = "0x6012546")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_Containers_003Ed__13(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012546 token=0x6012546 RVA=0x76B320");
        }

        [Token(Token = "0x6012547")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012547 token=0x6012547 RVA=0x6C2000");
        }

        [Token(Token = "0x6012548")]
        [Address(RVA = "0x111D490", Offset = "0x111BE90", VA = "0x18111D490", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012548 token=0x6012548 RVA=0x111D490");
        }

        [Token(Token = "0x601254A")]
        [Address(RVA = "0x111D530", Offset = "0x111BF30", VA = "0x18111D530", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601254A token=0x601254A RVA=0x111D530");
        }

        [Token(Token = "0x601254C")]
        [Address(RVA = "0x111D570", Offset = "0x111BF70", VA = "0x18111D570", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<IContainer> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EIContainer_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601254C token=0x601254C RVA=0x111D570");
        }

        [Token(Token = "0x601254D")]
        [Address(RVA = "0x111D570", Offset = "0x111BF70", VA = "0x18111D570", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601254D token=0x601254D RVA=0x111D570");
        }
    }

    [Token(Token = "0x400FBDC")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private StackSlot Cartridges__BackingField;

    [Token(Token = "0x17002F16")]
    public StackSlot Cartridges
    {
        [Token(Token = "0x6012537")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "33")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012537 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Cartridges__BackingField;
        }
        [Token(Token = "0x6012538")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012538 token=0x6012538 RVA=0x722910"); }
    }

    [Token(Token = "0x17002F17")]
    public int Count
    {
        [Token(Token = "0x6012539")]
        [Address(RVA = "0x111CBD0", Offset = "0x111B5D0", VA = "0x18111CBD0", Slot = "34")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012539 token=0x6012539 RVA=0x111CBD0"); }
    }

    [Token(Token = "0x17002F18")]
    public int MaxCount
    {
        [Token(Token = "0x601253A")]
        [Address(RVA = "0x111CBF0", Offset = "0x111B5F0", VA = "0x18111CBF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601253A token=0x601253A RVA=0x111CBF0"); }
    }

    [Token(Token = "0x17002F19")]
    public override bool CanSellOnRagfair
    {
        [Token(Token = "0x601253B")]
        [Address(RVA = "0x111CC10", Offset = "0x111B610", VA = "0x18111CC10", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601253B token=0x601253B RVA=0x111CC10"); }
    }

    [Token(Token = "0x17002F1A")]
    public override bool MergesWithChildren
    {
        [Token(Token = "0x601253C")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "8")]
        get
        {
            // Reimplemented token=0x0601253C nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17002F1B")]
    public override IEnumerable<IContainer> Containers
    {
        [Token(Token = "0x601253D")]
        [Address(RVA = "0x111CC70", Offset = "0x111B670", VA = "0x18111CC70", Slot = "29")]
        [IteratorStateMachine(typeof(_003Cget_Containers_003Ed__13))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601253D token=0x601253D RVA=0x111CC70"); }
    }

    [Token(Token = "0x17002F1C")]
    public override IEnumerable<EItemInfoButton> ItemInteractionButtons
    {
        [Token(Token = "0x6012540")]
        [Address(RVA = "0x111CE50", Offset = "0x111B850", VA = "0x18111CE50", Slot = "27")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012540 token=0x6012540 RVA=0x111CE50"); }
    }

    [Token(Token = "0x601253E")]
    [Address(RVA = "0x111CD20", Offset = "0x111B720", VA = "0x18111CD20", Slot = "31")]
    public override bool TryFindItem(string itemId, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601253E token=0x601253E RVA=0x111CD20");
    }

    [Token(Token = "0x601253F")]
    [Address(RVA = "0x111CD90", Offset = "0x111B790", VA = "0x18111CD90", Slot = "32")]
    public override bool TryFindItem(Func<Item, bool> predicate, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601253F token=0x601253F RVA=0x111CD90");
    }

    [Token(Token = "0x6012541")]
    [Address(RVA = "0x111CEA0", Offset = "0x111B8A0", VA = "0x18111CEA0")]
    public AmmoBox(string id, AmmoBoxTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012541 token=0x6012541 RVA=0x111CEA0");
    }

    [Token(Token = "0x6012542")]
    [Address(RVA = "0x111CFA0", Offset = "0x111B9A0", VA = "0x18111CFA0", Slot = "30")]
    public override IContainer GetContainer(string containerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012542 token=0x6012542 RVA=0x111CFA0");
    }

    [Token(Token = "0x6012543")]
    [Address(RVA = "0x111D000", Offset = "0x111BA00", VA = "0x18111D000", Slot = "37")]
    public Ammo GetBulletAtPosition(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012543 token=0x6012543 RVA=0x111D000");
    }

    [Token(Token = "0x6012544")]
    [Address(RVA = "0x111D0A0", Offset = "0x111BAA0", VA = "0x18111D0A0", Slot = "26")]
    public override bool Compare(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012544 token=0x6012544 RVA=0x111D0A0");
    }

    [Token(Token = "0x6012545")]
    [Address(RVA = "0x111D250", Offset = "0x111BC50", VA = "0x18111D250", Slot = "24")]
    public override int GetHashSum()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012545 token=0x6012545 RVA=0x111D250");
    }
}

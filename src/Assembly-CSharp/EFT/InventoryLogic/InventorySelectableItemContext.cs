// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030F6")]
public class InventorySelectableItemContext : SelectableItemContext
{
    [Token(Token = "0x20030F7")]
    private sealed class SelectionContextWrapper : ISelectionContext
    {
        [Token(Token = "0x400FFAE")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Action<Item, bool> m_OnItemSelected;

        [Token(Token = "0x400FFAF")]
        [FieldOffset(Offset = "0x18")]
        private ISelectionContext _realSelector;

        [Token(Token = "0x140003C2")]
        public event Action<Item, bool> OnItemSelected
        {
            [Token(Token = "0x6012AD3")]
            [Address(RVA = "0x117D920", Offset = "0x117C320", VA = "0x18117D920", Slot = "4")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AD3 token=0x6012AD3 RVA=0x117D920"); }
            [Token(Token = "0x6012AD4")]
            [Address(RVA = "0x117DA30", Offset = "0x117C430", VA = "0x18117DA30", Slot = "5")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AD4 token=0x6012AD4 RVA=0x117DA30"); }
        }

        [Token(Token = "0x6012AD5")]
        [Address(RVA = "0x117DB40", Offset = "0x117C540", VA = "0x18117DB40")]
        public void Enable(ISelectionContext realSelector)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AD5 token=0x6012AD5 RVA=0x117DB40");
        }

        [Token(Token = "0x6012AD6")]
        [Address(RVA = "0x117DC30", Offset = "0x117C630", VA = "0x18117DC30")]
        private void SelectionHandler(Item item, bool selected)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AD6 token=0x6012AD6 RVA=0x117DC30");
        }

        [Token(Token = "0x6012AD7")]
        [Address(RVA = "0x117DC50", Offset = "0x117C650", VA = "0x18117DC50")]
        public void Disable()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AD7 token=0x6012AD7 RVA=0x117DC50");
        }

        [Token(Token = "0x6012AD8")]
        [Address(RVA = "0x117DD50", Offset = "0x117C750", VA = "0x18117DD50", Slot = "6")]
        private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsActive(
            ItemContext context,
            out string tooltip
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AD8 token=0x6012AD8 RVA=0x117DD50");
        }

        [Token(Token = "0x6012AD9")]
        [Address(RVA = "0x117DE10", Offset = "0x117C810", VA = "0x18117DE10", Slot = "7")]
        private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsSelected(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AD9 token=0x6012AD9 RVA=0x117DE10");
        }

        [Token(Token = "0x6012ADA")]
        [Address(RVA = "0x117DE80", Offset = "0x117C880", VA = "0x18117DE80", Slot = "8")]
        private void EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EToggleSelection(
            SelectableItemContext context
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ADA token=0x6012ADA RVA=0x117DE80");
        }

        [Token(Token = "0x6012ADB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SelectionContextWrapper()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ADB token=0x6012ADB RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400FFAD")]
    [FieldOffset(Offset = "0x88")]
    private readonly SelectionContextWrapper _selectionWrapper;

    [Token(Token = "0x6012AC9")]
    [Address(RVA = "0x117D2A0", Offset = "0x117BCA0", VA = "0x18117D2A0")]
    public InventorySelectableItemContext(EItemViewType viewType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AC9 token=0x6012AC9 RVA=0x117D2A0");
    }

    [Token(Token = "0x6012ACA")]
    [Address(RVA = "0x117D300", Offset = "0x117BD00", VA = "0x18117D300")]
    protected InventorySelectableItemContext(Item item, EItemViewType viewType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ACA token=0x6012ACA RVA=0x117D300");
    }

    [Token(Token = "0x6012ACB")]
    [Address(RVA = "0x117D370", Offset = "0x117BD70", VA = "0x18117D370")]
    private InventorySelectableItemContext(Item item, EItemViewType viewType, SelectionContextWrapper selectionContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ACB token=0x6012ACB RVA=0x117D370");
    }

    [Token(Token = "0x6012ACC")]
    [Address(RVA = "0x117D3F0", Offset = "0x117BDF0", VA = "0x18117D3F0")]
    protected InventorySelectableItemContext(Item item, InventorySelectableItemContext sourceContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ACC token=0x6012ACC RVA=0x117D3F0");
    }

    [Token(Token = "0x6012ACD")]
    [Address(RVA = "0x117D490", Offset = "0x117BE90", VA = "0x18117D490")]
    private InventorySelectableItemContext(ItemContext sourceContext, SelectionContextWrapper selectionContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ACD token=0x6012ACD RVA=0x117D490");
    }

    [Token(Token = "0x6012ACE")]
    [Address(RVA = "0x117D530", Offset = "0x117BF30", VA = "0x18117D530")]
    public void Enable(ISelectionContext realSelector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ACE token=0x6012ACE RVA=0x117D530");
    }

    [Token(Token = "0x6012ACF")]
    [Address(RVA = "0x117D630", Offset = "0x117C030", VA = "0x18117D630")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ACF token=0x6012ACF RVA=0x117D630");
    }

    [Token(Token = "0x6012AD0")]
    [Address(RVA = "0x117D660", Offset = "0x117C060", VA = "0x18117D660")]
    public static InventorySelectableItemContext CreateFromDefaultContext(ItemContext sourceContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AD0 token=0x6012AD0 RVA=0x117D660");
    }

    [Token(Token = "0x6012AD1")]
    [Address(RVA = "0x117D750", Offset = "0x117C150", VA = "0x18117D750", Slot = "28")]
    public override SelectableItemContext CreateSelectableChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AD1 token=0x6012AD1 RVA=0x117D750");
    }

    [Token(Token = "0x6012AD2")]
    [Address(RVA = "0x117D830", Offset = "0x117C230", VA = "0x18117D830", Slot = "27")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AD2 token=0x6012AD2 RVA=0x117D830");
    }
}

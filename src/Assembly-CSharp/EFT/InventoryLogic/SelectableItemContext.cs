// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030F8")]
public class SelectableItemContext : ItemContext
{
    [Token(Token = "0x20030F9")]
    public interface ISelectionContext
    {
        [Token(Token = "0x140003C4")]
        event Action<Item, bool> OnItemSelected;

        [Token(Token = "0x6012AEC")]
        bool IsActive(ItemContext context, out string tooltip);

        [Token(Token = "0x6012AED")]
        bool IsSelected(Item item);

        [Token(Token = "0x6012AEE")]
        void ToggleSelection(SelectableItemContext context);
    }

    [Token(Token = "0x400FFB0")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action<bool> m_OnSelected;

    [Token(Token = "0x400FFB1")]
    [FieldOffset(Offset = "0x70")]
    private bool _selected;

    [Token(Token = "0x400FFB2")]
    [FieldOffset(Offset = "0x78")]
    protected readonly ISelectionContext _selectionContext;

    [Token(Token = "0x400FFB3")]
    [FieldOffset(Offset = "0x80")]
    private SelectableItemContext _selectableSource;

    [Token(Token = "0x17003007")]
    public bool IsSelected
    {
        [Token(Token = "0x6012ADE")]
        [Address(RVA = "0x117E0F0", Offset = "0x117CAF0", VA = "0x18117E0F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ADE token=0x6012ADE RVA=0x117E0F0"); }
    }

    [Token(Token = "0x140003C3")]
    public event Action<bool> OnSelected
    {
        [Token(Token = "0x6012ADC")]
        [Address(RVA = "0x117DED0", Offset = "0x117C8D0", VA = "0x18117DED0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ADC token=0x6012ADC RVA=0x117DED0"); }
        [Token(Token = "0x6012ADD")]
        [Address(RVA = "0x117DFE0", Offset = "0x117C9E0", VA = "0x18117DFE0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ADD token=0x6012ADD RVA=0x117DFE0"); }
    }

    [Token(Token = "0x6012ADF")]
    [Address(RVA = "0x117D0C0", Offset = "0x117BAC0", VA = "0x18117D0C0")]
    public SelectableItemContext(EItemViewType viewType, ISelectionContext selectionContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ADF token=0x6012ADF RVA=0x117D0C0");
    }

    [Token(Token = "0x6012AE0")]
    [Address(RVA = "0x117E150", Offset = "0x117CB50", VA = "0x18117E150")]
    protected SelectableItemContext(Item item, EItemViewType viewType, ISelectionContext selectionContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AE0 token=0x6012AE0 RVA=0x117E150");
    }

    [Token(Token = "0x6012AE1")]
    [Address(RVA = "0x117D0E0", Offset = "0x117BAE0", VA = "0x18117D0E0")]
    protected SelectableItemContext(Item item, SelectableItemContext sourceContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AE1 token=0x6012AE1 RVA=0x117D0E0");
    }

    [Token(Token = "0x6012AE2")]
    [Address(RVA = "0x117E2A0", Offset = "0x117CCA0", VA = "0x18117E2A0")]
    protected SelectableItemContext(Item item, ItemContext sourceContext, ISelectionContext selectionContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AE2 token=0x6012AE2 RVA=0x117E2A0");
    }

    [Token(Token = "0x6012AE3")]
    [Address(RVA = "0x117E400", Offset = "0x117CE00", VA = "0x18117E400")]
    public bool IsActive(out string tooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AE3 token=0x6012AE3 RVA=0x117E400");
    }

    [Token(Token = "0x6012AE4")]
    [Address(RVA = "0x117E460", Offset = "0x117CE60", VA = "0x18117E460")]
    public void ToggleSelection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AE4 token=0x6012AE4 RVA=0x117E460");
    }

    [Token(Token = "0x6012AE5")]
    [Address(RVA = "0x117E4B0", Offset = "0x117CEB0", VA = "0x18117E4B0", Slot = "28")]
    public virtual SelectableItemContext CreateSelectableChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AE5 token=0x6012AE5 RVA=0x117E4B0");
    }

    [Token(Token = "0x6012AE6")]
    [Address(RVA = "0x117E530", Offset = "0x117CF30", VA = "0x18117E530", Slot = "13")]
    public override ItemContext CreateChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AE6 token=0x6012AE6 RVA=0x117E530");
    }

    [Token(Token = "0x6012AE7")]
    [Address(RVA = "0x117E550", Offset = "0x117CF50", VA = "0x18117E550")]
    private void ItemSelectionHandler(Item item, bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AE7 token=0x6012AE7 RVA=0x117E550");
    }

    [Token(Token = "0x6012AE8")]
    [Address(RVA = "0x117E580", Offset = "0x117CF80", VA = "0x18117E580", Slot = "26")]
    protected override void SwitchToParentsSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AE8 token=0x6012AE8 RVA=0x117E580");
    }

    [Token(Token = "0x6012AE9")]
    [Address(RVA = "0x117E620", Offset = "0x117D020", VA = "0x18117E620", Slot = "27")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AE9 token=0x6012AE9 RVA=0x117E620");
    }
}

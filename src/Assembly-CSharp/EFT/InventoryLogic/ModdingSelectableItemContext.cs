// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030F3")]
public sealed class ModdingSelectableItemContext : SelectableItemContext
{
    [Token(Token = "0x20030F4")]
    public interface IModdingSelectionContext : ISelectionContext
    {
        [Token(Token = "0x6012AC0")]
        EEditBuildItemAvailability GetItemAvailability(Item item);

        [Token(Token = "0x6012AC1")]
        IEnumerable<Item> GetAllItems(Slot slot);

        [Token(Token = "0x6012AC2")]
        void Highlight([CanBeNull] ModdingSelectableItemContext context, bool selected);
    }

    [Token(Token = "0x400FFAA")]
    [FieldOffset(Offset = "0x88")]
    public readonly Slot Slot;

    [Token(Token = "0x400FFAB")]
    [FieldOffset(Offset = "0x90")]
    public readonly IModdingSelectionContext ModdingSelectionContext;

    [Token(Token = "0x6012AB9")]
    [Address(RVA = "0x117CB80", Offset = "0x117B580", VA = "0x18117CB80")]
    public ModdingSelectableItemContext(IModdingSelectionContext selectionContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AB9 token=0x6012AB9 RVA=0x117CB80");
    }

    [Token(Token = "0x6012ABA")]
    [Address(RVA = "0x117CC10", Offset = "0x117B610", VA = "0x18117CC10")]
    private ModdingSelectableItemContext(Item item, Slot slot, ModdingSelectableItemContext sourceContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ABA token=0x6012ABA RVA=0x117CC10");
    }

    [Token(Token = "0x6012ABB")]
    [Address(RVA = "0x117CD20", Offset = "0x117B720", VA = "0x18117CD20", Slot = "15")]
    public override ContextInteractions<EItemInfoButton> GetItemContextInteractions(Action closeAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ABB token=0x6012ABB RVA=0x117CD20");
    }

    [Token(Token = "0x6012ABC")]
    [Address(RVA = "0x117CE20", Offset = "0x117B820", VA = "0x18117CE20")]
    public void Highlight(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ABC token=0x6012ABC RVA=0x117CE20");
    }

    [Token(Token = "0x6012ABD")]
    [Address(RVA = "0x117CF00", Offset = "0x117B900", VA = "0x18117CF00")]
    public ModdingSelectableItemContext CreateModdingChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ABD token=0x6012ABD RVA=0x117CF00");
    }

    [Token(Token = "0x6012ABE")]
    [Address(RVA = "0x117CF10", Offset = "0x117B910", VA = "0x18117CF10")]
    public ModdingSelectableItemContext CreateModdingChild(Item item, Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ABE token=0x6012ABE RVA=0x117CF10");
    }

    [Token(Token = "0x6012ABF")]
    [Address(RVA = "0x117CF00", Offset = "0x117B900", VA = "0x18117CF00", Slot = "28")]
    public override SelectableItemContext CreateSelectableChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012ABF token=0x6012ABF RVA=0x117CF00");
    }
}

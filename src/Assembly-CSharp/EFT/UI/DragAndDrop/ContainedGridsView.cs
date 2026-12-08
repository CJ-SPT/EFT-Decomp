// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EAD")]
public abstract class ContainedGridsView : UIElement
{
    [Token(Token = "0x4014497")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private GridView[] GridViews__BackingField;

    [Token(Token = "0x4014498")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private SlotView[] SlotViews__BackingField;

    [Token(Token = "0x17003C32")]
    public GridView[] GridViews
    {
        [Token(Token = "0x6017DA7")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017DA7 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridViews__BackingField;
        }
        [Token(Token = "0x6017DA8")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DA8 token=0x6017DA8 RVA=0x7228A0"); }
    }

    [Token(Token = "0x17003C33")]
    public SlotView[] SlotViews
    {
        [Token(Token = "0x6017DA9")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017DA9 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SlotViews__BackingField;
        }
        [Token(Token = "0x6017DAA")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DAA token=0x6017DAA RVA=0x722910"); }
    }

    [Token(Token = "0x6017DAB")]
    [Address(RVA = "0x1835ED0", Offset = "0x18348D0", VA = "0x181835ED0")]
    [CanBeNull]
    public static ContainedGridsView CreateGrids(Item item, ContainedGridsView containedGridsTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DAB token=0x6017DAB RVA=0x1835ED0");
    }

    [Token(Token = "0x6017DAC")]
    public abstract void Show(
        CompoundItem compoundItem,
        ItemContext itemContext,
        ItemController itemController,
        FilterPanel filterPanel,
        ItemUiContext itemUiContext,
        bool magnify = false
    );

    [Token(Token = "0x6017DAD")]
    [Address(RVA = "0x1836010", Offset = "0x1834A10", VA = "0x181836010")]
    protected void Show(
        CompoundItem compoundItem,
        ItemContext itemContext,
        GridView[] gridViews,
        SlotView[] slotViews,
        ItemController itemController,
        FilterPanel filterPanel,
        ItemUiContext itemUiContext,
        bool magnify = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DAD token=0x6017DAD RVA=0x1836010");
    }

    [Token(Token = "0x6017DAE")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    protected ContainedGridsView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DAE token=0x6017DAE RVA=0xBD6320");
    }
}

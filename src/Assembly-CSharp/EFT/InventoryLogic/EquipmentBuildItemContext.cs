// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030EC")]
public sealed class EquipmentBuildItemContext<TItem> : DefaultItemContext<TItem>, IMissingChildrenContextComponent
    where TItem : Item
{
    [Token(Token = "0x400FF97")]
    [FieldOffset(Offset = "0x0")]
    private bool _hasMissingChildren;

    [Token(Token = "0x400FF98")]
    [FieldOffset(Offset = "0x0")]
    private MissingItemsError _missingItemsError;

    [Token(Token = "0x400FF99")]
    [FieldOffset(Offset = "0x0")]
    private new readonly EItemViewComponent[] _viewComponents;

    [Token(Token = "0x400FF9A")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private LocalizedError Error__BackingField;

    [Token(Token = "0x400FF9B")]
    [FieldOffset(Offset = "0x0")]
    private readonly IReadOnlyDictionary<string, int> _missingItems;

    [Token(Token = "0x17002FF4")]
    protected override IEnumerable<EItemViewComponent> ViewComponents
    {
        [Token(Token = "0x6012A90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A90 token=0x6012A90 RVA=unavailable"); }
    }

    [Token(Token = "0x17002FF5")]
    private bool EFT_002EInventoryLogic_002EIMissingChildrenContextComponent_002EHasMissingChildren
    {
        [Token(Token = "0x6012A91")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A91 token=0x6012A91 RVA=unavailable"); }
    }

    [Token(Token = "0x17002FF6")]
    private MissingItemsError EFT_002EInventoryLogic_002EIMissingChildrenContextComponent_002EError
    {
        [Token(Token = "0x6012A92")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A92 token=0x6012A92 RVA=unavailable"); }
    }

    [Token(Token = "0x17002FF7")]
    public override LocalizedError Error
    {
        [Token(Token = "0x6012A93")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A93 token=0x6012A93 RVA=unavailable"); }
        [Token(Token = "0x6012A94")]
        [CompilerGenerated]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A94 token=0x6012A94 RVA=unavailable");
        }
    }

    [Token(Token = "0x6012A95")]
    public EquipmentBuildItemContext(TItem item, IReadOnlyDictionary<string, int> missingItems, EItemViewType viewType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A95 token=0x6012A95 RVA=unavailable");
    }

    [Token(Token = "0x6012A96")]
    private EquipmentBuildItemContext(TItem item, ItemContext sourceContext, IReadOnlyDictionary<string, int> missingItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A96 token=0x6012A96 RVA=unavailable");
    }

    [Token(Token = "0x6012A97")]
    public override ItemContext CreateChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A97 token=0x6012A97 RVA=unavailable");
    }

    [Token(Token = "0x6012A98")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A98 token=0x6012A98 RVA=unavailable");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030F2")]
public sealed class OtherPlayerProfileItemContext : ItemContext
{
    [Token(Token = "0x400FFA9")]
    [FieldOffset(Offset = "0x68")]
    private new readonly EItemViewComponent[] _viewComponents;

    [Token(Token = "0x17003003")]
    public override bool ModificationAvailable
    {
        [Token(Token = "0x6012AB3")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "9")]
        get
        {
            // Reimplemented token=0x06012AB3 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003004")]
    public override bool DragAvailable
    {
        [Token(Token = "0x6012AB4")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "10")]
        get
        {
            // Reimplemented token=0x06012AB4 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003005")]
    protected override IEnumerable<EItemViewComponent> ViewComponents
    {
        [Token(Token = "0x6012AB5")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AB5 token=0x6012AB5 RVA=0x722830"); }
    }

    [Token(Token = "0x6012AB6")]
    [Address(RVA = "0x117C870", Offset = "0x117B270", VA = "0x18117C870")]
    private OtherPlayerProfileItemContext(Item item, EItemViewType viewType, ItemContext source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AB6 token=0x6012AB6 RVA=0x117C870");
    }

    [Token(Token = "0x6012AB7")]
    [Address(RVA = "0x117C970", Offset = "0x117B370", VA = "0x18117C970")]
    public OtherPlayerProfileItemContext(Item item, EItemViewType viewType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AB7 token=0x6012AB7 RVA=0x117C970");
    }

    [Token(Token = "0x6012AB8")]
    [Address(RVA = "0x117CA50", Offset = "0x117B450", VA = "0x18117CA50", Slot = "13")]
    public override ItemContext CreateChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AB8 token=0x6012AB8 RVA=0x117CA50");
    }
}

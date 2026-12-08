// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030E9")]
public sealed class EmptyItemContext : ItemContext
{
    [Token(Token = "0x17002FF1")]
    public override bool IsPreviewHighlightAvailable
    {
        [Token(Token = "0x6012A86")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "14")]
        get
        {
            // Reimplemented token=0x06012A86 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6012A87")]
    [Address(RVA = "0x117B480", Offset = "0x1179E80", VA = "0x18117B480")]
    public EmptyItemContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A87 token=0x6012A87 RVA=0x117B480");
    }

    [Token(Token = "0x6012A88")]
    [Address(RVA = "0x117B4F0", Offset = "0x1179EF0", VA = "0x18117B4F0")]
    public EmptyItemContext(EItemViewType viewType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A88 token=0x6012A88 RVA=0x117B4F0");
    }

    [Token(Token = "0x6012A89")]
    [Address(RVA = "0x117B560", Offset = "0x1179F60", VA = "0x18117B560", Slot = "13")]
    public override ItemContext CreateChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A89 token=0x6012A89 RVA=0x117B560");
    }

    [Token(Token = "0x6012A8A")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "18")]
    public override bool IsDropAvailable(DragItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A8A token=0x6012A8A RVA=0x6C3680");
    }
}

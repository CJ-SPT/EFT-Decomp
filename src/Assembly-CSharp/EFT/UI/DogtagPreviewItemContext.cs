// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20037EE")]
public sealed class DogtagPreviewItemContext : ItemContext
{
    [Token(Token = "0x170037DF")]
    public override bool IsPreviewHighlightAvailable
    {
        [Token(Token = "0x60156F4")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "14")]
        get
        {
            // Reimplemented token=0x060156F4 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x60156F5")]
    [Address(RVA = "0x14D8000", Offset = "0x14D6A00", VA = "0x1814D8000")]
    public DogtagPreviewItemContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156F5 token=0x60156F5 RVA=0x14D8000");
    }

    [Token(Token = "0x60156F6")]
    [Address(RVA = "0x14D8070", Offset = "0x14D6A70", VA = "0x1814D8070")]
    private DogtagPreviewItemContext(Item item, ItemContext source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156F6 token=0x60156F6 RVA=0x14D8070");
    }

    [Token(Token = "0x60156F7")]
    [Address(RVA = "0x14D8100", Offset = "0x14D6B00", VA = "0x1814D8100", Slot = "13")]
    public override ItemContext CreateChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156F7 token=0x60156F7 RVA=0x14D8100");
    }

    [Token(Token = "0x60156F8")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "18")]
    public override bool IsDropAvailable(DragItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156F8 token=0x60156F8 RVA=0x6C3680");
    }

    [Token(Token = "0x60156F9")]
    [Address(RVA = "0x14D81C0", Offset = "0x14D6BC0", VA = "0x1814D81C0", Slot = "15")]
    public override ContextInteractions<EItemInfoButton> GetItemContextInteractions(Action closeAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156F9 token=0x60156F9 RVA=0x14D81C0");
    }
}

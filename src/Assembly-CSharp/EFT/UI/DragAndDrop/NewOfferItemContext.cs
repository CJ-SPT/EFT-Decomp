// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003F02")]
public sealed class NewOfferItemContext : ItemContext
{
    [Token(Token = "0x4014654")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly RagfairNewOfferContext OfferContext__BackingField;

    [Token(Token = "0x17003C78")]
    public RagfairNewOfferContext OfferContext
    {
        [Token(Token = "0x601807E")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601807E nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OfferContext__BackingField;
        }
    }

    [Token(Token = "0x601807F")]
    [Address(RVA = "0x1875E00", Offset = "0x1874800", VA = "0x181875E00")]
    public NewOfferItemContext(Item item, RagfairNewOfferContext newOfferContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601807F token=0x601807F RVA=0x1875E00");
    }

    [Token(Token = "0x6018080")]
    [Address(RVA = "0x1875ED0", Offset = "0x18748D0", VA = "0x181875ED0")]
    private NewOfferItemContext(Item item, NewOfferItemContext source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018080 token=0x6018080 RVA=0x1875ED0");
    }

    [Token(Token = "0x6018081")]
    [Address(RVA = "0x1875FB0", Offset = "0x18749B0", VA = "0x181875FB0", Slot = "13")]
    public override ItemContext CreateChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018081 token=0x6018081 RVA=0x1875FB0");
    }
}

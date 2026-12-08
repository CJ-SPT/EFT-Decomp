// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DBF")]
public static class ContainerCollectionExtension
{
    [Token(Token = "0x2002DC0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x400F581")]
        [FieldOffset(Offset = "0x10")]
        public ContainerCollection container;

        [Token(Token = "0x6011A5C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A5C token=0x6011A5C RVA=0x6C2000");
        }

        [Token(Token = "0x6011A5D")]
        [Address(RVA = "0xB01860", Offset = "0xB00260", VA = "0x180B01860")]
        internal bool _003CContains_003Eb__0(Item parentItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A5D token=0x6011A5D RVA=0xB01860");
        }
    }

    [Token(Token = "0x6011A59")]
    public static bool TryFindItem<TItemComponent>(this ContainerCollection collection, string itemId, out TItemComponent component)
        where TItemComponent : ItemComponent
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A59 token=0x6011A59 RVA=unavailable");
    }

    [Token(Token = "0x6011A5A")]
    [Address(RVA = "0x10785F0", Offset = "0x1076FF0", VA = "0x1810785F0")]
    public static bool TryFindContainer(this ContainerCollection collection, string containerId, string parentId, out IContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A5A token=0x6011A5A RVA=0x10785F0");
    }

    [Token(Token = "0x6011A5B")]
    [Address(RVA = "0x1078780", Offset = "0x1077180", VA = "0x181078780")]
    public static bool Contains(this ContainerCollection container, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A5B token=0x6011A5B RVA=0x1078780");
    }
}

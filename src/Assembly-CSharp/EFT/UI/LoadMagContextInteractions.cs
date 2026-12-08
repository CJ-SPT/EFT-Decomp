// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20038BF")]
public sealed class LoadMagContextInteractions : LoadAmmoContextInteractions
{
    [Token(Token = "0x401240E")]
    [FieldOffset(Offset = "0x40")]
    private readonly Magazine _magazine;

    [Token(Token = "0x401240F")]
    [FieldOffset(Offset = "0x48")]
    private readonly ItemContext _itemContext;

    [Token(Token = "0x6015B88")]
    [Address(RVA = "0x153BBA0", Offset = "0x153A5A0", VA = "0x18153BBA0")]
    public LoadMagContextInteractions(Magazine magazine, ItemContext itemContext, ItemUiContext uiContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B88 token=0x6015B88 RVA=0x153BBA0");
    }

    [Token(Token = "0x6015B89")]
    [Address(RVA = "0x153BDA0", Offset = "0x153A7A0", VA = "0x18153BDA0", Slot = "17")]
    protected override Task Load(string ammoTemplateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B89 token=0x6015B89 RVA=0x153BDA0");
    }

    [Token(Token = "0x6015B8A")]
    [Address(RVA = "0x153BE60", Offset = "0x153A860", VA = "0x18153BE60", Slot = "18")]
    protected override bool ShouldRedraw(string ammoTemplateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B8A token=0x6015B8A RVA=0x153BE60");
    }
}

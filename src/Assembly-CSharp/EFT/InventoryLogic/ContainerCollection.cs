// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DBE")]
public abstract class ContainerCollection : Item, IItemContainer
{
    [Token(Token = "0x17002BEA")]
    public abstract IEnumerable<IContainer> Containers
    {
        [Token(Token = "0x6011A52")]
        get;
    }

    [Token(Token = "0x17002BEB")]
    public override float TotalWeight
    {
        [Token(Token = "0x6011A57")]
        [Address(RVA = "0x1078270", Offset = "0x1076C70", VA = "0x181078270", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A57 token=0x6011A57 RVA=0x1078270"); }
    }

    [Token(Token = "0x6011A53")]
    [CanBeNull]
    public abstract IContainer GetContainer(string containerId);

    [Token(Token = "0x6011A54")]
    public abstract bool TryFindItem(string itemId, out Item item);

    [Token(Token = "0x6011A55")]
    public abstract bool TryFindItem(Func<Item, bool> predicate, out Item item);

    [Token(Token = "0x6011A56")]
    [Address(RVA = "0x1078200", Offset = "0x1076C00", VA = "0x181078200")]
    protected ContainerCollection(string id, ItemTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A56 token=0x6011A56 RVA=0x1078200");
    }

    [Token(Token = "0x6011A58")]
    [Address(RVA = "0x10784E0", Offset = "0x1076EE0", VA = "0x1810784E0")]
    protected bool TryFindSelf(string itemId, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A58 token=0x6011A58 RVA=0x10784E0");
    }
}

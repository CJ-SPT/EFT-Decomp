// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DD4")]
public class GridItemCollection : IEnumerable<KeyValuePair<Item, LocationInGrid>>, IEnumerable
{
    [Token(Token = "0x400F5B0")]
    [FieldOffset(Offset = "0x10")]
    protected readonly Dictionary<Item, LocationInGrid> Items;

    [Token(Token = "0x400F5B1")]
    [FieldOffset(Offset = "0x18")]
    protected readonly List<Item> ItemsList;

    [Token(Token = "0x17002BFD")]
    public LocationInGrid this[Item item]
    {
        [Token(Token = "0x6011AD1")]
        [Address(RVA = "0x1083130", Offset = "0x1081B30", VA = "0x181083130")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AD1 token=0x6011AD1 RVA=0x1083130"); }
    }

    [Token(Token = "0x17002BFE")]
    public Dictionary<Item, LocationInGrid>.KeyCollection Keys
    {
        [Token(Token = "0x6011AD2")]
        [Address(RVA = "0x1083190", Offset = "0x1081B90", VA = "0x181083190")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AD2 token=0x6011AD2 RVA=0x1083190"); }
    }

    [Token(Token = "0x17002BFF")]
    public Dictionary<Item, LocationInGrid>.ValueCollection Values
    {
        [Token(Token = "0x6011AD3")]
        [Address(RVA = "0x10831E0", Offset = "0x1081BE0", VA = "0x1810831E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AD3 token=0x6011AD3 RVA=0x10831E0"); }
    }

    [Token(Token = "0x17002C00")]
    public List<Item> ItemsKeyList
    {
        [Token(Token = "0x6011AD4")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06011AD4 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemsList;
        }
    }

    [Token(Token = "0x17002C01")]
    public int Count
    {
        [Token(Token = "0x6011AD5")]
        [Address(RVA = "0x1083230", Offset = "0x1081C30", VA = "0x181083230")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AD5 token=0x6011AD5 RVA=0x1083230"); }
    }

    [Token(Token = "0x6011AD6")]
    [Address(RVA = "0x1083280", Offset = "0x1081C80", VA = "0x181083280", Slot = "6")]
    public virtual void Add(Item item, Grid grid, LocationInGrid location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AD6 token=0x6011AD6 RVA=0x1083280");
    }

    [Token(Token = "0x6011AD7")]
    [Address(RVA = "0x1083430", Offset = "0x1081E30", VA = "0x181083430", Slot = "7")]
    public virtual void Remove(Item item, Grid grid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AD7 token=0x6011AD7 RVA=0x1083430");
    }

    [Token(Token = "0x6011AD8")]
    [Address(RVA = "0x10835B0", Offset = "0x1081FB0", VA = "0x1810835B0")]
    public bool ContainsKey(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AD8 token=0x6011AD8 RVA=0x10835B0");
    }

    [Token(Token = "0x6011AD9")]
    [Address(RVA = "0x1083630", Offset = "0x1082030", VA = "0x181083630")]
    public LocationInGrid GetLocation(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AD9 token=0x6011AD9 RVA=0x1083630");
    }

    [Token(Token = "0x6011ADA")]
    [Address(RVA = "0x10836B0", Offset = "0x10820B0", VA = "0x1810836B0")]
    public bool TryFindItem(string itemId, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011ADA token=0x6011ADA RVA=0x10836B0");
    }

    [Token(Token = "0x6011ADB")]
    [Address(RVA = "0x1083970", Offset = "0x1082370", VA = "0x181083970")]
    public bool TryFindItem(Func<Item, bool> predicate, out Item result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011ADB token=0x6011ADB RVA=0x1083970");
    }

    [Token(Token = "0x6011ADC")]
    [Address(RVA = "0x1083BF0", Offset = "0x10825F0", VA = "0x181083BF0", Slot = "4")]
    public IEnumerator<KeyValuePair<Item, LocationInGrid>> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011ADC token=0x6011ADC RVA=0x1083BF0");
    }

    [Token(Token = "0x6011ADD")]
    [Address(RVA = "0x1083CF0", Offset = "0x10826F0", VA = "0x181083CF0", Slot = "5")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011ADD token=0x6011ADD RVA=0x1083CF0");
    }

    [Token(Token = "0x6011ADE")]
    [Address(RVA = "0x1083D00", Offset = "0x1082700", VA = "0x181083D00")]
    public GridItemCollection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011ADE token=0x6011ADE RVA=0x1083D00");
    }
}

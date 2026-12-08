// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DC5")]
public class Grid : IContainer, IItemContainer
{
    [Token(Token = "0x2002DC6")]
    private sealed class ProtectedGridItemAddress : GridItemAddress
    {
        [Token(Token = "0x6011AAA")]
        [Address(RVA = "0x10810D0", Offset = "0x107FAD0", VA = "0x1810810D0")]
        public ProtectedGridItemAddress(Grid grid, LocationInGrid locationInGrid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AAA token=0x6011AAA RVA=0x10810D0");
        }
    }

    [Token(Token = "0x2002DC7")]
    public sealed class WontFitToGridError : InventoryError
    {
        [Token(Token = "0x400F592")]
        [FieldOffset(Offset = "0x10")]
        private readonly Item _item;

        [Token(Token = "0x400F593")]
        [FieldOffset(Offset = "0x18")]
        private readonly Grid _grid;

        [Token(Token = "0x400F594")]
        [FieldOffset(Offset = "0x20")]
        private readonly LocationInGrid _location;

        [Token(Token = "0x6011AAB")]
        [Address(RVA = "0x10810E0", Offset = "0x107FAE0", VA = "0x1810810E0")]
        public WontFitToGridError(Item item, LocationInGrid location, Grid grid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AAB token=0x6011AAB RVA=0x10810E0");
        }

        [Token(Token = "0x6011AAC")]
        [Address(RVA = "0x1081240", Offset = "0x107FC40", VA = "0x181081240", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AAC token=0x6011AAC RVA=0x1081240");
        }
    }

    [Token(Token = "0x2002DC8")]
    public sealed class PlaceTakenByAnotherItemError : InventoryError
    {
        [Token(Token = "0x400F595")]
        [FieldOffset(Offset = "0x10")]
        private readonly Item _item;

        [Token(Token = "0x400F596")]
        [FieldOffset(Offset = "0x18")]
        private readonly LocationInGrid _location;

        [Token(Token = "0x400F597")]
        [FieldOffset(Offset = "0x20")]
        private readonly Grid _grid;

        [Token(Token = "0x6011AAD")]
        [Address(RVA = "0x1081490", Offset = "0x107FE90", VA = "0x181081490")]
        public PlaceTakenByAnotherItemError(Item item, LocationInGrid location, Grid grid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AAD token=0x6011AAD RVA=0x1081490");
        }

        [Token(Token = "0x6011AAE")]
        [Address(RVA = "0x10815F0", Offset = "0x107FFF0", VA = "0x1810815F0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AAE token=0x6011AAE RVA=0x10815F0");
        }
    }

    [Token(Token = "0x2002DC9")]
    public sealed class NoFreeSpaceError : InventoryError
    {
        [Token(Token = "0x400F598")]
        [FieldOffset(Offset = "0x10")]
        private readonly Item _item;

        [Token(Token = "0x400F599")]
        [FieldOffset(Offset = "0x18")]
        private readonly Grid _grid;

        [Token(Token = "0x6011AAF")]
        [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
        public NoFreeSpaceError(Item item, Grid grid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AAF token=0x6011AAF RVA=0x106FBB0");
        }

        [Token(Token = "0x6011AB0")]
        [Address(RVA = "0x1081690", Offset = "0x1080090", VA = "0x181081690", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AB0 token=0x6011AB0 RVA=0x1081690");
        }

        [Token(Token = "0x6011AB1")]
        [Address(RVA = "0x1081720", Offset = "0x1080120", VA = "0x181081720", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AB1 token=0x6011AB1 RVA=0x1081720");
        }
    }

    [Token(Token = "0x2002DCA")]
    public sealed class ItemFiltersWontAllowError : InventoryError
    {
        [Serializable]
        [Token(Token = "0x2002DCB")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400F59C")]
            [FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400F59D")]
            [FieldOffset(Offset = "0x8")]
            public static Func<ItemFilter, IEnumerable<MongoID>> _003C_003E9__3_0;

            [Token(Token = "0x400F59E")]
            [FieldOffset(Offset = "0x10")]
            public static Func<MongoID, string> _003C_003E9__3_1;

            [Token(Token = "0x400F59F")]
            [FieldOffset(Offset = "0x18")]
            public static Func<ItemFilter, bool> _003C_003E9__3_2;

            [Token(Token = "0x400F5A0")]
            [FieldOffset(Offset = "0x20")]
            public static Func<ItemFilter, IEnumerable<MongoID>> _003C_003E9__3_3;

            [Token(Token = "0x400F5A1")]
            [FieldOffset(Offset = "0x28")]
            public static Func<MongoID, string> _003C_003E9__3_4;

            [Token(Token = "0x6011AB5")]
            [Address(RVA = "0x1082280", Offset = "0x1080C80", VA = "0x181082280")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AB5 token=0x6011AB5 RVA=0x1082280");
            }

            [Token(Token = "0x6011AB6")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AB6 token=0x6011AB6 RVA=0x6C2000");
            }

            [Token(Token = "0x6011AB7")]
            [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
            internal IEnumerable<MongoID> _003CToString_003Eb__3_0(ItemFilter x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AB7 token=0x6011AB7 RVA=0xAD7900");
            }

            [Token(Token = "0x6011AB8")]
            [Address(RVA = "0x1082320", Offset = "0x1080D20", VA = "0x181082320")]
            internal string _003CToString_003Eb__3_1(MongoID x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AB8 token=0x6011AB8 RVA=0x1082320");
            }

            [Token(Token = "0x6011AB9")]
            [Address(RVA = "0x1082450", Offset = "0x1080E50", VA = "0x181082450")]
            internal bool _003CToString_003Eb__3_2(ItemFilter x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AB9 token=0x6011AB9 RVA=0x1082450");
            }

            [Token(Token = "0x6011ABA")]
            [Address(RVA = "0x1082470", Offset = "0x1080E70", VA = "0x181082470")]
            internal IEnumerable<MongoID> _003CToString_003Eb__3_3(ItemFilter x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011ABA token=0x6011ABA RVA=0x1082470");
            }

            [Token(Token = "0x6011ABB")]
            [Address(RVA = "0x1082490", Offset = "0x1080E90", VA = "0x181082490")]
            internal string _003CToString_003Eb__3_4(MongoID x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011ABB token=0x6011ABB RVA=0x1082490");
            }
        }

        [Token(Token = "0x400F59A")]
        [FieldOffset(Offset = "0x10")]
        private readonly Item _item;

        [Token(Token = "0x400F59B")]
        [FieldOffset(Offset = "0x18")]
        private readonly Grid _grid;

        [Token(Token = "0x6011AB2")]
        [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
        public ItemFiltersWontAllowError(Item item, Grid grid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AB2 token=0x6011AB2 RVA=0x106FBB0");
        }

        [Token(Token = "0x6011AB3")]
        [Address(RVA = "0x10817C0", Offset = "0x10801C0", VA = "0x1810817C0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AB3 token=0x6011AB3 RVA=0x10817C0");
        }

        [Token(Token = "0x6011AB4")]
        [Address(RVA = "0x10821E0", Offset = "0x1080BE0", VA = "0x1810821E0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AB4 token=0x6011AB4 RVA=0x10821E0");
        }
    }

    [Token(Token = "0x2002DCC")]
    public sealed class SecureContainerPerkRestrictionError : InventoryError
    {
        [Token(Token = "0x400F5A2")]
        private const string ERROR_KEY = "Perks/SecureContainerRestriction{0}";

        [Token(Token = "0x400F5A3")]
        [FieldOffset(Offset = "0x10")]
        private readonly Item _item;

        [Token(Token = "0x400F5A4")]
        [FieldOffset(Offset = "0x18")]
        private readonly Grid _grid;

        [Token(Token = "0x400F5A5")]
        [FieldOffset(Offset = "0x20")]
        private readonly string _perkName;

        [Token(Token = "0x6011ABC")]
        [Address(RVA = "0x1081490", Offset = "0x107FE90", VA = "0x181081490")]
        public SecureContainerPerkRestrictionError(Item item, Grid grid, string perkName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011ABC token=0x6011ABC RVA=0x1081490");
        }

        [Token(Token = "0x6011ABD")]
        [Address(RVA = "0x10825C0", Offset = "0x1080FC0", VA = "0x1810825C0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011ABD token=0x6011ABD RVA=0x10825C0");
        }

        [Token(Token = "0x6011ABE")]
        [Address(RVA = "0x1082660", Offset = "0x1081060", VA = "0x181082660", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011ABE token=0x6011ABE RVA=0x1082660");
        }
    }

    [Token(Token = "0x2002DCD")]
    public sealed class ItemNotInGridError : InventoryError
    {
        [Token(Token = "0x400F5A6")]
        [FieldOffset(Offset = "0x10")]
        private readonly string _itemId;

        [Token(Token = "0x400F5A7")]
        [FieldOffset(Offset = "0x18")]
        private readonly Item _item;

        [Token(Token = "0x400F5A8")]
        [FieldOffset(Offset = "0x20")]
        private readonly Grid _grid;

        [Token(Token = "0x6011ABF")]
        [Address(RVA = "0x1082720", Offset = "0x1081120", VA = "0x181082720")]
        public ItemNotInGridError(Item item, Grid grid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011ABF token=0x6011ABF RVA=0x1082720");
        }

        [Token(Token = "0x6011AC0")]
        [Address(RVA = "0x1082890", Offset = "0x1081290", VA = "0x181082890", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AC0 token=0x6011AC0 RVA=0x1082890");
        }
    }

    [Token(Token = "0x2002DCE")]
    public sealed class ModificationUnavailable : InventoryError
    {
        [Token(Token = "0x400F5A9")]
        [FieldOffset(Offset = "0x10")]
        public readonly IContainer Container;

        [Token(Token = "0x6011AC1")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public ModificationUnavailable(IContainer grid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AC1 token=0x6011AC1 RVA=0xCC7F00");
        }

        [Token(Token = "0x6011AC2")]
        [Address(RVA = "0x1082980", Offset = "0x1081380", VA = "0x181082980", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AC2 token=0x6011AC2 RVA=0x1082980");
        }

        [Token(Token = "0x6011AC3")]
        [Address(RVA = "0x1082A10", Offset = "0x1081410", VA = "0x181082A10", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AC3 token=0x6011AC3 RVA=0x1082A10");
        }
    }

    [Token(Token = "0x2002DCF")]
    public sealed class MaxItemsCountReachedError : InventoryError
    {
        [Token(Token = "0x400F5AA")]
        [FieldOffset(Offset = "0x10")]
        private readonly int _maxItemsCount;

        [Token(Token = "0x6011AC4")]
        [Address(RVA = "0x1082AB0", Offset = "0x10814B0", VA = "0x181082AB0")]
        public MaxItemsCountReachedError(int maxItemsCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AC4 token=0x6011AC4 RVA=0x1082AB0");
        }

        [Token(Token = "0x6011AC5")]
        [Address(RVA = "0x1082B10", Offset = "0x1081510", VA = "0x181082B10", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AC5 token=0x6011AC5 RVA=0x1082B10");
        }

        [Token(Token = "0x6011AC6")]
        [Address(RVA = "0x1082BB0", Offset = "0x10815B0", VA = "0x181082BB0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AC6 token=0x6011AC6 RVA=0x1082BB0");
        }
    }

    [Serializable]
    [Token(Token = "0x2002DD0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F5AB")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F5AC")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Grid, bool> _003C_003E9__67_0;

        [Token(Token = "0x400F5AD")]
        [FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<Item, LocationInGrid>, string> _003C_003E9__95_0;

        [Token(Token = "0x6011AC7")]
        [Address(RVA = "0x1082C80", Offset = "0x1081680", VA = "0x181082C80")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AC7 token=0x6011AC7 RVA=0x1082C80");
        }

        [Token(Token = "0x6011AC8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AC8 token=0x6011AC8 RVA=0x6C2000");
        }

        [Token(Token = "0x6011AC9")]
        [Address(RVA = "0x1082D20", Offset = "0x1081720", VA = "0x181082D20")]
        internal bool _003CCheckCompatibility_003Eb__67_0(Grid grid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AC9 token=0x6011AC9 RVA=0x1082D20");
        }

        [Token(Token = "0x6011ACA")]
        [Address(RVA = "0x1082DC0", Offset = "0x10817C0", VA = "0x181082DC0")]
        internal string _003CGetHashSum_003Eb__95_0(KeyValuePair<Item, LocationInGrid> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011ACA token=0x6011ACA RVA=0x1082DC0");
        }
    }

    [Token(Token = "0x2002DD1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass59_0
    {
        [Token(Token = "0x400F5AE")]
        [FieldOffset(Offset = "0x10")]
        public IntRect rect;

        [Token(Token = "0x6011ACB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass59_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011ACB token=0x6011ACB RVA=0x6C2000");
        }

        [Token(Token = "0x6011ACC")]
        [Address(RVA = "0x1082E10", Offset = "0x1081810", VA = "0x181082E10")]
        internal bool _003CGetItemsInRect_003Eb__0(KeyValuePair<Item, LocationInGrid> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011ACC token=0x6011ACC RVA=0x1082E10");
        }
    }

    [Token(Token = "0x400F583")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<int, int> m_OnResize;

    [Token(Token = "0x400F584")]
    [FieldOffset(Offset = "0x18")]
    protected readonly List<bool> LayoutBuffer;

    [Token(Token = "0x400F585")]
    [FieldOffset(Offset = "0x20")]
    protected readonly List<int> Horizontal;

    [Token(Token = "0x400F586")]
    [FieldOffset(Offset = "0x28")]
    protected readonly List<int> Vertical;

    [Token(Token = "0x400F587")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly bool CanStretchVertically__BackingField;

    [Token(Token = "0x400F588")]
    [FieldOffset(Offset = "0x31")]
    [CompilerGenerated]
    private readonly bool CanStretchHorizontally__BackingField;

    [Token(Token = "0x400F589")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private int GridWidth__BackingField;

    [Token(Token = "0x400F58A")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private int GridHeight__BackingField;

    [Token(Token = "0x400F58B")]
    [FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private int? MaxItemsCount__BackingField;

    [Token(Token = "0x400F58C")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly GridItemCollection ItemCollection__BackingField;

    [Token(Token = "0x400F58D")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly ItemFilter[] Filters__BackingField;

    [Token(Token = "0x400F58E")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private readonly CompoundItem ParentItem__BackingField;

    [Token(Token = "0x400F58F")]
    [FieldOffset(Offset = "0x60")]
    private HashSet<Item> _overlappingItems;

    [Token(Token = "0x400F590")]
    [FieldOffset(Offset = "0x68")]
    protected HashSet<Item> _outOfBoundsItems;

    [Token(Token = "0x400F591")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private readonly string ID__BackingField;

    [Token(Token = "0x17002BED")]
    public IReadOnlyList<bool> Layout
    {
        [Token(Token = "0x6011A6A")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A6A token=0x6011A6A RVA=0x765DD0"); }
    }

    [Token(Token = "0x17002BEE")]
    public virtual bool CanStretchVertically
    {
        [Token(Token = "0x6011A6B")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0", Slot = "14")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011A6B nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanStretchVertically__BackingField;
        }
    }

    [Token(Token = "0x17002BEF")]
    public bool CanStretchHorizontally
    {
        [Token(Token = "0x6011A6C")]
        [Address(RVA = "0xC814D0", Offset = "0xC7FED0", VA = "0x180C814D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011A6C nativeRVA=0xC814D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanStretchHorizontally__BackingField;
        }
    }

    [Token(Token = "0x17002BF0")]
    public int GridWidth
    {
        [Token(Token = "0x6011A6D")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011A6D nativeRVA=0x70EAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridWidth__BackingField;
        }
        [Token(Token = "0x6011A6E")]
        [Address(RVA = "0x75CC70", Offset = "0x75B670", VA = "0x18075CC70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06011A6E nativeRVA=0x75CC70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GridWidth__BackingField = value;
        }
    }

    [Token(Token = "0x17002BF1")]
    public int GridHeight
    {
        [Token(Token = "0x6011A6F")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011A6F nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridHeight__BackingField;
        }
        [Token(Token = "0x6011A70")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06011A70 nativeRVA=0x7C4DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GridHeight__BackingField = value;
        }
    }

    [Token(Token = "0x17002BF2")]
    public int? MaxItemsCount
    {
        [Token(Token = "0x6011A71")]
        [Address(RVA = "0x10795D0", Offset = "0x1077FD0", VA = "0x1810795D0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A71 token=0x6011A71 RVA=0x10795D0"); }
        [Token(Token = "0x6011A72")]
        [Address(RVA = "0x10795E0", Offset = "0x1077FE0", VA = "0x1810795E0")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A72 token=0x6011A72 RVA=0x10795E0"); }
    }

    [Token(Token = "0x17002BF3")]
    public virtual GridItemCollection ItemCollection
    {
        [Token(Token = "0x6011A73")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "15")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011A73 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemCollection__BackingField;
        }
    }

    [Token(Token = "0x17002BF4")]
    public GridItemCollection ContainedItems
    {
        [Token(Token = "0x6011A74")]
        [Address(RVA = "0x10795F0", Offset = "0x1077FF0", VA = "0x1810795F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A74 token=0x6011A74 RVA=0x10795F0"); }
    }

    [Token(Token = "0x17002BF5")]
    public IEnumerable<Item> Items
    {
        [Token(Token = "0x6011A75")]
        [Address(RVA = "0x1079610", Offset = "0x1078010", VA = "0x181079610", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A75 token=0x6011A75 RVA=0x1079610"); }
    }

    [Token(Token = "0x17002BF6")]
    public EParentMergeType MergeContainerWithChildren
    {
        [Token(Token = "0x6011A78")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A78 token=0x6011A78 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x17002BF7")]
    public ItemFilter[] Filters
    {
        [Token(Token = "0x6011A79")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011A79 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Filters__BackingField;
        }
    }

    [Token(Token = "0x17002BF8")]
    public CompoundItem ParentItem
    {
        [Token(Token = "0x6011A7A")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011A7A nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ParentItem__BackingField;
        }
    }

    [Token(Token = "0x17002BF9")]
    public IEnumerable<Item> OverlappingItems
    {
        [Token(Token = "0x6011A7B")]
        [Address(RVA = "0x10797E0", Offset = "0x10781E0", VA = "0x1810797E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A7B token=0x6011A7B RVA=0x10797E0"); }
    }

    [Token(Token = "0x17002BFA")]
    public IEnumerable<Item> OutOfBoundsItems
    {
        [Token(Token = "0x6011A7C")]
        [Address(RVA = "0x1079820", Offset = "0x1078220", VA = "0x181079820")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A7C token=0x6011A7C RVA=0x1079820"); }
    }

    [Token(Token = "0x17002BFB")]
    public string ID
    {
        [Token(Token = "0x6011A7D")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011A7D nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ID__BackingField;
        }
    }

    [Token(Token = "0x17002BFC")]
    private Item EFT_002EInventoryLogic_002EIContainer_002EParentItem
    {
        [Token(Token = "0x6011A7E")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A7E token=0x6011A7E RVA=0x722750"); }
    }

    [Token(Token = "0x1400039F")]
    public event Action<int, int> OnResize
    {
        [Token(Token = "0x6011A68")]
        [Address(RVA = "0x10793B0", Offset = "0x1077DB0", VA = "0x1810793B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A68 token=0x6011A68 RVA=0x10793B0"); }
        [Token(Token = "0x6011A69")]
        [Address(RVA = "0x10794C0", Offset = "0x1077EC0", VA = "0x1810794C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A69 token=0x6011A69 RVA=0x10794C0"); }
    }

    [Token(Token = "0x6011A76")]
    [Address(RVA = "0x1079680", Offset = "0x1078080", VA = "0x181079680", Slot = "13")]
    public bool TryFindItem(string itemId, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A76 token=0x6011A76 RVA=0x1079680");
    }

    [Token(Token = "0x6011A77")]
    [Address(RVA = "0x10796D0", Offset = "0x10780D0", VA = "0x1810796D0")]
    public bool TryFindItem(Func<Item, bool> predicate, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A77 token=0x6011A77 RVA=0x10796D0");
    }

    [Token(Token = "0x6011A7F")]
    [Address(RVA = "0x1079860", Offset = "0x1078260", VA = "0x181079860")]
    public Grid(
        string id,
        int gridWidth,
        int gridHeight,
        bool canStretchVertically,
        bool canStretchHorizontally,
        ItemFilter[] filters,
        CompoundItem parentItem,
        int maxItemsCount = -1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A7F token=0x6011A7F RVA=0x1079860");
    }

    [Token(Token = "0x6011A80")]
    [Address(RVA = "0x1078EB0", Offset = "0x10778B0", VA = "0x181078EB0")]
    public Grid(string id, int gridWidth, int gridHeight, bool canStretchVertically, ItemFilter[] filters, CompoundItem parentItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A80 token=0x6011A80 RVA=0x1078EB0");
    }

    [Token(Token = "0x6011A81")]
    [Address(RVA = "0x1079D30", Offset = "0x1078730", VA = "0x181079D30")]
    public Grid(Grid grid, CompoundItem parentItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A81 token=0x6011A81 RVA=0x1079D30");
    }

    [Token(Token = "0x6011A82")]
    [Address(RVA = "0x1079DE0", Offset = "0x10787E0", VA = "0x181079DE0")]
    public void RaiseResizeEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A82 token=0x6011A82 RVA=0x1079DE0");
    }

    [Token(Token = "0x6011A83")]
    [Address(RVA = "0x1079E10", Offset = "0x1078810", VA = "0x181079E10")]
    public IEnumerable<KeyValuePair<Item, LocationInGrid>> GetItemsInRect(IntRect rect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A83 token=0x6011A83 RVA=0x1079E10");
    }

    [Token(Token = "0x6011A84")]
    [Address(RVA = "0x1079F00", Offset = "0x1078900", VA = "0x181079F00")]
    private static bool IsInRect(Item item, LocationInGrid location, IntRect rect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A84 token=0x6011A84 RVA=0x1079F00");
    }

    [Token(Token = "0x6011A85")]
    [Address(RVA = "0x1079FE0", Offset = "0x10789E0", VA = "0x181079FE0")]
    private static bool IsConflicting(IntRect first, IntRect second)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A85 token=0x6011A85 RVA=0x1079FE0");
    }

    [Token(Token = "0x6011A86")]
    [Address(RVA = "0x107A010", Offset = "0x1078A10", VA = "0x18107A010", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A86 token=0x6011A86 RVA=0x107A010");
    }

    [Token(Token = "0x6011A87")]
    [Address(RVA = "0x107A0A0", Offset = "0x1078AA0", VA = "0x18107A0A0", Slot = "12")]
    public bool TryFindLocationForItem(Item item, out ItemAddress location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A87 token=0x6011A87 RVA=0x107A0A0");
    }

    [Token(Token = "0x6011A88")]
    [Address(RVA = "0x107A110", Offset = "0x1078B10", VA = "0x18107A110")]
    [CanBeNull]
    public GridItemAddress FindLocationForItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A88 token=0x6011A88 RVA=0x107A110");
    }

    [Token(Token = "0x6011A89")]
    [Address(RVA = "0x107A190", Offset = "0x1078B90", VA = "0x18107A190", Slot = "16")]
    public virtual GridItemAddress CreateItemAddress(LocationInGrid location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A89 token=0x6011A89 RVA=0x107A190");
    }

    [Token(Token = "0x6011A8A")]
    [Address(RVA = "0x107A200", Offset = "0x1078C00", VA = "0x18107A200", Slot = "9")]
    private ItemAddress EFT_002EInventoryLogic_002EIContainer_002ECreateItemAddress(ItemAddressDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A8A token=0x6011A8A RVA=0x107A200");
    }

    [Token(Token = "0x6011A8B")]
    [Address(RVA = "0x107A350", Offset = "0x1078D50", VA = "0x18107A350", Slot = "17")]
    public virtual bool CheckCompatibility(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A8B token=0x6011A8B RVA=0x107A350");
    }

    [Token(Token = "0x6011A8C")]
    [Address(RVA = "0x107A770", Offset = "0x1079170", VA = "0x18107A770")]
    public OperationResult<GridAddResult> AddAnywhere(Item item, EErrorHandlingType errorHandling)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A8C token=0x6011A8C RVA=0x107A770");
    }

    [Token(Token = "0x6011A8D")]
    [Address(RVA = "0x107A980", Offset = "0x1079380", VA = "0x18107A980")]
    public OperationResult<GridAddResult> Add(Item item, LocationInGrid location, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A8D token=0x6011A8D RVA=0x107A980");
    }

    [Token(Token = "0x6011A8E")]
    [Address(RVA = "0x107A9D0", Offset = "0x10793D0", VA = "0x18107A9D0")]
    public OperationResult<GridAddResult> AddItemWithoutRestrictions(Item item, LocationInGrid location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A8E token=0x6011A8E RVA=0x107A9D0");
    }

    [Token(Token = "0x6011A8F")]
    [Address(RVA = "0x107AA10", Offset = "0x1079410", VA = "0x18107AA10", Slot = "18")]
    protected virtual OperationResult<GridAddResult> AddInternal(Item item, LocationInGrid location, bool simulate, bool ignoreRestrictions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A8F token=0x6011A8F RVA=0x107AA10");
    }

    [Token(Token = "0x6011A90")]
    [Address(RVA = "0x107BE70", Offset = "0x107A870", VA = "0x18107BE70")]
    public OperationResult<ContainerRemoveResult> Remove(Item item, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A90 token=0x6011A90 RVA=0x107BE70");
    }

    [Token(Token = "0x6011A91")]
    [Address(RVA = "0x107BEB0", Offset = "0x107A8B0", VA = "0x18107BEB0")]
    public OperationResult<ContainerRemoveResult> RemoveWithoutRestrictions(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A91 token=0x6011A91 RVA=0x107BEB0");
    }

    [Token(Token = "0x6011A92")]
    [Address(RVA = "0x107BEF0", Offset = "0x107A8F0", VA = "0x18107BEF0", Slot = "19")]
    protected virtual OperationResult<ContainerRemoveResult> RemoveInternal(Item item, bool simulate, bool ignoreRestrictions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A92 token=0x6011A92 RVA=0x107BEF0");
    }

    [Token(Token = "0x6011A93")]
    [Address(RVA = "0x107C230", Offset = "0x107AC30", VA = "0x18107C230")]
    public void RemoveAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A93 token=0x6011A93 RVA=0x107C230");
    }

    [Token(Token = "0x6011A94")]
    [Address(RVA = "0x107C720", Offset = "0x107B120", VA = "0x18107C720")]
    public bool CanReplace(Item item, Item item1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A94 token=0x6011A94 RVA=0x107C720");
    }

    [Token(Token = "0x6011A95")]
    [Address(RVA = "0x107CD00", Offset = "0x107B700", VA = "0x18107CD00")]
    public OperationResult<IContainerResizeResult> Resize(Item item, IntVec2 oldSize, IntVec2 newSize, bool simulate = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A95 token=0x6011A95 RVA=0x107CD00");
    }

    [Token(Token = "0x6011A96")]
    [Address(RVA = "0x107D4A0", Offset = "0x107BEA0", VA = "0x18107D4A0")]
    [CanBeNull]
    public LocationInGrid GetItemLocation(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A96 token=0x6011A96 RVA=0x107D4A0");
    }

    [Token(Token = "0x6011A97")]
    [Address(RVA = "0x107D600", Offset = "0x107C000", VA = "0x18107D600")]
    public bool Contains(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A97 token=0x6011A97 RVA=0x107D600");
    }

    [Token(Token = "0x6011A98")]
    [Address(RVA = "0x107D6E0", Offset = "0x107C0E0", VA = "0x18107D6E0")]
    private bool HasFreeSpace(Item item, LocationInGrid location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A98 token=0x6011A98 RVA=0x107D6E0");
    }

    [Token(Token = "0x6011A99")]
    [Address(RVA = "0x107DE90", Offset = "0x107C890", VA = "0x18107DE90")]
    private bool CheckLayout(IntVec2 itemSize, LocationInGrid location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A99 token=0x6011A99 RVA=0x107DE90");
    }

    [Token(Token = "0x6011A9A")]
    [Address(RVA = "0x107E000", Offset = "0x107CA00", VA = "0x18107E000")]
    protected void SetLayout(Item item, LocationInGrid itemLocation, bool value, bool stretch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A9A token=0x6011A9A RVA=0x107E000");
    }

    [Token(Token = "0x6011A9B")]
    [Address(RVA = "0x107E0A0", Offset = "0x107CAA0", VA = "0x18107E0A0")]
    private void SetLayout(IntVec2 itemSize, LocationInGrid location, bool value, bool stretch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A9B token=0x6011A9B RVA=0x107E0A0");
    }

    [Token(Token = "0x6011A9C")]
    [Address(RVA = "0x107E600", Offset = "0x107D000", VA = "0x18107E600")]
    private bool LiesWithinGrid(IntVec2 size, LocationInGrid location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A9C token=0x6011A9C RVA=0x107E600");
    }

    [Token(Token = "0x6011A9D")]
    [Address(RVA = "0x107E6B0", Offset = "0x107D0B0", VA = "0x18107E6B0")]
    protected bool LiesWithinGrid(Item item, LocationInGrid location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A9D token=0x6011A9D RVA=0x107E6B0");
    }

    [Token(Token = "0x6011A9E")]
    [Address(RVA = "0x107E700", Offset = "0x107D100", VA = "0x18107E700")]
    public bool HasFreeSpaceForItems(IEnumerable<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A9E token=0x6011A9E RVA=0x107E700");
    }

    [Token(Token = "0x6011A9F")]
    [Address(RVA = "0x107EC80", Offset = "0x107D680", VA = "0x18107EC80", Slot = "20")]
    [CanBeNull]
    public virtual LocationInGrid FindFreeSpace(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A9F token=0x6011A9F RVA=0x107EC80");
    }

    [Token(Token = "0x6011AA0")]
    [Address(RVA = "0x107EDD0", Offset = "0x107D7D0", VA = "0x18107EDD0")]
    [CanBeNull]
    protected LocationInGrid FindFreeSpaceInGrid(int itemWidth, int itemHeight, ItemRotation rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AA0 token=0x6011AA0 RVA=0x107EDD0");
    }

    [Token(Token = "0x6011AA1")]
    [Address(RVA = "0x107EF10", Offset = "0x107D910", VA = "0x18107EF10")]
    private bool TryGetSecureContainerPerkRestriction(Item item, out string perkName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AA1 token=0x6011AA1 RVA=0x107EF10");
    }

    [Token(Token = "0x6011AA2")]
    [Address(RVA = "0x107F2C0", Offset = "0x107DCC0", VA = "0x18107F2C0")]
    private LocationInGrid GetFreeLocation(
        int itemMainSize,
        int itemSecondSize,
        ItemRotation rotation,
        int firstDimensionSize,
        int secondDimensionSize,
        List<int> firstDimensionSpaces,
        List<int> secondDimensionSpaces,
        bool invertDimensions = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AA2 token=0x6011AA2 RVA=0x107F2C0");
    }

    [Token(Token = "0x6011AA3")]
    [Address(RVA = "0x107F4D0", Offset = "0x107DED0", VA = "0x18107F4D0")]
    protected void FillSpaceBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AA3 token=0x6011AA3 RVA=0x107F4D0");
    }

    [Token(Token = "0x6011AA4")]
    [Address(RVA = "0x107F650", Offset = "0x107E050", VA = "0x18107F650")]
    private void PlaceItem(Item item, LocationInGrid location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AA4 token=0x6011AA4 RVA=0x107F650");
    }

    [Token(Token = "0x6011AA5")]
    [Address(RVA = "0x107F740", Offset = "0x107E140", VA = "0x18107F740")]
    protected void RemoveItem(Item item, LocationInGrid location, bool updateSpaceBuffer = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AA5 token=0x6011AA5 RVA=0x107F740");
    }

    [Token(Token = "0x6011AA6")]
    [Address(RVA = "0x107FA00", Offset = "0x107E400", VA = "0x18107FA00")]
    public void RevalidateSpaceBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AA6 token=0x6011AA6 RVA=0x107FA00");
    }

    [Token(Token = "0x6011AA7")]
    [Address(RVA = "0x1080290", Offset = "0x107EC90", VA = "0x181080290", Slot = "11")]
    public int GetHashSum()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AA7 token=0x6011AA7 RVA=0x1080290");
    }

    [Token(Token = "0x6011AA8")]
    [Address(RVA = "0x1080700", Offset = "0x107F100", VA = "0x181080700")]
    [CanBeNull]
    public Item GetItemAt(LocationInGrid location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AA8 token=0x6011AA8 RVA=0x1080700");
    }

    [Token(Token = "0x6011AA9")]
    [Address(RVA = "0x1080B10", Offset = "0x107F510", VA = "0x181080B10")]
    public void ClampSize(int preferredWidth, int preferredHeight, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AA9 token=0x6011AA9 RVA=0x1080B10");
    }
}

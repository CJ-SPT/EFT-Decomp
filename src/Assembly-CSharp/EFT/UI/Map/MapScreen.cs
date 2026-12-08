// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.Map;

[Token(Token = "0x20040D8")]
[UsedImplicitly]
public sealed class MapScreen : UIElement, SelectableItemContext.ISelectionContext
{
    [Token(Token = "0x20040D9")]
    public sealed class MapTabController : UIElementTabController<MapScreen>
    {
        [Token(Token = "0x40151A4")]
        [FieldOffset(Offset = "0x18")]
        private readonly Profile _profile;

        [Token(Token = "0x40151A5")]
        [FieldOffset(Offset = "0x20")]
        private readonly InventoryController _inventoryController;

        [Token(Token = "0x40151A6")]
        [FieldOffset(Offset = "0x28")]
        private readonly CompoundItem _container;

        [Token(Token = "0x6018BCD")]
        [Address(RVA = "0x1999890", Offset = "0x1998290", VA = "0x181999890")]
        public MapTabController(MapScreen mapTab, InventoryController inventoryController, CompoundItem container)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BCD token=0x6018BCD RVA=0x1999890");
        }

        [Token(Token = "0x6018BCE")]
        [Address(RVA = "0x19999E0", Offset = "0x19983E0", VA = "0x1819999E0", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BCE token=0x6018BCE RVA=0x19999E0");
        }
    }

    [Serializable]
    [Token(Token = "0x20040DA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40151A7")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40151A8")]
        [FieldOffset(Offset = "0x8")]
        public static Func<MapComponent, Item> _003C_003E9__15_0;

        [Token(Token = "0x6018BCF")]
        [Address(RVA = "0x1999A10", Offset = "0x1998410", VA = "0x181999A10")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BCF token=0x6018BCF RVA=0x1999A10");
        }

        [Token(Token = "0x6018BD0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BD0 token=0x6018BD0 RVA=0x6C2000");
        }

        [Token(Token = "0x6018BD1")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal Item _003CShow_003Eb__15_0(MapComponent x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BD1 token=0x6018BD1 RVA=0x9381A0");
        }
    }

    [Token(Token = "0x4015199")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<Item, bool> m_OnItemSelected;

    [Token(Token = "0x401519A")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private PocketMap _pocketMap;

    [Token(Token = "0x401519B")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private PocketMapMarkerManager _mapMarkerManager;

    [Token(Token = "0x401519C")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private MapMarkerWindow _markerWindow;

    [Token(Token = "0x401519D")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _mapBlock;

    [Token(Token = "0x401519E")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _emptyBlock;

    [Token(Token = "0x401519F")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private DropdownItemSelector _mapSelector;

    [Token(Token = "0x40151A0")]
    [FieldOffset(Offset = "0xA8")]
    private InventoryController _inventoryController;

    [Token(Token = "0x40151A1")]
    [FieldOffset(Offset = "0xB0")]
    private MapComponent _selectedMap;

    [Token(Token = "0x40151A2")]
    [FieldOffset(Offset = "0xB8")]
    private SelectableItemContext _itemContext;

    [Token(Token = "0x40151A3")]
    [FieldOffset(Offset = "0xC0")]
    private readonly HashSet<MapComponent> _availableMaps;

    [Token(Token = "0x14000502")]
    public event Action<Item, bool> OnItemSelected
    {
        [Token(Token = "0x6018BC0")]
        [Address(RVA = "0x1998940", Offset = "0x1997340", VA = "0x181998940", Slot = "19")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BC0 token=0x6018BC0 RVA=0x1998940"); }
        [Token(Token = "0x6018BC1")]
        [Address(RVA = "0x1998A50", Offset = "0x1997450", VA = "0x181998A50", Slot = "20")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BC1 token=0x6018BC1 RVA=0x1998A50"); }
    }

    [Token(Token = "0x6018BC2")]
    [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
    public void Init(MapComponent map)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BC2 token=0x6018BC2 RVA=0x722BD0");
    }

    [Token(Token = "0x6018BC3")]
    [Address(RVA = "0x1998B60", Offset = "0x1997560", VA = "0x181998B60")]
    public void Show(InventoryController inventoryController, CompoundItem container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BC3 token=0x6018BC3 RVA=0x1998B60");
    }

    [Token(Token = "0x6018BC4")]
    [Address(RVA = "0x1999140", Offset = "0x1997B40", VA = "0x181999140")]
    private void PickMapsFromCollection(IEnumerable<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BC4 token=0x6018BC4 RVA=0x1999140");
    }

    [Token(Token = "0x6018BC5")]
    [Address(RVA = "0x1466850", Offset = "0x1465250", VA = "0x181466850", Slot = "21")]
    private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsActive(
        ItemContext context,
        out string tooltip
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BC5 token=0x6018BC5 RVA=0x1466850");
    }

    [Token(Token = "0x6018BC6")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "22")]
    private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsSelected(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BC6 token=0x6018BC6 RVA=0x6C3680");
    }

    [Token(Token = "0x6018BC7")]
    [Address(RVA = "0x19993D0", Offset = "0x1997DD0", VA = "0x1819993D0", Slot = "23")]
    private void EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EToggleSelection(SelectableItemContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BC7 token=0x6018BC7 RVA=0x19993D0");
    }

    [Token(Token = "0x6018BC8")]
    [Address(RVA = "0x19994D0", Offset = "0x1997ED0", VA = "0x1819994D0")]
    private void SetSelectedMap(MapComponent map)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BC8 token=0x6018BC8 RVA=0x19994D0");
    }

    [Token(Token = "0x6018BC9")]
    [Address(RVA = "0x1999570", Offset = "0x1997F70", VA = "0x181999570")]
    private void ShowSelectedMap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BC9 token=0x6018BC9 RVA=0x1999570");
    }

    [Token(Token = "0x6018BCA")]
    [Address(RVA = "0x1999620", Offset = "0x1998020", VA = "0x181999620")]
    private void ShowMap(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BCA token=0x6018BCA RVA=0x1999620");
    }

    [Token(Token = "0x6018BCB")]
    [Address(RVA = "0x19996D0", Offset = "0x19980D0", VA = "0x1819996D0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BCB token=0x6018BCB RVA=0x19996D0");
    }

    [Token(Token = "0x6018BCC")]
    [Address(RVA = "0x19997C0", Offset = "0x19981C0", VA = "0x1819997C0")]
    public MapScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BCC token=0x6018BCC RVA=0x19997C0");
    }
}

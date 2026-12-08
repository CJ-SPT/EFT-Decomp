// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.WeaponModding;

[Token(Token = "0x2003E03")]
public sealed class ModdingScreenSlotView : UIElement
{
    [Token(Token = "0x2003E04")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x401407B")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Type, Sprite> _003C0_003E__LoadModIconSprite;
    }

    [Serializable]
    [Token(Token = "0x2003E05")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401407C")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401407D")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ItemFilter, IEnumerable<MongoID>> _003C_003E9__58_0;

        [Token(Token = "0x401407E")]
        [FieldOffset(Offset = "0x10")]
        public static Func<ItemFilter, bool> _003C_003E9__58_1;

        [Token(Token = "0x401407F")]
        [FieldOffset(Offset = "0x18")]
        public static Func<ItemFilter, IEnumerable<MongoID>> _003C_003E9__58_2;

        [Token(Token = "0x4014080")]
        [FieldOffset(Offset = "0x20")]
        public static Func<Sprite, bool> _003C_003E9__58_4;

        [Token(Token = "0x60178E8")]
        [Address(RVA = "0x17E62A0", Offset = "0x17E4CA0", VA = "0x1817E62A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178E8 token=0x60178E8 RVA=0x17E62A0");
        }

        [Token(Token = "0x60178E9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178E9 token=0x60178E9 RVA=0x6C2000");
        }

        [Token(Token = "0x60178EA")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal IEnumerable<MongoID> _003CSetFilters_003Eb__58_0(ItemFilter x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178EA token=0x60178EA RVA=0xAD7900");
        }

        [Token(Token = "0x60178EB")]
        [Address(RVA = "0x1082450", Offset = "0x1080E50", VA = "0x181082450")]
        internal bool _003CSetFilters_003Eb__58_1(ItemFilter f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178EB token=0x60178EB RVA=0x1082450");
        }

        [Token(Token = "0x60178EC")]
        [Address(RVA = "0x1082470", Offset = "0x1080E70", VA = "0x181082470")]
        internal IEnumerable<MongoID> _003CSetFilters_003Eb__58_2(ItemFilter x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178EC token=0x60178EC RVA=0x1082470");
        }

        [Token(Token = "0x60178ED")]
        [Address(RVA = "0x17E6340", Offset = "0x17E4D40", VA = "0x1817E6340")]
        internal bool _003CSetFilters_003Eb__58_4(Sprite sprite)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178ED token=0x60178ED RVA=0x17E6340");
        }
    }

    [Token(Token = "0x2003E06")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass44_0
    {
        [Token(Token = "0x4014081")]
        [FieldOffset(Offset = "0x10")]
        public ItemView itemView;

        [Token(Token = "0x60178EE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass44_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178EE token=0x60178EE RVA=0x6C2000");
        }

        [Token(Token = "0x60178EF")]
        [Address(RVA = "0x89FA60", Offset = "0x89E460", VA = "0x18089FA60")]
        internal void _003CCreateModdingItemView_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178EF token=0x60178EF RVA=0x89FA60");
        }
    }

    [Token(Token = "0x2003E07")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass58_0
    {
        [Token(Token = "0x4014082")]
        [FieldOffset(Offset = "0x10")]
        public IEnumerable<Type> excludeTypes;

        [Token(Token = "0x60178F0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass58_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178F0 token=0x60178F0 RVA=0x6C2000");
        }

        [Token(Token = "0x60178F1")]
        [Address(RVA = "0x17E6410", Offset = "0x17E4E10", VA = "0x1817E6410")]
        internal bool _003CSetFilters_003Eb__3(Type t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178F1 token=0x60178F1 RVA=0x17E6410");
        }
    }

    [Token(Token = "0x2003E08")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass58_1
    {
        [Token(Token = "0x4014083")]
        [FieldOffset(Offset = "0x10")]
        public Type t;

        [Token(Token = "0x60178F2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass58_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178F2 token=0x60178F2 RVA=0x6C2000");
        }

        [Token(Token = "0x60178F3")]
        [Address(RVA = "0x17E6530", Offset = "0x17E4F30", VA = "0x1817E6530")]
        internal bool _003CSetFilters_003Eb__5(Type excludeType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178F3 token=0x60178F3 RVA=0x17E6530");
        }
    }

    [Token(Token = "0x401405C")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Transform _filtersContainer;

    [Token(Token = "0x401405D")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _boneIcon;

    [Token(Token = "0x401405E")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RectTransform _slotCircleIcon;

    [Token(Token = "0x401405F")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private LineRenderer _lineRenderer;

    [Token(Token = "0x4014060")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _boneNamePanel;

    [Token(Token = "0x4014061")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TextMeshProUGUI _boneName;

    [Token(Token = "0x4014062")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private CanvasGroup _lockedBlockCanvasGroup;

    [Token(Token = "0x4014063")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Transform _lockedFade;

    [Token(Token = "0x4014064")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Image _boneNameBackground;

    [Token(Token = "0x4014065")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Button _dropDownButton;

    [Token(Token = "0x4014066")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private RectTransform _tooltipHoverArea;

    [Token(Token = "0x4014067")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private RectTransform _moddingItemContainer;

    [Token(Token = "0x4014068")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4014069")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private EmptyItemView _emptyItemViewTemplate;

    [Token(Token = "0x401406A")]
    [FieldOffset(Offset = "0xE0")]
    public RectTransform MenuAnchor;

    [Token(Token = "0x401406B")]
    [FieldOffset(Offset = "0xE8")]
    public TextMeshProUGUI DebugText;

    [Token(Token = "0x401406C")]
    [FieldOffset(Offset = "0xF0")]
    private CompoundItem _item;

    [Token(Token = "0x401406D")]
    [FieldOffset(Offset = "0xF8")]
    private DropDownMenu _menu;

    [Token(Token = "0x401406E")]
    [FieldOffset(Offset = "0x100")]
    private InventoryController _inventoryController;

    [Token(Token = "0x401406F")]
    [FieldOffset(Offset = "0x108")]
    private Transform _modBone;

    [Token(Token = "0x4014070")]
    [FieldOffset(Offset = "0x110")]
    private IItemObserverScreen _moddingScreen;

    [Token(Token = "0x4014071")]
    [FieldOffset(Offset = "0x118")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x4014072")]
    [FieldOffset(Offset = "0x120")]
    private bool _locked;

    [Token(Token = "0x4014073")]
    [FieldOffset(Offset = "0x128")]
    private Sprite _modOpenSprite;

    [Token(Token = "0x4014074")]
    [FieldOffset(Offset = "0x130")]
    private Sprite _modCloseSprite;

    [Token(Token = "0x4014075")]
    [FieldOffset(Offset = "0x138")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x4014076")]
    [FieldOffset(Offset = "0x140")]
    private ModdingSelectableItemContext _itemContext;

    [Token(Token = "0x4014077")]
    [FieldOffset(Offset = "0x148")]
    private Slot _slot;

    [Token(Token = "0x4014078")]
    [FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private Color Color__BackingField;

    [Token(Token = "0x4014079")]
    [FieldOffset(Offset = "0x160")]
    [CompilerGenerated]
    private EModClass ModClass__BackingField;

    [Token(Token = "0x401407A")]
    [FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private string BoneName__BackingField;

    [Token(Token = "0x17003B8A")]
    public Color Color
    {
        [Token(Token = "0x60178CC")]
        [Address(RVA = "0x72C8E0", Offset = "0x72B2E0", VA = "0x18072C8E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178CC token=0x60178CC RVA=0x72C8E0"); }
        [Token(Token = "0x60178CD")]
        [Address(RVA = "0x72C8F0", Offset = "0x72B2F0", VA = "0x18072C8F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178CD token=0x60178CD RVA=0x72C8F0"); }
    }

    [Token(Token = "0x17003B8B")]
    private bool UnacceptableCondition
    {
        [Token(Token = "0x60178CE")]
        [Address(RVA = "0x17E24E0", Offset = "0x17E0EE0", VA = "0x1817E24E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178CE token=0x60178CE RVA=0x17E24E0"); }
    }

    [Token(Token = "0x17003B8C")]
    private EModClass ModClass
    {
        [Token(Token = "0x60178CF")]
        [Address(RVA = "0x17E2540", Offset = "0x17E0F40", VA = "0x1817E2540")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060178CF nativeRVA=0x17E2540.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ModClass__BackingField;
        }
        [Token(Token = "0x60178D0")]
        [Address(RVA = "0x17E2550", Offset = "0x17E0F50", VA = "0x1817E2550")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060178D0 nativeRVA=0x17E2550.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ModClass__BackingField = value;
        }
    }

    [Token(Token = "0x17003B8D")]
    private string BoneName
    {
        [Token(Token = "0x60178D1")]
        [Address(RVA = "0x809770", Offset = "0x808170", VA = "0x180809770")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060178D1 nativeRVA=0x809770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BoneName__BackingField;
        }
        [Token(Token = "0x60178D2")]
        [Address(RVA = "0x809780", Offset = "0x808180", VA = "0x180809780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178D2 token=0x60178D2 RVA=0x809780"); }
    }

    [Token(Token = "0x60178D3")]
    [Address(RVA = "0x17E2560", Offset = "0x17E0F60", VA = "0x1817E2560")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178D3 token=0x60178D3 RVA=0x17E2560");
    }

    [Token(Token = "0x60178D4")]
    [Address(RVA = "0x17E2820", Offset = "0x17E1220", VA = "0x1817E2820")]
    public void Show(
        ModdingSelectableItemContext itemContext,
        IItemObserverScreen moddingScreen,
        Slot slot,
        CompoundItem item,
        DropDownMenu menu,
        Transform modBone,
        InventoryController inventoryController,
        ItemUiContext itemUiContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178D4 token=0x60178D4 RVA=0x17E2820");
    }

    [Token(Token = "0x60178D5")]
    [Address(RVA = "0x17E35E0", Offset = "0x17E1FE0", VA = "0x1817E35E0")]
    private void CreateModdingItemView(SelectableItemContext itemContext, Item item, ItemController itemController, Transform container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178D5 token=0x60178D5 RVA=0x17E35E0");
    }

    [Token(Token = "0x60178D6")]
    [Address(RVA = "0x17E39D0", Offset = "0x17E23D0", VA = "0x1817E39D0")]
    private void HoverEndHandler(PointerEventData pointerData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178D6 token=0x60178D6 RVA=0x17E39D0");
    }

    [Token(Token = "0x60178D7")]
    [Address(RVA = "0x17E3AA0", Offset = "0x17E24A0", VA = "0x1817E3AA0")]
    private void HoverStartHandler(PointerEventData pointerData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178D7 token=0x60178D7 RVA=0x17E3AA0");
    }

    [Token(Token = "0x60178D8")]
    [Address(RVA = "0x17E3D30", Offset = "0x17E2730", VA = "0x1817E3D30")]
    private void DropDownButtonClickHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178D8 token=0x60178D8 RVA=0x17E3D30");
    }

    [Token(Token = "0x60178D9")]
    [Address(RVA = "0x17E3DC0", Offset = "0x17E27C0", VA = "0x1817E3DC0")]
    public void SetLockedStatus(bool locked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178D9 token=0x60178D9 RVA=0x17E3DC0");
    }

    [Token(Token = "0x60178DA")]
    [Address(RVA = "0x17E3E40", Offset = "0x17E2840", VA = "0x1817E3E40")]
    private void MenuClosedHandler(ModdingScreenSlotView slotView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178DA token=0x60178DA RVA=0x17E3E40");
    }

    [Token(Token = "0x60178DB")]
    [Address(RVA = "0x17E3F80", Offset = "0x17E2980", VA = "0x1817E3F80")]
    private void MenuOpenHandler(ModdingScreenSlotView slotView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178DB token=0x60178DB RVA=0x17E3F80");
    }

    [Token(Token = "0x60178DC")]
    [Address(RVA = "0x17E41A0", Offset = "0x17E2BA0", VA = "0x1817E41A0")]
    private void SetMenuOpen(bool isOpen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178DC token=0x60178DC RVA=0x17E41A0");
    }

    [Token(Token = "0x60178DD")]
    [Address(RVA = "0x17E41F0", Offset = "0x17E2BF0", VA = "0x1817E41F0")]
    private void UpdateInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178DD token=0x60178DD RVA=0x17E41F0");
    }

    [Token(Token = "0x60178DE")]
    [Address(RVA = "0x17E48A0", Offset = "0x17E32A0", VA = "0x1817E48A0")]
    public void CheckVisibility(EModClass visibleClasses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178DE token=0x60178DE RVA=0x17E48A0");
    }

    [Token(Token = "0x60178DF")]
    [Address(RVA = "0x17E4940", Offset = "0x17E3340", VA = "0x1817E4940")]
    public void SetBoneScreenPosition(Vector2 boneScreenPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178DF token=0x60178DF RVA=0x17E4940");
    }

    [Token(Token = "0x60178E0")]
    [Address(RVA = "0x17E4C20", Offset = "0x17E3620", VA = "0x1817E4C20")]
    public void SetSlotScreenPosition(Vector2 slotScreenPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178E0 token=0x60178E0 RVA=0x17E4C20");
    }

    [Token(Token = "0x60178E1")]
    [Address(RVA = "0x17E4FA0", Offset = "0x17E39A0", VA = "0x1817E4FA0")]
    public Vector2 GetSlotScreenPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178E1 token=0x60178E1 RVA=0x17E4FA0");
    }

    [Token(Token = "0x60178E2")]
    [Address(RVA = "0x17E4FD0", Offset = "0x17E39D0", VA = "0x1817E4FD0")]
    public void SetDebugValue(string debugValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178E2 token=0x60178E2 RVA=0x17E4FD0");
    }

    [Token(Token = "0x60178E3")]
    [Address(RVA = "0x17E5000", Offset = "0x17E3A00", VA = "0x1817E5000")]
    private void SetFilters(Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178E3 token=0x60178E3 RVA=0x17E5000");
    }

    [Token(Token = "0x60178E4")]
    [Address(RVA = "0x17E5B20", Offset = "0x17E4520", VA = "0x1817E5B20")]
    private void ClearFilters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178E4 token=0x60178E4 RVA=0x17E5B20");
    }

    [Token(Token = "0x60178E5")]
    [Address(RVA = "0x17E5DD0", Offset = "0x17E47D0", VA = "0x1817E5DD0")]
    public void SetBoneIconActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178E5 token=0x60178E5 RVA=0x17E5DD0");
    }

    [Token(Token = "0x60178E6")]
    [Address(RVA = "0x17E5FA0", Offset = "0x17E49A0", VA = "0x1817E5FA0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178E6 token=0x60178E6 RVA=0x17E5FA0");
    }

    [Token(Token = "0x60178E7")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ModdingScreenSlotView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178E7 token=0x60178E7 RVA=0xBD6320");
    }
}

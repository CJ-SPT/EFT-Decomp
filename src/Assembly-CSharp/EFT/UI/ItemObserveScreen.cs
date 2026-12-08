// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using EFT.UI.WeaponModding;
using Il2CppDummyDll;
using JetBrains.Annotations;
using RenderStackStructure.HighlightStructure;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20039B9")]
public abstract class ItemObserveScreen<TScreenController, TScreen>
    : EftScreen<TScreenController, TScreen>,
        IItemObserverScreen,
        ModdingSelectableItemContext.IModdingSelectionContext,
        SelectableItemContext.ISelectionContext
    where TScreenController : EftScreenManager.EftScreenController<TScreenController, TScreen>
    where TScreen : EftScreen<TScreenController, TScreen>
{
    [Serializable]
    [Token(Token = "0x20039BA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40129F7")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40129F8")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Light, bool> _003C_003E9__38_0;

        [Token(Token = "0x40129F9")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Slot, bool> _003C_003E9__54_0;

        [Token(Token = "0x40129FA")]
        [FieldOffset(Offset = "0x0")]
        public static Comparison<KeyValuePair<float, ModdingScreenSlotView>> _003C_003E9__61_0;

        [Token(Token = "0x40129FB")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Light, bool> _003C_003E9__71_0;

        [Token(Token = "0x601616B")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601616B token=0x601616B RVA=unavailable");
        }

        [Token(Token = "0x601616C")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601616C token=0x601616C RVA=unavailable");
        }

        [Token(Token = "0x601616D")]
        internal bool _003CShow_003Eb__38_0(Light x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601616D token=0x601616D RVA=unavailable");
        }

        [Token(Token = "0x601616E")]
        internal bool _003CCreateModSlots_003Eb__54_0(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601616E token=0x601616E RVA=unavailable");
        }

        [Token(Token = "0x601616F")]
        internal int _003CUpdatePositions_003Eb__61_0(
            KeyValuePair<float, ModdingScreenSlotView> pair1,
            KeyValuePair<float, ModdingScreenSlotView> pair2
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601616F token=0x601616F RVA=unavailable");
        }

        [Token(Token = "0x6016170")]
        internal bool _003CClose_003Eb__71_0(Light x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016170 token=0x6016170 RVA=unavailable");
        }
    }

    [Token(Token = "0x20039BB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass52_0
    {
        [Token(Token = "0x40129FC")]
        [FieldOffset(Offset = "0x0")]
        public ItemObserveScreen<TScreenController, TScreen> _003C_003E4__this;

        [Token(Token = "0x40129FD")]
        [FieldOffset(Offset = "0x0")]
        public CompoundItem compoundItem;

        [Token(Token = "0x6016171")]
        public _003C_003Ec__DisplayClass52_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016171 token=0x6016171 RVA=unavailable");
        }

        [Token(Token = "0x6016172")]
        internal void _003CRefreshWeapon_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016172 token=0x6016172 RVA=unavailable");
        }

        [Token(Token = "0x6016173")]
        internal void _003CRefreshWeapon_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016173 token=0x6016173 RVA=unavailable");
        }

        [Token(Token = "0x6016174")]
        internal void _003CRefreshWeapon_003Eb__2(IResult error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016174 token=0x6016174 RVA=unavailable");
        }
    }

    [Token(Token = "0x20039BC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass67_0
    {
        [Token(Token = "0x40129FE")]
        [FieldOffset(Offset = "0x0")]
        public Vector2 center;

        [Token(Token = "0x6016175")]
        public _003C_003Ec__DisplayClass67_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016175 token=0x6016175 RVA=unavailable");
        }

        [Token(Token = "0x6016176")]
        internal Vector2 _003CProjectPointsOnEllipse_003Eb__0(Vector2 point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016176 token=0x6016176 RVA=unavailable");
        }
    }

    [Token(Token = "0x40129D8")]
    private const string NO_BUILD_SELECTED_TEXT = "NO BUILD SELECTED";

    [Token(Token = "0x40129D9")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private TextMeshProUGUI _weaponName;

    [Token(Token = "0x40129DA")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private DropDownMenu _menu;

    [Token(Token = "0x40129DB")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x40129DC")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private CameraViewporter _viewporter;

    [Token(Token = "0x40129DD")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private RectTransform _slotsContainer;

    [Token(Token = "0x40129DE")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private WeaponPreview _weaponPreview;

    [Token(Token = "0x40129DF")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private CharacteristicsPanel _characteristics;

    [Token(Token = "0x40129E0")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected Toggle[] ModClassToggles;

    [Token(Token = "0x40129E1")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private RectTransform _ellipseRect;

    [Token(Token = "0x40129E2")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x40129E3")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<Item, bool> m_OnItemSelected;

    [Token(Token = "0x40129E4")]
    [FieldOffset(Offset = "0x0")]
    public Camera LineCamera;

    [Token(Token = "0x40129E5")]
    [FieldOffset(Offset = "0x0")]
    [CanBeNull]
    protected Item Item;

    [Token(Token = "0x40129E6")]
    [FieldOffset(Offset = "0x0")]
    private Item _compareItem;

    [Token(Token = "0x40129E7")]
    [FieldOffset(Offset = "0x0")]
    protected readonly Dictionary<Transform, ModdingScreenSlotView> ModIcons;

    [Token(Token = "0x40129E8")]
    [FieldOffset(Offset = "0x0")]
    protected EModClass VisibleModClasses;

    [Token(Token = "0x40129E9")]
    [FieldOffset(Offset = "0x0")]
    protected bool RefreshingWeapon;

    [Token(Token = "0x40129EA")]
    [FieldOffset(Offset = "0x0")]
    protected ItemUiContext _itemUiContext;

    [Token(Token = "0x40129EB")]
    [FieldOffset(Offset = "0x0")]
    private Slot[] _cachedSlots;

    [Token(Token = "0x40129EC")]
    [FieldOffset(Offset = "0x0")]
    private ModdingScreenSlotView _slotView;

    [Token(Token = "0x40129ED")]
    [FieldOffset(Offset = "0x0")]
    private readonly EllipseCalculator _ellipseCalculator;

    [Token(Token = "0x40129EE")]
    [FieldOffset(Offset = "0x0")]
    private DropdownManipulation _manipulation;

    [Token(Token = "0x40129EF")]
    [FieldOffset(Offset = "0x0")]
    private bool _isRotating;

    [Token(Token = "0x40129F0")]
    [FieldOffset(Offset = "0x0")]
    private bool _isHighlightOverriden;

    [Token(Token = "0x40129F1")]
    [FieldOffset(Offset = "0x0")]
    private Vector2 _center;

    [Token(Token = "0x40129F2")]
    [FieldOffset(Offset = "0x0")]
    private Light[] _universeLights;

    [Token(Token = "0x40129F3")]
    [FieldOffset(Offset = "0x0")]
    private Transform[] _modTransforms;

    [Token(Token = "0x40129F4")]
    [FieldOffset(Offset = "0x0")]
    private IHighlight _meshHighlighter;

    [Token(Token = "0x40129F5")]
    [FieldOffset(Offset = "0x0")]
    private ModdingSelectableItemContext _itemContext;

    [Token(Token = "0x40129F6")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private InventoryController InventoryController__BackingField;

    [Token(Token = "0x17003924")]
    protected InventoryController InventoryController
    {
        [Token(Token = "0x6016140")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016140 token=0x6016140 RVA=unavailable"); }
        [Token(Token = "0x6016141")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016141 token=0x6016141 RVA=unavailable"); }
    }

    [Token(Token = "0x1400046D")]
    public event Action<Item, bool> OnItemSelected
    {
        [Token(Token = "0x601613E")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601613E token=0x601613E RVA=unavailable"); }
        [Token(Token = "0x601613F")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601613F token=0x601613F RVA=unavailable"); }
    }

    [Token(Token = "0x6016142")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016142 token=0x6016142 RVA=unavailable");
    }

    [Token(Token = "0x6016143")]
    protected abstract DropdownManipulation CreateBuildManipulation();

    [Token(Token = "0x6016144")]
    protected void Show([CanBeNull] Item item, InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016144 token=0x6016144 RVA=unavailable");
    }

    [Token(Token = "0x6016145")]
    protected void UpdateManipulation(DropdownManipulation manipulation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016145 token=0x6016145 RVA=unavailable");
    }

    [Token(Token = "0x6016146")]
    private EEditBuildItemAvailability EFT_002EInventoryLogic_002EModdingSelectableItemContext_002EIModdingSelectionContext_002EGetItemAvailability(
        Item item
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016146 token=0x6016146 RVA=unavailable");
    }

    [Token(Token = "0x6016147")]
    private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsActive(
        ItemContext context,
        out string tooltip
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016147 token=0x6016147 RVA=unavailable");
    }

    [Token(Token = "0x6016148")]
    private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsSelected(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016148 token=0x6016148 RVA=unavailable");
    }

    [Token(Token = "0x6016149")]
    private void EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EToggleSelection(SelectableItemContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016149 token=0x6016149 RVA=unavailable");
    }

    [Token(Token = "0x601614A")]
    private void EFT_002EInventoryLogic_002EModdingSelectableItemContext_002EIModdingSelectionContext_002EHighlight(
        ModdingSelectableItemContext context,
        bool selected
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601614A token=0x601614A RVA=unavailable");
    }

    [Token(Token = "0x601614B")]
    private IEnumerable<Item> EFT_002EInventoryLogic_002EModdingSelectableItemContext_002EIModdingSelectionContext_002EGetAllItems(
        Slot slot
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601614B token=0x601614B RVA=unavailable");
    }

    [Token(Token = "0x601614C")]
    protected virtual void UpdateItem([CanBeNull] Item newItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601614C token=0x601614C RVA=unavailable");
    }

    [Token(Token = "0x601614D")]
    public Vector3 ScreenToWorldPoint(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601614D token=0x601614D RVA=unavailable");
    }

    [Token(Token = "0x601614E")]
    private void OnResetCompare(Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601614E token=0x601614E RVA=unavailable");
    }

    [Token(Token = "0x601614F")]
    private void OnCompareRequested(Slot slot, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601614F token=0x601614F RVA=unavailable");
    }

    [Token(Token = "0x6016150")]
    protected virtual void WeaponUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016150 token=0x6016150 RVA=unavailable");
    }

    [Token(Token = "0x6016151")]
    protected virtual void CheckForVitalParts()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016151 token=0x6016151 RVA=unavailable");
    }

    [Token(Token = "0x6016152")]
    protected void RefreshWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016152 token=0x6016152 RVA=unavailable");
    }

    [Token(Token = "0x6016153")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016153 token=0x6016153 RVA=unavailable");
    }

    [Token(Token = "0x6016154")]
    private void CreateModSlots(CompoundItem weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016154 token=0x6016154 RVA=unavailable");
    }

    [Token(Token = "0x6016155")]
    private void CreateModSlotViews(CompoundItem weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016155 token=0x6016155 RVA=unavailable");
    }

    [Token(Token = "0x6016156")]
    private void ClearModSlots()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016156 token=0x6016156 RVA=unavailable");
    }

    [Token(Token = "0x6016157")]
    protected virtual void ToggleChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016157 token=0x6016157 RVA=unavailable");
    }

    [Token(Token = "0x6016158")]
    public void HighlightMod(Transform modTransform, Color color, bool overriding = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016158 token=0x6016158 RVA=unavailable");
    }

    [Token(Token = "0x6016159")]
    public void HideModHighlight(bool overriding = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016159 token=0x6016159 RVA=unavailable");
    }

    [Token(Token = "0x601615A")]
    private void UpdateNameLabel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601615A token=0x601615A RVA=unavailable");
    }

    [Token(Token = "0x601615B")]
    protected void UpdatePositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601615B token=0x601615B RVA=unavailable");
    }

    [Token(Token = "0x601615C")]
    private static Vector2[] CastPointsOnEllipse(Vector2[] points, Vector2 center, float a, float b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601615C token=0x601615C RVA=unavailable");
    }

    [Token(Token = "0x601615D")]
    private static float GetAngleFromCoords(Vector2 point, Vector2 center, float a, float b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601615D token=0x601615D RVA=unavailable");
    }

    [Token(Token = "0x601615E")]
    private static Vector2 GetCoordsFromAngle(float angle, Vector2 center, float a, float b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601615E token=0x601615E RVA=unavailable");
    }

    [Token(Token = "0x601615F")]
    private float GetEllipticalPosition(float angle, float a, float b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601615F token=0x601615F RVA=unavailable");
    }

    [Token(Token = "0x6016160")]
    private float InverseEllipticalPosition(float pos, float a, float b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016160 token=0x6016160 RVA=unavailable");
    }

    [Token(Token = "0x6016161")]
    private static Vector2[] ProjectPointsOnEllipse(Vector2[] points, Vector2 center, float a, float b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016161 token=0x6016161 RVA=unavailable");
    }

    [Token(Token = "0x6016162")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016162 token=0x6016162 RVA=unavailable");
    }

    [Token(Token = "0x6016163")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016163 token=0x6016163 RVA=unavailable");
    }

    [Token(Token = "0x6016164")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016164 token=0x6016164 RVA=unavailable");
    }

    [Token(Token = "0x6016165")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016165 token=0x6016165 RVA=unavailable");
    }

    [Token(Token = "0x6016166")]
    protected ItemObserveScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016166 token=0x6016166 RVA=unavailable");
    }

    [Token(Token = "0x6016167")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__36_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016167 token=0x6016167 RVA=unavailable");
    }

    [Token(Token = "0x6016168")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__36_1(PointerEventData pointerData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016168 token=0x6016168 RVA=unavailable");
    }

    [Token(Token = "0x6016169")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__36_2(PointerEventData pointerData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016169 token=0x6016169 RVA=unavailable");
    }

    [Token(Token = "0x601616A")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__36_3(bool x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601616A token=0x601616A RVA=unavailable");
    }
}

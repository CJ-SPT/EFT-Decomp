// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EE8")]
public sealed class DraggedItemView : MonoBehaviour
{
    [Token(Token = "0x40145A9")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Image _mainImage;

    [Token(Token = "0x40145AA")]
    [FieldOffset(Offset = "0x28")]
    private Item _item;

    [Token(Token = "0x40145AB")]
    [FieldOffset(Offset = "0x30")]
    private ItemIcon _itemIcon;

    [Token(Token = "0x40145AC")]
    [FieldOffset(Offset = "0x38")]
    private Action _iconSubscription;

    [Token(Token = "0x40145AD")]
    [FieldOffset(Offset = "0x40")]
    private RectTransform _rectTransform;

    [Token(Token = "0x40145AE")]
    [FieldOffset(Offset = "0x48")]
    private ItemUiContext _uiContext;

    [Token(Token = "0x40145AF")]
    [FieldOffset(Offset = "0x50")]
    private IContainerView _currentContainerUnderCursor;

    [Token(Token = "0x40145B0")]
    [FieldOffset(Offset = "0x58")]
    private ItemContext _currentTargetItemContext;

    [Token(Token = "0x40145B1")]
    [FieldOffset(Offset = "0x60")]
    private LocationInGrid _currentLocationInGrid;

    [Token(Token = "0x40145B2")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private DragItemContext ItemContext__BackingField;

    [Token(Token = "0x40145B3")]
    [FieldOffset(Offset = "0x70")]
    private ScrollRect _scroll;

    [Token(Token = "0x40145B4")]
    [FieldOffset(Offset = "0x78")]
    private Vector2 _scrollDifNormalized;

    [Token(Token = "0x40145B5")]
    [FieldOffset(Offset = "0x80")]
    private double? _scrollTime;

    [Token(Token = "0x17003C44")]
    public DragItemContext ItemContext
    {
        [Token(Token = "0x6017F41")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017F41 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemContext__BackingField;
        }
        [Token(Token = "0x6017F42")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F42 token=0x6017F42 RVA=0x722840"); }
    }

    [Token(Token = "0x17003C45")]
    private RectTransform RectTransform
    {
        [Token(Token = "0x6017F43")]
        [Address(RVA = "0x185BDE0", Offset = "0x185A7E0", VA = "0x18185BDE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F43 token=0x6017F43 RVA=0x185BDE0"); }
    }

    [Token(Token = "0x6017F44")]
    [Address(RVA = "0x185BF70", Offset = "0x185A970", VA = "0x18185BF70")]
    public static DraggedItemView Create(
        ItemContext originalItemContext,
        ItemRotation itemRotation,
        Color imageColor,
        ItemUiContext itemUiContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F44 token=0x6017F44 RVA=0x185BF70");
    }

    [Token(Token = "0x6017F45")]
    [Address(RVA = "0x185BFF0", Offset = "0x185A9F0", VA = "0x18185BFF0")]
    private DraggedItemView Construct(
        ItemContext originalItemContext,
        ItemRotation itemRotation,
        Color imageColor,
        ItemUiContext itemUiContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F45 token=0x6017F45 RVA=0x185BFF0");
    }

    [Token(Token = "0x6017F46")]
    [Address(RVA = "0x185C580", Offset = "0x185AF80", VA = "0x18185C580")]
    public void UpdateTargetUnderCursor(IContainerView containerUnderCursor, ItemContext itemUnderCursor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F46 token=0x6017F46 RVA=0x185C580");
    }

    [Token(Token = "0x6017F47")]
    [Address(RVA = "0x185C8D0", Offset = "0x185B2D0", VA = "0x18185C8D0")]
    public void Kill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F47 token=0x6017F47 RVA=0x185C8D0");
    }

    [Token(Token = "0x6017F48")]
    [Address(RVA = "0x185CB00", Offset = "0x185B500", VA = "0x18185CB00")]
    private void OnIconChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F48 token=0x6017F48 RVA=0x185CB00");
    }

    [Token(Token = "0x6017F49")]
    [Address(RVA = "0x185CC50", Offset = "0x185B650", VA = "0x18185CC50")]
    private void RotateItem(ItemRotation rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F49 token=0x6017F49 RVA=0x185CC50");
    }

    [Token(Token = "0x6017F4A")]
    [Address(RVA = "0x185CE70", Offset = "0x185B870", VA = "0x18185CE70")]
    public void OnDrag(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F4A token=0x6017F4A RVA=0x185CE70");
    }

    [Token(Token = "0x6017F4B")]
    [Address(RVA = "0x185D270", Offset = "0x185BC70", VA = "0x18185D270")]
    private void SetInCenter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F4B token=0x6017F4B RVA=0x185D270");
    }

    [Token(Token = "0x6017F4C")]
    [Address(RVA = "0x185D380", Offset = "0x185BD80", VA = "0x18185D380")]
    private void TryScroll(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F4C token=0x6017F4C RVA=0x185D380");
    }

    [Token(Token = "0x6017F4D")]
    [Address(RVA = "0x185DAC0", Offset = "0x185C4C0", VA = "0x18185DAC0")]
    private void UpdateScroll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F4D token=0x6017F4D RVA=0x185DAC0");
    }

    [Token(Token = "0x6017F4E")]
    [Address(RVA = "0x185DE10", Offset = "0x185C810", VA = "0x18185DE10")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F4E token=0x6017F4E RVA=0x185DE10");
    }

    [Token(Token = "0x6017F4F")]
    [Address(RVA = "0x185E160", Offset = "0x185CB60", VA = "0x18185E160")]
    private void UpdateRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F4F token=0x6017F4F RVA=0x185E160");
    }

    [Token(Token = "0x6017F50")]
    [Address(RVA = "0x185E290", Offset = "0x185CC90", VA = "0x18185E290")]
    private void RotateAccordingUnderCursorContext(ItemRotation targetRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F50 token=0x6017F50 RVA=0x185E290");
    }

    [Token(Token = "0x6017F51")]
    [Address(RVA = "0x185E2C0", Offset = "0x185CCC0", VA = "0x18185E2C0")]
    private void RotateByInput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F51 token=0x6017F51 RVA=0x185E2C0");
    }

    [Token(Token = "0x6017F52")]
    [Address(RVA = "0x185E480", Offset = "0x185CE80", VA = "0x18185E480")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F52 token=0x6017F52 RVA=0x185E480");
    }

    [Token(Token = "0x6017F53")]
    [Address(RVA = "0x185E4E0", Offset = "0x185CEE0", VA = "0x18185E4E0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F53 token=0x6017F53 RVA=0x185E4E0");
    }

    [Token(Token = "0x6017F54")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public DraggedItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F54 token=0x6017F54 RVA=0x6C3700");
    }
}

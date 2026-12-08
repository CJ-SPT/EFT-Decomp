// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;
using EFT.SeasonBP;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FAC")]
public abstract class BattlePassBaseItemView : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x4014A77")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _activeIcon;

    [Token(Token = "0x4014A78")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _inactiveIcon;

    [Token(Token = "0x4014A79")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Color32 _completeColor;

    [Token(Token = "0x4014A7A")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    private Color32 _incompleteColor;

    [Token(Token = "0x4014A7B")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TMP_Text _countField;

    [Token(Token = "0x4014A7C")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private List<GameObject> _completeObjects;

    [Token(Token = "0x4014A7D")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private List<GameObject> _incompleteObjects;

    [Token(Token = "0x4014A7E")]
    [FieldOffset(Offset = "0xA0")]
    private BattlePassDocumentScheme _document;

    [Token(Token = "0x4014A7F")]
    [FieldOffset(Offset = "0xA8")]
    private IImageLoader _imageLoader;

    [Token(Token = "0x4014A80")]
    [FieldOffset(Offset = "0xB0")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x4014A81")]
    [FieldOffset(Offset = "0xB8")]
    private CancellationToken _tooltipCloseToken;

    [Token(Token = "0x4014A82")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private BattlePassController Controller__BackingField;

    [Token(Token = "0x17003CC5")]
    protected BattlePassController Controller
    {
        [Token(Token = "0x60184B7")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060184B7 nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Controller__BackingField;
        }
        [Token(Token = "0x60184B8")]
        [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184B8 token=0x60184B8 RVA=0x722CB0"); }
    }

    [Token(Token = "0x60184B9")]
    [Address(RVA = "0x18EC750", Offset = "0x18EB150", VA = "0x1818EC750")]
    protected void ShowInternal(BattlePassDocumentScheme document, BattlePassController controller, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184B9 token=0x60184B9 RVA=0x18EC750");
    }

    [Token(Token = "0x60184BA")]
    [Address(RVA = "0x18ECBD0", Offset = "0x18EB5D0", VA = "0x1818ECBD0", Slot = "21")]
    protected virtual int GetItemsCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184BA token=0x60184BA RVA=0x18ECBD0");
    }

    [Token(Token = "0x60184BB")]
    protected abstract string GetCountText(int itemsCount);

    [Token(Token = "0x60184BC")]
    protected abstract bool IsActive(int itemsCount);

    [Token(Token = "0x60184BD")]
    [Address(RVA = "0x18ECE00", Offset = "0x18EB800", VA = "0x1818ECE00")]
    protected void ItemsChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184BD token=0x60184BD RVA=0x18ECE00");
    }

    [Token(Token = "0x60184BE")]
    [Address(RVA = "0x18ED320", Offset = "0x18EBD20", VA = "0x1818ED320")]
    private void ShowTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184BE token=0x60184BE RVA=0x18ED320");
    }

    [Token(Token = "0x60184BF")]
    [Address(RVA = "0x18ED420", Offset = "0x18EBE20", VA = "0x1818ED420")]
    private void CloseTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184BF token=0x60184BF RVA=0x18ED420");
    }

    [Token(Token = "0x60184C0")]
    [Address(RVA = "0x18ED320", Offset = "0x18EBD20", VA = "0x1818ED320", Slot = "19")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter(PointerEventData _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184C0 token=0x60184C0 RVA=0x18ED320");
    }

    [Token(Token = "0x60184C1")]
    [Address(RVA = "0x18ED420", Offset = "0x18EBE20", VA = "0x1818ED420", Slot = "20")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit(PointerEventData _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184C1 token=0x60184C1 RVA=0x18ED420");
    }

    [Token(Token = "0x60184C2")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    protected BattlePassBaseItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184C2 token=0x60184C2 RVA=0xBD6320");
    }

    [Token(Token = "0x60184C3")]
    [Address(RVA = "0x18ED4D0", Offset = "0x18EBED0", VA = "0x1818ED4D0")]
    [CompilerGenerated]
    private void _003CShowInternal_003Eg__ItemsCountHandler_007C15_0(BattlePassItem changedItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184C3 token=0x60184C3 RVA=0x18ED4D0");
    }
}

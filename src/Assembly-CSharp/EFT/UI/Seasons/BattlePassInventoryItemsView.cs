// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.SeasonBP;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FC8")]
public sealed class BattlePassInventoryItemsView : UIElement
{
    [Token(Token = "0x4014B1E")]
    private const string BATTLE_PASS_DOCUMENTS_TOOLTIP = "UI/BattlePass/DocsTooltip{0}{1}{2}{3}{4}{5}{6}";

    [Token(Token = "0x4014B1F")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private BattlePassInventoryItemView _itemViewTemplate;

    [Token(Token = "0x4014B20")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private List<RectTransform> _itemContainers;

    [Token(Token = "0x4014B21")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RectTransform _poolContainer;

    [Token(Token = "0x4014B22")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private BattlePassUniversalItemView _universalDocView;

    [Token(Token = "0x4014B23")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private MouseEventPropagator _hintRaycastTarget;

    [Token(Token = "0x4014B24")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TMP_Text _limitField;

    [Token(Token = "0x4014B25")]
    [FieldOffset(Offset = "0xA0")]
    private readonly Dictionary<BattlePassDocumentScheme, BattlePassInventoryItemView> _itemViews;

    [Token(Token = "0x4014B26")]
    [FieldOffset(Offset = "0xA8")]
    private UiElementPool<BattlePassInventoryItemView> _viewPool;

    [Token(Token = "0x4014B27")]
    [FieldOffset(Offset = "0xB0")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x4014B28")]
    [FieldOffset(Offset = "0xB8")]
    private CancellationToken _tooltipCloseToken;

    [Token(Token = "0x4014B29")]
    [FieldOffset(Offset = "0xC0")]
    private BattlePass _battlePass;

    [Token(Token = "0x4014B2A")]
    [FieldOffset(Offset = "0xC8")]
    private long _tooltipTimeLeftSeconds;

    [Token(Token = "0x17003CCA")]
    private bool IsOwnTooltipActive
    {
        [Token(Token = "0x601853E")]
        [Address(RVA = "0x18FB820", Offset = "0x18FA220", VA = "0x1818FB820")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601853E token=0x601853E RVA=0x18FB820"); }
    }

    [Token(Token = "0x601853D")]
    [Address(RVA = "0x18FB170", Offset = "0x18F9B70", VA = "0x1818FB170")]
    public void Show(BattlePassController controller, BattlePass battlePass, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601853D token=0x601853D RVA=0x18FB170");
    }

    [Token(Token = "0x601853F")]
    [Address(RVA = "0x18FB8C0", Offset = "0x18FA2C0", VA = "0x1818FB8C0")]
    private void ShowTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601853F token=0x601853F RVA=0x18FB8C0");
    }

    [Token(Token = "0x6018540")]
    [Address(RVA = "0x18FB9E0", Offset = "0x18FA3E0", VA = "0x1818FB9E0")]
    private void CloseTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018540 token=0x6018540 RVA=0x18FB9E0");
    }

    [Token(Token = "0x6018541")]
    [Address(RVA = "0x18FBB70", Offset = "0x18FA570", VA = "0x1818FBB70")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018541 token=0x6018541 RVA=0x18FBB70");
    }

    [Token(Token = "0x6018542")]
    [Address(RVA = "0x18FBCB0", Offset = "0x18FA6B0", VA = "0x1818FBCB0")]
    private long GetTooltipTimeLeftSeconds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018542 token=0x6018542 RVA=0x18FBCB0");
    }

    [Token(Token = "0x6018543")]
    [Address(RVA = "0x18FBDD0", Offset = "0x18FA7D0", VA = "0x1818FBDD0")]
    private string GetTooltipText(long timeLeftSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018543 token=0x6018543 RVA=0x18FBDD0");
    }

    [Token(Token = "0x6018544")]
    [Address(RVA = "0x18FC1D0", Offset = "0x18FABD0", VA = "0x1818FC1D0")]
    private void UpdateItems(BattlePassController controller, BattlePass battlePass, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018544 token=0x6018544 RVA=0x18FC1D0");
    }

    [Token(Token = "0x6018545")]
    [Address(RVA = "0x18FC950", Offset = "0x18FB350", VA = "0x1818FC950")]
    public BattlePassInventoryItemsView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018545 token=0x6018545 RVA=0x18FC950");
    }

    [Token(Token = "0x6018546")]
    [Address(RVA = "0x18FB8C0", Offset = "0x18FA2C0", VA = "0x1818FB8C0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__13_0(PointerEventData _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018546 token=0x6018546 RVA=0x18FB8C0");
    }

    [Token(Token = "0x6018547")]
    [Address(RVA = "0x18FB9E0", Offset = "0x18FA3E0", VA = "0x1818FB9E0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__13_1(PointerEventData _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018547 token=0x6018547 RVA=0x18FB9E0");
    }
}

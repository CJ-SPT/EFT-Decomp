// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.Hideout;

[Token(Token = "0x2002556")]
public sealed class FarmingView : ProduceViewBase<BitcoinProducer, ProductionScheme>
{
    [Token(Token = "0x400D236")]
    private const float INTERVAL_SECONDS = 0.5f;

    [Token(Token = "0x400D237")]
    private const string STASH_ITEMS_FORMAT = "<color=#c5c3b2>{0}</color>\n({1})";

    [Token(Token = "0x400D238")]
    private const string INSTALLED_ITEMS_FORMAT = "<color=#c5c3b2><b>{0}</b></color>/{1}";

    [Token(Token = "0x400D239")]
    [FieldOffset(Offset = "0x0")]
    private static readonly string _farmingKey;

    [Token(Token = "0x400D23A")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private HideoutItemViewFactory _stashItemIconViewFactory;

    [Token(Token = "0x400D23B")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private HideoutItemViewFactory _installedIconViewFactory;

    [Token(Token = "0x400D23C")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private HideoutItemViewFactory _resultItemIconViewFactory;

    [Token(Token = "0x400D23D")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private GameObject _productionPercentagesPanel;

    [Token(Token = "0x400D23E")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private TextMeshProUGUI _productionPercentages;

    [Token(Token = "0x400D23F")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private DefaultUIButton _getItemsButton;

    [Token(Token = "0x400D240")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private TextMeshProUGUI _productionStatus;

    [Token(Token = "0x400D241")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private GameObject _statusContainer;

    [Token(Token = "0x400D242")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private Button _setAllButton;

    [Token(Token = "0x400D243")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Button _setOneButton;

    [Token(Token = "0x400D244")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private Button _removeButton;

    [Token(Token = "0x400D245")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private CanvasGroup[] _addButtonsCanvases;

    [Token(Token = "0x400D246")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private CanvasGroup[] _removeButtonsCanvases;

    [Token(Token = "0x400D247")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    private GameObject _loaderPanel;

    [Token(Token = "0x400D248")]
    [FieldOffset(Offset = "0x138")]
    [SerializeField]
    private new Dictionary<EProductionState, List<GameObject>> _stateActiveObjects;

    [Token(Token = "0x400D249")]
    [FieldOffset(Offset = "0x140")]
    private bool _requestInProgress;

    [Token(Token = "0x400D24A")]
    [FieldOffset(Offset = "0x148")]
    private DateTime _lastTimerUpdate;

    [Token(Token = "0x170021C5")]
    protected override bool ShowItemsListWindow
    {
        [Token(Token = "0x600EA4B")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "20")]
        get
        {
            // Reimplemented token=0x0600EA4B nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600EA4C")]
    [Address(RVA = "0xD24320", Offset = "0xD22D20", VA = "0x180D24320")]
    public void Show(
        ItemUiContext itemUiContext,
        InventoryController inventoryController,
        ProductionScheme scheme,
        BitcoinProducer producer,
        Action<string> getProducedItems
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA4C token=0x600EA4C RVA=0xD24320");
    }

    [Token(Token = "0x600EA4D")]
    [Address(RVA = "0xD24870", Offset = "0xD23270", VA = "0x180D24870", Slot = "21")]
    public override void UpdateView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA4D token=0x600EA4D RVA=0xD24870");
    }

    [Token(Token = "0x600EA4E")]
    [Address(RVA = "0xD24970", Offset = "0xD23370", VA = "0x180D24970")]
    private void RemoveSupply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA4E token=0x600EA4E RVA=0xD24970");
    }

    [Token(Token = "0x600EA4F")]
    [Address(RVA = "0xD24A40", Offset = "0xD23440", VA = "0x180D24A40")]
    private void InstallOneSupplies()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA4F token=0x600EA4F RVA=0xD24A40");
    }

    [Token(Token = "0x600EA50")]
    [Address(RVA = "0xD24B10", Offset = "0xD23510", VA = "0x180D24B10")]
    private void InstallAllSupplies()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA50 token=0x600EA50 RVA=0xD24B10");
    }

    [Token(Token = "0x600EA51")]
    [Address(RVA = "0xD24BE0", Offset = "0xD235E0", VA = "0x180D24BE0")]
    private void RequestCompleteHandler(IResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA51 token=0x600EA51 RVA=0xD24BE0");
    }

    [Token(Token = "0x600EA52")]
    [Address(RVA = "0xD24C00", Offset = "0xD23600", VA = "0x180D24C00")]
    private void UpdateSuppliesText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA52 token=0x600EA52 RVA=0xD24C00");
    }

    [Token(Token = "0x600EA53")]
    [Address(RVA = "0xD24E30", Offset = "0xD23830", VA = "0x180D24E30")]
    private void UpdateButtonsActivenessAndText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA53 token=0x600EA53 RVA=0xD24E30");
    }

    [Token(Token = "0x600EA54")]
    [Address(RVA = "0xD25540", Offset = "0xD23F40", VA = "0x180D25540")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA54 token=0x600EA54 RVA=0xD25540");
    }

    [Token(Token = "0x600EA55")]
    [Address(RVA = "0xD256C0", Offset = "0xD240C0", VA = "0x180D256C0")]
    private void UpdateProducingInfo(ProducingItemController producingItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA55 token=0x600EA55 RVA=0xD256C0");
    }

    [Token(Token = "0x600EA56")]
    [Address(RVA = "0xD258E0", Offset = "0xD242E0", VA = "0x180D258E0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA56 token=0x600EA56 RVA=0xD258E0");
    }

    [Token(Token = "0x600EA57")]
    [Address(RVA = "0xD25BA0", Offset = "0xD245A0", VA = "0x180D25BA0")]
    public FarmingView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA57 token=0x600EA57 RVA=0xD25BA0");
    }

    [Token(Token = "0x600EA58")]
    [Address(RVA = "0xD25BE0", Offset = "0xD245E0", VA = "0x180D25BE0")]
    static FarmingView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA58 token=0x600EA58 RVA=0xD25BE0");
    }

    [Token(Token = "0x600EA59")]
    [Address(RVA = "0xD25CF0", Offset = "0xD246F0", VA = "0x180D25CF0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__23_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA59 token=0x600EA59 RVA=0xD25CF0");
    }
}

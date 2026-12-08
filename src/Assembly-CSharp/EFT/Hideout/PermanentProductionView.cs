// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002557")]
[UsedImplicitly]
public sealed class PermanentProductionView : ProduceViewBase<PermanentProducer, ProductionScheme>
{
    [Serializable]
    [Token(Token = "0x2002558")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D258")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D259")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Item, bool> _003C_003E9__15_1;

        [Token(Token = "0x600EA65")]
        [Address(RVA = "0xD27600", Offset = "0xD26000", VA = "0x180D27600")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA65 token=0x600EA65 RVA=0xD27600");
        }

        [Token(Token = "0x600EA66")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA66 token=0x600EA66 RVA=0x6C2000");
        }

        [Token(Token = "0x600EA67")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
        internal bool _003CShow_003Eb__15_1(Item itemToTest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA67 token=0x600EA67 RVA=0x746A10");
        }
    }

    [Token(Token = "0x2002559")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x400D25A")]
        [FieldOffset(Offset = "0x10")]
        public FuelSelectionCell selectionView;

        [Token(Token = "0x400D25B")]
        [FieldOffset(Offset = "0x18")]
        public PermanentProductionView _003C_003E4__this;

        [Token(Token = "0x600EA68")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA68 token=0x600EA68 RVA=0x6C2000");
        }

        [Token(Token = "0x600EA69")]
        [Address(RVA = "0xD276A0", Offset = "0xD260A0", VA = "0x180D276A0")]
        internal void _003CShow_003Eb__2(Item selectedItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA69 token=0x600EA69 RVA=0xD276A0");
        }

        [Token(Token = "0x600EA6A")]
        [Address(RVA = "0xD277E0", Offset = "0xD261E0", VA = "0x180D277E0")]
        internal void _003CShow_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA6A token=0x600EA6A RVA=0xD277E0");
        }
    }

    [Token(Token = "0x400D24B")]
    private const string INSTALLED_ITEMS_FORMAT = "<color=#c5c3b2><b>{0}</b></color>/{1}";

    [Token(Token = "0x400D24C")]
    private const int INTERVAL_SECONDS = 1;

    [Token(Token = "0x400D24D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly string _producingKey;

    [Token(Token = "0x400D24E")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private HideoutItemViewFactory _resultItemIconView;

    [Token(Token = "0x400D24F")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private GameObject _productionPercentagesPanel;

    [Token(Token = "0x400D250")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private TextMeshProUGUI _productionPercentages;

    [Token(Token = "0x400D251")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private DefaultUIButton _getItemsButton;

    [Token(Token = "0x400D252")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private TextMeshProUGUI _productionStatus;

    [Token(Token = "0x400D253")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private FuelSelectionCell _resourceContainerTemplate;

    [Token(Token = "0x400D254")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Transform _resourceCellsContainer;

    [Token(Token = "0x400D255")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private GameObject _loaderPanel;

    [Token(Token = "0x400D256")]
    [FieldOffset(Offset = "0x108")]
    private FuelSelectionCell[] _selectionCells;

    [Token(Token = "0x400D257")]
    [FieldOffset(Offset = "0x110")]
    private DateTime _lastTimerUpdate;

    [Token(Token = "0x170021C6")]
    protected override bool ShowItemsListWindow
    {
        [Token(Token = "0x600EA5A")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "20")]
        get
        {
            // Reimplemented token=0x0600EA5A nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600EA5B")]
    [Address(RVA = "0xD25DC0", Offset = "0xD247C0", VA = "0x180D25DC0")]
    public void Show(
        ItemUiContext itemUiContext,
        InventoryController inventoryController,
        ProductionScheme scheme,
        PermanentProducer producer,
        Action<string> getItems
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA5B token=0x600EA5B RVA=0xD25DC0");
    }

    [Token(Token = "0x600EA5C")]
    [Address(RVA = "0xD26690", Offset = "0xD25090", VA = "0x180D26690")]
    private void ItemSelectionChangedHandler(FuelSelectionCell sender, Item selectedItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA5C token=0x600EA5C RVA=0xD26690");
    }

    [Token(Token = "0x600EA5D")]
    [Address(RVA = "0xD267C0", Offset = "0xD251C0", VA = "0x180D267C0", Slot = "21")]
    public override void UpdateView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA5D token=0x600EA5D RVA=0xD267C0");
    }

    [Token(Token = "0x600EA5E")]
    [Address(RVA = "0xD26D00", Offset = "0xD25700", VA = "0x180D26D00")]
    [UsedImplicitly]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA5E token=0x600EA5E RVA=0xD26D00");
    }

    [Token(Token = "0x600EA5F")]
    [Address(RVA = "0xD26E80", Offset = "0xD25880", VA = "0x180D26E80")]
    private void UpdateProducingInfo(ProducingItemController producingItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA5F token=0x600EA5F RVA=0xD26E80");
    }

    [Token(Token = "0x600EA60")]
    [Address(RVA = "0xD270A0", Offset = "0xD25AA0", VA = "0x180D270A0")]
    private void UpdateConsumableItem(Item item, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA60 token=0x600EA60 RVA=0xD270A0");
    }

    [Token(Token = "0x600EA61")]
    [Address(RVA = "0xD270F0", Offset = "0xD25AF0", VA = "0x180D270F0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA61 token=0x600EA61 RVA=0xD270F0");
    }

    [Token(Token = "0x600EA62")]
    [Address(RVA = "0xD273E0", Offset = "0xD25DE0", VA = "0x180D273E0")]
    public PermanentProductionView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA62 token=0x600EA62 RVA=0xD273E0");
    }

    [Token(Token = "0x600EA63")]
    [Address(RVA = "0xD27420", Offset = "0xD25E20", VA = "0x180D27420")]
    static PermanentProductionView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA63 token=0x600EA63 RVA=0xD27420");
    }

    [Token(Token = "0x600EA64")]
    [Address(RVA = "0xD27530", Offset = "0xD25F30", VA = "0x180D27530")]
    [CompilerGenerated]
    private void _003CShow_003Eb__15_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA64 token=0x600EA64 RVA=0xD27530");
    }
}

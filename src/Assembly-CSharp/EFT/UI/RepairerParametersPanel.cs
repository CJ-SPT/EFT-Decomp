// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Repairing;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003907")]
public class RepairerParametersPanel : UIElement
{
    [Serializable]
    [Token(Token = "0x2003908")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012592")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012593")]
        [FieldOffset(Offset = "0x8")]
        public static Func<IRepairer, string> _003C_003E9__43_0;

        [Token(Token = "0x4012594")]
        [FieldOffset(Offset = "0x10")]
        public static Func<IRepairer, string> _003C_003E9__50_0;

        [Token(Token = "0x6015D2E")]
        [Address(RVA = "0x15647B0", Offset = "0x15631B0", VA = "0x1815647B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D2E token=0x6015D2E RVA=0x15647B0");
        }

        [Token(Token = "0x6015D2F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D2F token=0x6015D2F RVA=0x6C2000");
        }

        [Token(Token = "0x6015D30")]
        [Address(RVA = "0x1564850", Offset = "0x1563250", VA = "0x181564850")]
        internal string _003CShow_003Eb__43_0(IRepairer trader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D30 token=0x6015D30 RVA=0x1564850");
        }

        [Token(Token = "0x6015D31")]
        [Address(RVA = "0x15648A0", Offset = "0x15632A0", VA = "0x1815648A0")]
        internal string _003CUpdateRepairers_003Eb__50_0(IRepairer trader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D31 token=0x6015D31 RVA=0x15648A0");
        }
    }

    [Token(Token = "0x2003909")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass43_0
    {
        [Token(Token = "0x4012595")]
        [FieldOffset(Offset = "0x10")]
        public IItemOwner itemOwner;

        [Token(Token = "0x4012596")]
        [FieldOffset(Offset = "0x18")]
        public RepairerParametersPanel _003C_003E4__this;

        [Token(Token = "0x6015D32")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass43_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D32 token=0x6015D32 RVA=0x6C2000");
        }

        [Token(Token = "0x6015D33")]
        [Address(RVA = "0x15648F0", Offset = "0x15632F0", VA = "0x1815648F0")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D33 token=0x6015D33 RVA=0x15648F0");
        }
    }

    [Token(Token = "0x401256F")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private DropDownBox _tradersDropDown;

    [Token(Token = "0x4012570")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RankPanel _rankPanel;

    [Token(Token = "0x4012571")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _avatar;

    [Token(Token = "0x4012572")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _repairerStandingGameObject;

    [Token(Token = "0x4012573")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TextMeshProUGUI _repairPriceRate;

    [Token(Token = "0x4012574")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TextMeshProUGUI _repairerStanding;

    [Token(Token = "0x4012575")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TextMeshProUGUI _repairSpeed;

    [Token(Token = "0x4012576")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TextMeshProUGUI _repairQuality;

    [Token(Token = "0x4012577")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI _repairability;

    [Token(Token = "0x4012578")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI _enhancementChance;

    [Token(Token = "0x4012579")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private RepairWarningStatusPanel _repairWarningStatusPanel;

    [Token(Token = "0x401257A")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private ConditionCharacteristicsSlider _conditionSlider;

    [Token(Token = "0x401257B")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private TextMeshProUGUI _repairTime;

    [Token(Token = "0x401257C")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private TextMeshProUGUI _repairDp;

    [Token(Token = "0x401257D")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private LocalizedText _cashInStashLabel;

    [Token(Token = "0x401257E")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private TextMeshProUGUI _cashInStash;

    [Token(Token = "0x401257F")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private Image _cashInStashIcon;

    [Token(Token = "0x4012580")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Sprite _repairPointsInStashSprite;

    [Token(Token = "0x4012581")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private LocalizedText _sumToPayLabel;

    [Token(Token = "0x4012582")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private TextMeshProUGUI _sumToPay;

    [Token(Token = "0x4012583")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Image _sumToPayIcon;

    [Token(Token = "0x4012584")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private Sprite _repairPointsToPaySprite;

    [Token(Token = "0x4012585")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private TextMeshProUGUI _repairKitChargeText;

    [Token(Token = "0x4012586")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private Color _criticalColor;

    [Token(Token = "0x4012587")]
    [FieldOffset(Offset = "0x138")]
    [SerializeField]
    private Color _defaultColor;

    [Token(Token = "0x4012588")]
    private const string COLORIZED_LINE = "<color=#c5c3b4>{0}</color> {1}";

    [Token(Token = "0x4012589")]
    [FieldOffset(Offset = "0x148")]
    private RepairController _repairController;

    [Token(Token = "0x401258A")]
    [FieldOffset(Offset = "0x150")]
    private IRepairStrategy _repairStrategy;

    [Token(Token = "0x401258B")]
    [FieldOffset(Offset = "0x158")]
    private Inventory _inventory;

    [Token(Token = "0x401258C")]
    [FieldOffset(Offset = "0x160")]
    private Sprite _cashSprite;

    [Token(Token = "0x401258D")]
    [FieldOffset(Offset = "0x168")]
    private RepairKit _draggedRepairKit;

    [Token(Token = "0x401258E")]
    [FieldOffset(Offset = "0x170")]
    private RepairKit _initialDraggedRepairKit;

    [Token(Token = "0x401258F")]
    [FieldOffset(Offset = "0x178")]
    private CompositeDisposable _avatarCancellationSource;

    [Token(Token = "0x4012590")]
    [FieldOffset(Offset = "0x180")]
    private float _lastRepairAmount;

    [Token(Token = "0x4012591")]
    [FieldOffset(Offset = "0x188")]
    private Item _item;

    [Token(Token = "0x17003899")]
    private float RealCurrentDurability
    {
        [Token(Token = "0x6015D10")]
        [Address(RVA = "0x155FC60", Offset = "0x155E660", VA = "0x18155FC60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D10 token=0x6015D10 RVA=0x155FC60"); }
    }

    [Token(Token = "0x1700389A")]
    public IRepairer CurrentRepairer
    {
        [Token(Token = "0x6015D11")]
        [Address(RVA = "0x155FC90", Offset = "0x155E690", VA = "0x18155FC90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D11 token=0x6015D11 RVA=0x155FC90"); }
    }

    [Token(Token = "0x1700389B")]
    public float RepairAmount
    {
        [Token(Token = "0x6015D12")]
        [Address(RVA = "0x155FCF0", Offset = "0x155E6F0", VA = "0x18155FCF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D12 token=0x6015D12 RVA=0x155FCF0"); }
    }

    [Token(Token = "0x6015D13")]
    [Address(RVA = "0x155FD20", Offset = "0x155E720", VA = "0x18155FD20")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D13 token=0x6015D13 RVA=0x155FD20");
    }

    [Token(Token = "0x6015D14")]
    [Address(RVA = "0x155FFD0", Offset = "0x155E9D0", VA = "0x18155FFD0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D14 token=0x6015D14 RVA=0x155FFD0");
    }

    [Token(Token = "0x6015D15")]
    [Address(RVA = "0x1560070", Offset = "0x155EA70", VA = "0x181560070")]
    public void Show(
        IRepairStrategy repairStrategy,
        RepairController repairController,
        Item item,
        Inventory inventory,
        RepairKit draggedRepairKit
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D15 token=0x6015D15 RVA=0x1560070");
    }

    [Token(Token = "0x6015D16")]
    [Address(RVA = "0x15609D0", Offset = "0x155F3D0", VA = "0x1815609D0")]
    public void ItemAddedHandler(AddItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D16 token=0x6015D16 RVA=0x15609D0");
    }

    [Token(Token = "0x6015D17")]
    [Address(RVA = "0x1560A80", Offset = "0x155F480", VA = "0x181560A80")]
    private void AddRepairKit(RepairKit repairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D17 token=0x6015D17 RVA=0x1560A80");
    }

    [Token(Token = "0x6015D18")]
    [Address(RVA = "0x1560B80", Offset = "0x155F580", VA = "0x181560B80")]
    private bool CanRepair(RepairKit repairKit, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D18 token=0x6015D18 RVA=0x1560B80");
    }

    [Token(Token = "0x6015D19")]
    [Address(RVA = "0x1560D70", Offset = "0x155F770", VA = "0x181560D70")]
    public void ItemRemovedHandler(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D19 token=0x6015D19 RVA=0x1560D70");
    }

    [Token(Token = "0x6015D1A")]
    [Address(RVA = "0x1560E20", Offset = "0x155F820", VA = "0x181560E20")]
    private void RemoveRepairKit(RepairKit repairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D1A token=0x6015D1A RVA=0x1560E20");
    }

    [Token(Token = "0x6015D1B")]
    [Address(RVA = "0x15611F0", Offset = "0x155FBF0", VA = "0x1815611F0")]
    private void ItemRefreshHandler(RefreshItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D1B token=0x6015D1B RVA=0x15611F0");
    }

    [Token(Token = "0x6015D1C")]
    [Address(RVA = "0x15612A0", Offset = "0x155FCA0", VA = "0x1815612A0")]
    public void UpdateRepairers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D1C token=0x6015D1C RVA=0x15612A0");
    }

    [Token(Token = "0x6015D1D")]
    [Address(RVA = "0x15615F0", Offset = "0x155FFF0", VA = "0x1815615F0")]
    private void UpdateEnhancementChance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D1D token=0x6015D1D RVA=0x15615F0");
    }

    [Token(Token = "0x6015D1E")]
    [Address(RVA = "0x15618E0", Offset = "0x15602E0", VA = "0x1815618E0")]
    public void UpdateBuffState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D1E token=0x6015D1E RVA=0x15618E0");
    }

    [Token(Token = "0x6015D1F")]
    [Address(RVA = "0x1561B30", Offset = "0x1560530", VA = "0x181561B30")]
    private int GetRepairerIndex(IRepairer repairer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D1F token=0x6015D1F RVA=0x1561B30");
    }

    [Token(Token = "0x6015D20")]
    [Address(RVA = "0x1561CF0", Offset = "0x15606F0", VA = "0x181561CF0")]
    private void SetDegradationValues(float sliderValue, bool setMaxValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D20 token=0x6015D20 RVA=0x1561CF0");
    }

    [Token(Token = "0x6015D21")]
    [Address(RVA = "0x1561E30", Offset = "0x1560830", VA = "0x181561E30")]
    private static string RepairabilityText(Vector2 repairDegradation, bool isRepairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D21 token=0x6015D21 RVA=0x1561E30");
    }

    [Token(Token = "0x6015D22")]
    [Address(RVA = "0x1561F90", Offset = "0x1560990", VA = "0x181561F90")]
    private void TraderSelected(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D22 token=0x6015D22 RVA=0x1561F90");
    }

    [Token(Token = "0x6015D23")]
    [Address(RVA = "0x1562CA0", Offset = "0x15616A0", VA = "0x181562CA0")]
    public void UpdateRepairKitLabels()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D23 token=0x6015D23 RVA=0x1562CA0");
    }

    [Token(Token = "0x6015D24")]
    [Address(RVA = "0x1563560", Offset = "0x1561F60", VA = "0x181563560")]
    public void UpdateTraderLabels()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D24 token=0x6015D24 RVA=0x1563560");
    }

    [Token(Token = "0x6015D25")]
    [Address(RVA = "0x1563CE0", Offset = "0x15626E0", VA = "0x181563CE0")]
    private void ShowRepairKitCharges(RepairKit repairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D25 token=0x6015D25 RVA=0x1563CE0");
    }

    [Token(Token = "0x6015D26")]
    [Address(RVA = "0x1564000", Offset = "0x1562A00", VA = "0x181564000")]
    private void HideRepairKitCharges()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D26 token=0x6015D26 RVA=0x1564000");
    }

    [Token(Token = "0x6015D27")]
    [Address(RVA = "0x1564050", Offset = "0x1562A50", VA = "0x181564050")]
    public void UpdateConditionSlider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D27 token=0x6015D27 RVA=0x1564050");
    }

    [Token(Token = "0x6015D28")]
    [Address(RVA = "0x1564080", Offset = "0x1562A80", VA = "0x181564080")]
    private int GetCurrencyPrice(IRepairer repairer, Item item, float count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D28 token=0x6015D28 RVA=0x1564080");
    }

    [Token(Token = "0x6015D29")]
    [Address(RVA = "0x15641F0", Offset = "0x1562BF0", VA = "0x1815641F0")]
    private string GetEnhancementChance(double chance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D29 token=0x6015D29 RVA=0x15641F0");
    }

    [Token(Token = "0x6015D2A")]
    [Address(RVA = "0x1564340", Offset = "0x1562D40", VA = "0x181564340")]
    private string GetRepairPriceRateQuality(double priceRate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D2A token=0x6015D2A RVA=0x1564340");
    }

    [Token(Token = "0x6015D2B")]
    [Address(RVA = "0x1564520", Offset = "0x1562F20", VA = "0x181564520")]
    private string GetRepairQualityRate(float quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D2B token=0x6015D2B RVA=0x1564520");
    }

    [Token(Token = "0x6015D2C")]
    [Address(RVA = "0x1564660", Offset = "0x1563060", VA = "0x181564660")]
    public RepairerParametersPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D2C token=0x6015D2C RVA=0x1564660");
    }

    [Token(Token = "0x6015D2D")]
    [Address(RVA = "0x1564780", Offset = "0x1563180", VA = "0x181564780")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__41_0(float arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D2D token=0x6015D2D RVA=0x1564780");
    }
}

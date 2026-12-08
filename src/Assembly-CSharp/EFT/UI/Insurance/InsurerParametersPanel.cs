// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Trading;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Insurance;

[Token(Token = "0x2004099")]
public sealed class InsurerParametersPanel : UIElement
{
    [Serializable]
    [Token(Token = "0x200409A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4015040")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4015041")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Trader, string> _003C_003E9__42_0;

        [Token(Token = "0x4015042")]
        [FieldOffset(Offset = "0x10")]
        public static Func<Trader, string> _003C_003E9__42_1;

        [Token(Token = "0x4015043")]
        [FieldOffset(Offset = "0x18")]
        public static Func<string, EItemType> _003C_003E9__45_0;

        [Token(Token = "0x4015044")]
        [FieldOffset(Offset = "0x20")]
        public static Action<EItemType, TradeItemType> _003C_003E9__45_3;

        [Token(Token = "0x6018A55")]
        [Address(RVA = "0x1978580", Offset = "0x1976F80", VA = "0x181978580")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A55 token=0x6018A55 RVA=0x1978580");
        }

        [Token(Token = "0x6018A56")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A56 token=0x6018A56 RVA=0x6C2000");
        }

        [Token(Token = "0x6018A57")]
        [Address(RVA = "0x9C74B0", Offset = "0x9C5EB0", VA = "0x1809C74B0")]
        internal string _003CShow_003Eb__42_0(Trader trader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A57 token=0x6018A57 RVA=0x9C74B0");
        }

        [Token(Token = "0x6018A58")]
        [Address(RVA = "0x1978620", Offset = "0x1977020", VA = "0x181978620")]
        internal string _003CShow_003Eb__42_1(Trader trader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A58 token=0x6018A58 RVA=0x1978620");
        }

        [Token(Token = "0x6018A59")]
        [Address(RVA = "0x19786E0", Offset = "0x19770E0", VA = "0x1819786E0")]
        internal EItemType _003CInsurerSelected_003Eb__45_0(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A59 token=0x6018A59 RVA=0x19786E0");
        }

        [Token(Token = "0x6018A5A")]
        [Address(RVA = "0x19787A0", Offset = "0x19771A0", VA = "0x1819787A0")]
        internal void _003CInsurerSelected_003Eb__45_3(EItemType itemType, TradeItemType itemTypeView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A5A token=0x6018A5A RVA=0x19787A0");
        }
    }

    [Token(Token = "0x401501F")]
    public const string NO_SELECTED_ITEMS = "Trading/NoSelectedItems";

    [Token(Token = "0x4015020")]
    public const string NO_PRICES_FOR_ITEMS = "Trading/NoPricesForItems";

    [Token(Token = "0x4015021")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<bool> m_OnInsuranceAvailableChanged;

    [Token(Token = "0x4015022")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private DropDownBox _tradersDropDown;

    [Token(Token = "0x4015023")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RankPanel _rankPanel;

    [Token(Token = "0x4015024")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Image _avatar;

    [Token(Token = "0x4015025")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TextMeshProUGUI _minPayment;

    [Token(Token = "0x4015026")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TextMeshProUGUI _returnRate;

    [Token(Token = "0x4015027")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TextMeshProUGUI _repairerStanding;

    [Token(Token = "0x4015028")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private DefaultUIButton _insureButton;

    [Token(Token = "0x4015029")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI _returnTime;

    [Token(Token = "0x401502A")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI _cashInStash;

    [Token(Token = "0x401502B")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TextMeshProUGUI _sumToPay;

    [Token(Token = "0x401502C")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TradeItemType _sellTypeTemplate;

    [Token(Token = "0x401502D")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private RectTransform _sellTypesContainer;

    [Token(Token = "0x401502E")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Color _criticalColor;

    [Token(Token = "0x401502F")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Color _defaultColor;

    [Token(Token = "0x4015030")]
    [FieldOffset(Offset = "0xF8")]
    private Inventory _inventory;

    [Token(Token = "0x4015031")]
    [FieldOffset(Offset = "0x100")]
    private SkillManager _skills;

    [Token(Token = "0x4015032")]
    [FieldOffset(Offset = "0x108")]
    private ViewList<EItemType, TradeItemType> _sellTypesList;

    [Token(Token = "0x4015033")]
    [FieldOffset(Offset = "0x110")]
    private InsuranceCompany _insurance;

    [Token(Token = "0x4015034")]
    [FieldOffset(Offset = "0x118")]
    private Action _updateItemsPrices;

    [Token(Token = "0x4015035")]
    [FieldOffset(Offset = "0x120")]
    private int _minReturnTime;

    [Token(Token = "0x4015036")]
    [FieldOffset(Offset = "0x124")]
    private int _maxReturnTime;

    [Token(Token = "0x4015037")]
    [FieldOffset(Offset = "0x128")]
    private Dictionary<ECurrencyType, int> _moneySums;

    [Token(Token = "0x4015038")]
    [FieldOffset(Offset = "0x130")]
    private int _moneyToPay;

    [Token(Token = "0x4015039")]
    [FieldOffset(Offset = "0x134")]
    private bool _notEnoughMoney;

    [Token(Token = "0x401503A")]
    [FieldOffset(Offset = "0x138")]
    private double _charismaDiscount;

    [Token(Token = "0x401503B")]
    [FieldOffset(Offset = "0x140")]
    private List<Trader> _insurers;

    [Token(Token = "0x401503C")]
    [FieldOffset(Offset = "0x148")]
    private List<string> _insurersIndex;

    [Token(Token = "0x401503D")]
    [FieldOffset(Offset = "0x150")]
    private CompositeDisposable _avatarCancellationSource;

    [Token(Token = "0x401503E")]
    [FieldOffset(Offset = "0x158")]
    private MultiLineTooltip _tooltip;

    [Token(Token = "0x401503F")]
    [FieldOffset(Offset = "0x160")]
    private MultiLineInfo _dataForTooltip;

    [Token(Token = "0x17003D89")]
    private bool NotEnoughMoney
    {
        [Token(Token = "0x6018A44")]
        [Address(RVA = "0x1975A50", Offset = "0x1974450", VA = "0x181975A50")]
        get
        {
            // Reimplemented token=0x06018A44 nativeRVA=0x1975A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._notEnoughMoney;
        }
        [Token(Token = "0x6018A45")]
        [Address(RVA = "0x1975A60", Offset = "0x1974460", VA = "0x181975A60")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A45 token=0x6018A45 RVA=0x1975A60"); }
    }

    [Token(Token = "0x17003D8A")]
    private GlobalConfiguration.TraderInsurance InsuranceInfo
    {
        [Token(Token = "0x6018A46")]
        [Address(RVA = "0x1975A90", Offset = "0x1974490", VA = "0x181975A90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A46 token=0x6018A46 RVA=0x1975A90"); }
    }

    [Token(Token = "0x140004FE")]
    public event Action<bool> OnInsuranceAvailableChanged
    {
        [Token(Token = "0x6018A42")]
        [Address(RVA = "0x1975830", Offset = "0x1974230", VA = "0x181975830")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A42 token=0x6018A42 RVA=0x1975830"); }
        [Token(Token = "0x6018A43")]
        [Address(RVA = "0x1975940", Offset = "0x1974340", VA = "0x181975940")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A43 token=0x6018A43 RVA=0x1975940"); }
    }

    [Token(Token = "0x6018A47")]
    [Address(RVA = "0x1975B00", Offset = "0x1974500", VA = "0x181975B00")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A47 token=0x6018A47 RVA=0x1975B00");
    }

    [Token(Token = "0x6018A48")]
    [Address(RVA = "0x1975CD0", Offset = "0x19746D0", VA = "0x181975CD0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A48 token=0x6018A48 RVA=0x1975CD0");
    }

    [Token(Token = "0x6018A49")]
    [Address(RVA = "0x1975DE0", Offset = "0x19747E0", VA = "0x181975DE0")]
    public void Show(Inventory inventory, InsuranceCompany insurance, Action updateItemsPrices, SkillManager skills)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A49 token=0x6018A49 RVA=0x1975DE0");
    }

    [Token(Token = "0x6018A4A")]
    [Address(RVA = "0x19766D0", Offset = "0x19750D0", VA = "0x1819766D0")]
    public void ShowUnavailable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A4A token=0x6018A4A RVA=0x19766D0");
    }

    [Token(Token = "0x6018A4B")]
    [Address(RVA = "0x1976A90", Offset = "0x1975490", VA = "0x181976A90")]
    public void UpdateInsureButtonStatus(InsuranceCompany.EInsuranceError? error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A4B token=0x6018A4B RVA=0x1976A90");
    }

    [Token(Token = "0x6018A4C")]
    [Address(RVA = "0x1976BE0", Offset = "0x19755E0", VA = "0x181976BE0")]
    private void InsurerSelected(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A4C token=0x6018A4C RVA=0x1976BE0");
    }

    [Token(Token = "0x6018A4D")]
    [Address(RVA = "0x1977970", Offset = "0x1976370", VA = "0x181977970")]
    public void UpdateLabels(int moneyToPay, bool updateMoneyToPay = true, bool updateMoneySums = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A4D token=0x6018A4D RVA=0x1977970");
    }

    [Token(Token = "0x6018A4E")]
    [Address(RVA = "0x19780F0", Offset = "0x1976AF0", VA = "0x1819780F0")]
    private string GetReturnRate(int start, int end)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A4E token=0x6018A4E RVA=0x19780F0");
    }

    [Token(Token = "0x6018A4F")]
    [Address(RVA = "0x1978200", Offset = "0x1976C00", VA = "0x181978200", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A4F token=0x6018A4F RVA=0x1978200");
    }

    [Token(Token = "0x6018A50")]
    [Address(RVA = "0x1978260", Offset = "0x1976C60", VA = "0x181978260")]
    public InsurerParametersPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A50 token=0x6018A50 RVA=0x1978260");
    }

    [Token(Token = "0x6018A51")]
    [Address(RVA = "0x1978400", Offset = "0x1976E00", VA = "0x181978400")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__40_0(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A51 token=0x6018A51 RVA=0x1978400");
    }

    [Token(Token = "0x6018A52")]
    [Address(RVA = "0x1978470", Offset = "0x1976E70", VA = "0x181978470")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__40_1(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A52 token=0x6018A52 RVA=0x1978470");
    }

    [Token(Token = "0x6018A53")]
    [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
    [CompilerGenerated]
    private TradeItemType _003CInsurerSelected_003Eb__45_1(EItemType arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A53 token=0x6018A53 RVA=0x722D10");
    }

    [Token(Token = "0x6018A54")]
    [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
    [CompilerGenerated]
    private Transform _003CInsurerSelected_003Eb__45_2(EItemType arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A54 token=0x6018A54 RVA=0x702D70");
    }
}

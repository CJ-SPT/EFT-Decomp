// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.Achievements;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.Trading;
using EFT.UI.Health;
using EFT.UI.HealthTreatment;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003BD6")]
public sealed class HealthTreatmentServiceView : ServiceView
{
    [Serializable]
    [Token(Token = "0x2003BD7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401353D")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401353E")]
        [FieldOffset(Offset = "0x8")]
        public static Func<TreatmentWrapper, HealthTreatmentView> _003C_003E9__38_0;

        [Token(Token = "0x401353F")]
        [FieldOffset(Offset = "0x10")]
        public static Comparison<Item> _003C_003E9__41_0;

        [Token(Token = "0x6016C68")]
        [Address(RVA = "0x16D1650", Offset = "0x16D0050", VA = "0x1816D1650")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C68 token=0x6016C68 RVA=0x16D1650");
        }

        [Token(Token = "0x6016C69")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C69 token=0x6016C69 RVA=0x6C2000");
        }

        [Token(Token = "0x6016C6A")]
        [Address(RVA = "0x1082470", Offset = "0x1080E70", VA = "0x181082470")]
        internal HealthTreatmentView _003CShow_003Eb__38_0(TreatmentWrapper treatmentWrapper)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C6A token=0x6016C6A RVA=0x1082470");
        }

        [Token(Token = "0x6016C6B")]
        [Address(RVA = "0x15AF130", Offset = "0x15ADB30", VA = "0x1815AF130")]
        internal int _003CApplyTreatments_003Eb__41_0(Item a, Item b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C6B token=0x6016C6B RVA=0x15AF130");
        }
    }

    [Token(Token = "0x2003BD8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass35_0
    {
        [Token(Token = "0x4013540")]
        [FieldOffset(Offset = "0x10")]
        public HealthTreatmentServiceView _003C_003E4__this;

        [Token(Token = "0x4013541")]
        [FieldOffset(Offset = "0x18")]
        public MultiLineTooltip tooltip;

        [Token(Token = "0x6016C6C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass35_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C6C token=0x6016C6C RVA=0x6C2000");
        }

        [Token(Token = "0x6016C6D")]
        [Address(RVA = "0x16D16F0", Offset = "0x16D00F0", VA = "0x1816D16F0")]
        internal void _003CAwake_003Eb__0(PointerEventData arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C6D token=0x6016C6D RVA=0x16D16F0");
        }

        [Token(Token = "0x6016C6E")]
        [Address(RVA = "0x16D1780", Offset = "0x16D0180", VA = "0x1816D1780")]
        internal void _003CAwake_003Eb__1(PointerEventData arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C6E token=0x6016C6E RVA=0x16D1780");
        }
    }

    [Token(Token = "0x401351A")]
    private const string TREAT_ALL_LOC_KEY = "UI/HealthTreatmentScreen_TreatAll";

    [Token(Token = "0x401351B")]
    private const string TREAT_NONE_LOC_KEY = "UI/HealthTreatmentScreen_TreatNone";

    [Token(Token = "0x401351C")]
    private const string NOT_ENOUGH_MONEY_TOOLTIP = "UI/HealthTreatmentScreen_NotEnoughMoney";

    [Token(Token = "0x401351D")]
    private const string NOTHING_TO_HEAL_TOOLTIP = "UI/HealthTreatmentScreen_NoTreatmentSelected";

    [Token(Token = "0x401351E")]
    private const string QUICK_HEAL_DESCRIPTION = "UI/HealthTreatmentScreen_Description";

    [Token(Token = "0x401351F")]
    private const string TRIAL_PERIOD_DESCRIPTION = "UI/HealthTreatmentScreen_TrialDescription";

    [Token(Token = "0x4013520")]
    [FieldOffset(Offset = "0x0")]
    private static readonly List<IHealthFactorObserver> PossibleHealthFactors;

    [Token(Token = "0x4013521")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private InventoryScreenHealthPanel _bodyPreview;

    [Token(Token = "0x4013522")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RectTransform _healthConditionsContainer;

    [Token(Token = "0x4013523")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RectTransform _damageList;

    [Token(Token = "0x4013524")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private RectTransform _nothingToHealMessage;

    [Token(Token = "0x4013525")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private RectTransform _loadingIndicator;

    [Token(Token = "0x4013526")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private HealthTreatmentFactorView _healthFactorTemplate;

    [Token(Token = "0x4013527")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private HealthTreatmentEffectView _healthEffectTemplate;

    [Token(Token = "0x4013528")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TextMeshProUGUI _quickHealNote;

    [Token(Token = "0x4013529")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI _regenTimeField;

    [Token(Token = "0x401352A")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI _cashInStashField;

    [Token(Token = "0x401352B")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TextMeshProUGUI _costTotalField;

    [Token(Token = "0x401352C")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TextMeshProUGUI _treatAllField;

    [Token(Token = "0x401352D")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private CanvasGroup _regenTimeCanvasGroup;

    [Token(Token = "0x401352E")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private UpdatableToggle _selectAllToggle;

    [Token(Token = "0x401352F")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private DefaultUIButton _applyButton;

    [Token(Token = "0x4013530")]
    [FieldOffset(Offset = "0xE8")]
    private Trader _trader;

    [Token(Token = "0x4013531")]
    [FieldOffset(Offset = "0xF0")]
    private Profile _profile;

    [Token(Token = "0x4013532")]
    [FieldOffset(Offset = "0xF8")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4013533")]
    [FieldOffset(Offset = "0x100")]
    private OfflineHealthController _healthController;

    [Token(Token = "0x4013534")]
    [FieldOffset(Offset = "0x108")]
    private IEftSession _session;

    [Token(Token = "0x4013535")]
    [FieldOffset(Offset = "0x110")]
    private int _totalCost;

    [Token(Token = "0x4013536")]
    [FieldOffset(Offset = "0x114")]
    private int _moneyInStash;

    [Token(Token = "0x4013537")]
    [FieldOffset(Offset = "0x118")]
    private bool _nothingToHeal;

    [Token(Token = "0x4013538")]
    [FieldOffset(Offset = "0x119")]
    private bool _nothingSelected;

    [Token(Token = "0x4013539")]
    [FieldOffset(Offset = "0x120")]
    private double _healingDiscount;

    [Token(Token = "0x401353A")]
    [FieldOffset(Offset = "0x128")]
    private bool _isTooltipUpdateNeeded;

    [Token(Token = "0x401353B")]
    [FieldOffset(Offset = "0x130")]
    private MultiLineInfo _dataForTooltip;

    [Token(Token = "0x401353C")]
    [FieldOffset(Offset = "0x138")]
    private BindableList<TreatmentWrapper> _treatmentsList;

    [Token(Token = "0x6016C4E")]
    [Address(RVA = "0x16CD0E0", Offset = "0x16CBAE0", VA = "0x1816CD0E0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C4E token=0x6016C4E RVA=0x16CD0E0");
    }

    [Token(Token = "0x6016C4F")]
    [Address(RVA = "0x16CD320", Offset = "0x16CBD20", VA = "0x1816CD320")]
    public static string FormatRublesString(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C4F token=0x6016C4F RVA=0x16CD320");
    }

    [Token(Token = "0x6016C50")]
    [Address(RVA = "0x16CD3F0", Offset = "0x16CBDF0", VA = "0x1816CD3F0")]
    public void Preview(Profile profile, InventoryController inventoryController, OfflineHealthController healthController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C50 token=0x6016C50 RVA=0x16CD3F0");
    }

    [Token(Token = "0x6016C51")]
    [Address(RVA = "0x16CD500", Offset = "0x16CBF00", VA = "0x1816CD500", Slot = "20")]
    public override void Show(
        Trader trader,
        Profile profile,
        InventoryController inventoryController,
        OfflineHealthController healthController,
        QuestBook quests,
        AchievementsBook achievements,
        ItemUiContext context,
        IEftSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C51 token=0x6016C51 RVA=0x16CD500");
    }

    [Token(Token = "0x6016C52")]
    [Address(RVA = "0x16CE110", Offset = "0x16CCB10", VA = "0x1816CE110")]
    private void Init(Profile profile, InventoryController inventoryController, OfflineHealthController healthController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C52 token=0x6016C52 RVA=0x16CE110");
    }

    [Token(Token = "0x6016C53")]
    [Address(RVA = "0x16CE200", Offset = "0x16CCC00", VA = "0x1816CE200", Slot = "19")]
    public override bool CheckAvailable(Trader trader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C53 token=0x6016C53 RVA=0x16CE200");
    }

    [Token(Token = "0x6016C54")]
    [Address(RVA = "0x16CE230", Offset = "0x16CCC30", VA = "0x1816CE230")]
    private void ApplyTreatments()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C54 token=0x6016C54 RVA=0x16CE230");
    }

    [Token(Token = "0x6016C55")]
    [Address(RVA = "0x16CF570", Offset = "0x16CDF70", VA = "0x1816CF570")]
    public static IEnumerable<IHealthObserver> GetHealthObservers(
        Profile profile,
        OfflineHealthController healthController,
        Profile.TraderInfo trader
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C55 token=0x6016C55 RVA=0x16CF570");
    }

    [Token(Token = "0x6016C56")]
    [Address(RVA = "0x16CF6B0", Offset = "0x16CE0B0", VA = "0x1816CF6B0")]
    private static List<HealthEffectObserver> GetHealthEffectObservers(
        Profile profile,
        OfflineHealthController healthController,
        Profile.TraderInfo trader
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C56 token=0x6016C56 RVA=0x16CF6B0");
    }

    [Token(Token = "0x6016C57")]
    [Address(RVA = "0x16CF970", Offset = "0x16CE370", VA = "0x1816CF970")]
    private static List<IHealthFactorObserver> GetHealthFactorObservers(
        Profile profile,
        OfflineHealthController healthController,
        Profile.TraderInfo trader
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C57 token=0x6016C57 RVA=0x16CF970");
    }

    [Token(Token = "0x6016C58")]
    [Address(RVA = "0x16CFCA0", Offset = "0x16CE6A0", VA = "0x1816CFCA0")]
    private void UpdateRegenTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C58 token=0x6016C58 RVA=0x16CFCA0");
    }

    [Token(Token = "0x6016C59")]
    [Address(RVA = "0x16CFE70", Offset = "0x16CE870", VA = "0x1816CFE70")]
    private void UpdateMoneyInStash()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C59 token=0x6016C59 RVA=0x16CFE70");
    }

    [Token(Token = "0x6016C5A")]
    [Address(RVA = "0x16CFF30", Offset = "0x16CE930", VA = "0x1816CFF30")]
    private void UpdateTreatmentAvailability()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C5A token=0x6016C5A RVA=0x16CFF30");
    }

    [Token(Token = "0x6016C5B")]
    [Address(RVA = "0x16D0170", Offset = "0x16CEB70", VA = "0x1816D0170")]
    private void CreateHealthEffectsList(List<HealthEffectObserver> effectObservers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C5B token=0x6016C5B RVA=0x16D0170");
    }

    [Token(Token = "0x6016C5C")]
    [Address(RVA = "0x16D0320", Offset = "0x16CED20", VA = "0x1816D0320")]
    private void CreateHealthFactorsList(List<IHealthFactorObserver> factorObservers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C5C token=0x6016C5C RVA=0x16D0320");
    }

    [Token(Token = "0x6016C5D")]
    [Address(RVA = "0x16D04D0", Offset = "0x16CEED0", VA = "0x1816D04D0")]
    private void AddTreatment(TreatmentWrapper treatment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C5D token=0x6016C5D RVA=0x16D04D0");
    }

    [Token(Token = "0x6016C5E")]
    [Address(RVA = "0x16D0640", Offset = "0x16CF040", VA = "0x1816D0640")]
    private void RemoveTreatment(TreatmentWrapper treatment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C5E token=0x6016C5E RVA=0x16D0640");
    }

    [Token(Token = "0x6016C5F")]
    [Address(RVA = "0x16D07C0", Offset = "0x16CF1C0", VA = "0x1816D07C0")]
    private void OnSelectAll(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C5F token=0x6016C5F RVA=0x16D07C0");
    }

    [Token(Token = "0x6016C60")]
    [Address(RVA = "0x16D09E0", Offset = "0x16CF3E0", VA = "0x1816D09E0")]
    private void RecalculateCost()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C60 token=0x6016C60 RVA=0x16D09E0");
    }

    [Token(Token = "0x6016C61")]
    [Address(RVA = "0x16D1070", Offset = "0x16CFA70", VA = "0x1816D1070")]
    private void SetSelectAll(bool selected, bool sentCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C61 token=0x6016C61 RVA=0x16D1070");
    }

    [Token(Token = "0x6016C62")]
    [Address(RVA = "0x16D11A0", Offset = "0x16CFBA0", VA = "0x1816D11A0")]
    public HealthTreatmentServiceView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C62 token=0x6016C62 RVA=0x16D11A0");
    }

    [Token(Token = "0x6016C63")]
    [Address(RVA = "0x16D1270", Offset = "0x16CFC70", VA = "0x1816D1270")]
    static HealthTreatmentServiceView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C63 token=0x6016C63 RVA=0x16D1270");
    }

    [Token(Token = "0x6016C64")]
    [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
    [CompilerGenerated]
    private Transform _003CShow_003Eb__38_1(TreatmentWrapper treatmentWrapper)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C64 token=0x6016C64 RVA=0x722900");
    }

    [Token(Token = "0x6016C65")]
    [Address(RVA = "0x16D1450", Offset = "0x16CFE50", VA = "0x1816D1450")]
    [CompilerGenerated]
    private void _003CShow_003Eb__38_2(TreatmentWrapper treatmentWrapper, HealthTreatmentView treatmentView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C65 token=0x6016C65 RVA=0x16D1450");
    }

    [Token(Token = "0x6016C66")]
    [Address(RVA = "0x16D14A0", Offset = "0x16CFEA0", VA = "0x1816D14A0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__38_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C66 token=0x6016C66 RVA=0x16D14A0");
    }

    [Token(Token = "0x6016C67")]
    [Address(RVA = "0x16D1580", Offset = "0x16CFF80", VA = "0x1816D1580")]
    [CompilerGenerated]
    private void _003CShow_003Eb__38_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C67 token=0x6016C67 RVA=0x16D1580");
    }
}

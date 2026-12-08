// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.Hideout;

[Token(Token = "0x2002568")]
public sealed class ProduceView : ProduceViewBase<ItemsProducerBase, ProductionScheme>
{
    [Serializable]
    [Token(Token = "0x2002569")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D2CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D2CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action<HideoutProductionRequirementView> _003C_003E9__34_0;

        [Token(Token = "0x400D2CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<string> _003C_003E9__35_2;

        [Token(Token = "0x400D2CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<ItemRequirement, bool> _003C_003E9__40_0;

        [Token(Token = "0x400D2CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<ItemRequirement, bool> _003C_003E9__43_0;

        [Token(Token = "0x400D2CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<ItemRequirement, bool> _003C_003E9__43_1;

        [Token(Token = "0x600EB70")]
        [Address(RVA = "0xD388D0", Offset = "0xD372D0", VA = "0x180D388D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB70 token=0x600EB70 RVA=0xD388D0");
        }

        [Token(Token = "0x600EB71")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB71 token=0x600EB71 RVA=0x6C2000");
        }

        [Token(Token = "0x600EB72")]
        [Address(RVA = "0xD38970", Offset = "0xD37370", VA = "0x180D38970")]
        internal void _003CToggleFavorite_003Eb__34_0(HideoutProductionRequirementView val)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB72 token=0x600EB72 RVA=0xD38970");
        }

        [Token(Token = "0x600EB73")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
        internal string _003CShow_003Eb__35_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB73 token=0x600EB73 RVA=0x6C36F0");
        }

        [Token(Token = "0x600EB74")]
        [Address(RVA = "0xD389B0", Offset = "0xD373B0", VA = "0x180D389B0")]
        internal bool _003CSetStartButtonActive_003Eb__40_0(ItemRequirement x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB74 token=0x600EB74 RVA=0xD389B0");
        }

        [Token(Token = "0x600EB75")]
        [Address(RVA = "0xD389B0", Offset = "0xD373B0", VA = "0x180D389B0")]
        internal bool _003CGetBuyButtonTooltipText_003Eb__43_0(ItemRequirement x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB75 token=0x600EB75 RVA=0xD389B0");
        }

        [Token(Token = "0x600EB76")]
        [Address(RVA = "0xD38A00", Offset = "0xD37400", VA = "0x180D38A00")]
        internal bool _003CGetBuyButtonTooltipText_003Eb__43_1(ItemRequirement x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB76 token=0x600EB76 RVA=0xD38A00");
        }
    }

    [Token(Token = "0x200256A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass35_0
    {
        [Token(Token = "0x400D2D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ProduceView _003C_003E4__this;

        [Token(Token = "0x400D2D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public IEnumerable<Item> allItems;

        [Token(Token = "0x600EB77")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass35_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB77 token=0x600EB77 RVA=0x6C2000");
        }

        [Token(Token = "0x600EB78")]
        [Address(RVA = "0xD38A40", Offset = "0xD37440", VA = "0x180D38A40")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB78 token=0x600EB78 RVA=0xD38A40");
        }

        [Token(Token = "0x600EB79")]
        [Address(RVA = "0xD38B10", Offset = "0xD37510", VA = "0x180D38B10")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB79 token=0x600EB79 RVA=0xD38B10");
        }

        [Token(Token = "0x600EB7A")]
        [Address(RVA = "0xD38D70", Offset = "0xD37770", VA = "0x180D38D70")]
        internal void _003CShow_003Eb__3(ItemRequirement requirement, HideoutProductionRequirementView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB7A token=0x600EB7A RVA=0xD38D70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200256B")]
    [CompilerGenerated]
    private struct _003CBuyMaterials_003Ed__39 : IAsyncStateMachine
    {
        [Token(Token = "0x400D2D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D2D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D2D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ProduceView _003C_003E4__this;

        [Token(Token = "0x600EB7B")]
        [Address(RVA = "0xD38EB0", Offset = "0xD378B0", VA = "0x180D38EB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB7B token=0x600EB7B RVA=0xD38EB0");
        }

        [Token(Token = "0x600EB7C")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB7C token=0x600EB7C RVA=0x9C8840");
        }
    }

    [Token(Token = "0x400D2B2")]
    private const int INTERVAL_SECONDS = 1;

    [Token(Token = "0x400D2B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly string _producingKey;

    [Token(Token = "0x400D2B4")]
    private const string DEFAULT_CODE = "*********";

    [Token(Token = "0x400D2B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private CanvasGroup _viewCanvas;

    [Token(Token = "0x400D2B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private HideoutProductionRequirementView _requiredItemTemplate;

    [Token(Token = "0x400D2B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Transform _requiredItemsContainer;

    [Token(Token = "0x400D2B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private GameObject _expectedTimePanel;

    [Token(Token = "0x400D2B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private TextMeshProUGUI _expectedTime;

    [Token(Token = "0x400D2BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private GameObject _productionPercentagesPanel;

    [Token(Token = "0x400D2BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private GameObject _productionBackground;

    [Token(Token = "0x400D2BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private TextMeshProUGUI _productionPercentages;

    [Token(Token = "0x400D2BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private HideoutItemViewFactory _resultItemIconViewFactory;

    [Token(Token = "0x400D2BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private DefaultUIButton _startButton;

    [Token(Token = "0x400D2BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private DefaultUIButton _getItemsButton;

    [Token(Token = "0x400D2C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private ComplementaryButton _favoriteButton;

    [Token(Token = "0x400D2C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private ComplementaryButton _buyButton;

    [Token(Token = "0x400D2C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [SerializeField]
    private TextMeshProUGUI _productionStatus;

    [Token(Token = "0x400D2C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [SerializeField]
    private GameObject _loaderPanel;

    [Token(Token = "0x400D2C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private ViewList<ItemRequirement, HideoutProductionRequirementView> _requirementsViewList;

    [Token(Token = "0x400D2C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x400D2C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private bool _anyItemsReady;

    [Token(Token = "0x400D2C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x151")]
    private bool _isRequirementsFulfilled;

    [Token(Token = "0x400D2C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private DateTime _lastTimerUpdate;

    [Token(Token = "0x400D2C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [CompilerGenerated]
    private Action<ProductionScheme> m_OnUpdateFavoriteSchemesList;

    [Token(Token = "0x170021F9")]
    protected override bool ShowItemsListWindow
    {
        [Token(Token = "0x600EB5B")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "20")]
        get
        {
            // Reimplemented token=0x0600EB5B nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170021FA")]
    private bool IsRequirementsFulfilled
    {
        [Token(Token = "0x600EB5C")]
        [Address(RVA = "0xD35390", Offset = "0xD33D90", VA = "0x180D35390")]
        get
        {
            // Reimplemented token=0x0600EB5C nativeRVA=0xD35390.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isRequirementsFulfilled;
        }
        [Token(Token = "0x600EB5D")]
        [Address(RVA = "0xD353A0", Offset = "0xD33DA0", VA = "0x180D353A0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB5D token=0x600EB5D RVA=0xD353A0"); }
    }

    [Token(Token = "0x170021FB")]
    public bool AnyItemsReady
    {
        [Token(Token = "0x600EB5E")]
        [Address(RVA = "0xD353C0", Offset = "0xD33DC0", VA = "0x180D353C0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB5E token=0x600EB5E RVA=0xD353C0"); }
    }

    [Token(Token = "0x140002C2")]
    public event Action<ProductionScheme> OnUpdateFavoriteSchemesList
    {
        [Token(Token = "0x600EB59")]
        [Address(RVA = "0xD35150", Offset = "0xD33B50", VA = "0x180D35150")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB59 token=0x600EB59 RVA=0xD35150"); }
        [Token(Token = "0x600EB5A")]
        [Address(RVA = "0xD35270", Offset = "0xD33C70", VA = "0x180D35270")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB5A token=0x600EB5A RVA=0xD35270"); }
    }

    [Token(Token = "0x600EB5F")]
    [Address(RVA = "0xD353E0", Offset = "0xD33DE0", VA = "0x180D353E0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB5F token=0x600EB5F RVA=0xD353E0");
    }

    [Token(Token = "0x600EB60")]
    [Address(RVA = "0xD35580", Offset = "0xD33F80", VA = "0x180D35580")]
    private void ToggleFavorite(bool isClick = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB60 token=0x600EB60 RVA=0xD35580");
    }

    [Token(Token = "0x600EB61")]
    [Address(RVA = "0xD35820", Offset = "0xD34220", VA = "0x180D35820")]
    public void Show(
        ItemUiContext itemUiContext,
        InventoryController inventoryController,
        ProductionScheme scheme,
        ItemsProducerBase producer,
        Action<string> onStartProducing,
        Action<string> getProducedItems,
        bool availableFavorites
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB61 token=0x600EB61 RVA=0xD35820");
    }

    [Token(Token = "0x600EB62")]
    [Address(RVA = "0xD362E0", Offset = "0xD34CE0", VA = "0x180D362E0", Slot = "21")]
    public override void UpdateView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB62 token=0x600EB62 RVA=0xD362E0");
    }

    [Token(Token = "0x600EB63")]
    [Address(RVA = "0xD367D0", Offset = "0xD351D0", VA = "0x180D367D0")]
    private void UpdateButtonsActiveness()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB63 token=0x600EB63 RVA=0xD367D0");
    }

    [Token(Token = "0x600EB64")]
    [Address(RVA = "0xD36EB0", Offset = "0xD358B0", VA = "0x180D36EB0")]
    private void StartProducing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB64 token=0x600EB64 RVA=0xD36EB0");
    }

    [Token(Token = "0x600EB65")]
    [Address(RVA = "0xD373C0", Offset = "0xD35DC0", VA = "0x180D373C0")]
    [AsyncStateMachine(typeof(_003CBuyMaterials_003Ed__39))]
    private void BuyMaterials(bool isClick = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB65 token=0x600EB65 RVA=0xD373C0");
    }

    [Token(Token = "0x600EB66")]
    [Address(RVA = "0xD37580", Offset = "0xD35F80", VA = "0x180D37580")]
    private void SetStartButtonActive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB66 token=0x600EB66 RVA=0xD37580");
    }

    [Token(Token = "0x600EB67")]
    [Address(RVA = "0xD37B70", Offset = "0xD36570", VA = "0x180D37B70")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB67 token=0x600EB67 RVA=0xD37B70");
    }

    [Token(Token = "0x600EB68")]
    [Address(RVA = "0xD37CF0", Offset = "0xD366F0", VA = "0x180D37CF0")]
    private void UpdateProducingInfo(ProducingItemController producingItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB68 token=0x600EB68 RVA=0xD37CF0");
    }

    [Token(Token = "0x600EB69")]
    [Address(RVA = "0xD37F10", Offset = "0xD36910", VA = "0x180D37F10")]
    private string GetBuyButtonTooltipText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB69 token=0x600EB69 RVA=0xD37F10");
    }

    [Token(Token = "0x600EB6A")]
    [Address(RVA = "0xD38360", Offset = "0xD36D60", VA = "0x180D38360", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB6A token=0x600EB6A RVA=0xD38360");
    }

    [Token(Token = "0x600EB6B")]
    [Address(RVA = "0xD38520", Offset = "0xD36F20", VA = "0x180D38520")]
    public ProduceView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB6B token=0x600EB6B RVA=0xD38520");
    }

    [Token(Token = "0x600EB6C")]
    [Address(RVA = "0xD38560", Offset = "0xD36F60", VA = "0x180D38560")]
    static ProduceView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB6C token=0x600EB6C RVA=0xD38560");
    }

    [Token(Token = "0x600EB6D")]
    [Address(RVA = "0xD38670", Offset = "0xD37070", VA = "0x180D38670")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__33_0(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB6D token=0x600EB6D RVA=0xD38670");
    }

    [Token(Token = "0x600EB6E")]
    [Address(RVA = "0xD38820", Offset = "0xD37220", VA = "0x180D38820")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__33_1(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB6E token=0x600EB6E RVA=0xD38820");
    }

    [Token(Token = "0x600EB6F")]
    [Address(RVA = "0xD38850", Offset = "0xD37250", VA = "0x180D38850")]
    [CompilerGenerated]
    private void _003CStartProducing_003Eb__38_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB6F token=0x600EB6F RVA=0xD38850");
    }
}

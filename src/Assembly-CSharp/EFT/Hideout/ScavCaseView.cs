// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.Hideout;

[Token(Token = "0x200259B")]
public sealed class ScavCaseView : ProduceViewBase<ScavCaseProducer, ScavCaseScheme>
{
    [Serializable]
    [Token(Token = "0x200259C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D3CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D3CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<ItemRequirement, HideoutProductionRequirementView>, ItemRequirement> _003C_003E9__35_0;

        [Token(Token = "0x600ECB6")]
        [Address(RVA = "0xD4C7D0", Offset = "0xD4B1D0", VA = "0x180D4C7D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECB6 token=0x600ECB6 RVA=0xD4C7D0");
        }

        [Token(Token = "0x600ECB7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECB7 token=0x600ECB7 RVA=0x6C2000");
        }

        [Token(Token = "0x600ECB8")]
        [Address(RVA = "0xD4C870", Offset = "0xD4B270", VA = "0x180D4C870")]
        internal ItemRequirement _003CStartProducing_003Eb__35_0(KeyValuePair<ItemRequirement, HideoutProductionRequirementView> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECB8 token=0x600ECB8 RVA=0xD4C870");
        }
    }

    [Token(Token = "0x200259D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass31_0
    {
        [Token(Token = "0x400D3CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ScavCaseView _003C_003E4__this;

        [Token(Token = "0x400D3CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ItemUiContext itemUiContext;

        [Token(Token = "0x400D3CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public InventoryController inventoryController;

        [Token(Token = "0x400D3CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public List<Item> allItems;

        [Token(Token = "0x600ECB9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass31_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECB9 token=0x600ECB9 RVA=0x6C2000");
        }

        [Token(Token = "0x600ECBA")]
        [Address(RVA = "0xD4C8B0", Offset = "0xD4B2B0", VA = "0x180D4C8B0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECBA token=0x600ECBA RVA=0xD4C8B0");
        }

        [Token(Token = "0x600ECBB")]
        [Address(RVA = "0xD4CAF0", Offset = "0xD4B4F0", VA = "0x180D4CAF0")]
        internal void _003CShow_003Eb__1(ItemRequirement requirement, HideoutProductionRequirementView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECBB token=0x600ECBB RVA=0xD4CAF0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200259E")]
    [CompilerGenerated]
    private struct _003CStartProducing_003Ed__35 : IAsyncStateMachine
    {
        [Token(Token = "0x400D3D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D3D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D3D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ScavCaseView _003C_003E4__this;

        [Token(Token = "0x400D3D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600ECBC")]
        [Address(RVA = "0xD4CC10", Offset = "0xD4B610", VA = "0x180D4CC10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECBC token=0x600ECBC RVA=0xD4CC10");
        }

        [Token(Token = "0x600ECBD")]
        [Address(RVA = "0xD4D070", Offset = "0xD4BA70", VA = "0x180D4D070", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECBD token=0x600ECBD RVA=0xD4D070");
        }
    }

    [Token(Token = "0x400D3B3")]
    private const float INTERVAL_SECONDS = 0.5f;

    [Token(Token = "0x400D3B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly string _collectingKey;

    [Token(Token = "0x400D3B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x400D3B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private HideoutProductionRequirementView _requiredItemTemplate;

    [Token(Token = "0x400D3B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Transform _requiredItemsContainer;

    [Token(Token = "0x400D3B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private GameObject _expectedTimePanel;

    [Token(Token = "0x400D3B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private TextMeshProUGUI _expectedTime;

    [Token(Token = "0x400D3BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private GameObject _productionPercentagesPanel;

    [Token(Token = "0x400D3BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private GameObject _productionBackground;

    [Token(Token = "0x400D3BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private TextMeshProUGUI _productionPercentages;

    [Token(Token = "0x400D3BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private GameObject _resultItemImage;

    [Token(Token = "0x400D3BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private DefaultUIButton _startButton;

    [Token(Token = "0x400D3BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private DefaultUIButton _getItemsButton;

    [Token(Token = "0x400D3C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private TextMeshProUGUI _productionStatus;

    [Token(Token = "0x400D3C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private GameObject _loaderPanel;

    [Token(Token = "0x400D3C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [SerializeField]
    private GameObject _timerPanel;

    [Token(Token = "0x400D3C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private ViewList<ItemRequirement, HideoutProductionRequirementView> _requirementsViewList;

    [Token(Token = "0x400D3C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x400D3C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private MultiLineTooltip _discountTooltip;

    [Token(Token = "0x400D3C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private MultiLineInfo _dataForDiscountTooltip;

    [Token(Token = "0x400D3C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private bool _isRequirementsFulfilled;

    [Token(Token = "0x400D3C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x159")]
    private bool _anyItemsReady;

    [Token(Token = "0x400D3C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private DateTime _lastTimerUpdate;

    [Token(Token = "0x1700223C")]
    protected override bool ShowItemsListWindow
    {
        [Token(Token = "0x600ECA2")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "20")]
        get
        {
            // Reimplemented token=0x0600ECA2 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x1700223D")]
    private bool IsRequirementsFulfilled
    {
        [Token(Token = "0x600ECA3")]
        [Address(RVA = "0xD4A270", Offset = "0xD48C70", VA = "0x180D4A270")]
        get
        {
            // Reimplemented token=0x0600ECA3 nativeRVA=0xD4A270.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isRequirementsFulfilled;
        }
        [Token(Token = "0x600ECA4")]
        [Address(RVA = "0xD4A280", Offset = "0xD48C80", VA = "0x180D4A280")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECA4 token=0x600ECA4 RVA=0xD4A280"); }
    }

    [Token(Token = "0x1700223E")]
    public bool AnyItemsReady
    {
        [Token(Token = "0x600ECA5")]
        [Address(RVA = "0xD4A2A0", Offset = "0xD48CA0", VA = "0x180D4A2A0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECA5 token=0x600ECA5 RVA=0xD4A2A0"); }
    }

    [Token(Token = "0x600ECA6")]
    [Address(RVA = "0xD4A2C0", Offset = "0xD48CC0", VA = "0x180D4A2C0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECA6 token=0x600ECA6 RVA=0xD4A2C0");
    }

    [Token(Token = "0x600ECA7")]
    [Address(RVA = "0xD4A5B0", Offset = "0xD48FB0", VA = "0x180D4A5B0")]
    public new void Show(
        ItemUiContext itemUiContext,
        InventoryController inventoryController,
        ScavCaseScheme scheme,
        ScavCaseProducer producer,
        Action<string> onStartProducing,
        Action<string> getProducedItems
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECA7 token=0x600ECA7 RVA=0xD4A5B0");
    }

    [Token(Token = "0x600ECA8")]
    [Address(RVA = "0xD4ABE0", Offset = "0xD495E0", VA = "0x180D4ABE0")]
    private MultiLineInfo CalculateDiscountForTooltip(BaseHideoutScheme scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECA8 token=0x600ECA8 RVA=0xD4ABE0");
    }

    [Token(Token = "0x600ECA9")]
    [Address(RVA = "0xD4AEC0", Offset = "0xD498C0", VA = "0x180D4AEC0", Slot = "21")]
    public override void UpdateView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECA9 token=0x600ECA9 RVA=0xD4AEC0");
    }

    [Token(Token = "0x600ECAA")]
    [Address(RVA = "0xD4B440", Offset = "0xD49E40", VA = "0x180D4B440")]
    private void UpdateViewData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECAA token=0x600ECAA RVA=0xD4B440");
    }

    [Token(Token = "0x600ECAB")]
    [Address(RVA = "0xD4B990", Offset = "0xD4A390", VA = "0x180D4B990")]
    [AsyncStateMachine(typeof(_003CStartProducing_003Ed__35))]
    private Task StartProducing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECAB token=0x600ECAB RVA=0xD4B990");
    }

    [Token(Token = "0x600ECAC")]
    [Address(RVA = "0xD4BB40", Offset = "0xD4A540", VA = "0x180D4BB40")]
    private void SetStartButtonActive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECAC token=0x600ECAC RVA=0xD4BB40");
    }

    [Token(Token = "0x600ECAD")]
    [Address(RVA = "0xD4BCD0", Offset = "0xD4A6D0", VA = "0x180D4BCD0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECAD token=0x600ECAD RVA=0xD4BCD0");
    }

    [Token(Token = "0x600ECAE")]
    [Address(RVA = "0xD4BE50", Offset = "0xD4A850", VA = "0x180D4BE50")]
    private void UpdateProducingInfo(ProducingItemController producingItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECAE token=0x600ECAE RVA=0xD4BE50");
    }

    [Token(Token = "0x600ECAF")]
    [Address(RVA = "0xD4C070", Offset = "0xD4AA70", VA = "0x180D4C070", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECAF token=0x600ECAF RVA=0xD4C070");
    }

    [Token(Token = "0x600ECB0")]
    [Address(RVA = "0xD4C2F0", Offset = "0xD4ACF0", VA = "0x180D4C2F0")]
    public ScavCaseView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECB0 token=0x600ECB0 RVA=0xD4C2F0");
    }

    [Token(Token = "0x600ECB1")]
    [Address(RVA = "0xD4C330", Offset = "0xD4AD30", VA = "0x180D4C330")]
    static ScavCaseView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECB1 token=0x600ECB1 RVA=0xD4C330");
    }

    [Token(Token = "0x600ECB2")]
    [Address(RVA = "0xD4C440", Offset = "0xD4AE40", VA = "0x180D4C440")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__30_0(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECB2 token=0x600ECB2 RVA=0xD4C440");
    }

    [Token(Token = "0x600ECB3")]
    [Address(RVA = "0xD4C4B0", Offset = "0xD4AEB0", VA = "0x180D4C4B0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__30_1(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECB3 token=0x600ECB3 RVA=0xD4C4B0");
    }

    [Token(Token = "0x600ECB4")]
    [Address(RVA = "0xD4C5C0", Offset = "0xD4AFC0", VA = "0x180D4C5C0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__30_2(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECB4 token=0x600ECB4 RVA=0xD4C5C0");
    }

    [Token(Token = "0x600ECB5")]
    [Address(RVA = "0xD4C7A0", Offset = "0xD4B1A0", VA = "0x180D4C7A0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__30_3(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ECB5 token=0x600ECB5 RVA=0xD4C7A0");
    }
}

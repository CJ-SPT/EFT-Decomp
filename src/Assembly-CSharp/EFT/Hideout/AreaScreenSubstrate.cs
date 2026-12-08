// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.Hideout;

[Token(Token = "0x20025E1")]
public sealed class AreaScreenSubstrate : UIScreen
{
    [Serializable]
    [Token(Token = "0x20025E2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D4D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D4D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<EPanelType, Func<RelatedData>>, EPanelType> _003C_003E9__46_0;

        [Token(Token = "0x400D4D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<EPanelType, Func<RelatedData>>, RelatedData> _003C_003E9__46_1;

        [Token(Token = "0x400D4D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<KeyValuePair<EPanelType, RelatedData>, bool> _003C_003E9__46_2;

        [Token(Token = "0x400D4D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<KeyValuePair<EPanelType, RelatedData>, bool> _003C_003E9__46_3;

        [Token(Token = "0x400D4D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<KeyValuePair<EPanelType, RelatedData>, EPanelType> _003C_003E9__46_5;

        [Token(Token = "0x400D4D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<KeyValuePair<EPanelType, RelatedData>, RelatedData> _003C_003E9__46_6;

        [Token(Token = "0x600EE52")]
        [Address(RVA = "0xD66F60", Offset = "0xD65960", VA = "0x180D66F60")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE52 token=0x600EE52 RVA=0xD66F60");
        }

        [Token(Token = "0x600EE53")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE53 token=0x600EE53 RVA=0x6C2000");
        }

        [Token(Token = "0x600EE54")]
        [Address(RVA = "0xD67000", Offset = "0xD65A00", VA = "0x180D67000")]
        internal EPanelType _003CDataToDisplay_003Eb__46_0(KeyValuePair<EPanelType, Func<RelatedData>> kvp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE54 token=0x600EE54 RVA=0xD67000");
        }

        [Token(Token = "0x600EE55")]
        [Address(RVA = "0xD67040", Offset = "0xD65A40", VA = "0x180D67040")]
        internal RelatedData _003CDataToDisplay_003Eb__46_1(KeyValuePair<EPanelType, Func<RelatedData>> kvp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE55 token=0x600EE55 RVA=0xD67040");
        }

        [Token(Token = "0x600EE56")]
        [Address(RVA = "0xD67090", Offset = "0xD65A90", VA = "0x180D67090")]
        internal bool _003CDataToDisplay_003Eb__46_2(KeyValuePair<EPanelType, RelatedData> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE56 token=0x600EE56 RVA=0xD67090");
        }

        [Token(Token = "0x600EE57")]
        [Address(RVA = "0xD670D0", Offset = "0xD65AD0", VA = "0x180D670D0")]
        internal bool _003CDataToDisplay_003Eb__46_3(KeyValuePair<EPanelType, RelatedData> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE57 token=0x600EE57 RVA=0xD670D0");
        }

        [Token(Token = "0x600EE58")]
        [Address(RVA = "0xD67130", Offset = "0xD65B30", VA = "0x180D67130")]
        internal EPanelType _003CDataToDisplay_003Eb__46_5(KeyValuePair<EPanelType, RelatedData> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE58 token=0x600EE58 RVA=0xD67130");
        }

        [Token(Token = "0x600EE59")]
        [Address(RVA = "0xD67170", Offset = "0xD65B70", VA = "0x180D67170")]
        internal RelatedData _003CDataToDisplay_003Eb__46_6(KeyValuePair<EPanelType, RelatedData> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE59 token=0x600EE59 RVA=0xD67170");
        }
    }

    [Token(Token = "0x20025E3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass37_0
    {
        [Token(Token = "0x400D4D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemsProducerBase producer;

        [Token(Token = "0x400D4DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public AreaScreenSubstrate _003C_003E4__this;

        [Token(Token = "0x600EE5A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass37_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE5A token=0x600EE5A RVA=0x6C2000");
        }

        [Token(Token = "0x600EE5B")]
        [Address(RVA = "0xD671B0", Offset = "0xD65BB0", VA = "0x180D671B0")]
        internal void _003CSelectArea_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE5B token=0x600EE5B RVA=0xD671B0");
        }
    }

    [Token(Token = "0x20025E4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass42_0
    {
        [Token(Token = "0x400D4DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public AreaScreenSubstrate _003C_003E4__this;

        [Token(Token = "0x400D4DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ELevelType state;

        [Token(Token = "0x400D4DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CanvasGroup oldStageGroup;

        [Token(Token = "0x600EE5C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass42_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE5C token=0x600EE5C RVA=0x6C2000");
        }

        [Token(Token = "0x600EE5D")]
        [Address(RVA = "0xD67250", Offset = "0xD65C50", VA = "0x180D67250")]
        internal void _003CSetState_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE5D token=0x600EE5D RVA=0xD67250");
        }
    }

    [Token(Token = "0x20025E5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass43_0
    {
        [Token(Token = "0x400D4DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public AreaScreenSubstrate _003C_003E4__this;

        [Token(Token = "0x400D4DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool stateChanged;

        [Token(Token = "0x400D4E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RectTransform container;

        [Token(Token = "0x400D4E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public List<Task> showTasks;

        [Token(Token = "0x400D4E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Stage stage;

        [Token(Token = "0x400D4E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ELevelType levelType;

        [Token(Token = "0x600EE5E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass43_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE5E token=0x600EE5E RVA=0x6C2000");
        }

        [Token(Token = "0x600EE5F")]
        [Address(RVA = "0xD67360", Offset = "0xD65D60", VA = "0x180D67360")]
        internal void _003CCreateViewList_003Eg__OnStateChanged_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE5F token=0x600EE5F RVA=0xD67360");
        }

        [Token(Token = "0x600EE60")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        internal Transform _003CCreateViewList_003Eb__1(RelatedData arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE60 token=0x600EE60 RVA=0x710A10");
        }

        [Token(Token = "0x600EE61")]
        [Address(RVA = "0xD67400", Offset = "0xD65E00", VA = "0x180D67400")]
        internal void _003CCreateViewList_003Eb__2(RelatedData item, IAreaRelatedPanel view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE61 token=0x600EE61 RVA=0xD67400");
        }

        [Token(Token = "0x600EE62")]
        [Address(RVA = "0xD67550", Offset = "0xD65F50", VA = "0x180D67550")]
        internal bool _003CCreateViewList_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE62 token=0x600EE62 RVA=0xD67550");
        }
    }

    [Token(Token = "0x20025E6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass46_0
    {
        [Token(Token = "0x400D4E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public AreaScreenSubstrate _003C_003E4__this;

        [Token(Token = "0x400D4E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ELevelType levelType;

        [Token(Token = "0x600EE63")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass46_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE63 token=0x600EE63 RVA=0x6C2000");
        }

        [Token(Token = "0x600EE64")]
        [Address(RVA = "0xD67700", Offset = "0xD66100", VA = "0x180D67700")]
        internal bool _003CDataToDisplay_003Eb__4(KeyValuePair<EPanelType, RelatedData> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE64 token=0x600EE64 RVA=0xD67700");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20025E7")]
    [CompilerGenerated]
    private struct _003CCreateViewList_003Ed__43 : IAsyncStateMachine
    {
        [Token(Token = "0x400D4E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D4E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D4E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AreaScreenSubstrate _003C_003E4__this;

        [Token(Token = "0x400D4E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ELevelType levelType;

        [Token(Token = "0x400D4EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass43_0 _003C_003E8__1;

        [Token(Token = "0x400D4EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public AsyncViewList<RelatedData, IAreaRelatedPanel> viewList;

        [Token(Token = "0x400D4EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Dictionary<EPanelType, RelatedData> _003CdataToDisplay_003E5__2;

        [Token(Token = "0x400D4ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x400D4EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600EE65")]
        [Address(RVA = "0xD678A0", Offset = "0xD662A0", VA = "0x180D678A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE65 token=0x600EE65 RVA=0xD678A0");
        }

        [Token(Token = "0x600EE66")]
        [Address(RVA = "0xD68720", Offset = "0xD67120", VA = "0x180D68720", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE66 token=0x600EE66 RVA=0xD68720");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20025E8")]
    [CompilerGenerated]
    private struct _003CViewListCreated_003Ed__45 : IAsyncStateMachine
    {
        [Token(Token = "0x400D4EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D4F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D4F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AreaScreenSubstrate _003C_003E4__this;

        [Token(Token = "0x400D4F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EE67")]
        [Address(RVA = "0xD68780", Offset = "0xD67180", VA = "0x180D68780", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE67 token=0x600EE67 RVA=0xD68780");
        }

        [Token(Token = "0x600EE68")]
        [Address(RVA = "0xD68D20", Offset = "0xD67720", VA = "0x180D68D20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE68 token=0x600EE68 RVA=0xD68D20");
        }
    }

    [Token(Token = "0x400D4B2")]
    public const float FADE_DELAY = 0.3f;

    [Token(Token = "0x400D4B3")]
    public const float CONTENT_HEIGHT_DELTA = 80f;

    [Token(Token = "0x400D4B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private float _maxHeight;

    [Token(Token = "0x400D4B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private AreaSubstrateSettings _areaSubstrateSettings;

    [Token(Token = "0x400D4B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private RectTransform _nextStageContainer;

    [Token(Token = "0x400D4B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CanvasGroup _nextStageGroup;

    [Token(Token = "0x400D4B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private RectTransform _currentStageContainer;

    [Token(Token = "0x400D4B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CanvasGroup _currentStageGroup;

    [Token(Token = "0x400D4BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private DefaultUIButton _nextLevelButton;

    [Token(Token = "0x400D4BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private DefaultUIButton _currentLevelButton;

    [Token(Token = "0x400D4BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private AreaPanel _areaPanel;

    [Token(Token = "0x400D4BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Button _closeButton;

    [Token(Token = "0x400D4BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private AreaPanelSettings _areaPanelSettings;

    [Token(Token = "0x400D4BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Image _areaStatusImage;

    [Token(Token = "0x400D4C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private CanvasGroup _buttonCanvasGroup;

    [Token(Token = "0x400D4C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private DefaultUIButton _actionButton;

    [Token(Token = "0x400D4C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private AreaDetails _areaDetailsPanel;

    [Token(Token = "0x400D4C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private LayoutElement _contentLayout;

    [Token(Token = "0x400D4C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private Action<AreaData> _onButtonClicked;

    [Token(Token = "0x400D4C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private Action _onClosed;

    [Token(Token = "0x400D4C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private AreaData _dataToShow;

    [Token(Token = "0x400D4C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private AreaData _chosenData;

    [Token(Token = "0x400D4C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private int _selectedLevel;

    [Token(Token = "0x400D4C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private InventoryController _inventoryController;

    [Token(Token = "0x400D4CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private IEftSession _session;

    [Token(Token = "0x400D4CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private AsyncViewList<RelatedData, IAreaRelatedPanel> _nextViewList;

    [Token(Token = "0x400D4CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private AsyncViewList<RelatedData, IAreaRelatedPanel> _currentViewList;

    [Token(Token = "0x400D4CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private ELevelType _currentState;

    [Token(Token = "0x400D4CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x15C")]
    private bool _resetState;

    [Token(Token = "0x400D4CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x15D")]
    private bool _showOnEnable;

    [Token(Token = "0x400D4D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private UIParent _areaHandlers;

    [Token(Token = "0x400D4D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private Action m__stateChangedToken;

    [Token(Token = "0x140002D3")]
    private event Action _stateChangedToken
    {
        [Token(Token = "0x600EE39")]
        [Address(RVA = "0xD642C0", Offset = "0xD62CC0", VA = "0x180D642C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE39 token=0x600EE39 RVA=0xD642C0"); }
        [Token(Token = "0x600EE3A")]
        [Address(RVA = "0xD643C0", Offset = "0xD62DC0", VA = "0x180D643C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE3A token=0x600EE3A RVA=0xD643C0"); }
    }

    [Token(Token = "0x600EE3B")]
    [Address(RVA = "0xD644C0", Offset = "0xD62EC0", VA = "0x180D644C0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE3B token=0x600EE3B RVA=0xD644C0");
    }

    [Token(Token = "0x600EE3C")]
    [Address(RVA = "0xD64690", Offset = "0xD63090", VA = "0x180D64690")]
    public void Init(InventoryController inventoryController, IEftSession session, Action<AreaData> onButtonClicked, Action onClosed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE3C token=0x600EE3C RVA=0xD64690");
    }

    [Token(Token = "0x600EE3D")]
    [Address(RVA = "0xD64810", Offset = "0xD63210", VA = "0x180D64810")]
    public bool IsShowing(AreaData areaData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE3D token=0x600EE3D RVA=0xD64810");
    }

    [Token(Token = "0x600EE3E")]
    [Address(RVA = "0xD64850", Offset = "0xD63250", VA = "0x180D64850")]
    public void SelectArea(AreaData areaData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE3E token=0x600EE3E RVA=0xD64850");
    }

    [Token(Token = "0x600EE3F")]
    [Address(RVA = "0xD65010", Offset = "0xD63A10", VA = "0x180D65010")]
    private void SetErrorsChecked()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE3F token=0x600EE3F RVA=0xD65010");
    }

    [Token(Token = "0x600EE40")]
    [Address(RVA = "0xD651E0", Offset = "0xD63BE0", VA = "0x180D651E0")]
    private ELevelType GetAppropriateState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE40 token=0x600EE40 RVA=0xD651E0");
    }

    [Token(Token = "0x600EE41")]
    [Address(RVA = "0xD65270", Offset = "0xD63C70", VA = "0x180D65270")]
    private void OnLevelUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE41 token=0x600EE41 RVA=0xD65270");
    }

    [Token(Token = "0x600EE42")]
    [Address(RVA = "0xD652A0", Offset = "0xD63CA0", VA = "0x180D652A0")]
    private void ReconstructScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE42 token=0x600EE42 RVA=0xD652A0");
    }

    [Token(Token = "0x600EE43")]
    [Address(RVA = "0xD65660", Offset = "0xD64060", VA = "0x180D65660")]
    private void SetState(ELevelType state, bool force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE43 token=0x600EE43 RVA=0xD65660");
    }

    [Token(Token = "0x600EE44")]
    [Address(RVA = "0xD65C90", Offset = "0xD64690", VA = "0x180D65C90")]
    [AsyncStateMachine(typeof(_003CCreateViewList_003Ed__43))]
    private Task CreateViewList(AsyncViewList<RelatedData, IAreaRelatedPanel> viewList, ELevelType levelType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE44 token=0x600EE44 RVA=0xD65C90");
    }

    [Token(Token = "0x600EE45")]
    [Address(RVA = "0xD65EC0", Offset = "0xD648C0", VA = "0x180D65EC0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE45 token=0x600EE45 RVA=0xD65EC0");
    }

    [Token(Token = "0x600EE46")]
    [Address(RVA = "0xD66040", Offset = "0xD64A40", VA = "0x180D66040")]
    [AsyncStateMachine(typeof(_003CViewListCreated_003Ed__45))]
    private Task ViewListCreated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE46 token=0x600EE46 RVA=0xD66040");
    }

    [Token(Token = "0x600EE47")]
    [Address(RVA = "0xD661F0", Offset = "0xD64BF0", VA = "0x180D661F0")]
    private Dictionary<EPanelType, RelatedData> DataToDisplay(Stage stage, ELevelType levelType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE47 token=0x600EE47 RVA=0xD661F0");
    }

    [Token(Token = "0x600EE48")]
    [Address(RVA = "0xD66A10", Offset = "0xD65410", VA = "0x180D66A10")]
    private bool IsVisibilityPass(EPanelType panelType, ELevelType levelType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE48 token=0x600EE48 RVA=0xD66A10");
    }

    [Token(Token = "0x600EE49")]
    [Address(RVA = "0xD66B60", Offset = "0xD65560", VA = "0x180D66B60")]
    private IAreaRelatedPanel ChooseView(RelatedData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE49 token=0x600EE49 RVA=0xD66B60");
    }

    [Token(Token = "0x600EE4A")]
    [Address(RVA = "0xD66BF0", Offset = "0xD655F0", VA = "0x180D66BF0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE4A token=0x600EE4A RVA=0xD66BF0");
    }

    [Token(Token = "0x600EE4B")]
    [Address(RVA = "0xD66C50", Offset = "0xD65650", VA = "0x180D66C50")]
    private void CloseSelf()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE4B token=0x600EE4B RVA=0xD66C50");
    }

    [Token(Token = "0x600EE4C")]
    [Address(RVA = "0xD66C70", Offset = "0xD65670", VA = "0x180D66C70", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE4C token=0x600EE4C RVA=0xD66C70");
    }

    [Token(Token = "0x600EE4D")]
    [Address(RVA = "0xD66E10", Offset = "0xD65810", VA = "0x180D66E10")]
    public AreaScreenSubstrate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE4D token=0x600EE4D RVA=0xD66E10");
    }

    [Token(Token = "0x600EE4E")]
    [Address(RVA = "0xD66F10", Offset = "0xD65910", VA = "0x180D66F10")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__34_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE4E token=0x600EE4E RVA=0xD66F10");
    }

    [Token(Token = "0x600EE4F")]
    [Address(RVA = "0xD66F20", Offset = "0xD65920", VA = "0x180D66F20")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__34_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE4F token=0x600EE4F RVA=0xD66F20");
    }

    [Token(Token = "0x600EE50")]
    [Address(RVA = "0xD66F30", Offset = "0xD65930", VA = "0x180D66F30")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__34_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE50 token=0x600EE50 RVA=0xD66F30");
    }

    [Token(Token = "0x600EE51")]
    [Address(RVA = "0xD65270", Offset = "0xD63C70", VA = "0x180D65270")]
    [CompilerGenerated]
    private void _003CSelectArea_003Eb__37_0(bool silent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE51 token=0x600EE51 RVA=0xD65270");
    }
}

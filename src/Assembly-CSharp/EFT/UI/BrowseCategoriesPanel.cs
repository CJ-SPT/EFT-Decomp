// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.HandBook;
using EFT.UI.Ragfair;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003BC1")]
public class BrowseCategoriesPanel : UIElement
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003BC2")]
    [CompilerGenerated]
    private struct _003C_003CAwake_003Eb__53_0_003Ed : IAsyncStateMachine
    {
        [Token(Token = "0x40134B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40134B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40134B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BrowseCategoriesPanel _003C_003E4__this;

        [Token(Token = "0x40134B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string arg;

        [Token(Token = "0x40134B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016BFD")]
        [Address(RVA = "0x16C6360", Offset = "0x16C4D60", VA = "0x1816C6360", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BFD token=0x6016BFD RVA=0x16C6360");
        }

        [Token(Token = "0x6016BFE")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BFE token=0x6016BFE RVA=0x9C8840");
        }
    }

    [Serializable]
    [Token(Token = "0x2003BC3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40134B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40134B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<NodeBaseView, bool> _003C_003E9__56_0;

        [Token(Token = "0x40134B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<HandbookNode, IEnumerable<HandbookNode>> _003C_003E9__56_2;

        [Token(Token = "0x6016BFF")]
        [Address(RVA = "0x16C65A0", Offset = "0x16C4FA0", VA = "0x1816C65A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BFF token=0x6016BFF RVA=0x16C65A0");
        }

        [Token(Token = "0x6016C00")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C00 token=0x6016C00 RVA=0x6C2000");
        }

        [Token(Token = "0x6016C01")]
        [Address(RVA = "0x16C6640", Offset = "0x16C5040", VA = "0x1816C6640")]
        internal bool _003CGetNodeRecursively_003Eb__56_0(NodeBaseView nodeView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C01 token=0x6016C01 RVA=0x16C6640");
        }

        [Token(Token = "0x6016C02")]
        [Address(RVA = "0x16C6660", Offset = "0x16C5060", VA = "0x1816C6660")]
        internal IEnumerable<HandbookNode> _003CGetNodeRecursively_003Eb__56_2(HandbookNode y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C02 token=0x6016C02 RVA=0x16C6660");
        }
    }

    [Token(Token = "0x2003BC4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass56_0
    {
        [Token(Token = "0x40134BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string id;

        [Token(Token = "0x40134BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Func<HandbookNode, bool> _003C_003E9__3;

        [Token(Token = "0x6016C03")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass56_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C03 token=0x6016C03 RVA=0x6C2000");
        }

        [Token(Token = "0x6016C04")]
        [Address(RVA = "0x16C66B0", Offset = "0x16C50B0", VA = "0x1816C66B0")]
        internal bool _003CGetNodeRecursively_003Eb__1(NodeBaseView nodeView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C04 token=0x6016C04 RVA=0x16C66B0");
        }

        [Token(Token = "0x6016C05")]
        [Address(RVA = "0x16C6970", Offset = "0x16C5370", VA = "0x1816C6970")]
        internal bool _003CGetNodeRecursively_003Eb__3(HandbookNode childNode)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C05 token=0x6016C05 RVA=0x16C6970");
        }
    }

    [Token(Token = "0x2003BC5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass58_0
    {
        [Token(Token = "0x40134BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BrowseCategoriesPanel _003C_003E4__this;

        [Token(Token = "0x40134BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool searchCanceled;

        [Token(Token = "0x40134BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SearchQuery query;

        [Token(Token = "0x40134BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Func<HandbookNode, bool> _003C_003E9__3;

        [Token(Token = "0x6016C06")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass58_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C06 token=0x6016C06 RVA=0x6C2000");
        }

        [Token(Token = "0x6016C07")]
        [Address(RVA = "0x16C69E0", Offset = "0x16C53E0", VA = "0x1816C69E0")]
        internal void _003CFilter_003Eg__CancelSearch_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C07 token=0x6016C07 RVA=0x16C69E0");
        }

        [Token(Token = "0x6016C08")]
        [Address(RVA = "0x16C6BB0", Offset = "0x16C55B0", VA = "0x1816C6BB0")]
        internal bool _003CFilter_003Eb__1(HandbookNode x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C08 token=0x6016C08 RVA=0x16C6BB0");
        }

        [Token(Token = "0x6016C09")]
        [Address(RVA = "0x16C6C90", Offset = "0x16C5690", VA = "0x1816C6C90")]
        internal HandbookNode _003CFilter_003Eb__2(HandbookNode x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C09 token=0x6016C09 RVA=0x16C6C90");
        }

        [Token(Token = "0x6016C0A")]
        [Address(RVA = "0x16C6CD0", Offset = "0x16C56D0", VA = "0x1816C6CD0")]
        internal bool _003CFilter_003Eb__3(HandbookNode node)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C0A token=0x6016C0A RVA=0x16C6CD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003BC6")]
    [CompilerGenerated]
    private struct _003CFilter_003Ed__58 : IAsyncStateMachine
    {
        [Token(Token = "0x40134C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40134C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40134C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BrowseCategoriesPanel _003C_003E4__this;

        [Token(Token = "0x40134C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string value;

        [Token(Token = "0x40134C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass58_0 _003C_003E8__1;

        [Token(Token = "0x40134C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private int _003Ccounter_003E5__2;

        [Token(Token = "0x40134C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x40134C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private IEnumerator<HandbookNode> _003C_003E7__wrap2;

        [Token(Token = "0x40134C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x6016C0B")]
        [Address(RVA = "0x16C6D80", Offset = "0x16C5780", VA = "0x1816C6D80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C0B token=0x6016C0B RVA=0x16C6D80");
        }

        [Token(Token = "0x6016C0C")]
        [Address(RVA = "0x16C7CC0", Offset = "0x16C66C0", VA = "0x1816C7CC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C0C token=0x6016C0C RVA=0x16C7CC0");
        }
    }

    [Token(Token = "0x401349A")]
    protected const string QUEST_CATEGORY_ID = "5b619f1a86f77450a702a6f3";

    [Token(Token = "0x401349B")]
    private const int MINIMUM_SEARCH_THRESHOLD = 3;

    [Token(Token = "0x401349C")]
    private const float ANTISPAM_FILTER = 1f;

    [Token(Token = "0x401349D")]
    private const int SEARCH_BATCH_SIZE = 10;

    [Token(Token = "0x401349E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    protected TMP_InputField SearchInputField;

    [Token(Token = "0x401349F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    protected CombinedView CombinedCategoryView;

    [Token(Token = "0x40134A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    protected RectTransform CategoryViewsContainer;

    [Token(Token = "0x40134A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x40134A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _searchIcon;

    [Token(Token = "0x40134A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Action m__onSearchCancelled;

    [Token(Token = "0x40134A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private Action m_OnFiltered;

    [Token(Token = "0x40134A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private HandbookNodes FilteredNodes__BackingField;

    [Token(Token = "0x40134A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private SimpleContextMenu ContextMenu__BackingField;

    [Token(Token = "0x40134A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private RagFair Ragfair__BackingField;

    [Token(Token = "0x40134A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private Handbook Handbook__BackingField;

    [Token(Token = "0x40134A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private HandbookNodes Nodes__BackingField;

    [Token(Token = "0x40134AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private EViewListType ViewListType__BackingField;

    [Token(Token = "0x40134AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD4")]
    [CompilerGenerated]
    private EWindowType WindowType__BackingField;

    [Token(Token = "0x40134AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    protected readonly Dictionary<string, NodeBaseView> ViewNodes;

    [Token(Token = "0x40134AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    protected BindableAsyncViewList<HandbookNode, CombinedView> ViewList;

    [Token(Token = "0x40134AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    protected Action<NodeBaseView, string> OnSelection;

    [Token(Token = "0x40134AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private bool _clearedAlready;

    [Token(Token = "0x40134B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private string _previousFilter;

    [Token(Token = "0x40134B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private bool _loading;

    [Token(Token = "0x170039FC")]
    protected virtual string FilterString
    {
        [Token(Token = "0x6016BE1")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BE1 token=0x6016BE1 RVA=0xA8D1C0"); }
    }

    [Token(Token = "0x170039FD")]
    protected HandbookNodes FilteredNodes
    {
        [Token(Token = "0x6016BE2")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016BE2 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FilteredNodes__BackingField;
        }
        [Token(Token = "0x6016BE3")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BE3 token=0x6016BE3 RVA=0x722B60"); }
    }

    [Token(Token = "0x170039FE")]
    protected SimpleContextMenu ContextMenu
    {
        [Token(Token = "0x6016BE4")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016BE4 nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ContextMenu__BackingField;
        }
        [Token(Token = "0x6016BE5")]
        [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BE5 token=0x6016BE5 RVA=0x722BD0"); }
    }

    [Token(Token = "0x170039FF")]
    protected RagFair Ragfair
    {
        [Token(Token = "0x6016BE6")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016BE6 nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Ragfair__BackingField;
        }
        [Token(Token = "0x6016BE7")]
        [Address(RVA = "0x722C40", Offset = "0x721640", VA = "0x180722C40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BE7 token=0x6016BE7 RVA=0x722C40"); }
    }

    [Token(Token = "0x17003A00")]
    protected Handbook Handbook
    {
        [Token(Token = "0x6016BE8")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016BE8 nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Handbook__BackingField;
        }
        [Token(Token = "0x6016BE9")]
        [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BE9 token=0x6016BE9 RVA=0x722CB0"); }
    }

    [Token(Token = "0x17003A01")]
    protected virtual bool DisplayLoadingStatus
    {
        [Token(Token = "0x6016BEA")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "20")]
        get
        {
            // Reimplemented token=0x06016BEA nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003A02")]
    private HandbookNodes Nodes
    {
        [Token(Token = "0x6016BEB")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016BEB nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Nodes__BackingField;
        }
        [Token(Token = "0x6016BEC")]
        [Address(RVA = "0x722D20", Offset = "0x721720", VA = "0x180722D20")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BEC token=0x6016BEC RVA=0x722D20"); }
    }

    [Token(Token = "0x17003A03")]
    private EViewListType ViewListType
    {
        [Token(Token = "0x6016BED")]
        [Address(RVA = "0x729A30", Offset = "0x728430", VA = "0x180729A30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016BED nativeRVA=0x729A30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ViewListType__BackingField;
        }
        [Token(Token = "0x6016BEE")]
        [Address(RVA = "0x729A40", Offset = "0x728440", VA = "0x180729A40")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06016BEE nativeRVA=0x729A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ViewListType__BackingField = value;
        }
    }

    [Token(Token = "0x17003A04")]
    public EWindowType WindowType
    {
        [Token(Token = "0x6016BEF")]
        [Address(RVA = "0x729A50", Offset = "0x728450", VA = "0x180729A50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016BEF nativeRVA=0x729A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WindowType__BackingField;
        }
        [Token(Token = "0x6016BF0")]
        [Address(RVA = "0x729A60", Offset = "0x728460", VA = "0x180729A60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06016BF0 nativeRVA=0x729A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WindowType__BackingField = value;
        }
    }

    [Token(Token = "0x1400048F")]
    private event Action _onSearchCancelled
    {
        [Token(Token = "0x6016BDD")]
        [Address(RVA = "0x16C4D20", Offset = "0x16C3720", VA = "0x1816C4D20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BDD token=0x6016BDD RVA=0x16C4D20"); }
        [Token(Token = "0x6016BDE")]
        [Address(RVA = "0x16C4E20", Offset = "0x16C3820", VA = "0x1816C4E20")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BDE token=0x6016BDE RVA=0x16C4E20"); }
    }

    [Token(Token = "0x14000490")]
    public event Action OnFiltered
    {
        [Token(Token = "0x6016BDF")]
        [Address(RVA = "0x16C4F20", Offset = "0x16C3920", VA = "0x1816C4F20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BDF token=0x6016BDF RVA=0x16C4F20"); }
        [Token(Token = "0x6016BE0")]
        [Address(RVA = "0x16C5020", Offset = "0x16C3A20", VA = "0x1816C5020")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BE0 token=0x6016BE0 RVA=0x16C5020"); }
    }

    [Token(Token = "0x6016BF1")]
    [Address(RVA = "0x16C5120", Offset = "0x16C3B20", VA = "0x1816C5120", Slot = "21")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BF1 token=0x6016BF1 RVA=0x16C5120");
    }

    [Token(Token = "0x6016BF2")]
    [Address(RVA = "0x16C51E0", Offset = "0x16C3BE0", VA = "0x1816C51E0")]
    protected void Show(
        RagFair ragfair,
        Handbook handbook,
        HandbookNodes nodes,
        HandbookNodes filteredNodes,
        [CanBeNull] SimpleContextMenu contextMenu,
        EViewListType viewListType,
        EWindowType windowType,
        Action<NodeBaseView, string> onSelection
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BF2 token=0x6016BF2 RVA=0x16C51E0");
    }

    [Token(Token = "0x6016BF3")]
    [Address(RVA = "0x16C5560", Offset = "0x16C3F60", VA = "0x1816C5560")]
    [CanBeNull]
    protected NodeBaseView GetNode(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BF3 token=0x6016BF3 RVA=0x16C5560");
    }

    [Token(Token = "0x6016BF4")]
    [Address(RVA = "0x16C56F0", Offset = "0x16C40F0", VA = "0x1816C56F0")]
    [CanBeNull]
    private NodeBaseView GetNodeRecursively(string id, [CanBeNull] IEnumerable<NodeBaseView> selection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BF4 token=0x6016BF4 RVA=0x16C56F0");
    }

    [Token(Token = "0x6016BF5")]
    [Address(RVA = "0x16C5B80", Offset = "0x16C4580", VA = "0x1816C5B80")]
    [CanBeNull]
    public NodeBaseView SelectNode(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BF5 token=0x6016BF5 RVA=0x16C5B80");
    }

    [Token(Token = "0x6016BF6")]
    [Address(RVA = "0x16C5C70", Offset = "0x16C4670", VA = "0x1816C5C70")]
    [AsyncStateMachine(typeof(_003CFilter_003Ed__58))]
    protected Task Filter(string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BF6 token=0x6016BF6 RVA=0x16C5C70");
    }

    [Token(Token = "0x6016BF7")]
    [Address(RVA = "0x16C5E90", Offset = "0x16C4890", VA = "0x1816C5E90")]
    private void SetLoadingProcess(bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BF7 token=0x6016BF7 RVA=0x16C5E90");
    }

    [Token(Token = "0x6016BF8")]
    [Address(RVA = "0x16C5F00", Offset = "0x16C4900", VA = "0x1816C5F00", Slot = "22")]
    protected virtual void FilterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BF8 token=0x6016BF8 RVA=0x16C5F00");
    }

    [Token(Token = "0x6016BF9")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "23")]
    protected virtual bool Allowed(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BF9 token=0x6016BF9 RVA=0x746A10");
    }

    [Token(Token = "0x6016BFA")]
    [Address(RVA = "0x16C5F90", Offset = "0x16C4990", VA = "0x1816C5F90", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BFA token=0x6016BFA RVA=0x16C5F90");
    }

    [Token(Token = "0x6016BFB")]
    [Address(RVA = "0x16C6070", Offset = "0x16C4A70", VA = "0x1816C6070")]
    public BrowseCategoriesPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BFB token=0x6016BFB RVA=0x16C6070");
    }

    [Token(Token = "0x6016BFC")]
    [Address(RVA = "0x16C6140", Offset = "0x16C4B40", VA = "0x1816C6140")]
    [AsyncStateMachine(typeof(_003C_003CAwake_003Eb__53_0_003Ed))]
    [CompilerGenerated]
    private void _003CAwake_003Eb__53_0(string arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BFC token=0x6016BFC RVA=0x16C6140");
    }
}

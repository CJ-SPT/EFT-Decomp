// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003CD3")]
[UsedImplicitly]
public sealed class StashSearchWindow : PaginationWindow
{
    [Token(Token = "0x2003CD4")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4013A70")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Item, MongoID> _003C0_003E__TemplateIdSelector;
    }

    [Serializable]
    [Token(Token = "0x2003CD5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013A71")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013A72")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Item, string> _003C_003E9__48_1;

        [Token(Token = "0x601721D")]
        [Address(RVA = "0x1772110", Offset = "0x1770B10", VA = "0x181772110")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601721D token=0x601721D RVA=0x1772110");
        }

        [Token(Token = "0x601721E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601721E token=0x601721E RVA=0x6C2000");
        }

        [Token(Token = "0x601721F")]
        [Address(RVA = "0x76A280", Offset = "0x768C80", VA = "0x18076A280")]
        internal string _003CGetAllItems_003Eb__48_1(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601721F token=0x601721F RVA=0x76A280");
        }
    }

    [Token(Token = "0x2003CD6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass48_0
    {
        [Token(Token = "0x4013A73")]
        [FieldOffset(Offset = "0x10")]
        public StashSearchWindow _003C_003E4__this;

        [Token(Token = "0x4013A74")]
        [FieldOffset(Offset = "0x18")]
        public bool useFilter;

        [Token(Token = "0x6017220")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass48_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017220 token=0x6017220 RVA=0x6C2000");
        }

        [Token(Token = "0x6017221")]
        [Address(RVA = "0x17721B0", Offset = "0x1770BB0", VA = "0x1817721B0")]
        internal bool _003CGetAllItems_003Eb__0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017221 token=0x6017221 RVA=0x17721B0");
        }

        [Token(Token = "0x6017222")]
        [Address(RVA = "0x17721E0", Offset = "0x1770BE0", VA = "0x1817721E0")]
        internal bool _003CGetAllItems_003Eg__CheckItemInternal_007C2(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017222 token=0x6017222 RVA=0x17721E0");
        }

        [Token(Token = "0x6017223")]
        [Address(RVA = "0x1772210", Offset = "0x1770C10", VA = "0x181772210")]
        internal bool _003CGetAllItems_003Eg__GoDeeperCheck_007C3(IContainer container)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017223 token=0x6017223 RVA=0x1772210");
        }

        [Token(Token = "0x6017224")]
        [Address(RVA = "0x17723C0", Offset = "0x1770DC0", VA = "0x1817723C0")]
        internal bool _003CGetAllItems_003Eg__GoInsideCheck_007C4(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017224 token=0x6017224 RVA=0x17723C0");
        }
    }

    [Token(Token = "0x2003CD7")]
    [CompilerGenerated]
    private sealed class _003CGetGroupedItems_003Ed__50 : IEnumerable<Item>, IEnumerable, IEnumerator<Item>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4013A75")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4013A76")]
        [FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x4013A77")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4013A78")]
        [FieldOffset(Offset = "0x28")]
        public StashSearchWindow _003C_003E4__this;

        [Token(Token = "0x4013A79")]
        [FieldOffset(Offset = "0x30")]
        private IEnumerator<Item> _003C_003E7__wrap1;

        [Token(Token = "0x4013A7A")]
        [FieldOffset(Offset = "0x38")]
        private Dictionary<ItemTemplate, List<Item>>.Enumerator _003C_003E7__wrap2;

        [Token(Token = "0x17003AB5")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x601722A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601722A token=0x601722A RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003AB6")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601722C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601722C token=0x601722C RVA=0x765DD0"); }
        }

        [Token(Token = "0x6017225")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetGroupedItems_003Ed__50(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017225 token=0x6017225 RVA=0x76B320");
        }

        [Token(Token = "0x6017226")]
        [Address(RVA = "0x17724E0", Offset = "0x1770EE0", VA = "0x1817724E0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017226 token=0x6017226 RVA=0x17724E0");
        }

        [Token(Token = "0x6017227")]
        [Address(RVA = "0x1772690", Offset = "0x1771090", VA = "0x181772690", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017227 token=0x6017227 RVA=0x1772690");
        }

        [Token(Token = "0x6017228")]
        [Address(RVA = "0x1773230", Offset = "0x1771C30", VA = "0x181773230")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017228 token=0x6017228 RVA=0x1773230");
        }

        [Token(Token = "0x6017229")]
        [Address(RVA = "0x1773290", Offset = "0x1771C90", VA = "0x181773290")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017229 token=0x6017229 RVA=0x1773290");
        }

        [Token(Token = "0x601722B")]
        [Address(RVA = "0x17732E0", Offset = "0x1771CE0", VA = "0x1817732E0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601722B token=0x601722B RVA=0x17732E0");
        }

        [Token(Token = "0x601722D")]
        [Address(RVA = "0x1773320", Offset = "0x1771D20", VA = "0x181773320", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601722D token=0x601722D RVA=0x1773320");
        }

        [Token(Token = "0x601722E")]
        [Address(RVA = "0x1773320", Offset = "0x1771D20", VA = "0x181773320", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601722E token=0x601722E RVA=0x1773320");
        }
    }

    [Token(Token = "0x4013A59")]
    [FieldOffset(Offset = "0x150")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private ToggleEFT _searchEquipmentToggle;

    [Token(Token = "0x4013A5A")]
    [FieldOffset(Offset = "0x158")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private ToggleEFT _searchStashToggle;

    [Token(Token = "0x4013A5B")]
    [FieldOffset(Offset = "0x160")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private TMP_InputField _searchField;

    [Token(Token = "0x4013A5C")]
    [FieldOffset(Offset = "0x168")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private ToggleEFT _nestedSearchToggle;

    [Token(Token = "0x4013A5D")]
    [FieldOffset(Offset = "0x170")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private ToggleEFT _searchInLockedToggle;

    [Token(Token = "0x4013A5E")]
    [FieldOffset(Offset = "0x178")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private ToggleEFT _searchComponentsToggle;

    [Token(Token = "0x4013A5F")]
    [FieldOffset(Offset = "0x180")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private ToggleEFT _searchForSpawnedInSessionToggle;

    [Token(Token = "0x4013A60")]
    [FieldOffset(Offset = "0x188")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private FilterPanel _filterPanel;

    [Token(Token = "0x4013A61")]
    [FieldOffset(Offset = "0x190")]
    private CompoundItem _container;

    [Token(Token = "0x4013A62")]
    [FieldOffset(Offset = "0x198")]
    private CompoundItem _equipment;

    [Token(Token = "0x4013A63")]
    [FieldOffset(Offset = "0x1A0")]
    private CompoundItem _currentContainer;

    [Token(Token = "0x4013A64")]
    [FieldOffset(Offset = "0x1A8")]
    private bool _group;

    [Token(Token = "0x4013A65")]
    [FieldOffset(Offset = "0x1A9")]
    private bool _nestedSearch;

    [Token(Token = "0x4013A66")]
    [FieldOffset(Offset = "0x1AA")]
    private bool _skipLocked;

    [Token(Token = "0x4013A67")]
    [FieldOffset(Offset = "0x1AB")]
    private bool _searchForComponents;

    [Token(Token = "0x4013A68")]
    [FieldOffset(Offset = "0x1AC")]
    private bool _spawnedInSessionOnly;

    [Token(Token = "0x4013A69")]
    [FieldOffset(Offset = "0x1B0")]
    private string _textSearch;

    [Token(Token = "0x4013A6A")]
    [FieldOffset(Offset = "0x1B8")]
    private bool _filterUpdateRequired;

    [Token(Token = "0x4013A6B")]
    [FieldOffset(Offset = "0x1C0")]
    private readonly List<MongoID> _textSearchTemplates;

    [Token(Token = "0x4013A6C")]
    [FieldOffset(Offset = "0x1C8")]
    private readonly Dictionary<ItemTemplate, List<Item>> _groupedItems;

    [Token(Token = "0x4013A6D")]
    private const int MIN_GRID_WIDTH = 12;

    [Token(Token = "0x4013A6E")]
    private const int MIN_GRID_HEIGHT = 12;

    [Token(Token = "0x4013A6F")]
    [FieldOffset(Offset = "0x1D0")]
    private readonly HashSet<Item> _itemCache;

    [Token(Token = "0x17003AB0")]
    protected override bool DragEnabled
    {
        [Token(Token = "0x6017200")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "33")]
        get
        {
            // Reimplemented token=0x06017200 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17003AB1")]
    protected override bool ShowInCenter
    {
        [Token(Token = "0x6017201")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "42")]
        get
        {
            // Reimplemented token=0x06017201 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003AB2")]
    protected override int GridWidth
    {
        [Token(Token = "0x6017202")]
        [Address(RVA = "0xDD5100", Offset = "0xDD3B00", VA = "0x180DD5100", Slot = "47")]
        get
        {
            // Reimplemented token=0x06017202 nativeRVA=0xDD5100.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 12;
        }
    }

    [Token(Token = "0x17003AB3")]
    protected override int GridHeight
    {
        [Token(Token = "0x6017203")]
        [Address(RVA = "0xDD5100", Offset = "0xDD3B00", VA = "0x180DD5100", Slot = "48")]
        get
        {
            // Reimplemented token=0x06017203 nativeRVA=0xDD5100.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 12;
        }
    }

    [Token(Token = "0x17003AB4")]
    protected override bool ItemsUpdateRequired
    {
        [Token(Token = "0x6017204")]
        [Address(RVA = "0x15EADE0", Offset = "0x15E97E0", VA = "0x1815EADE0", Slot = "53")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017204 token=0x6017204 RVA=0x15EADE0"); }
        [Token(Token = "0x6017205")]
        [Address(RVA = "0x176F7B0", Offset = "0x176E1B0", VA = "0x18176F7B0", Slot = "54")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017205 token=0x6017205 RVA=0x176F7B0"); }
    }

    [Token(Token = "0x6017206")]
    [Address(RVA = "0x176F7D0", Offset = "0x176E1D0", VA = "0x18176F7D0")]
    public DialogWindowContext Show(
        CompoundItem container,
        InventoryEquipment equipment,
        IInventoryProfileInfo profile,
        ItemController itemController,
        ItemContext itemContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017206 token=0x6017206 RVA=0x176F7D0");
    }

    [Token(Token = "0x6017207")]
    [Address(RVA = "0x1770300", Offset = "0x176ED00", VA = "0x181770300", Slot = "43")]
    protected override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017207 token=0x6017207 RVA=0x1770300");
    }

    [Token(Token = "0x6017208")]
    [Address(RVA = "0x17705D0", Offset = "0x176EFD0", VA = "0x1817705D0")]
    private void SearchEquipmentHandler(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017208 token=0x6017208 RVA=0x17705D0");
    }

    [Token(Token = "0x6017209")]
    [Address(RVA = "0x17705F0", Offset = "0x176EFF0", VA = "0x1817705F0")]
    private void SearchStashHandler(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017209 token=0x6017209 RVA=0x17705F0");
    }

    [Token(Token = "0x601720A")]
    [Address(RVA = "0x1770610", Offset = "0x176F010", VA = "0x181770610")]
    private void SetCurrentContainer(CompoundItem container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601720A token=0x601720A RVA=0x1770610");
    }

    [Token(Token = "0x601720B")]
    [Address(RVA = "0x17706C0", Offset = "0x176F0C0", VA = "0x1817706C0")]
    private void NestedSearchToggleHandler(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601720B token=0x601720B RVA=0x17706C0");
    }

    [Token(Token = "0x601720C")]
    [Address(RVA = "0x17706E0", Offset = "0x176F0E0", VA = "0x1817706E0")]
    private void GroupToggleHandler(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601720C token=0x601720C RVA=0x17706E0");
    }

    [Token(Token = "0x601720D")]
    [Address(RVA = "0x1770700", Offset = "0x176F100", VA = "0x181770700")]
    private void SearchInLockedHandler(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601720D token=0x601720D RVA=0x1770700");
    }

    [Token(Token = "0x601720E")]
    [Address(RVA = "0x1770720", Offset = "0x176F120", VA = "0x181770720")]
    private void SearchForComponentsHandler(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601720E token=0x601720E RVA=0x1770720");
    }

    [Token(Token = "0x601720F")]
    [Address(RVA = "0x1770740", Offset = "0x176F140", VA = "0x181770740")]
    private void SearchSpawnedInSessionHandler(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601720F token=0x601720F RVA=0x1770740");
    }

    [Token(Token = "0x6017210")]
    [Address(RVA = "0x1770760", Offset = "0x176F160", VA = "0x181770760")]
    private void SearchTextChangeHandler(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017210 token=0x6017210 RVA=0x1770760");
    }

    [Token(Token = "0x6017211")]
    [Address(RVA = "0x1770D90", Offset = "0x176F790", VA = "0x181770D90")]
    private void FilterChangeHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017211 token=0x6017211 RVA=0x1770D90");
    }

    [Token(Token = "0x6017212")]
    [Address(RVA = "0x1770DC0", Offset = "0x176F7C0", VA = "0x181770DC0")]
    private bool CheckItem(Item item, bool useFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017212 token=0x6017212 RVA=0x1770DC0");
    }

    [Token(Token = "0x6017213")]
    [Address(RVA = "0x17710F0", Offset = "0x176FAF0", VA = "0x1817710F0", Slot = "56")]
    protected override bool CheckForUpdateItemsRequirement(Item item, ItemAddress itemAddress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017213 token=0x6017213 RVA=0x17710F0");
    }

    [Token(Token = "0x6017214")]
    [Address(RVA = "0x1771350", Offset = "0x176FD50", VA = "0x181771350")]
    private IEnumerable<Item> GetAllItems(bool useFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017214 token=0x6017214 RVA=0x1771350");
    }

    [Token(Token = "0x6017215")]
    [Address(RVA = "0x17718F0", Offset = "0x17702F0", VA = "0x1817718F0")]
    private Item GetRootItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017215 token=0x6017215 RVA=0x17718F0");
    }

    [Token(Token = "0x6017216")]
    [Address(RVA = "0x1771AB0", Offset = "0x17704B0", VA = "0x181771AB0")]
    [IteratorStateMachine(typeof(_003CGetGroupedItems_003Ed__50))]
    private IEnumerable<Item> GetGroupedItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017216 token=0x6017216 RVA=0x1771AB0");
    }

    [Token(Token = "0x6017217")]
    [Address(RVA = "0x1771B60", Offset = "0x1770560", VA = "0x181771B60", Slot = "55")]
    protected override IEnumerable<Item> GetItemsToHandover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017217 token=0x6017217 RVA=0x1771B60");
    }

    [Token(Token = "0x6017218")]
    [Address(RVA = "0x1771C20", Offset = "0x1770620", VA = "0x181771C20")]
    private static MongoID TemplateIdSelector(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017218 token=0x6017218 RVA=0x1771C20");
    }

    [Token(Token = "0x6017219")]
    [Address(RVA = "0x1771C80", Offset = "0x1770680", VA = "0x181771C80", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017219 token=0x6017219 RVA=0x1771C80");
    }

    [Token(Token = "0x601721A")]
    [Address(RVA = "0x1771D20", Offset = "0x1770720", VA = "0x181771D20")]
    public StashSearchWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601721A token=0x601721A RVA=0x1771D20");
    }

    [Token(Token = "0x601721B")]
    [Address(RVA = "0x1772060", Offset = "0x1770A60", VA = "0x181772060")]
    [CompilerGenerated]
    private void _003CShow_003Eb__34_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601721B token=0x601721B RVA=0x1772060");
    }

    [Token(Token = "0x601721C")]
    [Address(RVA = "0x1772100", Offset = "0x1770B00", VA = "0x181772100")]
    [CompilerGenerated]
    private void _003CShow_003Eb__34_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601721C token=0x601721C RVA=0x1772100");
    }
}

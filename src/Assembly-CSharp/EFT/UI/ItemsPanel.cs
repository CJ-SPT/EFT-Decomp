// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.UI.Builds;
using EFT.UI.DragAndDrop;
using EFT.UI.Health;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003AD6")]
[UsedImplicitly]
public sealed class ItemsPanel : UIElement
{
    [Token(Token = "0x2003AD7")]
    public enum EItemsTab
    {
        [Token(Token = "0x4012FC8")]
        Gear,

        [Token(Token = "0x4012FC9")]
        Health,
    }

    [Token(Token = "0x2003AD8")]
    public sealed class ItemsTabController : UIElementTabController<ItemsPanel>
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003AD9")]
        [CompilerGenerated]
        private struct _003CTryHide_003Ed__15 : IAsyncStateMachine
        {
            [Token(Token = "0x4012FD7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4012FD8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x4012FD9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public ItemsTabController _003C_003E4__this;

            [Token(Token = "0x4012FDA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x6016723")]
            [Address(RVA = "0x165BAB0", Offset = "0x165A4B0", VA = "0x18165BAB0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016723 token=0x6016723 RVA=0x165BAB0");
            }

            [Token(Token = "0x6016724")]
            [Address(RVA = "0x165BF40", Offset = "0x165A940", VA = "0x18165BF40", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016724 token=0x6016724 RVA=0x165BF40");
            }
        }

        [Token(Token = "0x4012FCA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly InventoryController _inventoryController;

        [Token(Token = "0x4012FCB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private readonly IEftSession _session;

        [Token(Token = "0x4012FCC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private readonly CompoundItem _lootItem;

        [Token(Token = "0x4012FCD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private readonly ItemContext _sourceContext;

        [Token(Token = "0x4012FCE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private readonly IHealthController _health;

        [Token(Token = "0x4012FCF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private readonly InsuranceCompany _insurance;

        [Token(Token = "0x4012FD0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private readonly EItemsTab _currentTab;

        [Token(Token = "0x4012FD1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private readonly EquipmentBuildsStorage _buildStorage;

        [Token(Token = "0x4012FD2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private readonly bool _inRaid;

        [Token(Token = "0x4012FD3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private readonly SortingTable _sortingTable;

        [Token(Token = "0x4012FD4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private readonly bool _inventoryBlocked;

        [Token(Token = "0x4012FD5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private readonly Profile _profile;

        [Token(Token = "0x4012FD6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private readonly SimpleStashPanel.EStashSearchAvailability _searchAvailability;

        [Token(Token = "0x601671F")]
        [Address(RVA = "0x165B380", Offset = "0x1659D80", VA = "0x18165B380")]
        public ItemsTabController(
            ItemsPanel itemsTab,
            ItemContext sourceContext,
            CompoundItem lootItem,
            IEftSession session,
            InventoryController inventoryController,
            IHealthController health,
            Profile profile,
            InsuranceCompany insurance,
            EquipmentBuildsStorage buildsStorage,
            EItemsTab currentTab,
            bool inRaid,
            SortingTable sortingTable,
            SimpleStashPanel.EStashSearchAvailability searchAvailability,
            bool inventoryBlocked
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601671F token=0x601671F RVA=0x165B380");
        }

        [Token(Token = "0x6016720")]
        [Address(RVA = "0x165B750", Offset = "0x165A150", VA = "0x18165B750", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016720 token=0x6016720 RVA=0x165B750");
        }

        [Token(Token = "0x6016721")]
        [Address(RVA = "0x165B880", Offset = "0x165A280", VA = "0x18165B880", Slot = "7")]
        [AsyncStateMachine(typeof(_003CTryHide_003Ed__15))]
        public override Task<bool> TryHide()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016721 token=0x6016721 RVA=0x165B880");
        }

        [Token(Token = "0x6016722")]
        [Address(RVA = "0x165BA00", Offset = "0x165A400", VA = "0x18165BA00")]
        [CompilerGenerated]
        [DebuggerHidden]
        private Task<bool> _003C_003En__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016722 token=0x6016722 RVA=0x165BA00");
        }
    }

    [Token(Token = "0x2003ADA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass26_0
    {
        [Token(Token = "0x4012FDB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BackEndInventoryController backendController;

        [Token(Token = "0x4012FDC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ItemsPanel _003C_003E4__this;

        [Token(Token = "0x6016725")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016725 token=0x6016725 RVA=0x6C2000");
        }

        [Token(Token = "0x6016726")]
        [Address(RVA = "0x165BFB0", Offset = "0x165A9B0", VA = "0x18165BFB0")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016726 token=0x6016726 RVA=0x165BFB0");
        }
    }

    [Token(Token = "0x2003ADB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x4012FDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemsPanel _003C_003E4__this;

        [Token(Token = "0x4012FDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ItemContext equipmentContext;

        [Token(Token = "0x6016727")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016727 token=0x6016727 RVA=0x6C2000");
        }

        [Token(Token = "0x6016728")]
        [Address(RVA = "0x165C090", Offset = "0x165AA90", VA = "0x18165C090")]
        internal void _003CUpdateEquipment_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016728 token=0x6016728 RVA=0x165C090");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003ADC")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__26 : IAsyncStateMachine
    {
        [Token(Token = "0x4012FDF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012FE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012FE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemsPanel _003C_003E4__this;

        [Token(Token = "0x4012FE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IEftSession session;

        [Token(Token = "0x4012FE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public InventoryController inventoryController;

        [Token(Token = "0x4012FE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public IHealthController health;

        [Token(Token = "0x4012FE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Profile profile;

        [Token(Token = "0x4012FE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public InsuranceCompany insurance;

        [Token(Token = "0x4012FE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public bool isInventoryBlocked;

        [Token(Token = "0x4012FE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
        public EItemsTab currentTab;

        [Token(Token = "0x4012FE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public EquipmentBuildsStorage buildsStorage;

        [Token(Token = "0x4012FEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public InventoryEquipment equipment;

        [Token(Token = "0x4012FEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public ItemContext sourceContext;

        [Token(Token = "0x4012FEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public bool inRaid;

        [Token(Token = "0x4012FED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public CompoundItem lootItem;

        [Token(Token = "0x4012FEE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public SortingTable sortingTable;

        [Token(Token = "0x4012FEF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public SimpleStashPanel.EStashSearchAvailability searchAvailability;

        [Token(Token = "0x4012FF0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4012FF1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x6016729")]
        [Address(RVA = "0x165C0D0", Offset = "0x165AAD0", VA = "0x18165C0D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016729 token=0x6016729 RVA=0x165C0D0");
        }

        [Token(Token = "0x601672A")]
        [Address(RVA = "0x165CED0", Offset = "0x165B8D0", VA = "0x18165CED0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601672A token=0x601672A RVA=0x165CED0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003ADD")]
    [CompilerGenerated]
    private struct _003CUpdateEquipment_003Ed__27 : IAsyncStateMachine
    {
        [Token(Token = "0x4012FF2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012FF3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012FF4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemsPanel _003C_003E4__this;

        [Token(Token = "0x4012FF5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemContext sourceContext;

        [Token(Token = "0x4012FF6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public InventoryEquipment inventoryEquipment;

        [Token(Token = "0x4012FF7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public bool inRaid;

        [Token(Token = "0x4012FF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x39")]
        public bool splitInFrames;

        [Token(Token = "0x4012FF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private _003C_003Ec__DisplayClass27_0 _003C_003E8__1;

        [Token(Token = "0x4012FFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x601672B")]
        [Address(RVA = "0x165CF30", Offset = "0x165B930", VA = "0x18165CF30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601672B token=0x601672B RVA=0x165CF30");
        }

        [Token(Token = "0x601672C")]
        [Address(RVA = "0x165D980", Offset = "0x165C380", VA = "0x18165D980", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601672C token=0x601672C RVA=0x165D980");
        }
    }

    [Token(Token = "0x4012FB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private SimpleStashPanel _simpleStashPanel;

    [Token(Token = "0x4012FB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private ComplexStashPanel _complexStashPanel;

    [Token(Token = "0x4012FB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private HealthParametersPanel _healthParametersPanel;

    [Token(Token = "0x4012FB4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private EquipmentBuildPanel _equipmentBuildPanel;

    [Token(Token = "0x4012FB5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private EquipmentTab _equipmentPanel;

    [Token(Token = "0x4012FB6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private InventoryScreenHealthPanel _healthPanel;

    [Token(Token = "0x4012FB7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private ContainersPanel _containers;

    [Token(Token = "0x4012FB8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private InventoryScreenQuickAccessPanel _quickUse;

    [Token(Token = "0x4012FB9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _equipmentPartBlocker;

    [Token(Token = "0x4012FBA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x4012FBB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private Action m_OnBackButtonClick;

    [Token(Token = "0x4012FBC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    public bool SplitInFrames;

    [Token(Token = "0x4012FBD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCC")]
    private EItemsTab _currentTab;

    [Token(Token = "0x4012FBE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private IEftSession _session;

    [Token(Token = "0x4012FBF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4012FC0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x4012FC1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private SkillManager _skills;

    [Token(Token = "0x4012FC2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private Inventory _inventory;

    [Token(Token = "0x4012FC3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private InsuranceCompany _insurance;

    [Token(Token = "0x4012FC4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private IHealthController _health;

    [Token(Token = "0x4012FC5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private Profile _profile;

    [Token(Token = "0x4012FC6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private bool _wasClosed;

    [Token(Token = "0x14000482")]
    public event Action OnBackButtonClick
    {
        [Token(Token = "0x6016718")]
        [Address(RVA = "0x165A990", Offset = "0x1659390", VA = "0x18165A990")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016718 token=0x6016718 RVA=0x165A990"); }
        [Token(Token = "0x6016719")]
        [Address(RVA = "0x165AA90", Offset = "0x1659490", VA = "0x18165AA90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016719 token=0x6016719 RVA=0x165AA90"); }
    }

    [Token(Token = "0x601671A")]
    [Address(RVA = "0x165AB90", Offset = "0x1659590", VA = "0x18165AB90")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__26))]
    public Task Show(
        ItemContext sourceContext,
        CompoundItem lootItem,
        IEftSession session,
        InventoryController inventoryController,
        IHealthController health,
        Profile profile,
        InsuranceCompany insurance,
        EquipmentBuildsStorage buildsStorage,
        EItemsTab currentTab,
        bool inRaid,
        SortingTable sortingTable,
        SimpleStashPanel.EStashSearchAvailability searchAvailability,
        bool isInventoryBlocked,
        [Optional] [CanBeNull] InventoryEquipment equipment
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601671A token=0x601671A RVA=0x165AB90");
    }

    [Token(Token = "0x601671B")]
    [Address(RVA = "0x165B0D0", Offset = "0x1659AD0", VA = "0x18165B0D0")]
    [AsyncStateMachine(typeof(_003CUpdateEquipment_003Ed__27))]
    private Task UpdateEquipment(InventoryEquipment inventoryEquipment, ItemContext sourceContext, bool inRaid, bool splitInFrames)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601671B token=0x601671B RVA=0x165B0D0");
    }

    [Token(Token = "0x601671C")]
    [Address(RVA = "0x165B360", Offset = "0x1659D60", VA = "0x18165B360")]
    public ItemsPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601671C token=0x601671C RVA=0x165B360");
    }

    [Token(Token = "0x601671D")]
    [Address(RVA = "0x165B370", Offset = "0x1659D70", VA = "0x18165B370")]
    [CompilerGenerated]
    private void _003CShow_003Eb__26_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601671D token=0x601671D RVA=0x165B370");
    }

    [Token(Token = "0x601671E")]
    [Address(RVA = "0x14DC310", Offset = "0x14DAD10", VA = "0x1814DC310")]
    [CompilerGenerated]
    private void _003CShow_003Eb__26_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601671E token=0x601671E RVA=0x14DC310");
    }
}

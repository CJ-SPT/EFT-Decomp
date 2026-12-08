// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.HealthSystem;
using EFT.Hideout;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Health;
using EFT.UI.Insurance;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UI.Hideout;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200388C")]
[UsedImplicitly]
public sealed class HideoutMannequinEquipmentScreen
    : BaseHideoutAreaTransferItemsScreen<
        HideoutMannequinEquipmentScreen.HideoutMannequinEquipmentScreenController,
        HideoutMannequinEquipmentScreen
    >
{
    [Token(Token = "0x200388D")]
    public sealed class HideoutMannequinEquipmentScreenController : BaseHideoutAreaTransferItemsScreenController
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x200388E")]
        [CompilerGenerated]
        private struct _003CCloseScreenInterruption_003Ed__18 : IAsyncStateMachine
        {
            [Token(Token = "0x4012363")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4012364")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x4012365")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public HideoutMannequinEquipmentScreenController _003C_003E4__this;

            [Token(Token = "0x4012366")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public bool moveForward;

            [Token(Token = "0x4012367")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x6015A76")]
            [Address(RVA = "0x1524B40", Offset = "0x1523540", VA = "0x181524B40", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A76 token=0x6015A76 RVA=0x1524B40");
            }

            [Token(Token = "0x6015A77")]
            [Address(RVA = "0x15250A0", Offset = "0x1523AA0", VA = "0x1815250A0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A77 token=0x6015A77 RVA=0x15250A0");
            }
        }

        [Token(Token = "0x4012360")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public readonly IHealthController HealthController;

        [Token(Token = "0x4012361")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        [CompilerGenerated]
        private int LastSelectedTabIndex__BackingField;

        [Token(Token = "0x4012362")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        [CompilerGenerated]
        private CompoundItem LastShowedEquipment__BackingField;

        [Token(Token = "0x17003835")]
        public int LastSelectedTabIndex
        {
            [Token(Token = "0x6015A6A")]
            [Address(RVA = "0xBAC3F0", Offset = "0xBAADF0", VA = "0x180BAC3F0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015A6A nativeRVA=0xBAC3F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.LastSelectedTabIndex__BackingField;
            }
            [Token(Token = "0x6015A6B")]
            [Address(RVA = "0xBAC400", Offset = "0xBAAE00", VA = "0x180BAC400")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06015A6B nativeRVA=0xBAC400.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.LastSelectedTabIndex__BackingField = value;
            }
        }

        [Token(Token = "0x17003836")]
        public CompoundItem LastShowedEquipment
        {
            [Token(Token = "0x6015A6C")]
            [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015A6C nativeRVA=0x7229D0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.LastShowedEquipment__BackingField;
            }
            [Token(Token = "0x6015A6D")]
            [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A6D token=0x6015A6D RVA=0x7229E0"); }
        }

        [Token(Token = "0x17003837")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6015A6E")]
            [Address(RVA = "0xF13900", Offset = "0xF12300", VA = "0x180F13900", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A6E token=0x6015A6E RVA=0xF13900"); }
        }

        [Token(Token = "0x17003838")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6015A6F")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A6F token=0x6015A6F RVA=0xB5B000"); }
        }

        [Token(Token = "0x17003839")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6015A70")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A70 token=0x6015A70 RVA=0xB5B000"); }
        }

        [Token(Token = "0x1700383A")]
        public override bool ShowSortingTable
        {
            [Token(Token = "0x6015A71")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "54")]
            get
            {
                // Reimplemented token=0x06015A71 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x6015A72")]
        [Address(RVA = "0x1524660", Offset = "0x1523060", VA = "0x181524660")]
        public HideoutMannequinEquipmentScreenController(
            AreaData areaData,
            IEftSession session,
            InventoryController inventoryController,
            IHealthController healthController
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A72 token=0x6015A72 RVA=0x1524660");
        }

        [Token(Token = "0x6015A73")]
        [Address(RVA = "0x1524730", Offset = "0x1523130", VA = "0x181524730", Slot = "34")]
        [AsyncStateMachine(typeof(_003CCloseScreenInterruption_003Ed__18))]
        protected override Task<bool> CloseScreenInterruption(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A73 token=0x6015A73 RVA=0x1524730");
        }

        [Token(Token = "0x6015A74")]
        [Address(RVA = "0x15248C0", Offset = "0x15232C0", VA = "0x1815248C0", Slot = "32")]
        protected override void CloseAction(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A74 token=0x6015A74 RVA=0x15248C0");
        }

        [Token(Token = "0x6015A75")]
        [Address(RVA = "0x1524980", Offset = "0x1523380", VA = "0x181524980")]
        [CompilerGenerated]
        [DebuggerHidden]
        private Task<bool> _003C_003En__0(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A75 token=0x6015A75 RVA=0x1524980");
        }
    }

    [Token(Token = "0x200388F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x4012368")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CompoundItem originalLootItem;

        [Token(Token = "0x4012369")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public HideoutMannequinEquipmentScreen _003C_003E4__this;

        [Token(Token = "0x6015A78")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A78 token=0x6015A78 RVA=0x6C2000");
        }

        [Token(Token = "0x6015A79")]
        [Address(RVA = "0x1525110", Offset = "0x1523B10", VA = "0x181525110")]
        internal void _003CSubscribeRemoveItemEvent_003Eg__RemoveHandler_007C0(RemoveItemEventArgs removeArgs)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A79 token=0x6015A79 RVA=0x1525110");
        }
    }

    [Token(Token = "0x2003890")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_1
    {
        [Token(Token = "0x401236A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IItemOwner itemOwner;

        [Token(Token = "0x401236B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass17_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6015A7A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A7A token=0x6015A7A RVA=0x6C2000");
        }

        [Token(Token = "0x6015A7B")]
        [Address(RVA = "0x1525190", Offset = "0x1523B90", VA = "0x181525190")]
        internal void _003CSubscribeRemoveItemEvent_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A7B token=0x6015A7B RVA=0x1525190");
        }
    }

    [Token(Token = "0x4012356")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [SerializeField]
    private EquipmentTab _equipmentPanel;

    [Token(Token = "0x4012357")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [SerializeField]
    private EquipmentBuildPanel _equipmentBuildPanel;

    [Token(Token = "0x4012358")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [SerializeField]
    private ContainersPanel _containersPanel;

    [Token(Token = "0x4012359")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [SerializeField]
    private HealthParameterPanel _weightPanel;

    [Token(Token = "0x401235A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private IHealthController _healthController;

    [Token(Token = "0x401235B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private InsuranceCompany _insurance;

    [Token(Token = "0x401235C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private InventoryEquipment _currentEquipment;

    [Token(Token = "0x401235D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private ItemContext _equipmentContext;

    [Token(Token = "0x401235E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private ItemContext _areaStashItemContext;

    [Token(Token = "0x401235F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private int _lastSelectedTabIndex;

    [Token(Token = "0x17003834")]
    protected override bool SetAsLastSiblingTabGroup
    {
        [Token(Token = "0x6015A5A")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "26")]
        get
        {
            // Reimplemented token=0x06015A5A nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6015A5B")]
    [Address(RVA = "0x1522210", Offset = "0x1520C10", VA = "0x181522210", Slot = "25")]
    public override void Show(HideoutMannequinEquipmentScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A5B token=0x6015A5B RVA=0x1522210");
    }

    [Token(Token = "0x6015A5C")]
    [Address(RVA = "0x1522280", Offset = "0x1520C80", VA = "0x181522280")]
    private void Show(AreaData areaData, InventoryController inventoryController, IHealthController healthController, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A5C token=0x6015A5C RVA=0x1522280");
    }

    [Token(Token = "0x6015A5D")]
    [Address(RVA = "0x1522C30", Offset = "0x1521630", VA = "0x181522C30")]
    private void OnItemAdded(AddItemEventArgs addInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A5D token=0x6015A5D RVA=0x1522C30");
    }

    [Token(Token = "0x6015A5E")]
    [Address(RVA = "0x1522C90", Offset = "0x1521690", VA = "0x181522C90")]
    private void OnItemRemoved(RemoveItemEventArgs removeInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A5E token=0x6015A5E RVA=0x1522C90");
    }

    [Token(Token = "0x6015A5F")]
    [Address(RVA = "0x1522D00", Offset = "0x1521700", VA = "0x181522D00")]
    private void SubscribeRemoveItemEvent(CompoundItem originalLootItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A5F token=0x6015A5F RVA=0x1522D00");
    }

    [Token(Token = "0x6015A60")]
    [Address(RVA = "0x1523060", Offset = "0x1521A60", VA = "0x181523060", Slot = "28")]
    protected override void UpdateTabGroup(int selectedTabIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A60 token=0x6015A60 RVA=0x1523060");
    }

    [Token(Token = "0x6015A61")]
    [Address(RVA = "0x1523500", Offset = "0x1521F00", VA = "0x181523500", Slot = "29")]
    protected override void UpdateAreaStashView(AreaData areaData, CompoundItem stash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A61 token=0x6015A61 RVA=0x1523500");
    }

    [Token(Token = "0x6015A62")]
    [Address(RVA = "0x15236C0", Offset = "0x15220C0", VA = "0x1815236C0")]
    private void UpdateEquipment(InventoryEquipment inventoryEquipment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A62 token=0x6015A62 RVA=0x15236C0");
    }

    [Token(Token = "0x6015A63")]
    [Address(RVA = "0x1523AA0", Offset = "0x15224A0", VA = "0x181523AA0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A63 token=0x6015A63 RVA=0x1523AA0");
    }

    [Token(Token = "0x6015A64")]
    [Address(RVA = "0x1523B80", Offset = "0x1522580", VA = "0x181523B80")]
    private void UpdateWeightValue(InventoryEquipment equipment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A64 token=0x6015A64 RVA=0x1523B80");
    }

    [Token(Token = "0x6015A65")]
    [Address(RVA = "0x1523F50", Offset = "0x1522950", VA = "0x181523F50", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A65 token=0x6015A65 RVA=0x1523F50");
    }

    [Token(Token = "0x6015A66")]
    [Address(RVA = "0x1524200", Offset = "0x1522C00", VA = "0x181524200")]
    public HideoutMannequinEquipmentScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A66 token=0x6015A66 RVA=0x1524200");
    }

    [Token(Token = "0x6015A67")]
    [Address(RVA = "0x1524240", Offset = "0x1522C40", VA = "0x181524240")]
    [CompilerGenerated]
    private void _003CShow_003Eb__14_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A67 token=0x6015A67 RVA=0x1524240");
    }

    [Token(Token = "0x6015A68")]
    [Address(RVA = "0x1524360", Offset = "0x1522D60", VA = "0x181524360")]
    [CompilerGenerated]
    private void _003CShow_003Eb__14_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A68 token=0x6015A68 RVA=0x1524360");
    }

    [Token(Token = "0x6015A69")]
    [Address(RVA = "0x1524400", Offset = "0x1522E00", VA = "0x181524400")]
    [CompilerGenerated]
    private void _003CShow_003Eb__14_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A69 token=0x6015A69 RVA=0x1524400");
    }
}

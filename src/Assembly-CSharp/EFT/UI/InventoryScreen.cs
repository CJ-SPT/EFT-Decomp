// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Achievements;
using EFT.Customization;
using EFT.Dialogs;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.Prestige;
using EFT.Quests;
using EFT.UI.Insurance;
using EFT.UI.Map;
using EFT.UI.Prestige;
using EFT.UI.Quests;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003924")]
[UsedImplicitly]
public sealed class InventoryScreen : EftScreen<InventoryScreen.InventoryScreenController, InventoryScreen>
{
    [Token(Token = "0x2003925")]
    public abstract class InventoryScreenController : EftScreenManager.EftScreenController<InventoryScreenController, InventoryScreen>
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003926")]
        [CompilerGenerated]
        private struct _003CCloseScreenInterruption_003Ed__44 : IAsyncStateMachine
        {
            [Token(Token = "0x401265A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x401265B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x401265C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public InventoryScreenController _003C_003E4__this;

            [Token(Token = "0x401265D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public bool moveForward;

            [Token(Token = "0x401265E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x401265F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter _003C_003Eu__2;

            [Token(Token = "0x6015DE6")]
            [Address(RVA = "0x1592CB0", Offset = "0x15916B0", VA = "0x181592CB0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DE6 token=0x6015DE6 RVA=0x1592CB0");
            }

            [Token(Token = "0x6015DE7")]
            [Address(RVA = "0x1593430", Offset = "0x1591E30", VA = "0x181593430", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DE7 token=0x6015DE7 RVA=0x1593430");
            }
        }

        [Token(Token = "0x4012651")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public readonly IEftSession Session;

        [Token(Token = "0x4012652")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public readonly IHealthController HealthController;

        [Token(Token = "0x4012653")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public readonly InventoryController InventoryController;

        [Token(Token = "0x4012654")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public readonly QuestController QuestController;

        [Token(Token = "0x4012655")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public readonly AchievementsController AchievementsController;

        [Token(Token = "0x4012656")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        [CanBeNull]
        public readonly PrestigeController PrestigeController;

        [Token(Token = "0x4012657")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public readonly CompoundItem LootItem;

        [Token(Token = "0x4012658")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        [CompilerGenerated]
        private EInventoryTab InventoryTab__BackingField;

        [Token(Token = "0x4012659")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
        [CompilerGenerated]
        private EInventoryTab? LastSelectedTab__BackingField;

        [Token(Token = "0x170038A5")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6015DCE")]
            [Address(RVA = "0xF0E970", Offset = "0xF0D370", VA = "0x180F0E970", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DCE token=0x6015DCE RVA=0xF0E970"); }
        }

        [Token(Token = "0x170038A6")]
        public EInventoryTab InventoryTab
        {
            [Token(Token = "0x6015DCF")]
            [Address(RVA = "0x85C030", Offset = "0x85AA30", VA = "0x18085C030")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015DCF nativeRVA=0x85C030.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.InventoryTab__BackingField;
            }
            [Token(Token = "0x6015DD0")]
            [Address(RVA = "0x85C040", Offset = "0x85AA40", VA = "0x18085C040")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06015DD0 nativeRVA=0x85C040.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.InventoryTab__BackingField = value;
            }
        }

        [Token(Token = "0x170038A7")]
        public abstract ItemContext ItemContext
        {
            [Token(Token = "0x6015DD1")]
            get;
        }

        [Token(Token = "0x170038A8")]
        protected virtual EItemUiContextType ContextType
        {
            [Token(Token = "0x6015DD2")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "52")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DD2 token=0x6015DD2 RVA=0x90B070"); }
        }

        [Token(Token = "0x170038A9")]
        public virtual Profile Profile
        {
            [Token(Token = "0x6015DD3")]
            [Address(RVA = "0x1591E70", Offset = "0x1590870", VA = "0x181591E70", Slot = "53")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DD3 token=0x6015DD3 RVA=0x1591E70"); }
        }

        [Token(Token = "0x170038AA")]
        public virtual bool InRaid
        {
            [Token(Token = "0x6015DD4")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "54")]
            get
            {
                // Reimplemented token=0x06015DD4 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x170038AB")]
        public virtual bool ShowAsGridContent
        {
            [Token(Token = "0x6015DD5")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "55")]
            get
            {
                // Reimplemented token=0x06015DD5 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x170038AC")]
        public virtual bool ShowSortingTable
        {
            [Token(Token = "0x6015DD6")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "56")]
            get
            {
                // Reimplemented token=0x06015DD6 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x170038AD")]
        public virtual SimpleStashPanel.EStashSearchAvailability SearchAvailability
        {
            [Token(Token = "0x6015DD7")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "57")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DD7 token=0x6015DD7 RVA=0x6C36F0"); }
        }

        [Token(Token = "0x170038AE")]
        public virtual bool IsInventoryBlocked
        {
            [Token(Token = "0x6015DD8")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "58")]
            get
            {
                // Reimplemented token=0x06015DD8 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x170038AF")]
        public virtual bool IsCustomizationTabAvailable
        {
            [Token(Token = "0x6015DD9")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "59")]
            get
            {
                // Reimplemented token=0x06015DD9 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x170038B0")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6015DDA")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DDA token=0x6015DDA RVA=0xB5B000"); }
        }

        [Token(Token = "0x170038B1")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6015DDB")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DDB token=0x6015DDB RVA=0xB5B000"); }
        }

        [Token(Token = "0x170038B2")]
        public EInventoryTab? LastSelectedTab
        {
            [Token(Token = "0x6015DDC")]
            [Address(RVA = "0x1591EC0", Offset = "0x15908C0", VA = "0x181591EC0")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DDC token=0x6015DDC RVA=0x1591EC0"); }
            [Token(Token = "0x6015DDD")]
            [Address(RVA = "0x1591ED0", Offset = "0x15908D0", VA = "0x181591ED0")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DDD token=0x6015DDD RVA=0x1591ED0");
            }
        }

        [Token(Token = "0x170038B3")]
        public EInventoryTab CurrentTab
        {
            [Token(Token = "0x6015DDE")]
            [Address(RVA = "0x1591EE0", Offset = "0x15908E0", VA = "0x181591EE0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DDE token=0x6015DDE RVA=0x1591EE0"); }
            [Token(Token = "0x6015DDF")]
            [Address(RVA = "0x1591FD0", Offset = "0x15909D0", VA = "0x181591FD0")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DDF token=0x6015DDF RVA=0x1591FD0"); }
        }

        [Token(Token = "0x6015DE0")]
        [Address(RVA = "0x15920D0", Offset = "0x1590AD0", VA = "0x1815920D0")]
        protected InventoryScreenController(
            IEftSession session,
            IHealthController healthController,
            InventoryController inventoryController,
            QuestController questController,
            AchievementsController achievementsController,
            PrestigeController prestigeController,
            CompoundItem lootItem,
            EInventoryTab inventoryTab
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DE0 token=0x6015DE0 RVA=0x15920D0");
        }

        [Token(Token = "0x6015DE1")]
        [Address(RVA = "0x1592390", Offset = "0x1590D90", VA = "0x181592390", Slot = "36")]
        protected override void ShowAction(InventoryScreen screen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DE1 token=0x6015DE1 RVA=0x1592390");
        }

        [Token(Token = "0x6015DE2")]
        [Address(RVA = "0x1592650", Offset = "0x1591050", VA = "0x181592650", Slot = "34")]
        [AsyncStateMachine(typeof(_003CCloseScreenInterruption_003Ed__44))]
        protected override Task<bool> CloseScreenInterruption(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DE2 token=0x6015DE2 RVA=0x1592650");
        }

        [Token(Token = "0x6015DE3")]
        [Address(RVA = "0x15927F0", Offset = "0x15911F0", VA = "0x1815927F0", Slot = "32")]
        protected override void CloseAction(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DE3 token=0x6015DE3 RVA=0x15927F0");
        }

        [Token(Token = "0x6015DE4")]
        [Address(RVA = "0x1592AB0", Offset = "0x15914B0", VA = "0x181592AB0")]
        public void ShowMap(MapComponent map)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DE4 token=0x6015DE4 RVA=0x1592AB0");
        }

        [Token(Token = "0x6015DE5")]
        [Address(RVA = "0x1592C30", Offset = "0x1591630", VA = "0x181592C30")]
        [CompilerGenerated]
        [DebuggerHidden]
        private Task<bool> _003C_003En__0(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DE5 token=0x6015DE5 RVA=0x1592C30");
        }
    }

    [Token(Token = "0x2003927")]
    public class LobbyInventoryScreenController : InventoryScreenController
    {
        [Token(Token = "0x4012660")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        [CompilerGenerated]
        private readonly ItemContext ItemContext__BackingField;

        [Token(Token = "0x4012661")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        [CompilerGenerated]
        private Action<DialogStartData> m_OnDialogStart;

        [Token(Token = "0x170038B4")]
        public override bool ShowSortingTable
        {
            [Token(Token = "0x6015DE8")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "56")]
            get
            {
                // Reimplemented token=0x06015DE8 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x170038B5")]
        public override SimpleStashPanel.EStashSearchAvailability SearchAvailability
        {
            [Token(Token = "0x6015DE9")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "57")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DE9 token=0x6015DE9 RVA=0x90B070"); }
        }

        [Token(Token = "0x170038B6")]
        public override bool IsCustomizationTabAvailable
        {
            [Token(Token = "0x6015DEA")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "59")]
            get
            {
                // Reimplemented token=0x06015DEA nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x170038B7")]
        public override ItemContext ItemContext
        {
            [Token(Token = "0x6015DEC")]
            [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "51")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015DEC nativeRVA=0x702D50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ItemContext__BackingField;
            }
        }

        [Token(Token = "0x14000462")]
        public event Action<DialogStartData> OnDialogStart
        {
            [Token(Token = "0x6015DED")]
            [Address(RVA = "0x1593600", Offset = "0x1592000", VA = "0x181593600")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DED token=0x6015DED RVA=0x1593600"); }
            [Token(Token = "0x6015DEE")]
            [Address(RVA = "0x1593720", Offset = "0x1592120", VA = "0x181593720")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DEE token=0x6015DEE RVA=0x1593720"); }
        }

        [Token(Token = "0x6015DEB")]
        [Address(RVA = "0x15934A0", Offset = "0x1591EA0", VA = "0x1815934A0")]
        public LobbyInventoryScreenController(
            IEftSession session,
            IHealthController healthController,
            InventoryController inventoryController,
            QuestController questController,
            AchievementsController achievementsController,
            PrestigeController prestigeController,
            CompoundItem lootItem,
            EInventoryTab inventoryTab
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DEB token=0x6015DEB RVA=0x15934A0");
        }

        [Token(Token = "0x6015DEF")]
        [Address(RVA = "0x1593840", Offset = "0x1592240", VA = "0x181593840")]
        public void InvokeOnDialogStart(DialogStartData dialogData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DEF token=0x6015DEF RVA=0x1593840");
        }

        [Token(Token = "0x6015DF0")]
        [Address(RVA = "0x1593890", Offset = "0x1592290", VA = "0x181593890", Slot = "36")]
        protected override void ShowAction(InventoryScreen screen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DF0 token=0x6015DF0 RVA=0x1593890");
        }
    }

    [Token(Token = "0x2003928")]
    public sealed class MatchmakingInventoryScreenController : InventoryScreenController
    {
        [Token(Token = "0x4012662")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        [CompilerGenerated]
        private readonly ItemContext ItemContext__BackingField;

        [Token(Token = "0x170038B8")]
        public override bool ShowSortingTable
        {
            [Token(Token = "0x6015DF1")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "56")]
            get
            {
                // Reimplemented token=0x06015DF1 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x170038B9")]
        public override SimpleStashPanel.EStashSearchAvailability SearchAvailability
        {
            [Token(Token = "0x6015DF2")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "57")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DF2 token=0x6015DF2 RVA=0xB5B000"); }
        }

        [Token(Token = "0x170038BA")]
        public override ItemContext ItemContext
        {
            [Token(Token = "0x6015DF4")]
            [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "51")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015DF4 nativeRVA=0x702D50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ItemContext__BackingField;
            }
        }

        [Token(Token = "0x170038BB")]
        public override bool IsInventoryBlocked
        {
            [Token(Token = "0x6015DF5")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "58")]
            get
            {
                // Reimplemented token=0x06015DF5 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x170038BC")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6015DF6")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DF6 token=0x6015DF6 RVA=0x6C36F0"); }
        }

        [Token(Token = "0x170038BD")]
        protected override string TaskBarButtonCustomTooltip
        {
            [Token(Token = "0x6015DF7")]
            [Address(RVA = "0x1593AD0", Offset = "0x15924D0", VA = "0x181593AD0", Slot = "44")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DF7 token=0x6015DF7 RVA=0x1593AD0"); }
        }

        [Token(Token = "0x6015DF3")]
        [Address(RVA = "0x1593970", Offset = "0x1592370", VA = "0x181593970")]
        public MatchmakingInventoryScreenController(
            IEftSession session,
            IHealthController healthController,
            InventoryController inventoryController,
            QuestController questController,
            AchievementsController achievementsController,
            CompoundItem lootItem,
            EInventoryTab inventoryTab
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DF3 token=0x6015DF3 RVA=0x1593970");
        }

        [Token(Token = "0x6015DF8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "38")]
        protected override void CloseAllWindows()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DF8 token=0x6015DF8 RVA=0x6C2000");
        }

        [Token(Token = "0x6015DF9")]
        [Address(RVA = "0x1593B10", Offset = "0x1592510", VA = "0x181593B10", Slot = "32")]
        protected override void CloseAction(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DF9 token=0x6015DF9 RVA=0x1593B10");
        }
    }

    [Token(Token = "0x2003929")]
    public abstract class NoTaskBarInventoryScreenController : InventoryScreenController
    {
        [Token(Token = "0x4012663")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        [CompilerGenerated]
        private readonly Profile Profile__BackingField;

        [Token(Token = "0x4012664")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        [CompilerGenerated]
        private readonly ItemContext ItemContext__BackingField;

        [Token(Token = "0x170038BE")]
        public override Profile Profile
        {
            [Token(Token = "0x6015DFA")]
            [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "53")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015DFA nativeRVA=0x702D50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Profile__BackingField;
            }
        }

        [Token(Token = "0x170038BF")]
        public override bool InRaid
        {
            [Token(Token = "0x6015DFB")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "54")]
            get
            {
                // Reimplemented token=0x06015DFB nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x170038C0")]
        protected override EStateSwitcher UnrestrictedFrameRate
        {
            [Token(Token = "0x6015DFC")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DFC token=0x6015DFC RVA=0xB5B000"); }
        }

        [Token(Token = "0x170038C1")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6015DFD")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DFD token=0x6015DFD RVA=0x90B070"); }
        }

        [Token(Token = "0x170038C2")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6015DFE")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DFE token=0x6015DFE RVA=0x90B070"); }
        }

        [Token(Token = "0x170038C3")]
        protected override EStateSwitcher EnvironmentOverlay
        {
            [Token(Token = "0x6015DFF")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "48")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DFF token=0x6015DFF RVA=0x90B070"); }
        }

        [Token(Token = "0x170038C4")]
        public override ItemContext ItemContext
        {
            [Token(Token = "0x6015E00")]
            [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20", Slot = "51")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015E00 nativeRVA=0x702D20.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ItemContext__BackingField;
            }
        }

        [Token(Token = "0x6015E01")]
        [Address(RVA = "0x1593D30", Offset = "0x1592730", VA = "0x181593D30")]
        protected NoTaskBarInventoryScreenController(
            IEftSession session,
            Profile profile,
            IHealthController healthController,
            InventoryController inventoryController,
            QuestController questController,
            AchievementsController achievementsController,
            PrestigeController prestigeController,
            CompoundItem lootItem,
            EInventoryTab inventoryTab,
            EItemViewType viewType
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E01 token=0x6015E01 RVA=0x1593D30");
        }
    }

    [Token(Token = "0x200392A")]
    public sealed class RaidInventoryScreenController : NoTaskBarInventoryScreenController
    {
        [Token(Token = "0x4012665")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        [CompilerGenerated]
        private readonly bool ShowAsGridContent__BackingField;

        [Token(Token = "0x170038C5")]
        public override bool ShowAsGridContent
        {
            [Token(Token = "0x6015E02")]
            [Address(RVA = "0xBD0070", Offset = "0xBCEA70", VA = "0x180BD0070", Slot = "55")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015E02 nativeRVA=0xBD0070.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ShowAsGridContent__BackingField;
            }
        }

        [Token(Token = "0x6015E03")]
        [Address(RVA = "0x1593EB0", Offset = "0x15928B0", VA = "0x181593EB0")]
        public RaidInventoryScreenController(
            IEftSession session,
            Profile profile,
            IHealthController healthController,
            InventoryController inventoryController,
            QuestController questController,
            AchievementsController achievementsController,
            PrestigeController prestigeController,
            CompoundItem lootItem,
            EInventoryTab inventoryTab,
            bool showAsGridContent,
            EItemViewType viewType
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E03 token=0x6015E03 RVA=0x1593EB0");
        }
    }

    [Token(Token = "0x200392B")]
    public sealed class HideoutInventoryScreenController : LobbyInventoryScreenController
    {
        [Token(Token = "0x170038C6")]
        protected override EStateSwitcher UnrestrictedFrameRate
        {
            [Token(Token = "0x6015E04")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E04 token=0x6015E04 RVA=0x90B070"); }
        }

        [Token(Token = "0x170038C7")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6015E05")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E05 token=0x6015E05 RVA=0xB5B000"); }
        }

        [Token(Token = "0x170038C8")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6015E06")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E06 token=0x6015E06 RVA=0xB5B000"); }
        }

        [Token(Token = "0x170038C9")]
        protected override EStateSwitcher EnvironmentOverlay
        {
            [Token(Token = "0x6015E07")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "48")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E07 token=0x6015E07 RVA=0x90B070"); }
        }

        [Token(Token = "0x6015E08")]
        [Address(RVA = "0x1594040", Offset = "0x1592A40", VA = "0x181594040")]
        public HideoutInventoryScreenController(
            IEftSession session,
            IHealthController healthController,
            InventoryController inventoryController,
            QuestController questController,
            AchievementsController achievementsController,
            PrestigeController prestigeController,
            CompoundItem lootItem,
            EInventoryTab inventoryTab
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E08 token=0x6015E08 RVA=0x1594040");
        }
    }

    [Token(Token = "0x200392C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass42_0
    {
        [Token(Token = "0x4012666")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CompoundItem originalLootItem;

        [Token(Token = "0x4012667")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public InventoryScreen _003C_003E4__this;

        [Token(Token = "0x6015E09")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass42_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E09 token=0x6015E09 RVA=0x6C2000");
        }

        [Token(Token = "0x6015E0A")]
        [Address(RVA = "0x1594050", Offset = "0x1592A50", VA = "0x181594050")]
        internal void _003CShow_003Eg__RemoveHandler_007C0(RemoveItemEventArgs removeArgs)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E0A token=0x6015E0A RVA=0x1594050");
        }
    }

    [Token(Token = "0x200392D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass42_1
    {
        [Token(Token = "0x4012668")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IItemOwner itemOwner;

        [Token(Token = "0x4012669")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass42_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6015E0B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass42_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E0B token=0x6015E0B RVA=0x6C2000");
        }

        [Token(Token = "0x6015E0C")]
        [Address(RVA = "0x15940D0", Offset = "0x1592AD0", VA = "0x1815940D0")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E0C token=0x6015E0C RVA=0x15940D0");
        }
    }

    [Token(Token = "0x200392E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass57_0
    {
        [Token(Token = "0x401266A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public PrestigeLevel nextPrestigeLevel;

        [Token(Token = "0x401266B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public InventoryScreen _003C_003E4__this;

        [Token(Token = "0x6015E0D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass57_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E0D token=0x6015E0D RVA=0x6C2000");
        }

        [Token(Token = "0x6015E0E")]
        [Address(RVA = "0x1594180", Offset = "0x1592B80", VA = "0x181594180")]
        internal void _003CConfigurePrestigeTab_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E0E token=0x6015E0E RVA=0x1594180");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200392F")]
    [CompilerGenerated]
    private struct _003CApplyCustomizationSuitesAsync_003Ed__64 : IAsyncStateMachine
    {
        [Token(Token = "0x401266C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401266D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401266E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public InventoryScreen _003C_003E4__this;

        [Token(Token = "0x401266F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6015E0F")]
        [Address(RVA = "0x1594230", Offset = "0x1592C30", VA = "0x181594230", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E0F token=0x6015E0F RVA=0x1594230");
        }

        [Token(Token = "0x6015E10")]
        [Address(RVA = "0x1594D20", Offset = "0x1593720", VA = "0x181594D20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E10 token=0x6015E10 RVA=0x1594D20");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003930")]
    [CompilerGenerated]
    private struct _003CShowWithTab_003Ed__44 : IAsyncStateMachine
    {
        [Token(Token = "0x4012670")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012671")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012672")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public InventoryScreen _003C_003E4__this;

        [Token(Token = "0x4012673")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool splitInFrames;

        [Token(Token = "0x4012674")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public EInventoryTab tab;

        [Token(Token = "0x4012675")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4012676")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x4012677")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6015E11")]
        [Address(RVA = "0x1594D80", Offset = "0x1593780", VA = "0x181594D80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E11 token=0x6015E11 RVA=0x1594D80");
        }

        [Token(Token = "0x6015E12")]
        [Address(RVA = "0x1595500", Offset = "0x1593F00", VA = "0x181595500", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E12 token=0x6015E12 RVA=0x1595500");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003931")]
    [CompilerGenerated]
    private struct _003CTrySwitchTab_003Ed__40 : IAsyncStateMachine
    {
        [Token(Token = "0x4012678")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012679")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401267A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EInventoryTab tab;

        [Token(Token = "0x401267B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public InventoryScreen _003C_003E4__this;

        [Token(Token = "0x401267C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Tab _003CtargetTab_003E5__2;

        [Token(Token = "0x401267D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private CancellationToken _003CcancellationToken_003E5__3;

        [Token(Token = "0x401267E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6015E13")]
        [Address(RVA = "0x1595560", Offset = "0x1593F60", VA = "0x181595560", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E13 token=0x6015E13 RVA=0x1595560");
        }

        [Token(Token = "0x6015E14")]
        [Address(RVA = "0x1595BE0", Offset = "0x15945E0", VA = "0x181595BE0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E14 token=0x6015E14 RVA=0x1595BE0");
        }
    }

    [Token(Token = "0x4012634")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [Header("Tabs")]
    [SerializeField]
    private OverallScreen _overallScreen;

    [Token(Token = "0x4012635")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private ItemsPanel _itemsPanel;

    [Token(Token = "0x4012636")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private SkillsAndMasteringScreen _skillsAndMasteringScreen;

    [Token(Token = "0x4012637")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private MapScreen _mapScreen;

    [Token(Token = "0x4012638")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TasksScreen _tasksScreen;

    [Token(Token = "0x4012639")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private AchievementsScreen _achievementsScreen;

    [Token(Token = "0x401263A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private PrestigeScreen _prestigeScreen;

    [Token(Token = "0x401263B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private CharacterCustomizationScreen CharacterCustomizationScreen;

    [Token(Token = "0x401263C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private IReadOnlyDictionary<EInventoryTab, Tab> _tabDictionary;

    [Token(Token = "0x401263D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [Header("Components")]
    [SerializeField]
    private SimpleStashPanel _simpleStashPanel;

    [Token(Token = "0x401263E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private GameObject _prestigeNewLevelIcon;

    [Token(Token = "0x401263F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private MainQuestUnreadWarning _unreadQuestWarning;

    [Token(Token = "0x4012640")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x4012641")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [Header("Config")]
    [SerializeField]
    private bool _playBackpackSounds;

    [Token(Token = "0x4012642")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private TabGroup _tabs;

    [Token(Token = "0x4012643")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4012644")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private IHealthController _healthController;

    [Token(Token = "0x4012645")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [CanBeNull]
    private CompoundItem _lootItem;

    [Token(Token = "0x4012646")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private Profile _profile;

    [Token(Token = "0x4012647")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private IEftSession _backEndSession;

    [Token(Token = "0x4012648")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private InsuranceCompany _insurance;

    [Token(Token = "0x4012649")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private QuestController _questController;

    [Token(Token = "0x401264A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private AchievementsController _achievementsController;

    [Token(Token = "0x401264B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private PrestigeController _prestigeController;

    [Token(Token = "0x401264C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private ItemContext _itemContext;

    [Token(Token = "0x401264D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private readonly Dictionary<EBodyModelPart, CustomizationSuite> _equippedSuites;

    [Token(Token = "0x401264E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private Dictionary<EBodyModelPart, MongoID> _oldCustomization;

    [Token(Token = "0x401264F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private Task _applyCustomizationSuitesTask;

    [Token(Token = "0x4012650")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private bool _isInventoryBlocked;

    [Token(Token = "0x170038A4")]
    private EInventoryTab CurrentTab
    {
        [Token(Token = "0x6015DAD")]
        [Address(RVA = "0x158C3F0", Offset = "0x158ADF0", VA = "0x18158C3F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DAD token=0x6015DAD RVA=0x158C3F0"); }
    }

    [Token(Token = "0x6015DAE")]
    [Address(RVA = "0x158C4B0", Offset = "0x158AEB0", VA = "0x18158C4B0")]
    [UsedImplicitly]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DAE token=0x6015DAE RVA=0x158C4B0");
    }

    [Token(Token = "0x6015DAF")]
    [Address(RVA = "0x158CB20", Offset = "0x158B520", VA = "0x18158CB20")]
    private void ShowMap(MapComponent map)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DAF token=0x6015DAF RVA=0x158CB20");
    }

    [Token(Token = "0x6015DB0")]
    [Address(RVA = "0x158CBA0", Offset = "0x158B5A0", VA = "0x18158CBA0")]
    private void ShowTab(EInventoryTab tab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DB0 token=0x6015DB0 RVA=0x158CBA0");
    }

    [Token(Token = "0x6015DB1")]
    [Address(RVA = "0x158CDF0", Offset = "0x158B7F0", VA = "0x18158CDF0")]
    [AsyncStateMachine(typeof(_003CTrySwitchTab_003Ed__40))]
    private Task TrySwitchTab(EInventoryTab tab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DB1 token=0x6015DB1 RVA=0x158CDF0");
    }

    [Token(Token = "0x6015DB2")]
    [Address(RVA = "0x158CFC0", Offset = "0x158B9C0", VA = "0x18158CFC0", Slot = "25")]
    public override void Show(InventoryScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DB2 token=0x6015DB2 RVA=0x158CFC0");
    }

    [Token(Token = "0x6015DB3")]
    [Address(RVA = "0x158D0F0", Offset = "0x158BAF0", VA = "0x18158D0F0")]
    private void Show(
        IHealthController healthController,
        InventoryController controller,
        QuestController questController,
        AchievementsController achievementsController,
        PrestigeController prestigeController,
        CompoundItem lootItem,
        EInventoryTab tab,
        IEftSession session,
        ItemContext itemContext,
        bool showAsGridContent
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DB3 token=0x6015DB3 RVA=0x158D0F0");
    }

    [Token(Token = "0x6015DB4")]
    [Address(RVA = "0x158DF00", Offset = "0x158C900", VA = "0x18158DF00")]
    private static CompoundItem CreateFakeStashWithLootItem(CompoundItem lootItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DB4 token=0x6015DB4 RVA=0x158DF00");
    }

    [Token(Token = "0x6015DB5")]
    [Address(RVA = "0x158E1E0", Offset = "0x158CBE0", VA = "0x18158E1E0")]
    [AsyncStateMachine(typeof(_003CShowWithTab_003Ed__44))]
    private Task ShowWithTab(EInventoryTab tab, bool splitInFrames)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DB5 token=0x6015DB5 RVA=0x158E1E0");
    }

    [Token(Token = "0x6015DB6")]
    [Address(RVA = "0x158E3C0", Offset = "0x158CDC0", VA = "0x18158E3C0")]
    private void InitTabs(out Tab[] tabs, out Tab initialTab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DB6 token=0x6015DB6 RVA=0x158E3C0");
    }

    [Token(Token = "0x6015DB7")]
    [Address(RVA = "0x158EFC0", Offset = "0x158D9C0", VA = "0x18158EFC0")]
    private ITabController CreateTabController(EInventoryTab tab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DB7 token=0x6015DB7 RVA=0x158EFC0");
    }

    [Token(Token = "0x6015DB8")]
    [Address(RVA = "0x158F890", Offset = "0x158E290", VA = "0x18158F890")]
    private ITabController CreateOverallTabController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DB8 token=0x6015DB8 RVA=0x158F890");
    }

    [Token(Token = "0x6015DB9")]
    [Address(RVA = "0x158FA40", Offset = "0x158E440", VA = "0x18158FA40")]
    private ITabController CreateGearTabController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DB9 token=0x6015DB9 RVA=0x158FA40");
    }

    [Token(Token = "0x6015DBA")]
    [Address(RVA = "0x158FCA0", Offset = "0x158E6A0", VA = "0x18158FCA0")]
    private ITabController CreateHealthTabController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DBA token=0x6015DBA RVA=0x158FCA0");
    }

    [Token(Token = "0x6015DBB")]
    [Address(RVA = "0x158FE20", Offset = "0x158E820", VA = "0x18158FE20")]
    private ITabController CreateSkillsTabController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DBB token=0x6015DBB RVA=0x158FE20");
    }

    [Token(Token = "0x6015DBC")]
    [Address(RVA = "0x158FED0", Offset = "0x158E8D0", VA = "0x18158FED0")]
    private ITabController CreateMapTabController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DBC token=0x6015DBC RVA=0x158FED0");
    }

    [Token(Token = "0x6015DBD")]
    [Address(RVA = "0x1590070", Offset = "0x158EA70", VA = "0x181590070")]
    private ITabController CreateQuestsTabController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DBD token=0x6015DBD RVA=0x1590070");
    }

    [Token(Token = "0x6015DBE")]
    [Address(RVA = "0x1590170", Offset = "0x158EB70", VA = "0x181590170")]
    private ITabController CreateAchievementsTabController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DBE token=0x6015DBE RVA=0x1590170");
    }

    [Token(Token = "0x6015DBF")]
    [Address(RVA = "0x1590270", Offset = "0x158EC70", VA = "0x181590270")]
    private ITabController CreatePrestigeTabController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DBF token=0x6015DBF RVA=0x1590270");
    }

    [Token(Token = "0x6015DC0")]
    [Address(RVA = "0x1590320", Offset = "0x158ED20", VA = "0x181590320")]
    private ITabController CreateCustomizationTabController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DC0 token=0x6015DC0 RVA=0x1590320");
    }

    [Token(Token = "0x6015DC1")]
    [Address(RVA = "0x15904C0", Offset = "0x158EEC0", VA = "0x1815904C0")]
    private void ConfigureCustomizationTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DC1 token=0x6015DC1 RVA=0x15904C0");
    }

    [Token(Token = "0x6015DC2")]
    [Address(RVA = "0x1590740", Offset = "0x158F140", VA = "0x181590740")]
    private void ConfigurePrestigeTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DC2 token=0x6015DC2 RVA=0x1590740");
    }

    [Token(Token = "0x6015DC3")]
    [Address(RVA = "0x1590CB0", Offset = "0x158F6B0", VA = "0x181590CB0")]
    private void ConfigureUnreadQuestWarning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DC3 token=0x6015DC3 RVA=0x1590CB0");
    }

    [Token(Token = "0x6015DC4")]
    [Address(RVA = "0x1590D90", Offset = "0x158F790", VA = "0x181590D90")]
    private void PrestigeLevelAvailabilityChanged(PrestigeLevel prestigeLevel, bool _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DC4 token=0x6015DC4 RVA=0x1590D90");
    }

    [Token(Token = "0x6015DC5")]
    [Address(RVA = "0x1590F70", Offset = "0x158F970", VA = "0x181590F70")]
    private void CustomizationChanged(CustomizationSuite suite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DC5 token=0x6015DC5 RVA=0x1590F70");
    }

    [Token(Token = "0x6015DC6")]
    [Address(RVA = "0x15910A0", Offset = "0x158FAA0", VA = "0x1815910A0")]
    private void CharacterCustomizationRollback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DC6 token=0x6015DC6 RVA=0x15910A0");
    }

    [Token(Token = "0x6015DC7")]
    [Address(RVA = "0x1591250", Offset = "0x158FC50", VA = "0x181591250", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DC7 token=0x6015DC7 RVA=0x1591250");
    }

    [Token(Token = "0x6015DC8")]
    [Address(RVA = "0x1591330", Offset = "0x158FD30", VA = "0x181591330")]
    private Task ApplyCustomizationSuites()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DC8 token=0x6015DC8 RVA=0x1591330");
    }

    [Token(Token = "0x6015DC9")]
    [Address(RVA = "0x1591590", Offset = "0x158FF90", VA = "0x181591590")]
    [AsyncStateMachine(typeof(_003CApplyCustomizationSuitesAsync_003Ed__64))]
    private Task ApplyCustomizationSuitesAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DC9 token=0x6015DC9 RVA=0x1591590");
    }

    [Token(Token = "0x6015DCA")]
    [Address(RVA = "0x1591740", Offset = "0x1590140", VA = "0x181591740", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DCA token=0x6015DCA RVA=0x1591740");
    }

    [Token(Token = "0x6015DCB")]
    [Address(RVA = "0x1591BE0", Offset = "0x15905E0", VA = "0x181591BE0")]
    public InventoryScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DCB token=0x6015DCB RVA=0x1591BE0");
    }

    [Token(Token = "0x6015DCC")]
    [Address(RVA = "0x1591CC0", Offset = "0x15906C0", VA = "0x181591CC0")]
    [CompilerGenerated]
    private bool _003Cget_CurrentTab_003Eb__36_0(KeyValuePair<EInventoryTab, Tab> pair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DCC token=0x6015DCC RVA=0x1591CC0");
    }

    [Token(Token = "0x6015DCD")]
    [Address(RVA = "0x1591E20", Offset = "0x1590820", VA = "0x181591E20")]
    [CompilerGenerated]
    private void _003CAwake_003Eg__CloseScreen_007C37_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DCD token=0x6015DCD RVA=0x1591E20");
    }
}

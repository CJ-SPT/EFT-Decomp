// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Binding;
using EFT.HandBook;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Builds;
using EFT.UI.Ragfair;
using EFT.UI.Screens;
using EFT.UI.WeaponModding;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20039A9")]
[UsedImplicitly]
public sealed class EditBuildScreen : ItemObserveScreen<EditBuildScreen.EditBuildScreenController, EditBuildScreen>
{
    [Token(Token = "0x20039AA")]
    public sealed class EditBuildScreenController : EftScreenManager.EftScreenController<EditBuildScreenController, EditBuildScreen>
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x20039AB")]
        [CompilerGenerated]
        private struct _003CCloseScreenInterruption_003Ed__17 : IAsyncStateMachine
        {
            [Token(Token = "0x40129A6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x40129A7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x40129A8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public EditBuildScreenController _003C_003E4__this;

            [Token(Token = "0x40129A9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public bool moveForward;

            [Token(Token = "0x40129AA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x6016114")]
            [Address(RVA = "0x15DC290", Offset = "0x15DAC90", VA = "0x1815DC290", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016114 token=0x6016114 RVA=0x15DC290");
            }

            [Token(Token = "0x6016115")]
            [Address(RVA = "0x15DC7B0", Offset = "0x15DB1B0", VA = "0x1815DC7B0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016115 token=0x6016115 RVA=0x15DC7B0");
            }
        }

        [Token(Token = "0x40129A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public readonly InventoryController InventoryController;

        [Token(Token = "0x40129A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public readonly IEftSession Session;

        [Token(Token = "0x40129A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private bool _queuePreviousScreen;

        [Token(Token = "0x40129A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private Item _item;

        [Token(Token = "0x40129A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public Item BuildItem;

        [Token(Token = "0x1700391F")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x601610B")]
            [Address(RVA = "0xF18BF0", Offset = "0xF175F0", VA = "0x180F18BF0", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601610B token=0x601610B RVA=0xF18BF0"); }
        }

        [Token(Token = "0x17003920")]
        public Profile Profile
        {
            [Token(Token = "0x601610C")]
            [Address(RVA = "0x15DBDC0", Offset = "0x15DA7C0", VA = "0x1815DBDC0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601610C token=0x601610C RVA=0x15DBDC0"); }
        }

        [Token(Token = "0x17003921")]
        public Item Item
        {
            [Token(Token = "0x601610D")]
            [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
            get
            {
                // Reimplemented token=0x0601610D nativeRVA=0x6F3AD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._item;
            }
            [Token(Token = "0x601610E")]
            [Address(RVA = "0x15DBE10", Offset = "0x15DA810", VA = "0x1815DBE10")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601610E token=0x601610E RVA=0x15DBE10"); }
        }

        [Token(Token = "0x17003922")]
        protected override bool QueuePreviousScreen
        {
            [Token(Token = "0x601610F")]
            [Address(RVA = "0x714AA0", Offset = "0x7134A0", VA = "0x180714AA0", Slot = "27")]
            get
            {
                // Reimplemented token=0x0601610F nativeRVA=0x714AA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._queuePreviousScreen;
            }
        }

        [Token(Token = "0x17003923")]
        protected override EStateSwitcher EnvironmentOverlay
        {
            [Token(Token = "0x6016110")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "48")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016110 token=0x6016110 RVA=0x90B070"); }
        }

        [Token(Token = "0x6016111")]
        [Address(RVA = "0x15DBE70", Offset = "0x15DA870", VA = "0x1815DBE70")]
        public EditBuildScreenController(Item item, InventoryController inventoryController, IEftSession session)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016111 token=0x6016111 RVA=0x15DBE70");
        }

        [Token(Token = "0x6016112")]
        [Address(RVA = "0x15DC080", Offset = "0x15DAA80", VA = "0x1815DC080", Slot = "34")]
        [AsyncStateMachine(typeof(_003CCloseScreenInterruption_003Ed__17))]
        protected override Task<bool> CloseScreenInterruption(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016112 token=0x6016112 RVA=0x15DC080");
        }

        [Token(Token = "0x6016113")]
        [Address(RVA = "0x15DC210", Offset = "0x15DAC10", VA = "0x1815DC210")]
        [CompilerGenerated]
        [DebuggerHidden]
        private Task<bool> _003C_003En__0(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016113 token=0x6016113 RVA=0x15DC210");
        }
    }

    [Serializable]
    [Token(Token = "0x20039AC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40129AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40129AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static UnityAction _003C_003E9__59_2;

        [Token(Token = "0x40129AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Mod, bool> _003C_003E9__62_0;

        [Token(Token = "0x40129AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<Mod, Mod> _003C_003E9__62_1;

        [Token(Token = "0x40129AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Action _003C_003E9__66_1;

        [Token(Token = "0x40129B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Action _003C_003E9__67_2;

        [Token(Token = "0x40129B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Action _003C_003E9__69_0;

        [Token(Token = "0x40129B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<Item, MongoID> _003C_003E9__70_0;

        [Token(Token = "0x40129B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<Slot, Item> _003C_003E9__71_0;

        [Token(Token = "0x40129B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static Func<Item, bool> _003C_003E9__71_1;

        [Token(Token = "0x40129B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public static Action _003C_003E9__73_1;

        [Token(Token = "0x6016116")]
        [Address(RVA = "0x15DC820", Offset = "0x15DB220", VA = "0x1815DC820")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016116 token=0x6016116 RVA=0x15DC820");
        }

        [Token(Token = "0x6016117")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016117 token=0x6016117 RVA=0x6C2000");
        }

        [Token(Token = "0x6016118")]
        [Address(RVA = "0x15DC8C0", Offset = "0x15DB2C0", VA = "0x1815DC8C0")]
        internal void _003CAwake_003Eb__59_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016118 token=0x6016118 RVA=0x15DC8C0");
        }

        [Token(Token = "0x6016119")]
        [Address(RVA = "0x15DC920", Offset = "0x15DB320", VA = "0x1815DC920")]
        internal bool _003CCreateBuildManipulation_003Eb__62_0(Mod item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016119 token=0x6016119 RVA=0x15DC920");
        }

        [Token(Token = "0x601611A")]
        [Address(RVA = "0x15DC9F0", Offset = "0x15DB3F0", VA = "0x1815DC9F0")]
        internal Mod _003CCreateBuildManipulation_003Eb__62_1(Mod playerItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601611A token=0x601611A RVA=0x15DC9F0");
        }

        [Token(Token = "0x601611B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CCreateNewBuild_003Eb__66_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601611B token=0x601611B RVA=0x6C2000");
        }

        [Token(Token = "0x601611C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003COpenBuild_003Eb__67_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601611C token=0x601611C RVA=0x6C2000");
        }

        [Token(Token = "0x601611D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CSaveAsBuild_003Eb__69_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601611D token=0x601611D RVA=0x6C2000");
        }

        [Token(Token = "0x601611E")]
        [Address(RVA = "0x1113480", Offset = "0x1111E80", VA = "0x181113480")]
        internal MongoID _003CFindBuildParts_003Eb__70_0(Item y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601611E token=0x601611E RVA=0x1113480");
        }

        [Token(Token = "0x601611F")]
        [Address(RVA = "0x7BF060", Offset = "0x7BDA60", VA = "0x1807BF060")]
        internal Item _003CGetItemsInBuild_003Eb__71_0(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601611F token=0x601611F RVA=0x7BF060");
        }

        [Token(Token = "0x6016120")]
        [Address(RVA = "0x15DCA60", Offset = "0x15DB460", VA = "0x1815DCA60")]
        internal bool _003CGetItemsInBuild_003Eb__71_1(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016120 token=0x6016120 RVA=0x15DCA60");
        }

        [Token(Token = "0x6016121")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CDeleteButtonHandler_003Eb__73_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016121 token=0x6016121 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20039AD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass61_0
    {
        [Token(Token = "0x40129B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool inProgress;

        [Token(Token = "0x6016122")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass61_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016122 token=0x6016122 RVA=0x6C2000");
        }

        [Token(Token = "0x6016123")]
        [Address(RVA = "0x15DCAE0", Offset = "0x15DB4E0", VA = "0x1815DCAE0")]
        internal void _003CShow_003Eb__5(Transform _, ModdingScreenSlotView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016123 token=0x6016123 RVA=0x15DCAE0");
        }
    }

    [Token(Token = "0x20039AE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass67_0
    {
        [Token(Token = "0x40129B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public WeaponBuild build;

        [Token(Token = "0x40129B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EditBuildScreen _003C_003E4__this;

        [Token(Token = "0x6016124")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass67_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016124 token=0x6016124 RVA=0x6C2000");
        }

        [Token(Token = "0x6016125")]
        [Address(RVA = "0x15DCB10", Offset = "0x15DB510", VA = "0x1815DCB10")]
        internal void _003COpenBuild_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016125 token=0x6016125 RVA=0x15DCB10");
        }
    }

    [Token(Token = "0x20039AF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass70_0
    {
        [Token(Token = "0x40129B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Dictionary<string, int> buildItems;

        [Token(Token = "0x40129BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Func<Item, bool> _003C_003E9__1;

        [Token(Token = "0x6016126")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass70_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016126 token=0x6016126 RVA=0x6C2000");
        }

        [Token(Token = "0x6016127")]
        [Address(RVA = "0x15DCCF0", Offset = "0x15DB6F0", VA = "0x1815DCCF0")]
        internal bool _003CFindBuildParts_003Eb__1(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016127 token=0x6016127 RVA=0x15DCCF0");
        }
    }

    [Token(Token = "0x20039B0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass70_1
    {
        [Token(Token = "0x40129BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item item;

        [Token(Token = "0x6016128")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass70_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016128 token=0x6016128 RVA=0x6C2000");
        }

        [Token(Token = "0x6016129")]
        [Address(RVA = "0x15DCE10", Offset = "0x15DB810", VA = "0x1815DCE10")]
        internal bool _003CFindBuildParts_003Eb__2(MongoID z)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016129 token=0x6016129 RVA=0x15DCE10");
        }
    }

    [Token(Token = "0x20039B1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass73_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x20039B2")]
        private struct _003C_003CDeleteButtonHandler_003Eg__DeleteBuildHandler_007C2_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x40129BE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x40129BF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x40129C0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass73_0 _003C_003E4__this;

            [Token(Token = "0x40129C1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter<IResult> _003C_003Eu__1;

            [Token(Token = "0x601612D")]
            [Address(RVA = "0x15DD300", Offset = "0x15DBD00", VA = "0x1815DD300", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601612D token=0x601612D RVA=0x15DD300");
            }

            [Token(Token = "0x601612E")]
            [Address(RVA = "0x15DD6D0", Offset = "0x15DC0D0", VA = "0x1815DD6D0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601612E token=0x601612E RVA=0x15DD6D0");
            }
        }

        [Token(Token = "0x40129BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EditBuildScreen _003C_003E4__this;

        [Token(Token = "0x40129BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MongoID buildId;

        [Token(Token = "0x601612A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass73_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601612A token=0x601612A RVA=0x6C2000");
        }

        [Token(Token = "0x601612B")]
        [Address(RVA = "0x15DCF10", Offset = "0x15DB910", VA = "0x1815DCF10")]
        internal void _003CDeleteButtonHandler_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601612B token=0x601612B RVA=0x15DCF10");
        }

        [Token(Token = "0x601612C")]
        [Address(RVA = "0x15DD150", Offset = "0x15DBB50", VA = "0x1815DD150")]
        [AsyncStateMachine(typeof(_003C_003CDeleteButtonHandler_003Eg__DeleteBuildHandler_007C2_003Ed))]
        internal Task _003CDeleteButtonHandler_003Eg__DeleteBuildHandler_007C2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601612C token=0x601612C RVA=0x15DD150");
        }
    }

    [Token(Token = "0x20039B3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass76_0
    {
        [Token(Token = "0x40129C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EditBuildScreen _003C_003E4__this;

        [Token(Token = "0x40129C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public List<Mod> alreadyInstalledMods;

        [Token(Token = "0x601612F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass76_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601612F token=0x601612F RVA=0x6C2000");
        }

        [Token(Token = "0x6016130")]
        [Address(RVA = "0x15DD730", Offset = "0x15DC130", VA = "0x1815DD730")]
        internal void _003CTryToAssembleBuild_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016130 token=0x6016130 RVA=0x15DD730");
        }

        [Token(Token = "0x6016131")]
        [Address(RVA = "0x15DD7F0", Offset = "0x15DC1F0", VA = "0x1815DD7F0")]
        internal void _003CTryToAssembleBuild_003Eb__1(bool arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016131 token=0x6016131 RVA=0x15DD7F0");
        }
    }

    [Token(Token = "0x20039B4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass84_0
    {
        [Token(Token = "0x40129C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item newItem;

        [Token(Token = "0x6016132")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass84_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016132 token=0x6016132 RVA=0x6C2000");
        }

        [Token(Token = "0x6016133")]
        [Address(RVA = "0x15DD820", Offset = "0x15DC220", VA = "0x1815DD820")]
        internal bool _003CUpdateItem_003Eb__0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016133 token=0x6016133 RVA=0x15DD820");
        }
    }

    [Token(Token = "0x20039B5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass88_0
    {
        [Token(Token = "0x40129C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> taskSource;

        [Token(Token = "0x6016134")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass88_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016134 token=0x6016134 RVA=0x6C2000");
        }

        [Token(Token = "0x6016135")]
        [Address(RVA = "0x15DD960", Offset = "0x15DC360", VA = "0x1815DD960")]
        internal void _003CTryCloseScreen_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016135 token=0x6016135 RVA=0x15DD960");
        }

        [Token(Token = "0x6016136")]
        [Address(RVA = "0x15DD9D0", Offset = "0x15DC3D0", VA = "0x1815DD9D0")]
        internal void _003CTryCloseScreen_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016136 token=0x6016136 RVA=0x15DD9D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20039B6")]
    [CompilerGenerated]
    private struct _003CPerformAssemble_003Ed__77 : IAsyncStateMachine
    {
        [Token(Token = "0x40129C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40129C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40129C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EditBuildScreen _003C_003E4__this;

        [Token(Token = "0x40129C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Weapon _003CbuildWeapon_003E5__2;

        [Token(Token = "0x40129CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x40129CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x6016137")]
        [Address(RVA = "0x15DDA40", Offset = "0x15DC440", VA = "0x1815DDA40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016137 token=0x6016137 RVA=0x15DDA40");
        }

        [Token(Token = "0x6016138")]
        [Address(RVA = "0x15DE190", Offset = "0x15DCB90", VA = "0x1815DE190", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016138 token=0x6016138 RVA=0x15DE190");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20039B7")]
    [CompilerGenerated]
    private struct _003CSaveAsBuild_003Ed__69 : IAsyncStateMachine
    {
        [Token(Token = "0x40129CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40129CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40129CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EditBuildScreen _003C_003E4__this;

        [Token(Token = "0x40129CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool asNewBuild;

        [Token(Token = "0x40129D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private MongoID _003CnextBuildId_003E5__2;

        [Token(Token = "0x40129D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private string _003CnewBuildName_003E5__3;

        [Token(Token = "0x40129D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private WeaponBuild _003CnewBuild_003E5__4;

        [Token(Token = "0x40129D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private Task<string> _003CacceptResult_003E5__5;

        [Token(Token = "0x40129D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private WeaponBuild _003CfoundBuild_003E5__6;

        [Token(Token = "0x40129D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter<string> _003C_003Eu__1;

        [Token(Token = "0x40129D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x40129D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private TaskAwaiter<IResult> _003C_003Eu__3;

        [Token(Token = "0x6016139")]
        [Address(RVA = "0x15DE1F0", Offset = "0x15DCBF0", VA = "0x1815DE1F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016139 token=0x6016139 RVA=0x15DE1F0");
        }

        [Token(Token = "0x601613A")]
        [Address(RVA = "0x15DF540", Offset = "0x15DDF40", VA = "0x1815DF540", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601613A token=0x601613A RVA=0x15DF540");
        }
    }

    [Token(Token = "0x4012971")]
    private const string REPLACE_WEAPON_BUILD_WARNING = "Build with the same name will be replaced. Continue?";

    [Token(Token = "0x4012972")]
    private const string DELETE_WEAPON_BUILD_WARNING = "Are you sure you want to delete this build?";

    [Token(Token = "0x4012973")]
    private const string WEAPON_BUILD_NAME_WINDOW_CAPTION = "WeaponBuild/SetNameWindowCaption";

    [Token(Token = "0x4012974")]
    private const string WEAPON_BUILD_NAME_WINDOW_PLACEHOLDER = "WeaponBuild/SetNameWindowPlaceholder";

    [Token(Token = "0x4012975")]
    private const string DISCARD_CHANGES_WARNING = "Are you sure you want to discard your changes?";

    [Token(Token = "0x4012976")]
    private const string WEAPON_HAS_BEEN_BUILT = "Weapon has been built";

    [Token(Token = "0x4012977")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    [SerializeField]
    private Toggle _onlyAvailableToggle;

    [Token(Token = "0x4012978")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    [SerializeField]
    private Button _newBuildButton;

    [Token(Token = "0x4012979")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    [SerializeField]
    private Button _openBuildButton;

    [Token(Token = "0x401297A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    [SerializeField]
    private HoverTooltipArea _saveAsHoverArea;

    [Token(Token = "0x401297B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    [SerializeField]
    private Button _saveAsBuildButton;

    [Token(Token = "0x401297C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    [SerializeField]
    private CanvasGroup _selectItemHoverArea;

    [Token(Token = "0x401297D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    [SerializeField]
    private Button _selectItemButton;

    [Token(Token = "0x401297E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    [SerializeField]
    private CanvasGroup _findPartsHoverArea;

    [Token(Token = "0x401297F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    [SerializeField]
    private Button _findPartsButton;

    [Token(Token = "0x4012980")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    [SerializeField]
    private Button _publishButton;

    [Token(Token = "0x4012981")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    [SerializeField]
    private Button _deleteBuildButton;

    [Token(Token = "0x4012982")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    [SerializeField]
    private CanvasGroup _deleteCanvasGroup;

    [Token(Token = "0x4012983")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    [SerializeField]
    private ButtonWithHint _saveButton;

    [Token(Token = "0x4012984")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    [SerializeField]
    private HoverTooltipArea _saveHoverArea;

    [Token(Token = "0x4012985")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    [SerializeField]
    private ButtonWithHint _assembleButton;

    [Token(Token = "0x4012986")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
    [SerializeField]
    private HoverTooltipArea _assembleHoverArea;

    [Token(Token = "0x4012987")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    [SerializeField]
    private ValidationInputField _buildName;

    [Token(Token = "0x4012988")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    [SerializeField]
    private GameObject _itemReadyToAssemble;

    [Token(Token = "0x4012989")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x210")]
    [SerializeField]
    private Button _itemReadyToAssembleButton;

    [Token(Token = "0x401298A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    [SerializeField]
    private OpenBuildWindow _openBuildWindow;

    [Token(Token = "0x401298B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x220")]
    [SerializeField]
    private SelectWeaponBodyWindow _selectWeaponBodyWindow;

    [Token(Token = "0x401298C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x228")]
    private readonly BindableState<bool> _itemChanged;

    [Token(Token = "0x401298D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    private readonly BindableState<bool> _anyMissingParts;

    [Token(Token = "0x401298E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x238")]
    private readonly BindableState<bool> _canDelete;

    [Token(Token = "0x401298F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    private readonly BindableState<bool> _savingInProgress;

    [Token(Token = "0x4012990")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x248")]
    private readonly BindableState<bool> _assemblingInProgress;

    [Token(Token = "0x4012991")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x250")]
    private readonly BindableState<bool> _assemblingAvailable;

    [Token(Token = "0x4012992")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x258")]
    [CanBeNull]
    private Item _itemBody;

    [Token(Token = "0x4012993")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x260")]
    private ItemFactory _itemFactory;

    [Token(Token = "0x4012994")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x268")]
    private RagFair _ragfair;

    [Token(Token = "0x4012995")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x270")]
    private Handbook _handbook;

    [Token(Token = "0x4012996")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x278")]
    private WeaponBuildsStorage _buildsStorage;

    [Token(Token = "0x4012997")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x280")]
    [CanBeNull]
    private WeaponBuild _selectedBuild;

    [Token(Token = "0x4012998")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x288")]
    private ItemController _allItemsFakeController;

    [Token(Token = "0x4012999")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x290")]
    private EditBuildManipulation _useAllManipulation;

    [Token(Token = "0x401299A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x298")]
    private DropdownManipulation _useAvailableManipulation;

    [Token(Token = "0x401299B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A0")]
    private IEftSession _session;

    [Token(Token = "0x401299C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A8")]
    private List<Item> _playerItems;

    [Token(Token = "0x401299D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B0")]
    private Item[] _acceptableWeaponBodies;

    [Token(Token = "0x401299E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B8")]
    private ItemAddress _weaponUnlimitedContainer;

    [Token(Token = "0x401299F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C0")]
    private Profile _profile;

    [Token(Token = "0x40129A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C8")]
    private EditBuildNameWindowContext _buildNameWindowContext;

    [Token(Token = "0x1700391A")]
    private ItemFactory ItemFactory
    {
        [Token(Token = "0x60160D6")]
        [Address(RVA = "0x15D3ED0", Offset = "0x15D28D0", VA = "0x1815D3ED0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160D6 token=0x60160D6 RVA=0x15D3ED0"); }
    }

    [Token(Token = "0x1700391B")]
    private string SaveHoverErrorText
    {
        [Token(Token = "0x60160D7")]
        [Address(RVA = "0x15D3FA0", Offset = "0x15D29A0", VA = "0x1815D3FA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160D7 token=0x60160D7 RVA=0x15D3FA0"); }
    }

    [Token(Token = "0x1700391C")]
    private string AssembleHoverErrorText
    {
        [Token(Token = "0x60160D8")]
        [Address(RVA = "0x15D4140", Offset = "0x15D2B40", VA = "0x1815D4140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160D8 token=0x60160D8 RVA=0x15D4140"); }
    }

    [Token(Token = "0x1700391D")]
    private IBindable<bool> DisplaySaveButton
    {
        [Token(Token = "0x60160D9")]
        [Address(RVA = "0x15D41D0", Offset = "0x15D2BD0", VA = "0x1815D41D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160D9 token=0x60160D9 RVA=0x15D41D0"); }
    }

    [Token(Token = "0x1700391E")]
    private IBindable<bool> DisplayAssembleButton
    {
        [Token(Token = "0x60160DA")]
        [Address(RVA = "0x15D4360", Offset = "0x15D2D60", VA = "0x1815D4360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160DA token=0x60160DA RVA=0x15D4360"); }
    }

    [Token(Token = "0x60160DB")]
    [Address(RVA = "0x15D4410", Offset = "0x15D2E10", VA = "0x1815D4410", Slot = "37")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160DB token=0x60160DB RVA=0x15D4410");
    }

    [Token(Token = "0x60160DC")]
    [Address(RVA = "0x15D4990", Offset = "0x15D3390", VA = "0x1815D4990", Slot = "25")]
    public override void Show(EditBuildScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160DC token=0x60160DC RVA=0x15D4990");
    }

    [Token(Token = "0x60160DD")]
    [Address(RVA = "0x15D49D0", Offset = "0x15D33D0", VA = "0x1815D49D0")]
    private void Show(Item itemBody, Item buildItem, InventoryController inventoryController, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160DD token=0x60160DD RVA=0x15D49D0");
    }

    [Token(Token = "0x60160DE")]
    [Address(RVA = "0x15D54C0", Offset = "0x15D3EC0", VA = "0x1815D54C0", Slot = "38")]
    protected override DropdownManipulation CreateBuildManipulation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160DE token=0x60160DE RVA=0x15D54C0");
    }

    [Token(Token = "0x60160DF")]
    [Address(RVA = "0x15D5E70", Offset = "0x15D4870", VA = "0x1815D5E70")]
    private void UpdateManipulationItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160DF token=0x60160DF RVA=0x15D5E70");
    }

    [Token(Token = "0x60160E0")]
    [Address(RVA = "0x15D60E0", Offset = "0x15D4AE0", VA = "0x1815D60E0")]
    private bool IsAcceptableItem(Item itemToCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160E0 token=0x60160E0 RVA=0x15D60E0");
    }

    [Token(Token = "0x60160E1")]
    [Address(RVA = "0x15D64A0", Offset = "0x15D4EA0", VA = "0x1815D64A0")]
    private bool IsAcceptableMod(Item itemToCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160E1 token=0x60160E1 RVA=0x15D64A0");
    }

    [Token(Token = "0x60160E2")]
    [Address(RVA = "0x15D65B0", Offset = "0x15D4FB0", VA = "0x1815D65B0")]
    private void CreateNewBuild()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160E2 token=0x60160E2 RVA=0x15D65B0");
    }

    [Token(Token = "0x60160E3")]
    [Address(RVA = "0x15D67F0", Offset = "0x15D51F0", VA = "0x1815D67F0")]
    private void OpenBuild()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160E3 token=0x60160E3 RVA=0x15D67F0");
    }

    [Token(Token = "0x60160E4")]
    [Address(RVA = "0x15D6B60", Offset = "0x15D5560", VA = "0x1815D6B60")]
    private void SetSelectedBuild([CanBeNull] WeaponBuild build)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160E4 token=0x60160E4 RVA=0x15D6B60");
    }

    [Token(Token = "0x60160E5")]
    [Address(RVA = "0x15D6C80", Offset = "0x15D5680", VA = "0x1815D6C80")]
    [AsyncStateMachine(typeof(_003CSaveAsBuild_003Ed__69))]
    private Task SaveAsBuild(bool asNewBuild = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160E5 token=0x60160E5 RVA=0x15D6C80");
    }

    [Token(Token = "0x60160E6")]
    [Address(RVA = "0x15D6E60", Offset = "0x15D5860", VA = "0x1815D6E60")]
    private void FindBuildParts(bool onlyContained, List<Mod> alreadyInstalledMods)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160E6 token=0x60160E6 RVA=0x15D6E60");
    }

    [Token(Token = "0x60160E7")]
    [Address(RVA = "0x15D7940", Offset = "0x15D6340", VA = "0x1815D7940")]
    private List<Item> GetItemsInBuild()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160E7 token=0x60160E7 RVA=0x15D7940");
    }

    [Token(Token = "0x60160E8")]
    [Address(RVA = "0x15D7D60", Offset = "0x15D6760", VA = "0x1815D7D60")]
    private List<Item> GetMissingBuildItems(List<Mod> alreadyInstalledMods)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160E8 token=0x60160E8 RVA=0x15D7D60");
    }

    [Token(Token = "0x60160E9")]
    [Address(RVA = "0x15D7EC0", Offset = "0x15D68C0", VA = "0x1815D7EC0")]
    private void DeleteButtonHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160E9 token=0x60160E9 RVA=0x15D7EC0");
    }

    [Token(Token = "0x60160EA")]
    [Address(RVA = "0x15D8280", Offset = "0x15D6C80", VA = "0x1815D8280")]
    private void OpenSelectBodyWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160EA token=0x60160EA RVA=0x15D8280");
    }

    [Token(Token = "0x60160EB")]
    [Address(RVA = "0x15D8290", Offset = "0x15D6C90", VA = "0x1815D8290")]
    private void OpenSelectBodyWindow(bool force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160EB token=0x60160EB RVA=0x15D8290");
    }

    [Token(Token = "0x60160EC")]
    [Address(RVA = "0x15D8780", Offset = "0x15D7180", VA = "0x1815D8780")]
    private void TryToAssembleBuild()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160EC token=0x60160EC RVA=0x15D8780");
    }

    [Token(Token = "0x60160ED")]
    [Address(RVA = "0x15D8AB0", Offset = "0x15D74B0", VA = "0x1815D8AB0")]
    [AsyncStateMachine(typeof(_003CPerformAssemble_003Ed__77))]
    private Task PerformAssemble()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160ED token=0x60160ED RVA=0x15D8AB0");
    }

    [Token(Token = "0x60160EE")]
    [Address(RVA = "0x15D8C60", Offset = "0x15D7660", VA = "0x1815D8C60")]
    private ItemController CreateFakeController(IEnumerable<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160EE token=0x60160EE RVA=0x15D8C60");
    }

    [Token(Token = "0x60160EF")]
    [Address(RVA = "0x15D9250", Offset = "0x15D7C50", VA = "0x1815D9250", Slot = "40")]
    protected override void WeaponUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160EF token=0x60160EF RVA=0x15D9250");
    }

    [Token(Token = "0x60160F0")]
    [Address(RVA = "0x15D9410", Offset = "0x15D7E10", VA = "0x1815D9410", Slot = "41")]
    protected override void CheckForVitalParts()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160F0 token=0x60160F0 RVA=0x15D9410");
    }

    [Token(Token = "0x60160F1")]
    [Address(RVA = "0x15D96B0", Offset = "0x15D80B0", VA = "0x1815D96B0")]
    private void SetItemReadyToAssembleActive(bool readyToAssemble, bool noMissingMods = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160F1 token=0x60160F1 RVA=0x15D96B0");
    }

    [Token(Token = "0x60160F2")]
    [Address(RVA = "0x15D9720", Offset = "0x15D8120", VA = "0x1815D9720")]
    private void OpenBuild(WeaponBuild build)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160F2 token=0x60160F2 RVA=0x15D9720");
    }

    [Token(Token = "0x60160F3")]
    [Address(RVA = "0x15D97E0", Offset = "0x15D81E0", VA = "0x1815D97E0")]
    private void UpdateItemBody(Item newBody)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160F3 token=0x60160F3 RVA=0x15D97E0");
    }

    [Token(Token = "0x60160F4")]
    [Address(RVA = "0x15D98E0", Offset = "0x15D82E0", VA = "0x1815D98E0", Slot = "39")]
    protected override void UpdateItem(Item newItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160F4 token=0x60160F4 RVA=0x15D98E0");
    }

    [Token(Token = "0x60160F5")]
    [Address(RVA = "0x15DA480", Offset = "0x15D8E80", VA = "0x1815DA480")]
    private void TryShowMessage(
        bool autoAccept,
        string message,
        [CanBeNull] Action acceptAction,
        [Optional] [CanBeNull] Action cancelAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160F5 token=0x60160F5 RVA=0x15DA480");
    }

    [Token(Token = "0x60160F6")]
    [Address(RVA = "0x15DA500", Offset = "0x15D8F00", VA = "0x1815DA500")]
    private void AddOrRemoveFromItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160F6 token=0x60160F6 RVA=0x15DA500");
    }

    [Token(Token = "0x60160F7")]
    [Address(RVA = "0x15DA5A0", Offset = "0x15D8FA0", VA = "0x1815DA5A0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160F7 token=0x60160F7 RVA=0x15DA5A0");
    }

    [Token(Token = "0x60160F8")]
    [Address(RVA = "0x15DA720", Offset = "0x15D9120", VA = "0x1815DA720")]
    private Task<bool> TryCloseScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160F8 token=0x60160F8 RVA=0x15DA720");
    }

    [Token(Token = "0x60160F9")]
    [Address(RVA = "0x15DAA00", Offset = "0x15D9400", VA = "0x1815DAA00", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160F9 token=0x60160F9 RVA=0x15DAA00");
    }

    [Token(Token = "0x60160FA")]
    [Address(RVA = "0x15DAC30", Offset = "0x15D9630", VA = "0x1815DAC30")]
    public EditBuildScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160FA token=0x60160FA RVA=0x15DAC30");
    }

    [Token(Token = "0x60160FB")]
    [Address(RVA = "0x15DB010", Offset = "0x15D9A10", VA = "0x1815DB010")]
    [CompilerGenerated]
    private bool _003Cget_DisplaySaveButton_003Eb__56_0(bool changed, bool missingParts, bool isSaving)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160FB token=0x60160FB RVA=0x15DB010");
    }

    [Token(Token = "0x60160FC")]
    [Address(RVA = "0x15DB200", Offset = "0x15D9C00", VA = "0x1815DB200")]
    [CompilerGenerated]
    private bool _003Cget_DisplayAssembleButton_003Eb__58_0(bool isAssembling, bool isAssemblingAvailable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160FC token=0x60160FC RVA=0x15DB200");
    }

    [Token(Token = "0x60160FD")]
    [Address(RVA = "0x15DB2F0", Offset = "0x15D9CF0", VA = "0x1815DB2F0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__59_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160FD token=0x60160FD RVA=0x15DB2F0");
    }

    [Token(Token = "0x60160FE")]
    [Address(RVA = "0x15DB3B0", Offset = "0x15D9DB0", VA = "0x1815DB3B0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__59_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160FE token=0x60160FE RVA=0x15DB3B0");
    }

    [Token(Token = "0x60160FF")]
    [Address(RVA = "0x15DB430", Offset = "0x15D9E30", VA = "0x1815DB430")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__59_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160FF token=0x60160FF RVA=0x15DB430");
    }

    [Token(Token = "0x6016100")]
    [Address(RVA = "0x15DB4F0", Offset = "0x15D9EF0", VA = "0x1815DB4F0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__59_4(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016100 token=0x6016100 RVA=0x15DB4F0");
    }

    [Token(Token = "0x6016101")]
    [Address(RVA = "0x15DB5B0", Offset = "0x15D9FB0", VA = "0x1815DB5B0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__61_0(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016101 token=0x6016101 RVA=0x15DB5B0");
    }

    [Token(Token = "0x6016102")]
    [Address(RVA = "0x15DB5E0", Offset = "0x15D9FE0", VA = "0x1815DB5E0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__61_1(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016102 token=0x6016102 RVA=0x15DB5E0");
    }

    [Token(Token = "0x6016103")]
    [Address(RVA = "0x15DB610", Offset = "0x15DA010", VA = "0x1815DB610")]
    [CompilerGenerated]
    private void _003CShow_003Eb__61_2(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016103 token=0x6016103 RVA=0x15DB610");
    }

    [Token(Token = "0x6016104")]
    [Address(RVA = "0x15DB6C0", Offset = "0x15DA0C0", VA = "0x1815DB6C0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__61_3(bool anyMissing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016104 token=0x6016104 RVA=0x15DB6C0");
    }

    [Token(Token = "0x6016105")]
    [Address(RVA = "0x15DB6F0", Offset = "0x15DA0F0", VA = "0x1815DB6F0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__61_4(bool inProgress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016105 token=0x6016105 RVA=0x15DB6F0");
    }

    [Token(Token = "0x6016106")]
    [Address(RVA = "0x15DB7F0", Offset = "0x15DA1F0", VA = "0x1815DB7F0")]
    [CompilerGenerated]
    private void _003CCreateNewBuild_003Eb__66_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016106 token=0x6016106 RVA=0x15DB7F0");
    }

    [Token(Token = "0x6016107")]
    [Address(RVA = "0x15DB8D0", Offset = "0x15DA2D0", VA = "0x1815DB8D0")]
    [CompilerGenerated]
    private void _003COpenBuild_003Eb__67_0(WeaponBuild build)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016107 token=0x6016107 RVA=0x15DB8D0");
    }

    [Token(Token = "0x6016108")]
    [Address(RVA = "0x15DBC00", Offset = "0x15DA600", VA = "0x1815DBC00")]
    [CompilerGenerated]
    private bool _003CGetMissingBuildItems_003Eb__72_0(Item x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016108 token=0x6016108 RVA=0x15DBC00");
    }

    [Token(Token = "0x6016109")]
    [Address(RVA = "0x15DBD40", Offset = "0x15DA740", VA = "0x1815DBD40")]
    [CompilerGenerated]
    private void _003COpenSelectBodyWindow_003Eb__75_0(Weapon selectedWeapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016109 token=0x6016109 RVA=0x15DBD40");
    }

    [Token(Token = "0x601610A")]
    [Address(RVA = "0x15DBD80", Offset = "0x15DA780", VA = "0x1815DBD80")]
    [CompilerGenerated]
    private bool _003CPerformAssemble_003Eb__77_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601610A token=0x601610A RVA=0x15DBD80");
    }
}

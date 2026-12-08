// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.Prestige;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003A09")]
public sealed class PrestigeTransferItemsState : EftScreenState, SelectableItemContext.ISelectionContext
{
    [Serializable]
    [Token(Token = "0x2003A0A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012BB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012BB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__26_0;

        [Token(Token = "0x4012BB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<Item, LocationInGrid>, PrestigeObtainData> _003C_003E9__27_0;

        [Token(Token = "0x601633C")]
        [Address(RVA = "0x1601D30", Offset = "0x1600730", VA = "0x181601D30")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601633C token=0x601633C RVA=0x1601D30");
        }

        [Token(Token = "0x601633D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601633D token=0x601633D RVA=0x6C2000");
        }

        [Token(Token = "0x601633E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CNextClickHandler_003Eb__26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601633E token=0x601633E RVA=0x6C2000");
        }

        [Token(Token = "0x601633F")]
        [Address(RVA = "0x1601DD0", Offset = "0x16007D0", VA = "0x181601DD0")]
        internal PrestigeObtainData _003CSendItemsAccept_003Eb__27_0(KeyValuePair<Item, LocationInGrid> itemInCollection)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601633F token=0x601633F RVA=0x1601DD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A0B")]
    [CompilerGenerated]
    private struct _003CHideState_003Ed__22 : IAsyncStateMachine
    {
        [Token(Token = "0x4012BB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012BB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012BB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PrestigeTransferItemsState _003C_003E4__this;

        [Token(Token = "0x4012BB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016340")]
        [Address(RVA = "0x1602030", Offset = "0x1600A30", VA = "0x181602030", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016340 token=0x6016340 RVA=0x1602030");
        }

        [Token(Token = "0x6016341")]
        [Address(RVA = "0x1602460", Offset = "0x1600E60", VA = "0x181602460", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016341 token=0x6016341 RVA=0x1602460");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A0C")]
    [CompilerGenerated]
    private struct _003CNextClickHandler_003Ed__26 : IAsyncStateMachine
    {
        [Token(Token = "0x4012BBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012BBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4012BBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PrestigeTransferItemsState _003C_003E4__this;

        [Token(Token = "0x4012BBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6016342")]
        [Address(RVA = "0x16024C0", Offset = "0x1600EC0", VA = "0x1816024C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016342 token=0x6016342 RVA=0x16024C0");
        }

        [Token(Token = "0x6016343")]
        [Address(RVA = "0x1602CA0", Offset = "0x16016A0", VA = "0x181602CA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016343 token=0x6016343 RVA=0x1602CA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A0D")]
    [CompilerGenerated]
    private struct _003CSendItemsAccept_003Ed__27 : IAsyncStateMachine
    {
        [Token(Token = "0x4012BBE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012BBF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4012BC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PrestigeTransferItemsState _003C_003E4__this;

        [Token(Token = "0x4012BC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private IEnumerable<PrestigeObtainData> _003Cdata_003E5__2;

        [Token(Token = "0x4012BC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6016344")]
        [Address(RVA = "0x1602D10", Offset = "0x1601710", VA = "0x181602D10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016344 token=0x6016344 RVA=0x1602D10");
        }

        [Token(Token = "0x6016345")]
        [Address(RVA = "0x16035A0", Offset = "0x1601FA0", VA = "0x1816035A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016345 token=0x6016345 RVA=0x16035A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A0E")]
    [CompilerGenerated]
    private struct _003CShowState_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x4012BC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012BC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012BC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PrestigeTransferItemsState _003C_003E4__this;

        [Token(Token = "0x4012BC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016346")]
        [Address(RVA = "0x1603610", Offset = "0x1602010", VA = "0x181603610", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016346 token=0x6016346 RVA=0x1603610");
        }

        [Token(Token = "0x6016347")]
        [Address(RVA = "0x1603C30", Offset = "0x1602630", VA = "0x181603C30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016347 token=0x6016347 RVA=0x1603C30");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A0F")]
    [CompilerGenerated]
    private struct _003CValidateTransform_003Ed__34 : IAsyncStateMachine
    {
        [Token(Token = "0x4012BC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012BC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012BC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PrestigeTransferItemsState _003C_003E4__this;

        [Token(Token = "0x4012BCA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016348")]
        [Address(RVA = "0x1603C90", Offset = "0x1602690", VA = "0x181603C90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016348 token=0x6016348 RVA=0x1603C90");
        }

        [Token(Token = "0x6016349")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016349 token=0x6016349 RVA=0x9C8840");
        }
    }

    [Token(Token = "0x4012BA1")]
    public const string MESSAGE_DESCRIPTION = "TransferItemsMessage/Description";

    [Token(Token = "0x4012BA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GridView _stashView;

    [Token(Token = "0x4012BA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private SimpleStashPanel _stashPanel;

    [Token(Token = "0x4012BA4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private ArenaEftItemTransferGridView _transferView;

    [Token(Token = "0x4012BA5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Image _prestigeLevel;

    [Token(Token = "0x4012BA6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TMP_Text _sizeLabel;

    [Token(Token = "0x4012BA7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private RectTransform _transferRoot;

    [Token(Token = "0x4012BA8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private ToggleButton _fitItemsButton;

    [Token(Token = "0x4012BA9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private PrestigeTransferTableWindow _fitItemsWindow;

    [Token(Token = "0x4012BAA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private HashSet<Item> _selectedItems;

    [Token(Token = "0x4012BAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x4012BAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private ReferenceGrid _transferGrid;

    [Token(Token = "0x4012BAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private ItemController _fakeController;

    [Token(Token = "0x4012BAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4012BAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private IEftSession _session;

    [Token(Token = "0x4012BB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private PrestigeTemplate.ItemsTransferConfig.TransferStashConfig _stashConfig;

    [Token(Token = "0x4012BB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private PrestigeSettings _prestigeSettings;

    [Token(Token = "0x4012BB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private Action<Item, bool> m_OnItemSelected;

    [Token(Token = "0x14000471")]
    public event Action<Item, bool> OnItemSelected
    {
        [Token(Token = "0x6016326")]
        [Address(RVA = "0x15FF920", Offset = "0x15FE320", VA = "0x1815FF920", Slot = "29")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016326 token=0x6016326 RVA=0x15FF920"); }
        [Token(Token = "0x6016327")]
        [Address(RVA = "0x15FFA40", Offset = "0x15FE440", VA = "0x1815FFA40", Slot = "30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016327 token=0x6016327 RVA=0x15FFA40"); }
    }

    [Token(Token = "0x6016328")]
    [Address(RVA = "0x15FFB60", Offset = "0x15FE560", VA = "0x1815FFB60")]
    public void Init(InventoryController inventoryController, IEftSession session, int prestigeLevelToOpen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016328 token=0x6016328 RVA=0x15FFB60");
    }

    [Token(Token = "0x6016329")]
    [Address(RVA = "0x15FFFB0", Offset = "0x15FE9B0", VA = "0x1815FFFB0", Slot = "26")]
    [AsyncStateMachine(typeof(_003CShowState_003Ed__21))]
    public override Task ShowState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016329 token=0x6016329 RVA=0x15FFFB0");
    }

    [Token(Token = "0x601632A")]
    [Address(RVA = "0x1600160", Offset = "0x15FEB60", VA = "0x181600160", Slot = "27")]
    [AsyncStateMachine(typeof(_003CHideState_003Ed__22))]
    public override Task HideState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601632A token=0x601632A RVA=0x1600160");
    }

    [Token(Token = "0x601632B")]
    [Address(RVA = "0x1600310", Offset = "0x15FED10", VA = "0x181600310")]
    private void ShowInventoryViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601632B token=0x601632B RVA=0x1600310");
    }

    [Token(Token = "0x601632C")]
    [Address(RVA = "0x1600690", Offset = "0x15FF090", VA = "0x181600690")]
    private void HideInventoryViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601632C token=0x601632C RVA=0x1600690");
    }

    [Token(Token = "0x601632D")]
    [Address(RVA = "0x16007E0", Offset = "0x15FF1E0", VA = "0x1816007E0")]
    private void ToggleFitWindowHandler(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601632D token=0x601632D RVA=0x16007E0");
    }

    [Token(Token = "0x601632E")]
    [Address(RVA = "0x1600940", Offset = "0x15FF340", VA = "0x181600940")]
    [AsyncStateMachine(typeof(_003CNextClickHandler_003Ed__26))]
    public Task<bool> NextClickHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601632E token=0x601632E RVA=0x1600940");
    }

    [Token(Token = "0x601632F")]
    [Address(RVA = "0x1600AC0", Offset = "0x15FF4C0", VA = "0x181600AC0")]
    [AsyncStateMachine(typeof(_003CSendItemsAccept_003Ed__27))]
    private Task<bool> SendItemsAccept()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601632F token=0x601632F RVA=0x1600AC0");
    }

    [Token(Token = "0x6016330")]
    [Address(RVA = "0x1600C40", Offset = "0x15FF640", VA = "0x181600C40")]
    private void SelectItem(Item item, [Optional] GridItemAddress to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016330 token=0x6016330 RVA=0x1600C40");
    }

    [Token(Token = "0x6016331")]
    [Address(RVA = "0x1600EB0", Offset = "0x15FF8B0", VA = "0x181600EB0")]
    private Stash CreateTransferStash()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016331 token=0x6016331 RVA=0x1600EB0");
    }

    [Token(Token = "0x6016332")]
    [Address(RVA = "0x1601360", Offset = "0x15FFD60", VA = "0x181601360")]
    private bool IsSelected(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016332 token=0x6016332 RVA=0x1601360");
    }

    [Token(Token = "0x6016333")]
    [Address(RVA = "0x16013C0", Offset = "0x15FFDC0", VA = "0x1816013C0", Slot = "31")]
    private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsActive(
        ItemContext context,
        out string tooltip
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016333 token=0x6016333 RVA=0x16013C0");
    }

    [Token(Token = "0x6016334")]
    [Address(RVA = "0x1601360", Offset = "0x15FFD60", VA = "0x181601360", Slot = "32")]
    private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsSelected(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016334 token=0x6016334 RVA=0x1601360");
    }

    [Token(Token = "0x6016335")]
    [Address(RVA = "0x16015C0", Offset = "0x15FFFC0", VA = "0x1816015C0", Slot = "33")]
    private void EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EToggleSelection(SelectableItemContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016335 token=0x6016335 RVA=0x16015C0");
    }

    [Token(Token = "0x6016336")]
    [Address(RVA = "0x1601A90", Offset = "0x1600490", VA = "0x181601A90")]
    [AsyncStateMachine(typeof(_003CValidateTransform_003Ed__34))]
    private void ValidateTransform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016336 token=0x6016336 RVA=0x1601A90");
    }

    [Token(Token = "0x6016337")]
    [Address(RVA = "0x1601C50", Offset = "0x1600650", VA = "0x181601C50", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016337 token=0x6016337 RVA=0x1601C50");
    }

    [Token(Token = "0x6016338")]
    [Address(RVA = "0x14BC6A0", Offset = "0x14BB0A0", VA = "0x1814BC6A0")]
    public PrestigeTransferItemsState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016338 token=0x6016338 RVA=0x14BC6A0");
    }

    [Token(Token = "0x6016339")]
    [Address(RVA = "0x14BC6B0", Offset = "0x14BB0B0", VA = "0x1814BC6B0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016339 token=0x6016339 RVA=0x14BC6B0");
    }

    [Token(Token = "0x601633A")]
    [Address(RVA = "0x14BDD90", Offset = "0x14BC790", VA = "0x1814BDD90")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601633A token=0x601633A RVA=0x14BDD90");
    }

    [Token(Token = "0x601633B")]
    [Address(RVA = "0x1601D00", Offset = "0x1600700", VA = "0x181601D00")]
    [CompilerGenerated]
    private void _003CToggleFitWindowHandler_003Eb__25_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601633B token=0x601633B RVA=0x1601D00");
    }
}

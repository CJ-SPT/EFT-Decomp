// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003BF4")]
public sealed class TraderAvatar : UIElement
{
    [Token(Token = "0x2003BF5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x40135E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TraderAvatar _003C_003E4__this;

        [Token(Token = "0x40135E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public InventoryController inventoryController;

        [Token(Token = "0x6016CFB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CFB token=0x6016CFB RVA=0x6C2000");
        }

        [Token(Token = "0x6016CFC")]
        [Address(RVA = "0x16DE870", Offset = "0x16DD270", VA = "0x1816DE870")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CFC token=0x6016CFC RVA=0x16DE870");
        }

        [Token(Token = "0x6016CFD")]
        [Address(RVA = "0x16DE920", Offset = "0x16DD320", VA = "0x1816DE920")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CFD token=0x6016CFD RVA=0x16DE920");
        }

        [Token(Token = "0x6016CFE")]
        [Address(RVA = "0x16DE9E0", Offset = "0x16DD3E0", VA = "0x1816DE9E0")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CFE token=0x6016CFE RVA=0x16DE9E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003BF6")]
    [CompilerGenerated]
    private struct _003CSetAvatar_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x40135E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40135E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40135E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TraderAvatar _003C_003E4__this;

        [Token(Token = "0x40135E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6016CFF")]
        [Address(RVA = "0x16DEB50", Offset = "0x16DD550", VA = "0x1816DEB50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CFF token=0x6016CFF RVA=0x16DEB50");
        }

        [Token(Token = "0x6016D00")]
        [Address(RVA = "0x16DF040", Offset = "0x16DDA40", VA = "0x1816DF040", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D00 token=0x6016D00 RVA=0x16DF040");
        }
    }

    [Token(Token = "0x40135DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _availableToStartQuestsIcon;

    [Token(Token = "0x40135DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _availableToFinishQuestsIcon;

    [Token(Token = "0x40135DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _availableToHandoverQuestsIcon;

    [Token(Token = "0x40135DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _availableDialogueIcon;

    [Token(Token = "0x40135DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _avatar;

    [Token(Token = "0x40135DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x40135E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private Profile.TraderInfo _traderInfo;

    [Token(Token = "0x40135E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private QuestController _questController;

    [Token(Token = "0x40135E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private bool _traderHasDialogue;

    [Token(Token = "0x40135E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB1")]
    private bool _questStatusRefreshPending;

    [Token(Token = "0x6016CEF")]
    [Address(RVA = "0x16DDBD0", Offset = "0x16DC5D0", VA = "0x1816DDBD0")]
    public void Show(Profile.TraderInfo trader, QuestController questController, bool traderHasDialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CEF token=0x6016CEF RVA=0x16DDBD0");
    }

    [Token(Token = "0x6016CF0")]
    [Address(RVA = "0x16DE360", Offset = "0x16DCD60", VA = "0x1816DE360")]
    private void UpdateConditionalStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CF0 token=0x6016CF0 RVA=0x16DE360");
    }

    [Token(Token = "0x6016CF1")]
    [Address(RVA = "0x16DE540", Offset = "0x16DCF40", VA = "0x1816DE540")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CF1 token=0x6016CF1 RVA=0x16DE540");
    }

    [Token(Token = "0x6016CF2")]
    [Address(RVA = "0x16DE560", Offset = "0x16DCF60", VA = "0x1816DE560")]
    private void OnInventoryItemAdded(AddItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CF2 token=0x6016CF2 RVA=0x16DE560");
    }

    [Token(Token = "0x6016CF3")]
    [Address(RVA = "0x16DE560", Offset = "0x16DCF60", VA = "0x1816DE560")]
    private void OnInventoryItemRemoved(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CF3 token=0x6016CF3 RVA=0x16DE560");
    }

    [Token(Token = "0x6016CF4")]
    [Address(RVA = "0x16DE590", Offset = "0x16DCF90", VA = "0x1816DE590")]
    private void OnInventoryItemRefreshed(RefreshItemEventArgs _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CF4 token=0x6016CF4 RVA=0x16DE590");
    }

    [Token(Token = "0x6016CF5")]
    [Address(RVA = "0x16DE5A0", Offset = "0x16DCFA0", VA = "0x1816DE5A0")]
    private void OnConditionStatusChanged(Conditional<Quest> _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CF5 token=0x6016CF5 RVA=0x16DE5A0");
    }

    [Token(Token = "0x6016CF6")]
    [Address(RVA = "0x16DE5B0", Offset = "0x16DCFB0", VA = "0x1816DE5B0")]
    private void OnTraderAvailabilityChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CF6 token=0x6016CF6 RVA=0x16DE5B0");
    }

    [Token(Token = "0x6016CF7")]
    [Address(RVA = "0x16DE610", Offset = "0x16DD010", VA = "0x1816DE610")]
    private void UpdateDialogueStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CF7 token=0x6016CF7 RVA=0x16DE610");
    }

    [Token(Token = "0x6016CF8")]
    [Address(RVA = "0x16DE670", Offset = "0x16DD070", VA = "0x1816DE670")]
    [AsyncStateMachine(typeof(_003CSetAvatar_003Ed__19))]
    private Task SetAvatar()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CF8 token=0x6016CF8 RVA=0x16DE670");
    }

    [Token(Token = "0x6016CF9")]
    [Address(RVA = "0x16DE820", Offset = "0x16DD220", VA = "0x1816DE820", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CF9 token=0x6016CF9 RVA=0x16DE820");
    }

    [Token(Token = "0x6016CFA")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public TraderAvatar()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CFA token=0x6016CFA RVA=0xBD6320");
    }
}

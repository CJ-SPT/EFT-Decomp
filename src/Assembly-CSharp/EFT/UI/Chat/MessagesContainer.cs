// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ChatShared;
using Diz.Binding;
using EFT.InputSystem;
using EFT.UI.Utilities.LightScroller;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F51")]
public sealed class MessagesContainer : UIElement
{
    [Token(Token = "0x2003F52")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4014862")]
        [FieldOffset(Offset = "0x0")]
        public static Comparison<MessageData> _003C0_003E__Comparer;
    }

    [Serializable]
    [Token(Token = "0x2003F53")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014863")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014864")]
        [FieldOffset(Offset = "0x8")]
        public static LightScroller.LightScrollerDataTypeGetter<MessageData, Enum> _003C_003E9__16_3;

        [Token(Token = "0x4014865")]
        [FieldOffset(Offset = "0x10")]
        public static Action<MessageData, MessageFork> _003C_003E9__16_4;

        [Token(Token = "0x601826A")]
        [Address(RVA = "0x18BD480", Offset = "0x18BBE80", VA = "0x1818BD480")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601826A token=0x601826A RVA=0x18BD480");
        }

        [Token(Token = "0x601826B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601826B token=0x601826B RVA=0x6C2000");
        }

        [Token(Token = "0x601826C")]
        [Address(RVA = "0x18BD520", Offset = "0x18BBF20", VA = "0x1818BD520")]
        internal Enum _003CShow_003Eb__16_3(MessageData messageData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601826C token=0x601826C RVA=0x18BD520");
        }

        [Token(Token = "0x601826D")]
        [Address(RVA = "0x18BD570", Offset = "0x18BBF70", VA = "0x1818BD570")]
        internal void _003CShow_003Eb__16_4(MessageData messageData, MessageFork view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601826D token=0x601826D RVA=0x18BD570");
        }
    }

    [Token(Token = "0x2003F54")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x4014866")]
        [FieldOffset(Offset = "0x10")]
        public GlobalConfiguration.TraderSettings traderSettings;

        [Token(Token = "0x601826E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601826E token=0x601826E RVA=0x6C2000");
        }

        [Token(Token = "0x601826F")]
        [Address(RVA = "0x18BD5A0", Offset = "0x18BBFA0", VA = "0x1818BD5A0")]
        internal UpdatableChatMember _003CGetProfileByMessage_003Eb__0(string id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601826F token=0x601826F RVA=0x18BD5A0");
        }
    }

    [Token(Token = "0x4014853")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private LightScroller _scroller;

    [Token(Token = "0x4014854")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private MessageFork _cellViewPrefab;

    [Token(Token = "0x4014855")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x4014856")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private SimpleContextMenu _contextMenu;

    [Token(Token = "0x4014857")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private BanTimeWindow _banTimeWindow;

    [Token(Token = "0x4014858")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private ChatMembersPanel _chatMembersPanel;

    [Token(Token = "0x4014859")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _dateSeparator;

    [Token(Token = "0x401485A")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TMP_Text _dateText;

    [Token(Token = "0x401485B")]
    [FieldOffset(Offset = "0xB0")]
    private SocialNetwork _social;

    [Token(Token = "0x401485C")]
    [FieldOffset(Offset = "0xB8")]
    private ChatScreen _screen;

    [Token(Token = "0x401485D")]
    [FieldOffset(Offset = "0xC0")]
    private UpdatableChatDialogue _dialogue;

    [Token(Token = "0x401485E")]
    [FieldOffset(Offset = "0xC8")]
    private ConvertedBindableList<DialogueChatMessage, MessageData> _messageList;

    [Token(Token = "0x401485F")]
    [FieldOffset(Offset = "0xD0")]
    private IEnumerable<DialogueChatMessage> _newMessages;

    [Token(Token = "0x4014860")]
    [FieldOffset(Offset = "0xD8")]
    private Action<string> _onOfferSelected;

    [Token(Token = "0x4014861")]
    [FieldOffset(Offset = "0xE0")]
    private Action<DialogueChatMessage> _onItemsTransfer;

    [Token(Token = "0x601825C")]
    [Address(RVA = "0x18BBE40", Offset = "0x18BA840", VA = "0x1818BBE40", Slot = "17")]
    public override void Display()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601825C token=0x601825C RVA=0x18BBE40");
    }

    [Token(Token = "0x601825D")]
    [Address(RVA = "0x18BBF30", Offset = "0x18BA930", VA = "0x1818BBF30")]
    public void Show(
        SocialNetwork social,
        ChatScreen screen,
        UpdatableChatDialogue dialogue,
        Action<DialogueChatMessage> onItemsTransferClicked,
        Action<string> onOfferSelected
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601825D token=0x601825D RVA=0x18BBF30");
    }

    [Token(Token = "0x601825E")]
    [Address(RVA = "0x18BC800", Offset = "0x18BB200", VA = "0x1818BC800")]
    private void SetChatMembersVisibleStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601825E token=0x601825E RVA=0x18BC800");
    }

    [Token(Token = "0x601825F")]
    [Address(RVA = "0x18BC8D0", Offset = "0x18BB2D0", VA = "0x1818BC8D0")]
    private bool MessageDataFromMessage(DialogueChatMessage info, out MessageData messageData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601825F token=0x601825F RVA=0x18BC8D0");
    }

    [Token(Token = "0x6018260")]
    [Address(RVA = "0x18BCEA0", Offset = "0x18BB8A0", VA = "0x1818BCEA0")]
    public bool HandleScrollCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018260 token=0x6018260 RVA=0x18BCEA0");
    }

    [Token(Token = "0x6018261")]
    [Address(RVA = "0x18BCEB0", Offset = "0x18BB8B0", VA = "0x1818BCEB0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018261 token=0x6018261 RVA=0x18BCEB0");
    }

    [Token(Token = "0x6018262")]
    [Address(RVA = "0x18BD080", Offset = "0x18BBA80", VA = "0x1818BD080")]
    private UpdatableChatMember GetProfileByMessage(DialogueChatMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018262 token=0x6018262 RVA=0x18BD080");
    }

    [Token(Token = "0x6018263")]
    [Address(RVA = "0x18BD290", Offset = "0x18BBC90", VA = "0x1818BD290")]
    private void ShowContextMenu(DialogueChatMessage message, Vector2 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018263 token=0x6018263 RVA=0x18BD290");
    }

    [Token(Token = "0x6018264")]
    [Address(RVA = "0x18BD3F0", Offset = "0x18BBDF0", VA = "0x1818BD3F0")]
    private void ScrollToTheBottom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018264 token=0x6018264 RVA=0x18BD3F0");
    }

    [Token(Token = "0x6018265")]
    [Address(RVA = "0x18BD420", Offset = "0x18BBE20", VA = "0x1818BD420", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018265 token=0x6018265 RVA=0x18BD420");
    }

    [Token(Token = "0x6018266")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public MessagesContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018266 token=0x6018266 RVA=0xBD6320");
    }

    [Token(Token = "0x6018267")]
    [Address(RVA = "0x18BD3F0", Offset = "0x18BBDF0", VA = "0x1818BD3F0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__16_0(DialogueChatMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018267 token=0x6018267 RVA=0x18BD3F0");
    }

    [Token(Token = "0x6018268")]
    [Address(RVA = "0x15F4C30", Offset = "0x15F3630", VA = "0x1815F4C30")]
    [CompilerGenerated]
    private void _003CShow_003Eb__16_1(bool isLoading)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018268 token=0x6018268 RVA=0x15F4C30");
    }

    [Token(Token = "0x6018269")]
    [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
    [CompilerGenerated]
    private MessageFork _003CShow_003Eb__16_2(MessageData messageData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018269 token=0x6018269 RVA=0x722900");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using ChatShared;
using Comfort.Common;
using EFT.Communications;
using EFT.Dialogs;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F2B")]
public sealed class ChatScreen : UIScreen, IPointerClickHandler, IEventSystemHandler
{
    [Token(Token = "0x2003F2C")]
    protected sealed class DialoguesListSwitcherTabController : SimpleTabController
    {
        [Token(Token = "0x4014741")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly ChatScreen _screen;

        [Token(Token = "0x4014742")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly DialoguesContainer.EDialogType _dialogType;

        [Token(Token = "0x60181AD")]
        [Address(RVA = "0x18ACBB0", Offset = "0x18AB5B0", VA = "0x1818ACBB0")]
        public DialoguesListSwitcherTabController(DialoguesContainer.EDialogType dialogType, ChatScreen screen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181AD token=0x60181AD RVA=0x18ACBB0");
        }

        [Token(Token = "0x60181AE")]
        [Address(RVA = "0x18ACC10", Offset = "0x18AB610", VA = "0x1818ACC10", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181AE token=0x60181AE RVA=0x18ACC10");
        }
    }

    [Serializable]
    [Token(Token = "0x2003F2D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014743")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014744")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__47_2;

        [Token(Token = "0x4014745")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<ProfileChangeEvent, bool> _003C_003E9__57_1;

        [Token(Token = "0x4014746")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<DialogueChatMessage, IEnumerable<Item>> _003C_003E9__57_2;

        [Token(Token = "0x4014747")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<Item, bool> _003C_003E9__57_3;

        [Token(Token = "0x4014748")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<Item, string> _003C_003E9__57_4;

        [Token(Token = "0x4014749")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<ProfileChangeEvent, bool> _003C_003E9__57_0;

        [Token(Token = "0x401474A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Action<ProfileChangeEvent> _003C_003E9__57_5;

        [Token(Token = "0x401474B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Action<DialogueChatMessage> _003C_003E9__57_6;

        [Token(Token = "0x401474C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static Action _003C_003E9__62_0;

        [Token(Token = "0x60181AF")]
        [Address(RVA = "0x18ACDC0", Offset = "0x18AB7C0", VA = "0x1818ACDC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181AF token=0x60181AF RVA=0x18ACDC0");
        }

        [Token(Token = "0x60181B0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181B0 token=0x60181B0 RVA=0x6C2000");
        }

        [Token(Token = "0x60181B1")]
        [Address(RVA = "0x18ACE60", Offset = "0x18AB860", VA = "0x1818ACE60")]
        internal void _003CAwake_003Eb__47_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181B1 token=0x60181B1 RVA=0x18ACE60");
        }

        [Token(Token = "0x60181B2")]
        [Address(RVA = "0x18ACF20", Offset = "0x18AB920", VA = "0x1818ACF20")]
        internal bool _003CProcessRewards_003Eb__57_1(ProfileChangeEvent evt)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181B2 token=0x60181B2 RVA=0x18ACF20");
        }

        [Token(Token = "0x60181B3")]
        [Address(RVA = "0x1739170", Offset = "0x1737B70", VA = "0x181739170")]
        internal IEnumerable<Item> _003CProcessRewards_003Eb__57_2(DialogueChatMessage message)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181B3 token=0x60181B3 RVA=0x1739170");
        }

        [Token(Token = "0x60181B4")]
        [Address(RVA = "0xC5DE20", Offset = "0xC5C820", VA = "0x180C5DE20")]
        internal bool _003CProcessRewards_003Eb__57_3(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181B4 token=0x60181B4 RVA=0xC5DE20");
        }

        [Token(Token = "0x60181B5")]
        [Address(RVA = "0x18ACF40", Offset = "0x18AB940", VA = "0x1818ACF40")]
        internal string _003CProcessRewards_003Eb__57_4(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181B5 token=0x60181B5 RVA=0x18ACF40");
        }

        [Token(Token = "0x60181B6")]
        [Address(RVA = "0x18ACF20", Offset = "0x18AB920", VA = "0x1818ACF20")]
        internal bool _003CProcessRewards_003Eb__57_0(ProfileChangeEvent evt)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181B6 token=0x60181B6 RVA=0x18ACF20");
        }

        [Token(Token = "0x60181B7")]
        [Address(RVA = "0x18ACFA0", Offset = "0x18AB9A0", VA = "0x1818ACFA0")]
        internal void _003CProcessRewards_003Eb__57_5(ProfileChangeEvent evt)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181B7 token=0x60181B7 RVA=0x18ACFA0");
        }

        [Token(Token = "0x60181B8")]
        [Address(RVA = "0x18ACFE0", Offset = "0x18AB9E0", VA = "0x1818ACFE0")]
        internal void _003CProcessRewards_003Eb__57_6(DialogueChatMessage message)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181B8 token=0x60181B8 RVA=0x18ACFE0");
        }

        [Token(Token = "0x60181B9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CSendInputFieldMessage_003Eb__62_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181B9 token=0x60181B9 RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003F2E")]
    [CompilerGenerated]
    private struct _003CProcessRewards_003Ed__57 : IAsyncStateMachine
    {
        [Token(Token = "0x401474D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401474E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401474F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DialogueChatMessage[] messages;

        [Token(Token = "0x4014750")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ChatScreen _003C_003E4__this;

        [Token(Token = "0x4014751")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private List<DialogueChatMessage> _003CmessagesWithItems_003E5__2;

        [Token(Token = "0x4014752")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private List<DialogueChatMessage> _003CmessagesWithQuestItems_003E5__3;

        [Token(Token = "0x4014753")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private List<ProfileChangeEvent> _003CprofileChangeEvents_003E5__4;

        [Token(Token = "0x4014754")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private DateTime _003CexpirationTime_003E5__5;

        [Token(Token = "0x4014755")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private Item[] _003CquestItems_003E5__6;

        [Token(Token = "0x4014756")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x4014757")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<IEnumerable<ProfileChangeEvent>> _003C_003Eu__2;

        [Token(Token = "0x60181BA")]
        [Address(RVA = "0x18AD020", Offset = "0x18ABA20", VA = "0x1818AD020", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181BA token=0x60181BA RVA=0x18AD020");
        }

        [Token(Token = "0x60181BB")]
        [Address(RVA = "0x18AE520", Offset = "0x18ACF20", VA = "0x1818AE520", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181BB token=0x60181BB RVA=0x18AE520");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003F2F")]
    [CompilerGenerated]
    private struct _003CTransferAllQuestItems_003Ed__58 : IAsyncStateMachine
    {
        [Token(Token = "0x4014758")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014759")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401475A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IEnumerable<Item> items;

        [Token(Token = "0x401475B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ChatScreen _003C_003E4__this;

        [Token(Token = "0x401475C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public List<DialogueChatMessage> messagesWithQuestItems;

        [Token(Token = "0x401475D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TemporaryGrid _003CtemporaryGrid_003E5__2;

        [Token(Token = "0x401475E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private DefaultItemContext<Item> _003CitemContext_003E5__3;

        [Token(Token = "0x401475F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private Item _003Citem_003E5__4;

        [Token(Token = "0x4014760")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private ItemUiContext _003CitemUiContext_003E5__5;

        [Token(Token = "0x4014761")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private List<Item> _003CcompletableItems_003E5__6;

        [Token(Token = "0x4014762")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x60181BC")]
        [Address(RVA = "0x18AE580", Offset = "0x18ACF80", VA = "0x1818AE580", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181BC token=0x60181BC RVA=0x18AE580");
        }

        [Token(Token = "0x60181BD")]
        [Address(RVA = "0x18AF360", Offset = "0x18ADD60", VA = "0x1818AF360", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181BD token=0x60181BD RVA=0x18AF360");
        }
    }

    [Token(Token = "0x401471C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Action<DialogStartData> m_DialogStartEvent;

    [Token(Token = "0x401471D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Action m_CloseEvent;

    [Token(Token = "0x401471E")]
    private const float UPDATE_DIALOGUE_STATUS_DELAY = 80f;

    [Token(Token = "0x401471F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _chatScreenObject;

    [Token(Token = "0x4014720")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _captionPanel;

    [Token(Token = "0x4014721")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private ChatMessageSendBlock _inputPanel;

    [Token(Token = "0x4014722")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private ChatMembersPanel _chatMembersPanel;

    [Token(Token = "0x4014723")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Button _closeButton;

    [Token(Token = "0x4014724")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private SwitchableParamsButton _switchableParamsButton;

    [Token(Token = "0x4014725")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Button _friendsButton;

    [Token(Token = "0x4014726")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private CustomTextMeshProUGUI _friendsButtonLabel;

    [Token(Token = "0x4014727")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Button _createGroupDialog;

    [Token(Token = "0x4014728")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private GameObject _quoteGameObject;

    [Token(Token = "0x4014729")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private CustomTextMeshProUGUI _quoteLabel;

    [Token(Token = "0x401472A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private RectTransform _messagesContainerParent;

    [Token(Token = "0x401472B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private MessagesContainer _messagesContainerTemplate;

    [Token(Token = "0x401472C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private DialoguesContainer _dialoguesContainer;

    [Token(Token = "0x401472D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private ChatFriendsPanel _chatFriendsPanel;

    [Token(Token = "0x401472E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private ChatCreateDialoguePanel _chatCreateDialoguePanel;

    [Token(Token = "0x401472F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private ValidationInputField _chatInputField;

    [Token(Token = "0x4014730")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private DefaultUIButton _sendButton;

    [Token(Token = "0x4014731")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [SerializeField]
    private ProfileEventsWindow _profileEventsWindow;

    [Token(Token = "0x4014732")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [SerializeField]
    private UiElementBlocker _friendsBlocker;

    [Token(Token = "0x4014733")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [SerializeField]
    private Tab _usersTab;

    [Token(Token = "0x4014734")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [SerializeField]
    private Tab _tradersTab;

    [Token(Token = "0x4014735")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [SerializeField]
    private DialogueInviteMessageView _dialogueInviteMessageView;

    [Token(Token = "0x4014736")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private SocialNetwork _social;

    [Token(Token = "0x4014737")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private ProfileInfo _profileInfo;

    [Token(Token = "0x4014738")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private ItemController _itemController;

    [Token(Token = "0x4014739")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private Action<IEnumerable<DialogueChatMessage>, DateTime?> _onTransferItems;

    [Token(Token = "0x401473A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private Action<string> _onOfferSelected;

    [Token(Token = "0x401473B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private DateTime _lastResponse;

    [Token(Token = "0x401473C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private int _friendsListCount;

    [Token(Token = "0x401473D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18C")]
    private int _requestsCount;

    [Token(Token = "0x401473E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private TabGroup _tabGroup;

    [Token(Token = "0x401473F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private DialoguesContainer.EDialogType _selectedDialogsGroup;

    [Token(Token = "0x4014740")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private readonly Dictionary<UpdatableChatDialogue, MessagesContainer> _instantiatedContainers;

    [Token(Token = "0x17003C8E")]
    private GameObject ChatScreenObject
    {
        [Token(Token = "0x601818B")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        get
        {
            // Reimplemented token=0x0601818B nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._chatScreenObject;
        }
    }

    [Token(Token = "0x17003C8F")]
    private DialogueChatMessage GetPlayerChatMessage
    {
        [Token(Token = "0x601818C")]
        [Address(RVA = "0x1888B80", Offset = "0x1887580", VA = "0x181888B80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601818C token=0x601818C RVA=0x1888B80"); }
    }

    [Token(Token = "0x140004E3")]
    public event Action<DialogStartData> DialogStartEvent
    {
        [Token(Token = "0x6018187")]
        [Address(RVA = "0x1888740", Offset = "0x1887140", VA = "0x181888740")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018187 token=0x6018187 RVA=0x1888740"); }
        [Token(Token = "0x6018188")]
        [Address(RVA = "0x1888860", Offset = "0x1887260", VA = "0x181888860")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018188 token=0x6018188 RVA=0x1888860"); }
    }

    [Token(Token = "0x140004E4")]
    public event Action CloseEvent
    {
        [Token(Token = "0x6018189")]
        [Address(RVA = "0x1888980", Offset = "0x1887380", VA = "0x181888980")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018189 token=0x6018189 RVA=0x1888980"); }
        [Token(Token = "0x601818A")]
        [Address(RVA = "0x1888A80", Offset = "0x1887480", VA = "0x181888A80")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601818A token=0x601818A RVA=0x1888A80"); }
    }

    [Token(Token = "0x601818D")]
    [Address(RVA = "0x1888DF0", Offset = "0x18877F0", VA = "0x181888DF0")]
    private void UpdateDialoguesContainer(DialoguesContainer.EDialogType dialogType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601818D token=0x601818D RVA=0x1888DF0");
    }

    [Token(Token = "0x601818E")]
    [Address(RVA = "0x1888F90", Offset = "0x1887990", VA = "0x181888F90")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601818E token=0x601818E RVA=0x1888F90");
    }

    [Token(Token = "0x601818F")]
    [Address(RVA = "0x1889420", Offset = "0x1887E20", VA = "0x181889420")]
    public void Show(
        SocialNetwork social,
        ProfileInfo profileInfo,
        ItemController itemController,
        Action<IEnumerable<DialogueChatMessage>, DateTime?> onTransferItems,
        Action<string> onOfferSelected
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601818F token=0x601818F RVA=0x1889420");
    }

    [Token(Token = "0x6018190")]
    [Address(RVA = "0x1889C80", Offset = "0x1888680", VA = "0x181889C80")]
    private void CreateTabGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018190 token=0x6018190 RVA=0x1889C80");
    }

    [Token(Token = "0x6018191")]
    [Address(RVA = "0x1889FD0", Offset = "0x18889D0", VA = "0x181889FD0")]
    private void SetSelectedDialogueGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018191 token=0x6018191 RVA=0x1889FD0");
    }

    [Token(Token = "0x6018192")]
    [Address(RVA = "0x188A020", Offset = "0x1888A20", VA = "0x18188A020")]
    private bool FilterDialogue(UpdatableChatDialogue dialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018192 token=0x6018192 RVA=0x188A020");
    }

    [Token(Token = "0x6018193")]
    [Address(RVA = "0x188A0F0", Offset = "0x1888AF0", VA = "0x18188A0F0")]
    private void BanChangedHandler(EBanType banType = EBanType.Friends)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018193 token=0x6018193 RVA=0x188A0F0");
    }

    [Token(Token = "0x6018194")]
    [Address(RVA = "0x188A1C0", Offset = "0x1888BC0", VA = "0x18188A1C0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018194 token=0x6018194 RVA=0x188A1C0");
    }

    [Token(Token = "0x6018195")]
    [Address(RVA = "0x188A450", Offset = "0x1888E50", VA = "0x18188A450")]
    private void TransferAll(UpdatableChatDialogue dialog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018195 token=0x6018195 RVA=0x188A450");
    }

    [Token(Token = "0x6018196")]
    [Address(RVA = "0x188A500", Offset = "0x1888F00", VA = "0x18188A500")]
    private void OnSelectedDialogChanged(UpdatableChatDialogue dialog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018196 token=0x6018196 RVA=0x188A500");
    }

    [Token(Token = "0x6018197")]
    [Address(RVA = "0x188A8E0", Offset = "0x18892E0", VA = "0x18188A8E0")]
    private void DialogueSelected(UpdatableChatDialogue dialogue, DialogueView dialogueView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018197 token=0x6018197 RVA=0x188A8E0");
    }

    [Token(Token = "0x6018198")]
    [Address(RVA = "0x188AF80", Offset = "0x1889980", VA = "0x18188AF80")]
    [AsyncStateMachine(typeof(_003CProcessRewards_003Ed__57))]
    private Task ProcessRewards(DialogueChatMessage[] messages)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018198 token=0x6018198 RVA=0x188AF80");
    }

    [Token(Token = "0x6018199")]
    [Address(RVA = "0x188B1A0", Offset = "0x1889BA0", VA = "0x18188B1A0")]
    [AsyncStateMachine(typeof(_003CTransferAllQuestItems_003Ed__58))]
    private Task TransferAllQuestItems(List<DialogueChatMessage> messagesWithQuestItems, IEnumerable<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018199 token=0x6018199 RVA=0x188B1A0");
    }

    [Token(Token = "0x601819A")]
    [Address(RVA = "0x188B430", Offset = "0x1889E30", VA = "0x18188B430")]
    private void DialogRemoved(UpdatableChatDialogue dialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601819A token=0x601819A RVA=0x188B430");
    }

    [Token(Token = "0x601819B")]
    [Address(RVA = "0x188B610", Offset = "0x188A010", VA = "0x18188B610")]
    public void SetQuotedMessage([CanBeNull] DialogueChatMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601819B token=0x601819B RVA=0x188B610");
    }

    [Token(Token = "0x601819C")]
    [Address(RVA = "0x188B910", Offset = "0x188A310", VA = "0x18188B910")]
    private void RepeatUpdateReadStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601819C token=0x601819C RVA=0x188B910");
    }

    [Token(Token = "0x601819D")]
    [Address(RVA = "0x188BA60", Offset = "0x188A460", VA = "0x18188BA60")]
    private void SendInputFieldMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601819D token=0x601819D RVA=0x188BA60");
    }

    [Token(Token = "0x601819E")]
    [Address(RVA = "0x188BC80", Offset = "0x188A680", VA = "0x18188BC80")]
    private void SelectInputField()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601819E token=0x601819E RVA=0x188BC80");
    }

    [Token(Token = "0x601819F")]
    [Address(RVA = "0x188BCD0", Offset = "0x188A6D0", VA = "0x18188BCD0")]
    private void SetFriendsLabelText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601819F token=0x601819F RVA=0x188BCD0");
    }

    [Token(Token = "0x60181A0")]
    [Address(RVA = "0x164F810", Offset = "0x164E210", VA = "0x18164F810", Slot = "25")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181A0 token=0x60181A0 RVA=0x164F810");
    }

    [Token(Token = "0x60181A1")]
    [Address(RVA = "0x1884C60", Offset = "0x1883660", VA = "0x181884C60")]
    private void SetPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181A1 token=0x60181A1 RVA=0x1884C60");
    }

    [Token(Token = "0x60181A2")]
    [Address(RVA = "0x188BFB0", Offset = "0x188A9B0", VA = "0x18188BFB0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181A2 token=0x60181A2 RVA=0x188BFB0");
    }

    [Token(Token = "0x60181A3")]
    [Address(RVA = "0x188C1E0", Offset = "0x188ABE0", VA = "0x18188C1E0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181A3 token=0x60181A3 RVA=0x188C1E0");
    }

    [Token(Token = "0x60181A4")]
    [Address(RVA = "0x188C3D0", Offset = "0x188ADD0", VA = "0x18188C3D0")]
    public ChatScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181A4 token=0x60181A4 RVA=0x188C3D0");
    }

    [Token(Token = "0x60181A5")]
    [Address(RVA = "0x188C4B0", Offset = "0x188AEB0", VA = "0x18188C4B0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__47_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181A5 token=0x60181A5 RVA=0x188C4B0");
    }

    [Token(Token = "0x60181A6")]
    [Address(RVA = "0x188C5C0", Offset = "0x188AFC0", VA = "0x18188C5C0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__47_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181A6 token=0x60181A6 RVA=0x188C5C0");
    }

    [Token(Token = "0x60181A7")]
    [Address(RVA = "0x188C7F0", Offset = "0x188B1F0", VA = "0x18188C7F0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__48_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181A7 token=0x60181A7 RVA=0x188C7F0");
    }

    [Token(Token = "0x60181A8")]
    [Address(RVA = "0x188C890", Offset = "0x188B290", VA = "0x18188C890")]
    [CompilerGenerated]
    private void _003CCreateTabGroup_003Eb__49_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181A8 token=0x60181A8 RVA=0x188C890");
    }

    [Token(Token = "0x60181A9")]
    [Address(RVA = "0x188C8C0", Offset = "0x188B2C0", VA = "0x18188C8C0")]
    [CompilerGenerated]
    private void _003CTransferAll_003Eb__54_0(DialogueChatMessage[] messages)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181A9 token=0x60181A9 RVA=0x188C8C0");
    }

    [Token(Token = "0x60181AA")]
    [Address(RVA = "0x188C980", Offset = "0x188B380", VA = "0x18188C980")]
    [CompilerGenerated]
    private void _003CDialogueSelected_003Eb__56_1(DialogueChatMessage chatMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181AA token=0x60181AA RVA=0x188C980");
    }

    [Token(Token = "0x60181AB")]
    [Address(RVA = "0x188CAD0", Offset = "0x188B4D0", VA = "0x18188CAD0")]
    [CompilerGenerated]
    private void _003CDialogueSelected_003Eb__56_2(string arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181AB token=0x60181AB RVA=0x188CAD0");
    }

    [Token(Token = "0x60181AC")]
    [Address(RVA = "0x188CB30", Offset = "0x188B530", VA = "0x18188CB30")]
    [CompilerGenerated]
    private void _003CDialogueSelected_003Eb__56_0(DialogInvitationMessageData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181AC token=0x60181AC RVA=0x188CB30");
    }
}

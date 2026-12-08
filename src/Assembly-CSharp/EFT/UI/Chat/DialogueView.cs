// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using ChatShared;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F32")]
public sealed class DialogueView : UIElement, IPointerExitHandler, IEventSystemHandler, IPointerEnterHandler, IPointerClickHandler
{
    [Token(Token = "0x2003F33")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass48_0
    {
        [Token(Token = "0x4014799")]
        [FieldOffset(Offset = "0x10")]
        public GlobalConfiguration.TraderSettings traderSettings;

        [Token(Token = "0x60181E2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass48_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181E2 token=0x60181E2 RVA=0x6C2000");
        }

        [Token(Token = "0x60181E3")]
        [Address(RVA = "0x18B2BE0", Offset = "0x18B15E0", VA = "0x1818B2BE0")]
        internal UpdatableChatMember _003CSetValuesByDialogueType_003Eb__0(string id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181E3 token=0x60181E3 RVA=0x18B2BE0");
        }
    }

    [Token(Token = "0x4014771")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _playerNameLabel;

    [Token(Token = "0x4014772")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _lastMessageLabel;

    [Token(Token = "0x4014773")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextMeshProUGUI _timeStamp;

    [Token(Token = "0x4014774")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _dialogueInvitationObject;

    [Token(Token = "0x4014775")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _newMessagesObject;

    [Token(Token = "0x4014776")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TextMeshProUGUI _newMessagesCount;

    [Token(Token = "0x4014777")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _newAttachmentsMessagesObject;

    [Token(Token = "0x4014778")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TextMeshProUGUI _newAttachmentsMessagesCount;

    [Token(Token = "0x4014779")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private ChatSpecialIcon _specialIcon;

    [Token(Token = "0x401477A")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Toggle _pinButton;

    [Token(Token = "0x401477B")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Image _pinImage;

    [Token(Token = "0x401477C")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Sprite _pinnedSprite;

    [Token(Token = "0x401477D")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Sprite _unpinnedSprite;

    [Token(Token = "0x401477E")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Button _settingsButton;

    [Token(Token = "0x401477F")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Image _backgroundImage;

    [Token(Token = "0x4014780")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Toggle _dialogueToggle;

    [Token(Token = "0x4014781")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private Image _dialogueIcon;

    [Token(Token = "0x4014782")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Sprite _singleDialogueSprite;

    [Token(Token = "0x4014783")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Sprite _groupDialogueSprite;

    [Token(Token = "0x4014784")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private Sprite _systemDialogueSprite;

    [Token(Token = "0x4014785")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Color _defaultImageColor;

    [Token(Token = "0x4014786")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private Color _hoverImageColor;

    [Token(Token = "0x4014787")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    private Color _selectedImageColor;

    [Token(Token = "0x4014788")]
    [FieldOffset(Offset = "0x140")]
    [SerializeField]
    private Color _defaultHeaderColor;

    [Token(Token = "0x4014789")]
    [FieldOffset(Offset = "0x150")]
    [SerializeField]
    private Color _selectedHeaderColor;

    [Token(Token = "0x401478A")]
    [FieldOffset(Offset = "0x160")]
    [SerializeField]
    private Color _defaultTimestampColor;

    [Token(Token = "0x401478B")]
    [FieldOffset(Offset = "0x170")]
    [SerializeField]
    private Color _defaultMessageColor;

    [Token(Token = "0x401478C")]
    [FieldOffset(Offset = "0x180")]
    [SerializeField]
    private Color _selectedMessageColor;

    [Token(Token = "0x401478D")]
    [FieldOffset(Offset = "0x190")]
    private Action<bool, UpdatableChatDialogue> _onPinButtonPressed;

    [Token(Token = "0x401478E")]
    [FieldOffset(Offset = "0x198")]
    private Action<UpdatableChatDialogue> _onTransferAll;

    [Token(Token = "0x401478F")]
    [FieldOffset(Offset = "0x1A0")]
    private Action<UpdatableChatDialogue, Vector2> _onContextMenuClicked;

    [Token(Token = "0x4014790")]
    [FieldOffset(Offset = "0x1A8")]
    private Action<bool, UpdatableChatDialogue, DialogueView> _onDialogueSelected;

    [Token(Token = "0x4014791")]
    [FieldOffset(Offset = "0x1B0")]
    private Action<UpdatableChatDialogue> _onDialogueRemoved;

    [Token(Token = "0x4014792")]
    [FieldOffset(Offset = "0x1B8")]
    private Action<Vector2> _onChannelListClicked;

    [Token(Token = "0x4014793")]
    [FieldOffset(Offset = "0x1C0")]
    private bool _selected;

    [Token(Token = "0x4014794")]
    [FieldOffset(Offset = "0x1C8")]
    private SocialNetwork _social;

    [Token(Token = "0x4014795")]
    [FieldOffset(Offset = "0x1D0")]
    private UpdatableChatDialogue _dialogue;

    [Token(Token = "0x4014796")]
    [FieldOffset(Offset = "0x1D8")]
    private UpdatableChatMember _playerProfileMember;

    [Token(Token = "0x4014797")]
    [FieldOffset(Offset = "0x1E0")]
    private ChatMessageSendBlock _chatMessageSendBlock;

    [Token(Token = "0x4014798")]
    [FieldOffset(Offset = "0x1E8")]
    private TMP_Text _dialogueUsersCountLabel;

    [Token(Token = "0x17003C90")]
    private int NewMessagesCount
    {
        [Token(Token = "0x60181CA")]
        [Address(RVA = "0x18B0160", Offset = "0x18AEB60", VA = "0x1818B0160")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181CA token=0x60181CA RVA=0x18B0160"); }
    }

    [Token(Token = "0x17003C91")]
    private int NewAttachmentsMessagesCount
    {
        [Token(Token = "0x60181CB")]
        [Address(RVA = "0x18B0270", Offset = "0x18AEC70", VA = "0x1818B0270")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181CB token=0x60181CB RVA=0x18B0270"); }
    }

    [Token(Token = "0x60181CC")]
    [Address(RVA = "0x18B0380", Offset = "0x18AED80", VA = "0x1818B0380")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181CC token=0x60181CC RVA=0x18B0380");
    }

    [Token(Token = "0x60181CD")]
    [Address(RVA = "0x18B0430", Offset = "0x18AEE30", VA = "0x1818B0430")]
    public void Show(DialogueData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181CD token=0x60181CD RVA=0x18B0430");
    }

    [Token(Token = "0x60181CE")]
    [Address(RVA = "0x18B1120", Offset = "0x18AFB20", VA = "0x1818B1120")]
    private void SetUsersCountLabel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181CE token=0x60181CE RVA=0x18B1120");
    }

    [Token(Token = "0x60181CF")]
    [Address(RVA = "0x18B11E0", Offset = "0x18AFBE0", VA = "0x1818B11E0")]
    private void SetSelectedStatus(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181CF token=0x60181CF RVA=0x18B11E0");
    }

    [Token(Token = "0x60181D0")]
    [Address(RVA = "0x18B1350", Offset = "0x18AFD50", VA = "0x1818B1350")]
    private void SetValuesByDialogueType()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181D0 token=0x60181D0 RVA=0x18B1350");
    }

    [Token(Token = "0x60181D1")]
    [Address(RVA = "0x18B1A30", Offset = "0x18B0430", VA = "0x1818B1A30")]
    private void SetToggle(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181D1 token=0x60181D1 RVA=0x18B1A30");
    }

    [Token(Token = "0x60181D2")]
    [Address(RVA = "0x18B1A60", Offset = "0x18B0460", VA = "0x1818B1A60")]
    private void CloseSendBlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181D2 token=0x60181D2 RVA=0x18B1A60");
    }

    [Token(Token = "0x60181D3")]
    [Address(RVA = "0x18B1BC0", Offset = "0x18B05C0", VA = "0x1818B1BC0")]
    private void OnCultureUpdatedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181D3 token=0x60181D3 RVA=0x18B1BC0");
    }

    [Token(Token = "0x60181D4")]
    [Address(RVA = "0x18B1BF0", Offset = "0x18B05F0", VA = "0x1818B1BF0")]
    private void SetSendMessageBlockPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181D4 token=0x60181D4 RVA=0x18B1BF0");
    }

    [Token(Token = "0x60181D5")]
    [Address(RVA = "0x18B1CF0", Offset = "0x18B06F0", VA = "0x1818B1CF0")]
    private void UpdateLastMessage(DialogueChatMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181D5 token=0x60181D5 RVA=0x18B1CF0");
    }

    [Token(Token = "0x60181D6")]
    [Address(RVA = "0x18B1D60", Offset = "0x18B0760", VA = "0x1818B1D60")]
    private void SetLastMessage(DialogueChatMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181D6 token=0x60181D6 RVA=0x18B1D60");
    }

    [Token(Token = "0x60181D7")]
    [Address(RVA = "0x18B21F0", Offset = "0x18B0BF0", VA = "0x1818B21F0")]
    private void SelectView(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181D7 token=0x60181D7 RVA=0x18B21F0");
    }

    [Token(Token = "0x60181D8")]
    [Address(RVA = "0x18B2580", Offset = "0x18B0F80", VA = "0x1818B2580")]
    private void OnDialogueRemoved()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181D8 token=0x60181D8 RVA=0x18B2580");
    }

    [Token(Token = "0x60181D9")]
    [Address(RVA = "0x18B2700", Offset = "0x18B1100", VA = "0x1818B2700")]
    private void SetPinState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181D9 token=0x60181D9 RVA=0x18B2700");
    }

    [Token(Token = "0x60181DA")]
    [Address(RVA = "0x18B2770", Offset = "0x18B1170", VA = "0x1818B2770", Slot = "20")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181DA token=0x60181DA RVA=0x18B2770");
    }

    [Token(Token = "0x60181DB")]
    [Address(RVA = "0x18B27C0", Offset = "0x18B11C0", VA = "0x1818B27C0", Slot = "19")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181DB token=0x60181DB RVA=0x18B27C0");
    }

    [Token(Token = "0x60181DC")]
    [Address(RVA = "0x18B2810", Offset = "0x18B1210", VA = "0x1818B2810", Slot = "21")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181DC token=0x60181DC RVA=0x18B2810");
    }

    [Token(Token = "0x60181DD")]
    [Address(RVA = "0x18B2870", Offset = "0x18B1270", VA = "0x1818B2870")]
    private void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181DD token=0x60181DD RVA=0x18B2870");
    }

    [Token(Token = "0x60181DE")]
    [Address(RVA = "0x18B2A60", Offset = "0x18B1460", VA = "0x1818B2A60", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181DE token=0x60181DE RVA=0x18B2A60");
    }

    [Token(Token = "0x60181DF")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public DialogueView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181DF token=0x60181DF RVA=0xBD6320");
    }

    [Token(Token = "0x60181E0")]
    [Address(RVA = "0x18B2AB0", Offset = "0x18B14B0", VA = "0x1818B2AB0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__44_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181E0 token=0x60181E0 RVA=0x18B2AB0");
    }

    [Token(Token = "0x60181E1")]
    [Address(RVA = "0x18B2BB0", Offset = "0x18B15B0", VA = "0x1818B2BB0")]
    [CompilerGenerated]
    private void _003CSetSendMessageBlockPanel_003Eb__52_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181E1 token=0x60181E1 RVA=0x18B2BB0");
    }
}

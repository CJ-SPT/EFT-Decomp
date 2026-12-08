// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using ChatShared;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F4F")]
public class MessageView : UIElement, IPointerClickHandler, IEventSystemHandler
{
    [Token(Token = "0x4014834")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _senderName;

    [Token(Token = "0x4014835")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private ClickableUIText _senderMessage;

    [Token(Token = "0x4014836")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextMeshProUGUI _timestampLabel;

    [Token(Token = "0x4014837")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _quoteGameObject;

    [Token(Token = "0x4014838")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TextMeshProUGUI _quotedName;

    [Token(Token = "0x4014839")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TextMeshProUGUI _quotedMessage;

    [Token(Token = "0x401483A")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private ChatSpecialIcon _specialIcon;

    [Token(Token = "0x401483B")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _senderNameBlock;

    [Token(Token = "0x401483C")]
    [FieldOffset(Offset = "0xB0")]
    protected DialogueChatMessage DialogueChatMessage;

    [Token(Token = "0x401483D")]
    [FieldOffset(Offset = "0xB8")]
    private UpdatableChatMember _chatMember;

    [Token(Token = "0x401483E")]
    [FieldOffset(Offset = "0xC0")]
    private EMessageType _dialogueType;

    [Token(Token = "0x401483F")]
    [FieldOffset(Offset = "0xC8")]
    private Action<DialogueChatMessage, Vector2> _onMessageClicked;

    [Token(Token = "0x4014840")]
    [FieldOffset(Offset = "0xD0")]
    private Action<DialogueChatMessage> _onMessageDoubleClicked;

    [Token(Token = "0x4014841")]
    [FieldOffset(Offset = "0xD8")]
    private Action<string> _onOfferSelected;

    [Token(Token = "0x4014842")]
    private const float DoubleClickDelay = 0.3f;

    [Token(Token = "0x4014843")]
    [FieldOffset(Offset = "0xE0")]
    private float _doubleClickTimer;

    [Token(Token = "0x4014844")]
    [FieldOffset(Offset = "0xE4")]
    private bool _mouseClicked;

    [Token(Token = "0x4014845")]
    [FieldOffset(Offset = "0xE5")]
    private bool _showSenderName;

    [Token(Token = "0x4014846")]
    [FieldOffset(Offset = "0x0")]
    private static readonly EMessageType[] TraderMessageTypes;

    [Token(Token = "0x6018251")]
    [Address(RVA = "0x18BAF70", Offset = "0x18B9970", VA = "0x1818BAF70")]
    public void Show(
        DialogueChatMessage chatMessage,
        UpdatableChatMember chatMember,
        EMessageType dialogueType,
        [CanBeNull] MessageQuote quote,
        Action<DialogueChatMessage, Vector2> onMessageClicked,
        Action<DialogueChatMessage> onMessageDoubleClicked,
        Action<string> onOfferSelected
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018251 token=0x6018251 RVA=0x18BAF70");
    }

    [Token(Token = "0x6018252")]
    [Address(RVA = "0x18BB5C0", Offset = "0x18B9FC0", VA = "0x1818BB5C0")]
    protected void SetSenderName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018252 token=0x6018252 RVA=0x18BB5C0");
    }

    [Token(Token = "0x6018253")]
    [Address(RVA = "0x18BB8E0", Offset = "0x18BA2E0", VA = "0x1818BB8E0")]
    protected void SetSenderMessage(DialogueChatMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018253 token=0x6018253 RVA=0x18BB8E0");
    }

    [Token(Token = "0x6018254")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    public virtual void UpdateMessageStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018254 token=0x6018254 RVA=0x6C2000");
    }

    [Token(Token = "0x6018255")]
    [Address(RVA = "0x18BBA60", Offset = "0x18BA460", VA = "0x1818BBA60")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018255 token=0x6018255 RVA=0x18BBA60");
    }

    [Token(Token = "0x6018256")]
    [Address(RVA = "0x18BBB00", Offset = "0x18BA500", VA = "0x1818BBB00", Slot = "19")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018256 token=0x6018256 RVA=0x18BBB00");
    }

    [Token(Token = "0x6018257")]
    [Address(RVA = "0x18BBBE0", Offset = "0x18BA5E0", VA = "0x1818BBBE0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018257 token=0x6018257 RVA=0x18BBBE0");
    }

    [Token(Token = "0x6018258")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public MessageView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018258 token=0x6018258 RVA=0xBD6320");
    }

    [Token(Token = "0x6018259")]
    [Address(RVA = "0x18BBC80", Offset = "0x18BA680", VA = "0x1818BBC80")]
    static MessageView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018259 token=0x6018259 RVA=0x18BBC80");
    }
}

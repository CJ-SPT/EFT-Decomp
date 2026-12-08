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
using UnityEngine.UI;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F1B")]
public sealed class AttachmentMessageView : MessageView
{
    [Token(Token = "0x40146C0")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private DefaultUIButton _transferButtonSpawner;

    [Token(Token = "0x40146C1")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private LocalizedText _receivedLabel;

    [Token(Token = "0x40146C2")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private LocalizedText _outOfTimeLabel;

    [Token(Token = "0x40146C3")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private TextMeshProUGUI _timeToGetLabel;

    [Token(Token = "0x40146C4")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private Image _messageIcon;

    [Token(Token = "0x40146C5")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Sprite _insuranceIcon;

    [Token(Token = "0x40146C6")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private Sprite _questIcon;

    [Token(Token = "0x40146C7")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private Sprite _systemIcon;

    [Token(Token = "0x40146C8")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private Sprite _deliveryIcon;

    [Token(Token = "0x40146C9")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    private TextMeshProUGUI _messageDescriptionLabel;

    [Token(Token = "0x40146CA")]
    [FieldOffset(Offset = "0x138")]
    [SerializeField]
    private Color _insuranceTextColor;

    [Token(Token = "0x40146CB")]
    [FieldOffset(Offset = "0x148")]
    [SerializeField]
    private Color _questTextColor;

    [Token(Token = "0x40146CC")]
    [FieldOffset(Offset = "0x158")]
    [SerializeField]
    private Color _systemTextColor;

    [Token(Token = "0x40146CD")]
    [FieldOffset(Offset = "0x168")]
    [SerializeField]
    private Image _messageBackground;

    [Token(Token = "0x40146CE")]
    [FieldOffset(Offset = "0x170")]
    [SerializeField]
    private GameObject _insuranceLimiter;

    [Token(Token = "0x40146CF")]
    [FieldOffset(Offset = "0x178")]
    [SerializeField]
    private GameObject _messageAttachmentsObject;

    [Token(Token = "0x40146D0")]
    [FieldOffset(Offset = "0x180")]
    [SerializeField]
    private Color _insuranceColor;

    [Token(Token = "0x40146D1")]
    [FieldOffset(Offset = "0x190")]
    [SerializeField]
    private Color _questColor;

    [Token(Token = "0x40146D2")]
    [FieldOffset(Offset = "0x1A0")]
    [SerializeField]
    private Color _systemColor;

    [Token(Token = "0x40146D3")]
    [FieldOffset(Offset = "0x1B0")]
    [SerializeField]
    private Color _deliveryColor;

    [Token(Token = "0x40146D4")]
    [FieldOffset(Offset = "0x1C0")]
    private Action _onTransferAll;

    [Token(Token = "0x40146D5")]
    [FieldOffset(Offset = "0x1C8")]
    private Action<DialogueChatMessage> _onItemsTransfer;

    [Token(Token = "0x40146D6")]
    [FieldOffset(Offset = "0x1D0")]
    private DateTime _lastUpdate;

    [Token(Token = "0x40146D7")]
    [FieldOffset(Offset = "0x1D8")]
    private TimeSpan _maxStorageTime;

    [Token(Token = "0x40146D8")]
    [FieldOffset(Offset = "0x1E0")]
    private long _messageStorageTime;

    [Token(Token = "0x17003C8B")]
    private DateTime PackageExpirationTime
    {
        [Token(Token = "0x601813C")]
        [Address(RVA = "0x1883100", Offset = "0x1881B00", VA = "0x181883100")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601813C token=0x601813C RVA=0x1883100"); }
    }

    [Token(Token = "0x17003C8C")]
    private bool AvailableForObtain
    {
        [Token(Token = "0x601813D")]
        [Address(RVA = "0x18831B0", Offset = "0x1881BB0", VA = "0x1818831B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601813D token=0x601813D RVA=0x18831B0"); }
    }

    [Token(Token = "0x17003C8D")]
    private bool AnyAttachments
    {
        [Token(Token = "0x601813E")]
        [Address(RVA = "0x1883250", Offset = "0x1881C50", VA = "0x181883250")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601813E token=0x601813E RVA=0x1883250"); }
    }

    [Token(Token = "0x601813F")]
    [Address(RVA = "0x1883280", Offset = "0x1881C80", VA = "0x181883280")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601813F token=0x601813F RVA=0x1883280");
    }

    [Token(Token = "0x6018140")]
    [Address(RVA = "0x1883330", Offset = "0x1881D30", VA = "0x181883330")]
    public void Show(
        DialogueChatMessage chatMessage,
        UpdatableChatMember member,
        EMessageType dialogueType,
        [CanBeNull] MessageQuote quote,
        Action<DialogueChatMessage, Vector2> onMessageClicked,
        Action<DialogueChatMessage> onMessageDoubleClicked,
        Action<DialogueChatMessage> onItemsTransfer,
        Action<string> onOfferSelected
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018140 token=0x6018140 RVA=0x1883330");
    }

    [Token(Token = "0x6018141")]
    [Address(RVA = "0x1883710", Offset = "0x1882110", VA = "0x181883710")]
    private void SetMessageFormalization(EMessageType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018141 token=0x6018141 RVA=0x1883710");
    }

    [Token(Token = "0x6018142")]
    [Address(RVA = "0x1883A40", Offset = "0x1882440", VA = "0x181883A40")]
    private void SetMessageDescriptionLabel(EMessageType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018142 token=0x6018142 RVA=0x1883A40");
    }

    [Token(Token = "0x6018143")]
    [Address(RVA = "0x1883CC0", Offset = "0x18826C0", VA = "0x181883CC0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018143 token=0x6018143 RVA=0x1883CC0");
    }

    [Token(Token = "0x6018144")]
    [Address(RVA = "0x1884330", Offset = "0x1882D30", VA = "0x181884330")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018144 token=0x6018144 RVA=0x1884330");
    }

    [Token(Token = "0x6018145")]
    [Address(RVA = "0x1884350", Offset = "0x1882D50", VA = "0x181884350")]
    private void SetButtonsStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018145 token=0x6018145 RVA=0x1884350");
    }

    [Token(Token = "0x6018146")]
    [Address(RVA = "0x18844E0", Offset = "0x1882EE0", VA = "0x1818844E0")]
    private void OnCultureUpdatedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018146 token=0x6018146 RVA=0x18844E0");
    }

    [Token(Token = "0x6018147")]
    [Address(RVA = "0x1884530", Offset = "0x1882F30", VA = "0x181884530", Slot = "20")]
    public override void UpdateMessageStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018147 token=0x6018147 RVA=0x1884530");
    }

    [Token(Token = "0x6018148")]
    [Address(RVA = "0x1884610", Offset = "0x1883010", VA = "0x181884610")]
    public AttachmentMessageView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018148 token=0x6018148 RVA=0x1884610");
    }

    [Token(Token = "0x6018149")]
    [Address(RVA = "0x1884660", Offset = "0x1883060", VA = "0x181884660")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__31_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018149 token=0x6018149 RVA=0x1884660");
    }
}

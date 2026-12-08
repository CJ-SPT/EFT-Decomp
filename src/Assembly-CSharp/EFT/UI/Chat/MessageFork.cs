// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F4E")]
public class MessageFork : UIElement
{
    [Token(Token = "0x401482E")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private MessageView _yourChatMessage;

    [Token(Token = "0x401482F")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private MessageView _opponentChatMessage;

    [Token(Token = "0x4014830")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private MessageView _systemMessage;

    [Token(Token = "0x4014831")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private AttachmentMessageView _attachmentMessage;

    [Token(Token = "0x4014832")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _dateLabel;

    [Token(Token = "0x4014833")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TMP_Text _dateText;

    [Token(Token = "0x601824E")]
    [Address(RVA = "0x18BAA50", Offset = "0x18B9450", VA = "0x1818BAA50")]
    public void Show(MessageData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601824E token=0x601824E RVA=0x18BAA50");
    }

    [Token(Token = "0x601824F")]
    [Address(RVA = "0x18BAEB0", Offset = "0x18B98B0", VA = "0x1818BAEB0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601824F token=0x601824F RVA=0x18BAEB0");
    }

    [Token(Token = "0x6018250")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public MessageFork()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018250 token=0x6018250 RVA=0xBD6320");
    }
}

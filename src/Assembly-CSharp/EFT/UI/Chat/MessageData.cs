// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using ChatShared;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F50")]
public class MessageData
{
    [Token(Token = "0x4014847")]
    [FieldOffset(Offset = "0x10")]
    public DateTime LocalDateTime;

    [Token(Token = "0x4014848")]
    [FieldOffset(Offset = "0x18")]
    public DialogueChatMessage Message;

    [Token(Token = "0x4014849")]
    [FieldOffset(Offset = "0x20")]
    public SocialNetwork SocialNetwork;

    [Token(Token = "0x401484A")]
    [FieldOffset(Offset = "0x28")]
    public EMessageType DialogueType;

    [Token(Token = "0x401484B")]
    [FieldOffset(Offset = "0x2C")]
    public EMessageViewType MessageType;

    [Token(Token = "0x401484C")]
    [FieldOffset(Offset = "0x30")]
    public UpdatableChatMember Member;

    [Token(Token = "0x401484D")]
    [FieldOffset(Offset = "0x38")]
    [CanBeNull]
    public MessageQuote Quote;

    [Token(Token = "0x401484E")]
    [FieldOffset(Offset = "0x40")]
    public Action<DialogueChatMessage> ItemsTransfer;

    [Token(Token = "0x401484F")]
    [FieldOffset(Offset = "0x48")]
    public Action<DialogueChatMessage, Vector2> ContextMenuClicked;

    [Token(Token = "0x4014850")]
    [FieldOffset(Offset = "0x50")]
    public Action<DialogueChatMessage> MessageDoubleClicked;

    [Token(Token = "0x4014851")]
    [FieldOffset(Offset = "0x58")]
    public Action<string> OfferSelected;

    [Token(Token = "0x4014852")]
    [FieldOffset(Offset = "0x60")]
    public bool ShowDateLabel;

    [Token(Token = "0x601825A")]
    [Address(RVA = "0x18BBD70", Offset = "0x18BA770", VA = "0x1818BBD70")]
    public static int Comparer(MessageData data1, MessageData data2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601825A token=0x601825A RVA=0x18BBD70");
    }

    [Token(Token = "0x601825B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MessageData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601825B token=0x601825B RVA=0x6C2000");
    }
}

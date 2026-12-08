// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using ChatShared;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F34")]
public sealed class DialogueData
{
    [Token(Token = "0x401479A")]
    [FieldOffset(Offset = "0x10")]
    public DateTime LocalDateTime;

    [Token(Token = "0x401479B")]
    [FieldOffset(Offset = "0x18")]
    public bool Pinned;

    [Token(Token = "0x401479C")]
    [FieldOffset(Offset = "0x20")]
    public TMP_Text UsersCountLabel;

    [Token(Token = "0x401479D")]
    [FieldOffset(Offset = "0x28")]
    public ChatMessageSendBlock ChatMessageSendBlock;

    [Token(Token = "0x401479E")]
    [FieldOffset(Offset = "0x30")]
    public Action<bool, UpdatableChatDialogue, DialogueView> OnDialogueSelected;

    [Token(Token = "0x401479F")]
    [FieldOffset(Offset = "0x38")]
    public Action<UpdatableChatDialogue> OnDialogueRemoved;

    [Token(Token = "0x40147A0")]
    [FieldOffset(Offset = "0x40")]
    public SocialNetwork SocialNetwork;

    [Token(Token = "0x40147A1")]
    [FieldOffset(Offset = "0x48")]
    public UpdatableChatDialogue Dialogue;

    [Token(Token = "0x40147A2")]
    [FieldOffset(Offset = "0x50")]
    public Action<bool, UpdatableChatDialogue> OnPinned;

    [Token(Token = "0x40147A3")]
    [FieldOffset(Offset = "0x58")]
    public Action<UpdatableChatDialogue> OnTransferAll;

    [Token(Token = "0x40147A4")]
    [FieldOffset(Offset = "0x60")]
    public Action<UpdatableChatDialogue, Vector2> OnContextMenuCalled;

    [Token(Token = "0x40147A5")]
    [FieldOffset(Offset = "0x68")]
    public Action<Vector2> OnChannelListCalled;

    [Token(Token = "0x60181E4")]
    [Address(RVA = "0x18B2C60", Offset = "0x18B1660", VA = "0x1818B2C60")]
    public static int Comparer(DialogueData data1, DialogueData data2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181E4 token=0x60181E4 RVA=0x18B2C60");
    }

    [Token(Token = "0x60181E5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DialogueData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181E5 token=0x60181E5 RVA=0x6C2000");
    }
}

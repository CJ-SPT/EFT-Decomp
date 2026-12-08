// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ChatShared;
using Diz.Binding;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F2A")]
public sealed class ChatMessageSendBlock : UIElement
{
    [Token(Token = "0x4014713")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private DefaultUIButton _receiveAllButton;

    [Token(Token = "0x4014714")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _backgroundImage;

    [Token(Token = "0x4014715")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _enterMessagePanel;

    [Token(Token = "0x4014716")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _messageSendBlockPanel;

    [Token(Token = "0x4014717")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private CustomTextMeshProUGUI _messageBlockLabel;

    [Token(Token = "0x4014718")]
    [FieldOffset(Offset = "0x98")]
    private UpdatableChatDialogue _dialogue;

    [Token(Token = "0x4014719")]
    [FieldOffset(Offset = "0xA0")]
    private Action _onTransferAll;

    [Token(Token = "0x401471A")]
    [FieldOffset(Offset = "0xA8")]
    private float _nextCheckTime;

    [Token(Token = "0x401471B")]
    [FieldOffset(Offset = "0xB0")]
    private UpdatableBindableList<UpdatableChatMember> _friendsList;

    [Token(Token = "0x601817B")]
    [Address(RVA = "0x1887620", Offset = "0x1886020", VA = "0x181887620")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601817B token=0x601817B RVA=0x1887620");
    }

    [Token(Token = "0x601817C")]
    [Address(RVA = "0x18876F0", Offset = "0x18860F0", VA = "0x1818876F0")]
    public void Show(
        UpdatableBindableList<UpdatableChatMember> friendsList,
        BindableEvent<KeyValuePair<UpdatableChatDialogue, DialogueChatMessage>> onLastMessageUpdatedGlobal,
        UpdatableChatDialogue selectedDialogue,
        UpdatableChatDialogue dialogue,
        Action onTransferAll
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601817C token=0x601817C RVA=0x18876F0");
    }

    [Token(Token = "0x601817D")]
    [Address(RVA = "0x1887C30", Offset = "0x1886630", VA = "0x181887C30")]
    public void CloseMessageSendBlock(UpdatableChatDialogue dialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601817D token=0x601817D RVA=0x1887C30");
    }

    [Token(Token = "0x601817E")]
    [Address(RVA = "0x1887CB0", Offset = "0x18866B0", VA = "0x181887CB0")]
    private void EnableBlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601817E token=0x601817E RVA=0x1887CB0");
    }

    [Token(Token = "0x601817F")]
    [Address(RVA = "0x1887CF0", Offset = "0x18866F0", VA = "0x181887CF0")]
    private void DisableBlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601817F token=0x601817F RVA=0x1887CF0");
    }

    [Token(Token = "0x6018180")]
    [Address(RVA = "0x1887D30", Offset = "0x1886730", VA = "0x181887D30")]
    private void UpdateRewards()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018180 token=0x6018180 RVA=0x1887D30");
    }

    [Token(Token = "0x6018181")]
    [Address(RVA = "0x1887FD0", Offset = "0x18869D0", VA = "0x181887FD0")]
    private void UpdateInputField()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018181 token=0x6018181 RVA=0x1887FD0");
    }

    [Token(Token = "0x6018182")]
    [Address(RVA = "0x18881D0", Offset = "0x1886BD0", VA = "0x1818881D0")]
    private void LastMessageUpdatedHandler(KeyValuePair<UpdatableChatDialogue, DialogueChatMessage> dialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018182 token=0x6018182 RVA=0x18881D0");
    }

    [Token(Token = "0x6018183")]
    [Address(RVA = "0x18883D0", Offset = "0x1886DD0", VA = "0x1818883D0")]
    private void CalculateEndStorageTime([CanBeNull] DialogueChatMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018183 token=0x6018183 RVA=0x18883D0");
    }

    [Token(Token = "0x6018184")]
    [Address(RVA = "0x1888570", Offset = "0x1886F70", VA = "0x181888570")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018184 token=0x6018184 RVA=0x1888570");
    }

    [Token(Token = "0x6018185")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ChatMessageSendBlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018185 token=0x6018185 RVA=0xBD6320");
    }

    [Token(Token = "0x6018186")]
    [Address(RVA = "0x1888720", Offset = "0x1887120", VA = "0x181888720")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__9_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018186 token=0x6018186 RVA=0x1888720");
    }
}

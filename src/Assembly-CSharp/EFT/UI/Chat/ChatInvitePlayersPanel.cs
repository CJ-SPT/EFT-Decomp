// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ChatShared;
using Comfort.Common;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F21")]
public sealed class ChatInvitePlayersPanel : UIElement, IPointerClickHandler, IEventSystemHandler
{
    [Serializable]
    [Token(Token = "0x2003F22")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40146F2")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40146F3")]
        [FieldOffset(Offset = "0x8")]
        public static Callback _003C_003E9__8_1;

        [Token(Token = "0x6018161")]
        [Address(RVA = "0x1885E30", Offset = "0x1884830", VA = "0x181885E30")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018161 token=0x6018161 RVA=0x1885E30");
        }

        [Token(Token = "0x6018162")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018162 token=0x6018162 RVA=0x6C2000");
        }

        [Token(Token = "0x6018163")]
        [Address(RVA = "0x1885ED0", Offset = "0x18848D0", VA = "0x181885ED0")]
        internal void _003CAwake_003Eb__8_1(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018163 token=0x6018163 RVA=0x1885ED0");
        }
    }

    [Token(Token = "0x2003F23")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x40146F4")]
        [FieldOffset(Offset = "0x10")]
        public SocialNetwork social;

        [Token(Token = "0x40146F5")]
        [FieldOffset(Offset = "0x18")]
        public UpdatableChatDialogue selectedDialogue;

        [Token(Token = "0x40146F6")]
        [FieldOffset(Offset = "0x20")]
        public ChatInvitePlayersPanel _003C_003E4__this;

        [Token(Token = "0x6018164")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018164 token=0x6018164 RVA=0x6C2000");
        }

        [Token(Token = "0x6018165")]
        [Address(RVA = "0x1885F30", Offset = "0x1884930", VA = "0x181885F30")]
        internal void _003CShow_003Eb__0(UpdatableChatMember member, ChatMember view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018165 token=0x6018165 RVA=0x1885F30");
        }
    }

    [Token(Token = "0x2003F24")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_1
    {
        [Token(Token = "0x40146F7")]
        [FieldOffset(Offset = "0x10")]
        public UpdatableChatMember member;

        [Token(Token = "0x40146F8")]
        [FieldOffset(Offset = "0x18")]
        public ChatMember view;

        [Token(Token = "0x40146F9")]
        [FieldOffset(Offset = "0x20")]
        public _003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6018166")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018166 token=0x6018166 RVA=0x6C2000");
        }

        [Token(Token = "0x6018167")]
        [Address(RVA = "0x1886160", Offset = "0x1884B60", VA = "0x181886160")]
        internal void _003CShow_003Eb__1(Vector2 pos)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018167 token=0x6018167 RVA=0x1886160");
        }
    }

    [Token(Token = "0x40146EA")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _captionPanel;

    [Token(Token = "0x40146EB")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Button _closeButton;

    [Token(Token = "0x40146EC")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private DefaultUIButton _inviteButtonSpawner;

    [Token(Token = "0x40146ED")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private ChatMember _chatMemberTemplate;

    [Token(Token = "0x40146EE")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private RectTransform _membersPlaceholder;

    [Token(Token = "0x40146EF")]
    [FieldOffset(Offset = "0x98")]
    private readonly List<UpdatableChatMember> _chosenMembers;

    [Token(Token = "0x40146F0")]
    [FieldOffset(Offset = "0xA0")]
    private SocialNetwork _social;

    [Token(Token = "0x40146F1")]
    [FieldOffset(Offset = "0xA8")]
    private UpdatableChatDialogue _selectedDialogue;

    [Token(Token = "0x601815B")]
    [Address(RVA = "0x18856B0", Offset = "0x18840B0", VA = "0x1818856B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601815B token=0x601815B RVA=0x18856B0");
    }

    [Token(Token = "0x601815C")]
    [Address(RVA = "0x1885800", Offset = "0x1884200", VA = "0x181885800")]
    public void Show(SocialNetwork social, UpdatableChatDialogue selectedDialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601815C token=0x601815C RVA=0x1885800");
    }

    [Token(Token = "0x601815D")]
    [Address(RVA = "0x1884C50", Offset = "0x1883650", VA = "0x181884C50", Slot = "19")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601815D token=0x601815D RVA=0x1884C50");
    }

    [Token(Token = "0x601815E")]
    [Address(RVA = "0x1884C60", Offset = "0x1883660", VA = "0x181884C60")]
    private void SetPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601815E token=0x601815E RVA=0x1884C60");
    }

    [Token(Token = "0x601815F")]
    [Address(RVA = "0x1885B80", Offset = "0x1884580", VA = "0x181885B80")]
    public ChatInvitePlayersPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601815F token=0x601815F RVA=0x1885B80");
    }

    [Token(Token = "0x6018160")]
    [Address(RVA = "0x1885C50", Offset = "0x1884650", VA = "0x181885C50")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__8_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018160 token=0x6018160 RVA=0x1885C50");
    }
}

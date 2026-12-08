// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ChatShared;
using Diz.Binding;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F26")]
public sealed class ChatMembersPanel : UIElement
{
    [Token(Token = "0x2003F27")]
    private sealed class ChatMemberComparer : IComparer<UpdatableChatMember>
    {
        [Token(Token = "0x401470E")]
        [FieldOffset(Offset = "0x0")]
        public static readonly ChatMemberComparer Instance;

        [Token(Token = "0x6018174")]
        [Address(RVA = "0x1887200", Offset = "0x1885C00", VA = "0x181887200", Slot = "4")]
        public int Compare(UpdatableChatMember x, UpdatableChatMember y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018174 token=0x6018174 RVA=0x1887200");
        }

        [Token(Token = "0x6018175")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ChatMemberComparer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018175 token=0x6018175 RVA=0x6C2000");
        }

        [Token(Token = "0x6018176")]
        [Address(RVA = "0x18872D0", Offset = "0x1885CD0", VA = "0x1818872D0")]
        static ChatMemberComparer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018176 token=0x6018176 RVA=0x18872D0");
        }
    }

    [Token(Token = "0x2003F28")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x401470F")]
        [FieldOffset(Offset = "0x10")]
        public SocialNetwork social;

        [Token(Token = "0x4014710")]
        [FieldOffset(Offset = "0x18")]
        public ChatMembersPanel _003C_003E4__this;

        [Token(Token = "0x6018177")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018177 token=0x6018177 RVA=0x6C2000");
        }

        [Token(Token = "0x6018178")]
        [Address(RVA = "0x1887370", Offset = "0x1885D70", VA = "0x181887370")]
        internal void _003CShow_003Eb__0(UpdatableChatMember member, ChatMember view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018178 token=0x6018178 RVA=0x1887370");
        }
    }

    [Token(Token = "0x2003F29")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_1
    {
        [Token(Token = "0x4014711")]
        [FieldOffset(Offset = "0x10")]
        public UpdatableChatMember member;

        [Token(Token = "0x4014712")]
        [FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6018179")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018179 token=0x6018179 RVA=0x6C2000");
        }

        [Token(Token = "0x601817A")]
        [Address(RVA = "0x1887510", Offset = "0x1885F10", VA = "0x181887510")]
        internal void _003CShow_003Eb__1(Vector2 pos)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601817A token=0x601817A RVA=0x1887510");
        }
    }

    [Token(Token = "0x4014708")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private SimpleContextMenu _contextMenu;

    [Token(Token = "0x4014709")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private BanTimeWindow _banTimeWindow;

    [Token(Token = "0x401470A")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private ChatMember _chatMemberTemplate;

    [Token(Token = "0x401470B")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private RectTransform _membersPlaceholder;

    [Token(Token = "0x401470C")]
    [FieldOffset(Offset = "0x90")]
    private SocialNetwork _social;

    [Token(Token = "0x401470D")]
    [FieldOffset(Offset = "0x98")]
    private UpdatableBindableList<UpdatableChatMember> _chatMembers;

    [Token(Token = "0x6018171")]
    [Address(RVA = "0x1886D30", Offset = "0x1885730", VA = "0x181886D30")]
    public void Show(SocialNetwork social, UpdatableBindableList<UpdatableChatMember> chatMembers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018171 token=0x6018171 RVA=0x1886D30");
    }

    [Token(Token = "0x6018172")]
    [Address(RVA = "0x1887060", Offset = "0x1885A60", VA = "0x181887060", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018172 token=0x6018172 RVA=0x1887060");
    }

    [Token(Token = "0x6018173")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ChatMembersPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018173 token=0x6018173 RVA=0xBD6320");
    }
}

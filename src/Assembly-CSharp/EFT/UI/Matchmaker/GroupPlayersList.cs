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

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E46")]
public sealed class GroupPlayersList : UIElement
{
    [Token(Token = "0x2003E47")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x40141C0")]
        [FieldOffset(Offset = "0x10")]
        public IList<UpdatableChatMember> friends;

        [Token(Token = "0x40141C1")]
        [FieldOffset(Offset = "0x18")]
        public string profileAid;

        [Token(Token = "0x40141C2")]
        [FieldOffset(Offset = "0x20")]
        public BindableState<MatchmakerUpdatableGroup> group;

        [Token(Token = "0x40141C3")]
        [FieldOffset(Offset = "0x28")]
        public GroupPlayersList _003C_003E4__this;

        [Token(Token = "0x6017AC0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AC0 token=0x6017AC0 RVA=0x6C2000");
        }

        [Token(Token = "0x6017AC1")]
        [Address(RVA = "0x17F5960", Offset = "0x17F4360", VA = "0x1817F5960")]
        internal void _003CShow_003Eb__0(RaidPlayer player, AbstractGroupPlayerPanel playerPanel)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AC1 token=0x6017AC1 RVA=0x17F5960");
        }
    }

    [Token(Token = "0x2003E48")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_1
    {
        [Token(Token = "0x40141C4")]
        [FieldOffset(Offset = "0x10")]
        public RaidPlayer player;

        [Token(Token = "0x40141C5")]
        [FieldOffset(Offset = "0x18")]
        public AbstractGroupPlayerPanel playerPanel;

        [Token(Token = "0x40141C6")]
        [FieldOffset(Offset = "0x20")]
        public _003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6017AC2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AC2 token=0x6017AC2 RVA=0x6C2000");
        }

        [Token(Token = "0x6017AC3")]
        [Address(RVA = "0x926EB0", Offset = "0x9258B0", VA = "0x180926EB0")]
        internal bool _003CShow_003Eb__1(UpdatableChatMember foundFriend)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AC3 token=0x6017AC3 RVA=0x926EB0");
        }

        [Token(Token = "0x6017AC4")]
        [Address(RVA = "0x17F5D60", Offset = "0x17F4760", VA = "0x1817F5D60")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AC4 token=0x6017AC4 RVA=0x17F5D60");
        }
    }

    [Token(Token = "0x40141BC")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<RaidPlayer, Vector2> m_OnPlayerClick;

    [Token(Token = "0x40141BD")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RectTransform _groupPlayersContainer;

    [Token(Token = "0x40141BE")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private AbstractGroupPlayerPanel _groupPlayerPanelTemplate;

    [Token(Token = "0x40141BF")]
    [FieldOffset(Offset = "0x88")]
    private BindableViewList<RaidPlayer, AbstractGroupPlayerPanel> _views;

    [Token(Token = "0x140004CE")]
    public event Action<RaidPlayer, Vector2> OnPlayerClick
    {
        [Token(Token = "0x6017ABA")]
        [Address(RVA = "0x17F4F40", Offset = "0x17F3940", VA = "0x1817F4F40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ABA token=0x6017ABA RVA=0x17F4F40"); }
        [Token(Token = "0x6017ABB")]
        [Address(RVA = "0x17F5050", Offset = "0x17F3A50", VA = "0x1817F5050")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ABB token=0x6017ABB RVA=0x17F5050"); }
    }

    [Token(Token = "0x6017ABC")]
    [Address(RVA = "0x17F5160", Offset = "0x17F3B60", VA = "0x1817F5160")]
    public void Show(
        BindableList<RaidPlayer> playersList,
        BindableState<MatchmakerUpdatableGroup> group,
        IList<UpdatableChatMember> friends,
        string profileAid
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ABC token=0x6017ABC RVA=0x17F5160");
    }

    [Token(Token = "0x6017ABD")]
    [Address(RVA = "0x17F5540", Offset = "0x17F3F40", VA = "0x1817F5540")]
    private void UpdateLeader(RaidPlayer leader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ABD token=0x6017ABD RVA=0x17F5540");
    }

    [Token(Token = "0x6017ABE")]
    [Address(RVA = "0x17F5940", Offset = "0x17F4340", VA = "0x1817F5940")]
    private void PlayerPanelOnPlayerClick(RaidPlayer player, Vector2 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ABE token=0x6017ABE RVA=0x17F5940");
    }

    [Token(Token = "0x6017ABF")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public GroupPlayersList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ABF token=0x6017ABF RVA=0xBD6320");
    }
}

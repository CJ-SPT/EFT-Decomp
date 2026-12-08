// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ChatShared;
using Diz.Binding;
using EFT;
using EFT.UI;
using EFT.UI.Matchmaker;
using Il2CppDummyDll;
using UnityEngine;

namespace UI.Matchmaker.Group;

[Token(Token = "0x2000FD2")]
public sealed class FriendListInvitePlayerPanel : UIElement
{
    [Token(Token = "0x40062BC")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private RaidReadyList _friendsList;

    [Token(Token = "0x40062BD")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GroupPlayersList _groupPlayersList;

    [Token(Token = "0x40062BE")]
    [FieldOffset(Offset = "0x80")]
    private IMatchmakerController _matchmaker;

    [Token(Token = "0x40062BF")]
    [FieldOffset(Offset = "0x88")]
    private UpdatableBindableList<RaidPlayer> _friendPlayers;

    [Token(Token = "0x40062C0")]
    [FieldOffset(Offset = "0x90")]
    private BindableList<UpdatableChatMember> _friendsBindableList;

    [Token(Token = "0x40062C1")]
    [FieldOffset(Offset = "0x98")]
    private readonly HashSet<string> _groupMemberAccountIds;

    [Token(Token = "0x40062C2")]
    [FieldOffset(Offset = "0xA0")]
    private readonly Dictionary<string, RaidPlayer> _cachedRaidPlayers;

    [Token(Token = "0x40062C3")]
    [FieldOffset(Offset = "0xA8")]
    private readonly GroupPlayer _groupPlayerBuffer;

    [Token(Token = "0x40062C4")]
    [FieldOffset(Offset = "0xB0")]
    private readonly List<RaidPlayer> _rebuiltFriendPlayers;

    [Token(Token = "0x6006AA8")]
    [Address(RVA = "0x213BF20", Offset = "0x213A920", VA = "0x18213BF20")]
    public void Show(string profileAid, BindableList<UpdatableChatMember> friendsList, IMatchmakerController matchmakerPlayersController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AA8 token=0x6006AA8 RVA=0x213BF20");
    }

    [Token(Token = "0x6006AA9")]
    [Address(RVA = "0x213C4F0", Offset = "0x213AEF0", VA = "0x18213C4F0")]
    private void RebuildFriendList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AA9 token=0x6006AA9 RVA=0x213C4F0");
    }

    [Token(Token = "0x6006AAA")]
    [Address(RVA = "0x213CC70", Offset = "0x213B670", VA = "0x18213CC70")]
    private void RequestFriendContextMenu(RaidPlayer player, Vector2 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AAA token=0x6006AAA RVA=0x213CC70");
    }

    [Token(Token = "0x6006AAB")]
    [Address(RVA = "0x213CCE0", Offset = "0x213B6E0", VA = "0x18213CCE0")]
    private void RequestGroupContextMenu(RaidPlayer player, Vector2 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AAB token=0x6006AAB RVA=0x213CCE0");
    }

    [Token(Token = "0x6006AAC")]
    [Address(RVA = "0x213CD50", Offset = "0x213B750", VA = "0x18213CD50")]
    public FriendListInvitePlayerPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AAC token=0x6006AAC RVA=0x213CD50");
    }

    [Token(Token = "0x6006AAD")]
    [Address(RVA = "0x213D100", Offset = "0x213BB00", VA = "0x18213D100")]
    [CompilerGenerated]
    private void _003CShow_003Eb__9_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AAD token=0x6006AAD RVA=0x213D100");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using ChatShared;
using Diz.Binding;
using EFT.UI.Matchmaker;
using Il2CppDummyDll;
using UI.Matchmaker.Group;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200397E")]
public sealed class PlayersInviteWindow : Window<WindowContext>
{
    [Token(Token = "0x4012838")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private FriendListInvitePlayerPanel _friendListInvitePlayerPanel;

    [Token(Token = "0x4012839")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private SimpleContextMenu _contextMenu;

    [Token(Token = "0x401283A")]
    [FieldOffset(Offset = "0xD0")]
    private IMatchmakerController _matchmaker;

    [Token(Token = "0x17003901")]
    protected override bool ShowOnTop
    {
        [Token(Token = "0x6015FC1")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "35")]
        get
        {
            // Reimplemented token=0x06015FC1 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6015FC2")]
    [Address(RVA = "0x15BCB00", Offset = "0x15BB500", VA = "0x1815BCB00")]
    public WindowContext Show(
        string profileAid,
        BindableList<UpdatableChatMember> friendsList,
        IMatchmakerController matchmakerPlayersController,
        float offsetX = 0f,
        float offsetY = 0f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FC2 token=0x6015FC2 RVA=0x15BCB00");
    }

    [Token(Token = "0x6015FC3")]
    [Address(RVA = "0x15BCDC0", Offset = "0x15BB7C0", VA = "0x1815BCDC0")]
    private void MatchmakerPlayerContextRequestHandler(RaidPlayer raidPlayer, Vector2 position, bool allowFriendPin)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FC3 token=0x6015FC3 RVA=0x15BCDC0");
    }

    [Token(Token = "0x6015FC4")]
    [Address(RVA = "0x15BCE70", Offset = "0x15BB870", VA = "0x1815BCE70")]
    public PlayersInviteWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FC4 token=0x6015FC4 RVA=0x15BCE70");
    }

    [Token(Token = "0x6015FC5")]
    [Address(RVA = "0x15BCEB0", Offset = "0x15BB8B0", VA = "0x1815BCEB0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__5_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FC5 token=0x6015FC5 RVA=0x15BCEB0");
    }
}

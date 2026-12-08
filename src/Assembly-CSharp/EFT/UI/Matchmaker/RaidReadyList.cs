// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ChatShared;
using Diz.Binding;
using EFT.UI.Utilities.LightScroller;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E5C")]
public sealed class RaidReadyList : UIElement
{
    [Token(Token = "0x2003E5D")]
    public sealed class RaidPlayerComparer : IComparer<RaidPlayer>
    {
        [Token(Token = "0x4014231")]
        [FieldOffset(Offset = "0x0")]
        public static readonly RaidPlayerComparer Instance;

        [Token(Token = "0x4014232")]
        [FieldOffset(Offset = "0x8")]
        private static readonly List<EMemberCategory> _priorities;

        [Token(Token = "0x6017B6A")]
        [Address(RVA = "0x18025F0", Offset = "0x1800FF0", VA = "0x1818025F0", Slot = "4")]
        public int Compare(RaidPlayer x, RaidPlayer y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B6A token=0x6017B6A RVA=0x18025F0");
        }

        [Token(Token = "0x6017B6B")]
        [Address(RVA = "0x18027A0", Offset = "0x18011A0", VA = "0x1818027A0")]
        private static int GetPriority(EMemberCategory memberCategory)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B6B token=0x6017B6B RVA=0x18027A0");
        }

        [Token(Token = "0x6017B6C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public RaidPlayerComparer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B6C token=0x6017B6C RVA=0x6C2000");
        }

        [Token(Token = "0x6017B6D")]
        [Address(RVA = "0x18028E0", Offset = "0x18012E0", VA = "0x1818028E0")]
        static RaidPlayerComparer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B6D token=0x6017B6D RVA=0x18028E0");
        }
    }

    [Token(Token = "0x2003E5E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x4014233")]
        [FieldOffset(Offset = "0x10")]
        public RaidReadyList _003C_003E4__this;

        [Token(Token = "0x4014234")]
        [FieldOffset(Offset = "0x18")]
        public IList<UpdatableChatMember> friends;

        [Token(Token = "0x4014235")]
        [FieldOffset(Offset = "0x20")]
        public BindableList<GroupInvite> invites;

        [Token(Token = "0x4014236")]
        [FieldOffset(Offset = "0x28")]
        public string profileAid;

        [Token(Token = "0x6017B6E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B6E token=0x6017B6E RVA=0x6C2000");
        }

        [Token(Token = "0x6017B6F")]
        [Address(RVA = "0x15BB030", Offset = "0x15B9A30", VA = "0x1815BB030")]
        internal RaidReadyPlayerPanel _003CShow_003Eb__0(RaidPlayer _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B6F token=0x6017B6F RVA=0x15BB030");
        }

        [Token(Token = "0x6017B70")]
        [Address(RVA = "0x1802CB0", Offset = "0x18016B0", VA = "0x181802CB0")]
        internal void _003CShow_003Eb__1(RaidPlayer player, RaidReadyPlayerPanel playerPanel)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B70 token=0x6017B70 RVA=0x1802CB0");
        }
    }

    [Token(Token = "0x401421F")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<RaidPlayer, Vector2> m_OnPlayerClick;

    [Token(Token = "0x4014220")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TMP_InputField _inputField;

    [Token(Token = "0x4014221")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private LightScroller _lightScroller;

    [Token(Token = "0x4014222")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private RaidReadyPlayerPanel _playerPanelTemplate;

    [Token(Token = "0x4014223")]
    [FieldOffset(Offset = "0x90")]
    private readonly List<string> _stalePanelKeys;

    [Token(Token = "0x4014224")]
    [FieldOffset(Offset = "0x98")]
    private readonly List<string> _panelAliasKeys;

    [Token(Token = "0x4014225")]
    [FieldOffset(Offset = "0xA0")]
    private readonly List<RaidPlayer> _sortedPlayersBuffer;

    [Token(Token = "0x4014226")]
    [FieldOffset(Offset = "0xA8")]
    private readonly HashSet<string> _friendAccountIds;

    [Token(Token = "0x4014227")]
    [FieldOffset(Offset = "0xB0")]
    private readonly HashSet<string> _pinnedAccountIds;

    [Token(Token = "0x4014228")]
    [FieldOffset(Offset = "0xB8")]
    private readonly HashSet<string> _displayAccountIds;

    [Token(Token = "0x4014229")]
    [FieldOffset(Offset = "0xC0")]
    private readonly BindableList<RaidPlayer> _displayPlayersList;

    [Token(Token = "0x401422A")]
    [FieldOffset(Offset = "0xC8")]
    private readonly Dictionary<string, RaidReadyPlayerPanel> _playerPanels;

    [Token(Token = "0x401422B")]
    [FieldOffset(Offset = "0xD0")]
    private IList<UpdatableChatMember> _friends;

    [Token(Token = "0x401422C")]
    [FieldOffset(Offset = "0xD8")]
    private string _profileAid;

    [Token(Token = "0x401422D")]
    [FieldOffset(Offset = "0xE0")]
    private UpdatableBindableList<RaidPlayer> _playersList;

    [Token(Token = "0x401422E")]
    [FieldOffset(Offset = "0xE8")]
    private bool _allowFriendPin;

    [Token(Token = "0x401422F")]
    [FieldOffset(Offset = "0xF0")]
    private readonly List<Action> _pinUnsubscribes;

    [Token(Token = "0x4014230")]
    [FieldOffset(Offset = "0xF8")]
    private string _filter;

    [Token(Token = "0x140004D5")]
    public event Action<RaidPlayer, Vector2> OnPlayerClick
    {
        [Token(Token = "0x6017B58")]
        [Address(RVA = "0x17FF2C0", Offset = "0x17FDCC0", VA = "0x1817FF2C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B58 token=0x6017B58 RVA=0x17FF2C0"); }
        [Token(Token = "0x6017B59")]
        [Address(RVA = "0x17FF3D0", Offset = "0x17FDDD0", VA = "0x1817FF3D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B59 token=0x6017B59 RVA=0x17FF3D0"); }
    }

    [Token(Token = "0x6017B5A")]
    [Address(RVA = "0x17FF4E0", Offset = "0x17FDEE0", VA = "0x1817FF4E0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B5A token=0x6017B5A RVA=0x17FF4E0");
    }

    [Token(Token = "0x6017B5B")]
    [Address(RVA = "0x17FF5A0", Offset = "0x17FDFA0", VA = "0x1817FF5A0")]
    public void Show(
        UpdatableBindableList<RaidPlayer> playersList,
        BindableList<GroupInvite> invites,
        IList<UpdatableChatMember> friends,
        string profileAid,
        bool allowFriendPin = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B5B token=0x6017B5B RVA=0x17FF5A0");
    }

    [Token(Token = "0x6017B5C")]
    [Address(RVA = "0x17FFAC0", Offset = "0x17FE4C0", VA = "0x1817FFAC0")]
    private void ShowPlayer(
        RaidPlayer player,
        RaidReadyPlayerPanel playerPanel,
        IList<UpdatableChatMember> friends,
        BindableList<GroupInvite> invites,
        string profileAid
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B5C token=0x6017B5C RVA=0x17FFAC0");
    }

    [Token(Token = "0x6017B5D")]
    [Address(RVA = "0x17F5940", Offset = "0x17F4340", VA = "0x1817F5940")]
    private void PlayerPanelOnPlayerClick(RaidPlayer player, Vector2 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B5D token=0x6017B5D RVA=0x17F5940");
    }

    [Token(Token = "0x6017B5E")]
    [Address(RVA = "0x17FFF10", Offset = "0x17FE910", VA = "0x1817FFF10")]
    private void OnPlayersListChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B5E token=0x6017B5E RVA=0x17FFF10");
    }

    [Token(Token = "0x6017B5F")]
    [Address(RVA = "0x17FFF30", Offset = "0x17FE930", VA = "0x1817FFF30")]
    private void ResubscribePins()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B5F token=0x6017B5F RVA=0x17FFF30");
    }

    [Token(Token = "0x6017B60")]
    [Address(RVA = "0x1800290", Offset = "0x17FEC90", VA = "0x181800290")]
    private void ClearPinSubscriptions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B60 token=0x6017B60 RVA=0x1800290");
    }

    [Token(Token = "0x6017B61")]
    [Address(RVA = "0x18003A0", Offset = "0x17FEDA0", VA = "0x1818003A0")]
    private void RebuildSortedPlayers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B61 token=0x6017B61 RVA=0x18003A0");
    }

    [Token(Token = "0x6017B62")]
    [Address(RVA = "0x1800990", Offset = "0x17FF390", VA = "0x181800990")]
    private int ComparePlayers(RaidPlayer x, RaidPlayer y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B62 token=0x6017B62 RVA=0x1800990");
    }

    [Token(Token = "0x6017B63")]
    [Address(RVA = "0x1800D30", Offset = "0x17FF730", VA = "0x181800D30")]
    private void RebuildDisplayList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B63 token=0x6017B63 RVA=0x1800D30");
    }

    [Token(Token = "0x6017B64")]
    [Address(RVA = "0x1801150", Offset = "0x17FFB50", VA = "0x181801150")]
    private void CleanupStalePanels()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B64 token=0x6017B64 RVA=0x1801150");
    }

    [Token(Token = "0x6017B65")]
    [Address(RVA = "0x1801590", Offset = "0x17FFF90", VA = "0x181801590", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B65 token=0x6017B65 RVA=0x1801590");
    }

    [Token(Token = "0x6017B66")]
    [Address(RVA = "0x1801980", Offset = "0x1800380", VA = "0x181801980")]
    private void RemovePanelAliases(RaidReadyPlayerPanel panel, string accountId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B66 token=0x6017B66 RVA=0x1801980");
    }

    [Token(Token = "0x6017B67")]
    [Address(RVA = "0x1801DB0", Offset = "0x18007B0", VA = "0x181801DB0")]
    private static bool IsPanelAlive(RaidReadyPlayerPanel panel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B67 token=0x6017B67 RVA=0x1801DB0");
    }

    [Token(Token = "0x6017B68")]
    [Address(RVA = "0x1801F30", Offset = "0x1800930", VA = "0x181801F30")]
    public RaidReadyList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B68 token=0x6017B68 RVA=0x1801F30");
    }

    [Token(Token = "0x6017B69")]
    [Address(RVA = "0x1802570", Offset = "0x1800F70", VA = "0x181802570")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__21_0(string arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B69 token=0x6017B69 RVA=0x1802570");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.UI.UI.Matchmaker;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E58")]
public sealed class PartyInfoPanel : UIElement
{
    [Token(Token = "0x2003E59")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x4014217")]
        [FieldOffset(Offset = "0x10")]
        public PartyPlayerItem playerView;

        [Token(Token = "0x4014218")]
        [FieldOffset(Offset = "0x18")]
        public PartyInfoPanel _003C_003E4__this;

        [Token(Token = "0x6017B4A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B4A token=0x6017B4A RVA=0x6C2000");
        }

        [Token(Token = "0x6017B4B")]
        [Address(RVA = "0x17FE760", Offset = "0x17FD160", VA = "0x1817FE760")]
        internal void _003CShow_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B4B token=0x6017B4B RVA=0x17FE760");
        }
    }

    [Token(Token = "0x401420D")]
    private const string NOT_AVAILABLE_IN_RAID = "Not available in raid";

    [Token(Token = "0x401420E")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private PartyPlayerItem _playerItemTemplate;

    [Token(Token = "0x401420F")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _separator;

    [Token(Token = "0x4014210")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Transform _playersContainer;

    [Token(Token = "0x4014211")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private UiElementBlocker _uiElementBlocker;

    [Token(Token = "0x4014212")]
    [FieldOffset(Offset = "0x90")]
    private Profile _profile;

    [Token(Token = "0x4014213")]
    [FieldOffset(Offset = "0x98")]
    private MatchmakerPlayersController _matchmaker;

    [Token(Token = "0x4014214")]
    [FieldOffset(Offset = "0xA0")]
    private PlayerEquipmentWindowContext _selectedContext;

    [Token(Token = "0x4014215")]
    [FieldOffset(Offset = "0xA8")]
    private ViewList<RaidPlayer, PartyPlayerItem> _views;

    [Token(Token = "0x4014216")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Action<RaidPlayer> m_OnPlayerClick;

    [Token(Token = "0x140004D4")]
    public event Action<RaidPlayer> OnPlayerClick
    {
        [Token(Token = "0x6017B40")]
        [Address(RVA = "0x17FD150", Offset = "0x17FBB50", VA = "0x1817FD150")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B40 token=0x6017B40 RVA=0x17FD150"); }
        [Token(Token = "0x6017B41")]
        [Address(RVA = "0x17FD270", Offset = "0x17FBC70", VA = "0x1817FD270")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B41 token=0x6017B41 RVA=0x17FD270"); }
    }

    [Token(Token = "0x6017B42")]
    [Address(RVA = "0x17FD390", Offset = "0x17FBD90", VA = "0x1817FD390")]
    public void Show(BindableList<RaidPlayer> groupPlayers, Profile profile, bool isBlocked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B42 token=0x6017B42 RVA=0x17FD390");
    }

    [Token(Token = "0x6017B43")]
    [Address(RVA = "0x17FDB80", Offset = "0x17FC580", VA = "0x1817FDB80")]
    public void SetEquipmentViewClicksAvailable(bool available)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B43 token=0x6017B43 RVA=0x17FDB80");
    }

    [Token(Token = "0x6017B44")]
    [Address(RVA = "0x17FDEC0", Offset = "0x17FC8C0", VA = "0x1817FDEC0")]
    private void HandleOnPlayerEquipWindowClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B44 token=0x6017B44 RVA=0x17FDEC0");
    }

    [Token(Token = "0x6017B45")]
    [Address(RVA = "0x17FDF20", Offset = "0x17FC920", VA = "0x1817FDF20", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B45 token=0x6017B45 RVA=0x17FDF20");
    }

    [Token(Token = "0x6017B46")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public PartyInfoPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B46 token=0x6017B46 RVA=0xBD6320");
    }

    [Token(Token = "0x6017B47")]
    [Address(RVA = "0x17FE070", Offset = "0x17FCA70", VA = "0x1817FE070")]
    [CompilerGenerated]
    private void _003CShow_003Eb__12_0(RaidPlayer raidPlayer, PartyPlayerItem playerView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B47 token=0x6017B47 RVA=0x17FE070");
    }

    [Token(Token = "0x6017B48")]
    [Address(RVA = "0x17FE470", Offset = "0x17FCE70", VA = "0x1817FE470")]
    [CompilerGenerated]
    private void _003CShow_003Eg__HandleOnPlayerNameClick_007C12_1(RaidPlayer raidPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B48 token=0x6017B48 RVA=0x17FE470");
    }

    [Token(Token = "0x6017B49")]
    [Address(RVA = "0x17FE490", Offset = "0x17FCE90", VA = "0x1817FE490")]
    [CompilerGenerated]
    private void _003CShow_003Eg__HandleOnPlayerEquipmentClick_007C12_2(RaidPlayer raidPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B49 token=0x6017B49 RVA=0x17FE490");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.UI.Matchmaker;
using EFT.UI.Screens;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003867")]
public sealed class GroupPanel : BaseGroupPanel
{
    [Token(Token = "0x2003868")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x40122BB")]
        [FieldOffset(Offset = "0x10")]
        public GroupPanel _003C_003E4__this;

        [Token(Token = "0x40122BC")]
        [FieldOffset(Offset = "0x18")]
        public MatchmakerPlayersController matchmakerPlayersController;

        [Token(Token = "0x6015965")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015965 token=0x6015965 RVA=0x6C2000");
        }

        [Token(Token = "0x6015966")]
        [Address(RVA = "0x1510950", Offset = "0x150F350", VA = "0x181510950")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015966 token=0x6015966 RVA=0x1510950");
        }

        [Token(Token = "0x6015967")]
        [Address(RVA = "0x1510A00", Offset = "0x150F400", VA = "0x181510A00")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015967 token=0x6015967 RVA=0x1510A00");
        }
    }

    [Token(Token = "0x40122B0")]
    private const float PRE_OFFSET_X = -4f;

    [Token(Token = "0x40122B1")]
    private const float PRE_OFFSET_Y = 25f;

    [Token(Token = "0x40122B2")]
    private const double UPDATE_INTERVAL = 1.0;

    [Token(Token = "0x40122B3")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Button _backToMatchingButton;

    [Token(Token = "0x40122B4")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private TextMeshProUGUI _matchingStatusLabel;

    [Token(Token = "0x40122B5")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private TextMeshProUGUI _matchingTimeLabel;

    [Token(Token = "0x40122B6")]
    [FieldOffset(Offset = "0x118")]
    private bool _isOnMatchingScreen;

    [Token(Token = "0x40122B7")]
    [FieldOffset(Offset = "0x120")]
    private DateTime _startTime;

    [Token(Token = "0x40122B8")]
    [FieldOffset(Offset = "0x128")]
    private DateTime _lastUpdateTime;

    [Token(Token = "0x40122B9")]
    [FieldOffset(Offset = "0x130")]
    private TimeSpan _timePassed;

    [Token(Token = "0x40122BA")]
    [FieldOffset(Offset = "0x138")]
    private MatchmakerPlayersController _matchmakerPlayersController;

    [Token(Token = "0x17003817")]
    private bool CanShowBackToMatchingButton
    {
        [Token(Token = "0x6015959")]
        [Address(RVA = "0x150F750", Offset = "0x150E150", VA = "0x18150F750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015959 token=0x6015959 RVA=0x150F750"); }
    }

    [Token(Token = "0x601595A")]
    [Address(RVA = "0x150F7E0", Offset = "0x150E1E0", VA = "0x18150F7E0", Slot = "20")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601595A token=0x601595A RVA=0x150F7E0");
    }

    [Token(Token = "0x601595B")]
    [Address(RVA = "0x150F910", Offset = "0x150E310", VA = "0x18150F910")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601595B token=0x601595B RVA=0x150F910");
    }

    [Token(Token = "0x601595C")]
    [Address(RVA = "0x150FBB0", Offset = "0x150E5B0", VA = "0x18150FBB0")]
    public void Show(MatchmakerPlayersController matchmakerPlayersController, SocialNetwork socialNetwork)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601595C token=0x601595C RVA=0x150FBB0");
    }

    [Token(Token = "0x601595D")]
    [Address(RVA = "0x150FFB0", Offset = "0x150E9B0", VA = "0x18150FFB0")]
    private void OnBackToMatchingButtonClick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601595D token=0x601595D RVA=0x150FFB0");
    }

    [Token(Token = "0x601595E")]
    [Address(RVA = "0x1510000", Offset = "0x150EA00", VA = "0x181510000")]
    private void ChangeStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601595E token=0x601595E RVA=0x1510000");
    }

    [Token(Token = "0x601595F")]
    [Address(RVA = "0x1510220", Offset = "0x150EC20", VA = "0x181510220")]
    private void ScreenChangedHandler(EEftScreenType eftScreen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601595F token=0x601595F RVA=0x1510220");
    }

    [Token(Token = "0x6015960")]
    [Address(RVA = "0x1510380", Offset = "0x150ED80", VA = "0x181510380")]
    private void ShowBackToMatchingButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015960 token=0x6015960 RVA=0x1510380");
    }

    [Token(Token = "0x6015961")]
    [Address(RVA = "0x1510470", Offset = "0x150EE70", VA = "0x181510470", Slot = "24")]
    protected override void OnEmptyViewClickHandler(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015961 token=0x6015961 RVA=0x1510470");
    }

    [Token(Token = "0x6015962")]
    [Address(RVA = "0x1510500", Offset = "0x150EF00", VA = "0x181510500", Slot = "25")]
    public override void ShowContextMenu(GroupPlayer player, PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015962 token=0x6015962 RVA=0x1510500");
    }

    [Token(Token = "0x6015963")]
    [Address(RVA = "0x1510620", Offset = "0x150F020", VA = "0x181510620")]
    private void ShowPLayersInviteWindow(PointerEventData eventData, string profileId, IMatchmakerController matchmakerPlayersController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015963 token=0x6015963 RVA=0x1510620");
    }

    [Token(Token = "0x6015964")]
    [Address(RVA = "0x150D930", Offset = "0x150C330", VA = "0x18150D930")]
    public GroupPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015964 token=0x6015964 RVA=0x150D930");
    }
}

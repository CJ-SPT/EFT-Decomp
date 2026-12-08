// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.UI.Matchmaker;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200385F")]
public abstract class BaseGroupPanel : UIElement
{
    [Token(Token = "0x2003860")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass25_0
    {
        [Token(Token = "0x401228D")]
        [FieldOffset(Offset = "0x10")]
        public BindableState<MatchmakerUpdatableGroup> group;

        [Token(Token = "0x401228E")]
        [FieldOffset(Offset = "0x18")]
        public BaseGroupPanel _003C_003E4__this;

        [Token(Token = "0x401228F")]
        [FieldOffset(Offset = "0x20")]
        public BindableList<RaidPlayer> groupPlayers;

        [Token(Token = "0x601593C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass25_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601593C token=0x601593C RVA=0x6C2000");
        }

        [Token(Token = "0x601593D")]
        [Address(RVA = "0x150DA70", Offset = "0x150C470", VA = "0x18150DA70")]
        internal void _003CShow_003Eb__0(RaidPlayer player, GroupMemberView playerPanel)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601593D token=0x601593D RVA=0x150DA70");
        }

        [Token(Token = "0x601593E")]
        [Address(RVA = "0x150DF30", Offset = "0x150C930", VA = "0x18150DF30")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601593E token=0x601593E RVA=0x150DF30");
        }
    }

    [Token(Token = "0x2003861")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass25_1
    {
        [Token(Token = "0x4012290")]
        [FieldOffset(Offset = "0x10")]
        public GroupMemberView playerPanel;

        [Token(Token = "0x4012291")]
        [FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass25_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x601593F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass25_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601593F token=0x601593F RVA=0x6C2000");
        }

        [Token(Token = "0x6015940")]
        [Address(RVA = "0x150E1D0", Offset = "0x150CBD0", VA = "0x18150E1D0")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015940 token=0x6015940 RVA=0x150E1D0");
        }
    }

    [Token(Token = "0x2003862")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass30_0
    {
        [Token(Token = "0x4012292")]
        [FieldOffset(Offset = "0x10")]
        public RaidPlayer raidPlayer;

        [Token(Token = "0x6015941")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass30_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015941 token=0x6015941 RVA=0x6C2000");
        }

        [Token(Token = "0x6015942")]
        [Address(RVA = "0x150E360", Offset = "0x150CD60", VA = "0x18150E360")]
        internal bool _003CAddVisibleGroupPlayers_003Eb__0(RaidPlayer p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015942 token=0x6015942 RVA=0x150E360");
        }
    }

    [Token(Token = "0x2003863")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass36_0
    {
        [Token(Token = "0x4012293")]
        [FieldOffset(Offset = "0x10")]
        public EmptyMemberView emptyView;

        [Token(Token = "0x4012294")]
        [FieldOffset(Offset = "0x18")]
        public BaseGroupPanel _003C_003E4__this;

        [Token(Token = "0x6015943")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass36_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015943 token=0x6015943 RVA=0x6C2000");
        }

        [Token(Token = "0x6015944")]
        [Address(RVA = "0x150E3D0", Offset = "0x150CDD0", VA = "0x18150E3D0")]
        internal void _003CSetEmptySlots_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015944 token=0x6015944 RVA=0x150E3D0");
        }
    }

    [Token(Token = "0x4012279")]
    protected const string IN_RAID_LABEL = "InRaidButton";

    [Token(Token = "0x401227A")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action m_RaidReadyButtonPressed;

    [Token(Token = "0x401227B")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    protected SimpleContextMenu _contextMenu;

    [Token(Token = "0x401227C")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Transform _groupListContainer;

    [Token(Token = "0x401227D")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Transform _emptyMemberContainer;

    [Token(Token = "0x401227E")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GroupMemberView _groupMemberTemplate;

    [Token(Token = "0x401227F")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private EmptyMemberView _emptyMemberTemplate;

    [Token(Token = "0x4012280")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    protected Button _inRaidButton;

    [Token(Token = "0x4012281")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TextMeshProUGUI _inRaidButtonLabel;

    [Token(Token = "0x4012282")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _groupPanelBlocker;

    [Token(Token = "0x4012283")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private HoverTooltipArea _blockerTooltip;

    [Token(Token = "0x4012284")]
    [FieldOffset(Offset = "0xC0")]
    private readonly List<EmptyMemberView> _emptyViews;

    [Token(Token = "0x4012285")]
    [FieldOffset(Offset = "0xC8")]
    protected IMatchmakerController _matchmaker;

    [Token(Token = "0x4012286")]
    [FieldOffset(Offset = "0xD0")]
    private BindableList<RaidPlayer> _visibleGroupPlayers;

    [Token(Token = "0x4012287")]
    [FieldOffset(Offset = "0xD8")]
    private bool _leaderReady;

    [Token(Token = "0x4012288")]
    [FieldOffset(Offset = "0xD9")]
    protected bool _onForbiddenScreenForGoInRaid;

    [Token(Token = "0x4012289")]
    [FieldOffset(Offset = "0xE0")]
    private BindableViewList<RaidPlayer, GroupMemberView> _views;

    [Token(Token = "0x401228A")]
    [FieldOffset(Offset = "0xE8")]
    protected SocialNetwork _socialNetwork;

    [Token(Token = "0x401228B")]
    [FieldOffset(Offset = "0xF0")]
    private bool _isGoInRaidButtonBlocked;

    [Token(Token = "0x401228C")]
    [FieldOffset(Offset = "0xF8")]
    protected string _buttonLabel;

    [Token(Token = "0x17003816")]
    protected virtual bool CanShowInRaidButton
    {
        [Token(Token = "0x601592A")]
        [Address(RVA = "0x150BB40", Offset = "0x150A540", VA = "0x18150BB40", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601592A token=0x601592A RVA=0x150BB40"); }
    }

    [Token(Token = "0x1400044F")]
    public event Action RaidReadyButtonPressed
    {
        [Token(Token = "0x6015928")]
        [Address(RVA = "0x150B960", Offset = "0x150A360", VA = "0x18150B960")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015928 token=0x6015928 RVA=0x150B960"); }
        [Token(Token = "0x6015929")]
        [Address(RVA = "0x150BA50", Offset = "0x150A450", VA = "0x18150BA50")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015929 token=0x6015929 RVA=0x150BA50"); }
    }

    [Token(Token = "0x601592B")]
    [Address(RVA = "0x150BD20", Offset = "0x150A720", VA = "0x18150BD20", Slot = "20")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601592B token=0x601592B RVA=0x150BD20");
    }

    [Token(Token = "0x601592C")]
    [Address(RVA = "0x150BDD0", Offset = "0x150A7D0", VA = "0x18150BDD0", Slot = "21")]
    public virtual void Show(IMatchmakerController matchmakerPlayersController, SocialNetwork socialNetwork)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601592C token=0x601592C RVA=0x150BDD0");
    }

    [Token(Token = "0x601592D")]
    [Address(RVA = "0x150C6B0", Offset = "0x150B0B0", VA = "0x18150C6B0")]
    private void UpdateLeader(RaidPlayer leader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601592D token=0x601592D RVA=0x150C6B0");
    }

    [Token(Token = "0x601592E")]
    [Address(RVA = "0x150CAB0", Offset = "0x150B4B0", VA = "0x18150CAB0")]
    public void SetGroupViewsActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601592E token=0x601592E RVA=0x150CAB0");
    }

    [Token(Token = "0x601592F")]
    [Address(RVA = "0x150CB20", Offset = "0x150B520", VA = "0x18150CB20", Slot = "22")]
    public virtual void SetGroupsAvailability(bool available, string tooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601592F token=0x601592F RVA=0x150CB20");
    }

    [Token(Token = "0x6015930")]
    [Address(RVA = "0x150CC60", Offset = "0x150B660", VA = "0x18150CC60")]
    private void ClearVisibleGroupPlayers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015930 token=0x6015930 RVA=0x150CC60");
    }

    [Token(Token = "0x6015931")]
    [Address(RVA = "0x150CC90", Offset = "0x150B690", VA = "0x18150CC90")]
    private void AddVisibleGroupPlayers(RaidPlayer raidPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015931 token=0x6015931 RVA=0x150CC90");
    }

    [Token(Token = "0x6015932")]
    [Address(RVA = "0x150CE20", Offset = "0x150B820", VA = "0x18150CE20")]
    private void RemoveVisibleGroupPlayers(RaidPlayer raidPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015932 token=0x6015932 RVA=0x150CE20");
    }

    [Token(Token = "0x6015933")]
    [Address(RVA = "0x150CE50", Offset = "0x150B850", VA = "0x18150CE50")]
    private void MatchingTypeUpdateHandler(EMatchingType _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015933 token=0x6015933 RVA=0x150CE50");
    }

    [Token(Token = "0x6015934")]
    [Address(RVA = "0x150CE50", Offset = "0x150B850", VA = "0x18150CE50")]
    private void ReadyStatusChangedHandler(RaidPlayer player, bool _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015934 token=0x6015934 RVA=0x150CE50");
    }

    [Token(Token = "0x6015935")]
    [Address(RVA = "0x150CE70", Offset = "0x150B870", VA = "0x18150CE70", Slot = "23")]
    protected virtual void UpdateRaidReadyButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015935 token=0x6015935 RVA=0x150CE70");
    }

    [Token(Token = "0x6015936")]
    [Address(RVA = "0x150D0F0", Offset = "0x150BAF0", VA = "0x18150D0F0")]
    private void OnRaidReadyButtonPressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015936 token=0x6015936 RVA=0x150D0F0");
    }

    [Token(Token = "0x6015937")]
    [Address(RVA = "0x150D120", Offset = "0x150BB20", VA = "0x18150D120")]
    private void SetEmptySlots()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015937 token=0x6015937 RVA=0x150D120");
    }

    [Token(Token = "0x6015938")]
    [Address(RVA = "0x150D880", Offset = "0x150C280", VA = "0x18150D880")]
    private bool IsLocationAvailable(IEnumerable<string> unlockedLocations)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015938 token=0x6015938 RVA=0x150D880");
    }

    [Token(Token = "0x6015939")]
    protected abstract void OnEmptyViewClickHandler(PointerEventData eventData);

    [Token(Token = "0x601593A")]
    public abstract void ShowContextMenu(GroupPlayer player, PointerEventData eventData);

    [Token(Token = "0x601593B")]
    [Address(RVA = "0x150D930", Offset = "0x150C330", VA = "0x18150D930")]
    protected BaseGroupPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601593B token=0x601593B RVA=0x150D930");
    }
}

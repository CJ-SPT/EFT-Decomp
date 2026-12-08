// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using ChatShared;
using Diz.Binding;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E5F")]
public sealed class RaidReadyPlayerPanel
    : UIElement,
        IPointerEnterHandler,
        IEventSystemHandler,
        IPointerExitHandler,
        IPointerClickHandler,
        IPointerUpHandler,
        IPointerDownHandler
{
    [Token(Token = "0x2003E60")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x401424D")]
        [FieldOffset(Offset = "0x10")]
        public RaidReadyPlayerPanel _003C_003E4__this;

        [Token(Token = "0x401424E")]
        [FieldOffset(Offset = "0x18")]
        public BindableList<GroupInvite> invites;

        [Token(Token = "0x401424F")]
        [FieldOffset(Offset = "0x20")]
        public RaidPlayer player;

        [Token(Token = "0x4014250")]
        [FieldOffset(Offset = "0x28")]
        public Func<GroupInvite, bool> _003C_003E9__1;

        [Token(Token = "0x6017B81")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B81 token=0x6017B81 RVA=0x6C2000");
        }

        [Token(Token = "0x6017B82")]
        [Address(RVA = "0x1804200", Offset = "0x1802C00", VA = "0x181804200")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B82 token=0x6017B82 RVA=0x1804200");
        }

        [Token(Token = "0x6017B83")]
        [Address(RVA = "0x1804360", Offset = "0x1802D60", VA = "0x181804360")]
        internal bool _003CShow_003Eb__1(GroupInvite invite)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B83 token=0x6017B83 RVA=0x1804360");
        }
    }

    [Token(Token = "0x4014237")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<RaidPlayer, Vector2> m_OnPlayerClick;

    [Token(Token = "0x4014238")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _backgroundImage;

    [Token(Token = "0x4014239")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Color _defaultImageColor;

    [Token(Token = "0x401423A")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Color _yourImageColor;

    [Token(Token = "0x401423B")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Color _selectedImageColor;

    [Token(Token = "0x401423C")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Image _platformImage;

    [Token(Token = "0x401423D")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private ChatSpecialIcon _icon;

    [Token(Token = "0x401423E")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GreenTeamMarkerView _greenTeamMarker;

    [Token(Token = "0x401423F")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private GameObject _pinRoot;

    [Token(Token = "0x4014240")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private GameObject _unpinnedIcon;

    [Token(Token = "0x4014241")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private GameObject _pinnedIcon;

    [Token(Token = "0x4014242")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private FriendPinClickHandler _unpinnedClick;

    [Token(Token = "0x4014243")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private FriendPinClickHandler _pinnedClick;

    [Token(Token = "0x4014244")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private CustomTextMeshProUGUI _sideLabel;

    [Token(Token = "0x4014245")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private CustomTextMeshProUGUI _statusLabel;

    [Token(Token = "0x4014246")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private GameObject _inviteSentGameObject;

    [Token(Token = "0x4014247")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private GameObject _lookingForGroupGameObject;

    [Token(Token = "0x4014248")]
    [FieldOffset(Offset = "0x110")]
    private RaidPlayer _player;

    [Token(Token = "0x4014249")]
    [FieldOffset(Offset = "0x118")]
    private UpdatableChatMember _friendMember;

    [Token(Token = "0x401424A")]
    [FieldOffset(Offset = "0x120")]
    private bool _yourPanel;

    [Token(Token = "0x401424B")]
    [FieldOffset(Offset = "0x121")]
    private bool _isFriendPanel;

    [Token(Token = "0x401424C")]
    [FieldOffset(Offset = "0x122")]
    private bool _allowFriendPin;

    [Token(Token = "0x140004D6")]
    public event Action<RaidPlayer, Vector2> OnPlayerClick
    {
        [Token(Token = "0x6017B71")]
        [Address(RVA = "0x1802CF0", Offset = "0x18016F0", VA = "0x181802CF0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B71 token=0x6017B71 RVA=0x1802CF0"); }
        [Token(Token = "0x6017B72")]
        [Address(RVA = "0x1802E00", Offset = "0x1801800", VA = "0x181802E00")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B72 token=0x6017B72 RVA=0x1802E00"); }
    }

    [Token(Token = "0x6017B73")]
    [Address(RVA = "0x1802F10", Offset = "0x1801910", VA = "0x181802F10")]
    public void Show(
        RaidPlayer player,
        bool yourPanel,
        UpdatableChatMember friendMember,
        BindableList<GroupInvite> invites,
        bool allowFriendPin = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B73 token=0x6017B73 RVA=0x1802F10");
    }

    [Token(Token = "0x6017B74")]
    [Address(RVA = "0x1803850", Offset = "0x1802250", VA = "0x181803850")]
    public void SetLookingForGroupStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B74 token=0x6017B74 RVA=0x1803850");
    }

    [Token(Token = "0x6017B75")]
    [Address(RVA = "0x1803930", Offset = "0x1802330", VA = "0x181803930")]
    public void SetInviteSentStatus(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B75 token=0x6017B75 RVA=0x1803930");
    }

    [Token(Token = "0x6017B76")]
    [Address(RVA = "0x18039A0", Offset = "0x18023A0", VA = "0x1818039A0")]
    private void SetBackgroundImage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B76 token=0x6017B76 RVA=0x18039A0");
    }

    [Token(Token = "0x6017B77")]
    [Address(RVA = "0x1803A00", Offset = "0x1802400", VA = "0x181803A00", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B77 token=0x6017B77 RVA=0x1803A00");
    }

    [Token(Token = "0x6017B78")]
    [Address(RVA = "0x18039A0", Offset = "0x18023A0", VA = "0x1818039A0", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B78 token=0x6017B78 RVA=0x18039A0");
    }

    [Token(Token = "0x6017B79")]
    [Address(RVA = "0x1803A40", Offset = "0x1802440", VA = "0x181803A40", Slot = "21")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B79 token=0x6017B79 RVA=0x1803A40");
    }

    [Token(Token = "0x6017B7A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    public void OnPointerUp(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B7A token=0x6017B7A RVA=0x6C2000");
    }

    [Token(Token = "0x6017B7B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "23")]
    public void OnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B7B token=0x6017B7B RVA=0x6C2000");
    }

    [Token(Token = "0x6017B7C")]
    [Address(RVA = "0x1803AA0", Offset = "0x18024A0", VA = "0x181803AA0")]
    private void BindPinClicks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B7C token=0x6017B7C RVA=0x1803AA0");
    }

    [Token(Token = "0x6017B7D")]
    [Address(RVA = "0x1803D70", Offset = "0x1802770", VA = "0x181803D70")]
    private void HandlePinClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B7D token=0x6017B7D RVA=0x1803D70");
    }

    [Token(Token = "0x6017B7E")]
    [Address(RVA = "0x1803E90", Offset = "0x1802890", VA = "0x181803E90")]
    private void ToggleFriendPin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B7E token=0x6017B7E RVA=0x1803E90");
    }

    [Token(Token = "0x6017B7F")]
    [Address(RVA = "0x1803F60", Offset = "0x1802960", VA = "0x181803F60")]
    private void UpdatePinState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B7F token=0x6017B7F RVA=0x1803F60");
    }

    [Token(Token = "0x6017B80")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public RaidReadyPlayerPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B80 token=0x6017B80 RVA=0xBD6320");
    }
}

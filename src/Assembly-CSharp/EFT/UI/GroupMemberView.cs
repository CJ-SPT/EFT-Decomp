// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.UI.Matchmaker;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003865")]
public sealed class GroupMemberView : ButtonFeedback
{
    [Token(Token = "0x2003866")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x40122AE")]
        [FieldOffset(Offset = "0x10")]
        public GroupMemberView _003C_003E4__this;

        [Token(Token = "0x40122AF")]
        [FieldOffset(Offset = "0x18")]
        public GroupPlayer player;

        [Token(Token = "0x6015957")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015957 token=0x6015957 RVA=0x6C2000");
        }

        [Token(Token = "0x6015958")]
        [Address(RVA = "0x150F650", Offset = "0x150E050", VA = "0x18150F650")]
        internal void _003CShow_003Eb__0(RaidPlayer owner)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015958 token=0x6015958 RVA=0x150F650");
        }
    }

    [Token(Token = "0x401229F")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Action<GroupPlayer, PointerEventData> m_OnGroupMemberClick;

    [Token(Token = "0x40122A0")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Image _bgImage;

    [Token(Token = "0x40122A1")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Image _border;

    [Token(Token = "0x40122A2")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Image _borderLeader;

    [Token(Token = "0x40122A3")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Sprite _bgIdle;

    [Token(Token = "0x40122A4")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Sprite _bgHover;

    [Token(Token = "0x40122A5")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Sprite _borderIdle;

    [Token(Token = "0x40122A6")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Sprite _borderHover;

    [Token(Token = "0x40122A7")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Sprite _borderLeaderIdle;

    [Token(Token = "0x40122A8")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private Sprite _borderLeaderHover;

    [Token(Token = "0x40122A9")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private TextMeshProUGUI _nicknameLetter;

    [Token(Token = "0x40122AA")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private ChatSpecialIcon _playerNickname;

    [Token(Token = "0x40122AB")]
    [FieldOffset(Offset = "0x108")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x40122AC")]
    [FieldOffset(Offset = "0x110")]
    private GroupPlayer _player;

    [Token(Token = "0x40122AD")]
    [FieldOffset(Offset = "0x118")]
    private bool _isLeader;

    [Token(Token = "0x14000451")]
    public event Action<GroupPlayer, PointerEventData> OnGroupMemberClick
    {
        [Token(Token = "0x601594D")]
        [Address(RVA = "0x150EA70", Offset = "0x150D470", VA = "0x18150EA70")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601594D token=0x601594D RVA=0x150EA70"); }
        [Token(Token = "0x601594E")]
        [Address(RVA = "0x150EB90", Offset = "0x150D590", VA = "0x18150EB90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601594E token=0x601594E RVA=0x150EB90"); }
    }

    [Token(Token = "0x601594F")]
    [Address(RVA = "0x150ECB0", Offset = "0x150D6B0", VA = "0x18150ECB0")]
    public void Show(GroupPlayer player, BindableState<RaidPlayer> groupOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601594F token=0x601594F RVA=0x150ECB0");
    }

    [Token(Token = "0x6015950")]
    [Address(RVA = "0x150EE70", Offset = "0x150D870", VA = "0x18150EE70")]
    public void Show(GroupPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015950 token=0x6015950 RVA=0x150EE70");
    }

    [Token(Token = "0x6015951")]
    [Address(RVA = "0x150EF00", Offset = "0x150D900", VA = "0x18150EF00")]
    private void Init(GroupPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015951 token=0x6015951 RVA=0x150EF00");
    }

    [Token(Token = "0x6015952")]
    [Address(RVA = "0x150F1C0", Offset = "0x150DBC0", VA = "0x18150F1C0")]
    private void HoverHandler(bool hover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015952 token=0x6015952 RVA=0x150F1C0");
    }

    [Token(Token = "0x6015953")]
    [Address(RVA = "0x150F240", Offset = "0x150DC40", VA = "0x18150F240", Slot = "31")]
    public override void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015953 token=0x6015953 RVA=0x150F240");
    }

    [Token(Token = "0x6015954")]
    [Address(RVA = "0x150F2C0", Offset = "0x150DCC0", VA = "0x18150F2C0", Slot = "27")]
    protected override void PointerEnterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015954 token=0x6015954 RVA=0x150F2C0");
    }

    [Token(Token = "0x6015955")]
    [Address(RVA = "0x150F4C0", Offset = "0x150DEC0", VA = "0x18150F4C0", Slot = "29")]
    protected override void PointerExitHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015955 token=0x6015955 RVA=0x150F4C0");
    }

    [Token(Token = "0x6015956")]
    [Address(RVA = "0xD95F80", Offset = "0xD94980", VA = "0x180D95F80")]
    public GroupMemberView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015956 token=0x6015956 RVA=0xD95F80");
    }
}

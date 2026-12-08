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

[Token(Token = "0x2003E20")]
public abstract class AbstractGroupPlayerPanel
    : UIElement,
        IPointerEnterHandler,
        IEventSystemHandler,
        IPointerExitHandler,
        IPointerClickHandler,
        IPointerUpHandler,
        IPointerDownHandler
{
    [Token(Token = "0x4014125")]
    protected const float HOVER_VALUE = 0.76f;

    [Token(Token = "0x4014126")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<RaidPlayer, Vector2> m_OnPlayerClick;

    [Token(Token = "0x4014127")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    protected Image _backgroundImage;

    [Token(Token = "0x4014128")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    protected Image _platformImage;

    [Token(Token = "0x4014129")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    protected ChatSpecialIcon _icon;

    [Token(Token = "0x401412A")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    protected GreenTeamMarkerView _greenTeamMarker;

    [Token(Token = "0x401412B")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    protected CustomTextMeshProUGUI _sideLabel;

    [Token(Token = "0x401412C")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    protected CustomTextMeshProUGUI _statusLabel;

    [Token(Token = "0x401412D")]
    [FieldOffset(Offset = "0xA8")]
    protected RaidPlayer _player;

    [Token(Token = "0x401412E")]
    [FieldOffset(Offset = "0xB0")]
    protected bool _yourPanel;

    [Token(Token = "0x401412F")]
    [FieldOffset(Offset = "0xB1")]
    protected bool _isFriendPanel;

    [Token(Token = "0x4014130")]
    [FieldOffset(Offset = "0xB2")]
    protected bool _isHovered;

    [Token(Token = "0x4014131")]
    [FieldOffset(Offset = "0xB8")]
    protected RaidPlayer _owner;

    [Token(Token = "0x140004BC")]
    public event Action<RaidPlayer, Vector2> OnPlayerClick
    {
        [Token(Token = "0x60179AD")]
        [Address(RVA = "0x17F41A0", Offset = "0x17F2BA0", VA = "0x1817F41A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179AD token=0x60179AD RVA=0x17F41A0"); }
        [Token(Token = "0x60179AE")]
        [Address(RVA = "0x17F42B0", Offset = "0x17F2CB0", VA = "0x1817F42B0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179AE token=0x60179AE RVA=0x17F42B0"); }
    }

    [Token(Token = "0x60179AF")]
    public abstract void Show(RaidPlayer player, UpdatableChatMember friendMember, string profileAid, BindableState<RaidPlayer> groupOwner);

    [Token(Token = "0x60179B0")]
    protected abstract void SetBackgroundImage(bool hover);

    [Token(Token = "0x60179B1")]
    [Address(RVA = "0x17F43C0", Offset = "0x17F2DC0", VA = "0x1817F43C0", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179B1 token=0x60179B1 RVA=0x17F43C0");
    }

    [Token(Token = "0x60179B2")]
    [Address(RVA = "0x17F43E0", Offset = "0x17F2DE0", VA = "0x1817F43E0", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179B2 token=0x60179B2 RVA=0x17F43E0");
    }

    [Token(Token = "0x60179B3")]
    [Address(RVA = "0x17F4400", Offset = "0x17F2E00", VA = "0x1817F4400", Slot = "21")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179B3 token=0x60179B3 RVA=0x17F4400");
    }

    [Token(Token = "0x60179B4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    public void OnPointerUp(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179B4 token=0x60179B4 RVA=0x6C2000");
    }

    [Token(Token = "0x60179B5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "23")]
    public void OnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179B5 token=0x60179B5 RVA=0x6C2000");
    }

    [Token(Token = "0x60179B6")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    protected AbstractGroupPlayerPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060179B6 token=0x60179B6 RVA=0xBD6320");
    }
}

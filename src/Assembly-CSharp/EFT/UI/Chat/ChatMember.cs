// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using ChatShared;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F25")]
public class ChatMember : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
    [Token(Token = "0x40146FA")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _playerNameLabel;

    [Token(Token = "0x40146FB")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private ChatSpecialIcon _specialIcon;

    [Token(Token = "0x40146FC")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x40146FD")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Image _backgroundImage;

    [Token(Token = "0x40146FE")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _muteIcon;

    [Token(Token = "0x40146FF")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _banIcon;

    [Token(Token = "0x4014700")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Image _steamIcon;

    [Token(Token = "0x4014701")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Color _defaultImageColor;

    [Token(Token = "0x4014702")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Color _hoveredImageColor;

    [Token(Token = "0x4014703")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Color _chosenHoverImageColor;

    [Token(Token = "0x4014704")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Color _chosenImageColor;

    [Token(Token = "0x4014705")]
    [FieldOffset(Offset = "0xE8")]
    private UpdatableChatMember _member;

    [Token(Token = "0x4014706")]
    [FieldOffset(Offset = "0xF0")]
    private Action<Vector2> _onClick;

    [Token(Token = "0x4014707")]
    [FieldOffset(Offset = "0xF8")]
    private bool _markedAsChosen;

    [Token(Token = "0x6018168")]
    [Address(RVA = "0x18862B0", Offset = "0x1884CB0", VA = "0x1818862B0")]
    public void Show(UpdatableChatMember member, UpdatableChatMember playerMember, bool active, Action<Vector2> onClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018168 token=0x6018168 RVA=0x18862B0");
    }

    [Token(Token = "0x6018169")]
    [Address(RVA = "0x1886970", Offset = "0x1885370", VA = "0x181886970")]
    public void MarkAsChosen(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018169 token=0x6018169 RVA=0x1886970");
    }

    [Token(Token = "0x601816A")]
    [Address(RVA = "0x18869D0", Offset = "0x18853D0", VA = "0x1818869D0", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601816A token=0x601816A RVA=0x18869D0");
    }

    [Token(Token = "0x601816B")]
    [Address(RVA = "0x1886A30", Offset = "0x1885430", VA = "0x181886A30", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601816B token=0x601816B RVA=0x1886A30");
    }

    [Token(Token = "0x601816C")]
    [Address(RVA = "0x1886A90", Offset = "0x1885490", VA = "0x181886A90", Slot = "21")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601816C token=0x601816C RVA=0x1886A90");
    }

    [Token(Token = "0x601816D")]
    [Address(RVA = "0x1886AE0", Offset = "0x18854E0", VA = "0x181886AE0")]
    public void UpdateIgnoreStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601816D token=0x601816D RVA=0x1886AE0");
    }

    [Token(Token = "0x601816E")]
    [Address(RVA = "0x1886B20", Offset = "0x1885520", VA = "0x181886B20")]
    private void SetBanStatus(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601816E token=0x601816E RVA=0x1886B20");
    }

    [Token(Token = "0x601816F")]
    [Address(RVA = "0x1886C20", Offset = "0x1885620", VA = "0x181886C20")]
    private void UpdateSteamIconVisibility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601816F token=0x601816F RVA=0x1886C20");
    }

    [Token(Token = "0x6018170")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ChatMember()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018170 token=0x6018170 RVA=0xBD6320");
    }
}

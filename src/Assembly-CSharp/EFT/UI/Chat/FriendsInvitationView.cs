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

[Token(Token = "0x2003F49")]
public class FriendsInvitationView : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
    [Token(Token = "0x4014810")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _playerNameLabel;

    [Token(Token = "0x4014811")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _backgroundImage;

    [Token(Token = "0x4014812")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _friendIcon;

    [Token(Token = "0x4014813")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private ChatSpecialIcon _icon;

    [Token(Token = "0x4014814")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Sprite _inputInvitation;

    [Token(Token = "0x4014815")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Sprite _outputInvitation;

    [Token(Token = "0x4014816")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Color _defaultImageColor;

    [Token(Token = "0x4014817")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Color _selectedImageColor;

    [Token(Token = "0x4014818")]
    [FieldOffset(Offset = "0xC0")]
    private UpdatableFriendsInvitation _invitation;

    [Token(Token = "0x4014819")]
    [FieldOffset(Offset = "0xC8")]
    private Action<UpdatableFriendsInvitation, Vector2> _onClick;

    [Token(Token = "0x601823A")]
    [Address(RVA = "0x18B9FB0", Offset = "0x18B89B0", VA = "0x1818B9FB0")]
    public void Show(UpdatableFriendsInvitation invitation, Action<UpdatableFriendsInvitation, Vector2> onClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601823A token=0x601823A RVA=0x18B9FB0");
    }

    [Token(Token = "0x601823B")]
    [Address(RVA = "0x18BA170", Offset = "0x18B8B70", VA = "0x1818BA170", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601823B token=0x601823B RVA=0x18BA170");
    }

    [Token(Token = "0x601823C")]
    [Address(RVA = "0x1803A00", Offset = "0x1802400", VA = "0x181803A00", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601823C token=0x601823C RVA=0x1803A00");
    }

    [Token(Token = "0x601823D")]
    [Address(RVA = "0x18BA1B0", Offset = "0x18B8BB0", VA = "0x1818BA1B0", Slot = "21")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601823D token=0x601823D RVA=0x18BA1B0");
    }

    [Token(Token = "0x601823E")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public FriendsInvitationView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601823E token=0x601823E RVA=0xBD6320");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003A12")]
public sealed class ProfileDisplayOptionView : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
    [Token(Token = "0x4012BD9")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x4012BDA")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private GameObject _emptyIcon;

    [Token(Token = "0x4012BDB")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x4012BDC")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Image _border;

    [Token(Token = "0x4012BDD")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Color _backgroundActiveColor;

    [Token(Token = "0x4012BDE")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Color _backgroundInactiveColor;

    [Token(Token = "0x4012BDF")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Color _borderActiveColor;

    [Token(Token = "0x4012BE0")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Color _borderInactiveColor;

    [Token(Token = "0x4012BE1")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4012BE2")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private HoverTooltipArea _tooltip;

    [Token(Token = "0x4012BE3")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private ProfileDisplayOption Option__BackingField;

    [Token(Token = "0x4012BE4")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Action<ProfileDisplayOptionView> m_OnClick;

    [Token(Token = "0x17003953")]
    public ProfileDisplayOption Option
    {
        [Token(Token = "0x6016356")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016356 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Option__BackingField;
        }
        [Token(Token = "0x6016357")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016357 token=0x6016357 RVA=0x722A40"); }
    }

    [Token(Token = "0x14000473")]
    public event Action<ProfileDisplayOptionView> OnClick
    {
        [Token(Token = "0x6016358")]
        [Address(RVA = "0x1604E20", Offset = "0x1603820", VA = "0x181604E20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016358 token=0x6016358 RVA=0x1604E20"); }
        [Token(Token = "0x6016359")]
        [Address(RVA = "0x1604F40", Offset = "0x1603940", VA = "0x181604F40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016359 token=0x6016359 RVA=0x1604F40"); }
    }

    [Token(Token = "0x601635A")]
    [Address(RVA = "0x1605060", Offset = "0x1603A60", VA = "0x181605060")]
    public void Show(ProfileDisplayOption option, bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601635A token=0x601635A RVA=0x1605060");
    }

    [Token(Token = "0x601635B")]
    [Address(RVA = "0x16054E0", Offset = "0x1603EE0", VA = "0x1816054E0")]
    public void SetSelected(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601635B token=0x601635B RVA=0x16054E0");
    }

    [Token(Token = "0x601635C")]
    [Address(RVA = "0x16056C0", Offset = "0x16040C0", VA = "0x1816056C0", Slot = "4")]
    public void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601635C token=0x601635C RVA=0x16056C0");
    }

    [Token(Token = "0x601635D")]
    [Address(RVA = "0x1605700", Offset = "0x1604100", VA = "0x181605700")]
    public void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601635D token=0x601635D RVA=0x1605700");
    }

    [Token(Token = "0x601635E")]
    [Address(RVA = "0x16057F0", Offset = "0x16041F0", VA = "0x1816057F0")]
    public ProfileDisplayOptionView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601635E token=0x601635E RVA=0x16057F0");
    }
}

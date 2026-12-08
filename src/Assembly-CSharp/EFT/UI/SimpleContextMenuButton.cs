// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20037F7")]
public class SimpleContextMenuButton : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x4012005")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4012006")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Button _button;

    [Token(Token = "0x4012007")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _backgroundImage;

    [Token(Token = "0x4012008")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Sprite _backgroundSprite;

    [Token(Token = "0x4012009")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Color _defaultBackgroundColor;

    [Token(Token = "0x401200A")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Color _selectedBackgroundColor;

    [Token(Token = "0x401200B")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Image _subMenuArrow;

    [Token(Token = "0x401200C")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    [CanBeNull]
    private RectTransform _singleInstanceParent;

    [Token(Token = "0x401200D")]
    [FieldOffset(Offset = "0xC0")]
    private Action _onClicked;

    [Token(Token = "0x401200E")]
    [FieldOffset(Offset = "0xC8")]
    private Action _onHover;

    [Token(Token = "0x401200F")]
    [FieldOffset(Offset = "0xD0")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x4012010")]
    [FieldOffset(Offset = "0xD8")]
    private bool _locked;

    [Token(Token = "0x4012011")]
    [FieldOffset(Offset = "0xD9")]
    private bool _displayTooltip;

    [Token(Token = "0x4012012")]
    [FieldOffset(Offset = "0xE0")]
    private string _lockReason;

    [Token(Token = "0x4012013")]
    [FieldOffset(Offset = "0xE8")]
    private bool _blocked;

    [Token(Token = "0x4012014")]
    [FieldOffset(Offset = "0xE9")]
    private bool _underCursor;

    [Token(Token = "0x4012015")]
    [FieldOffset(Offset = "0xEA")]
    private bool _shown;

    [Token(Token = "0x170037E3")]
    public bool SingleInstance
    {
        [Token(Token = "0x6015726")]
        [Address(RVA = "0x14DB5A0", Offset = "0x14D9FA0", VA = "0x1814DB5A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015726 token=0x6015726 RVA=0x14DB5A0"); }
    }

    [Token(Token = "0x170037E4")]
    public override Transform Transform
    {
        [Token(Token = "0x6015727")]
        [Address(RVA = "0x14DB670", Offset = "0x14DA070", VA = "0x1814DB670", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015727 token=0x6015727 RVA=0x14DB670"); }
    }

    [Token(Token = "0x170037E5")]
    public bool Blocked
    {
        [Token(Token = "0x6015728")]
        [Address(RVA = "0x14DB6A0", Offset = "0x14DA0A0", VA = "0x1814DB6A0")]
        get
        {
            // Reimplemented token=0x06015728 nativeRVA=0x14DB6A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._blocked;
        }
        [Token(Token = "0x6015729")]
        [Address(RVA = "0x14DB6B0", Offset = "0x14DA0B0", VA = "0x1814DB6B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015729 token=0x6015729 RVA=0x14DB6B0"); }
    }

    [Token(Token = "0x601572A")]
    [Address(RVA = "0x14DB710", Offset = "0x14DA110", VA = "0x1814DB710", Slot = "21")]
    public virtual void Show(
        string caption,
        string imageText,
        Sprite sprite,
        Action onClicked,
        Action onHover,
        bool subMenu = false,
        bool hideIcon = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601572A token=0x601572A RVA=0x14DB710");
    }

    [Token(Token = "0x601572B")]
    [Address(RVA = "0x14DBC10", Offset = "0x14DA610", VA = "0x1814DBC10")]
    public void SetButtonInteraction(IResult interactionState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601572B token=0x601572B RVA=0x14DBC10");
    }

    [Token(Token = "0x601572C")]
    [Address(RVA = "0x14DBEC0", Offset = "0x14DA8C0", VA = "0x1814DBEC0", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601572C token=0x601572C RVA=0x14DBEC0");
    }

    [Token(Token = "0x601572D")]
    [Address(RVA = "0x14DBFA0", Offset = "0x14DA9A0", VA = "0x1814DBFA0", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601572D token=0x601572D RVA=0x14DBFA0");
    }

    [Token(Token = "0x601572E")]
    [Address(RVA = "0x14DC030", Offset = "0x14DAA30", VA = "0x1814DC030", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601572E token=0x601572E RVA=0x14DC030");
    }

    [Token(Token = "0x601572F")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public SimpleContextMenuButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601572F token=0x601572F RVA=0xBD6320");
    }

    [Token(Token = "0x6015730")]
    [Address(RVA = "0x14DC310", Offset = "0x14DAD10", VA = "0x1814DC310")]
    [CompilerGenerated]
    private void _003CShow_003Eb__24_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015730 token=0x6015730 RVA=0x14DC310");
    }
}

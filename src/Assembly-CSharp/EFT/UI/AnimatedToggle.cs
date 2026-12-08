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

[Token(Token = "0x2003C45")]
public sealed class AnimatedToggle : Toggle
{
    [Token(Token = "0x40137C9")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private string _onTrigger;

    [Token(Token = "0x40137CA")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    private string _offTrigger;

    [Token(Token = "0x40137CB")]
    [FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private Action m_OnMouseDown;

    [Token(Token = "0x17003A46")]
    public string OnTrigger
    {
        [Token(Token = "0x6016EA1")]
        [Address(RVA = "0x723220", Offset = "0x721C20", VA = "0x180723220")]
        get
        {
            // Reimplemented token=0x06016EA1 nativeRVA=0x723220.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._onTrigger;
        }
        [Token(Token = "0x6016EA2")]
        [Address(RVA = "0x723230", Offset = "0x721C30", VA = "0x180723230")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EA2 token=0x6016EA2 RVA=0x723230"); }
    }

    [Token(Token = "0x17003A47")]
    public string OffTrigger
    {
        [Token(Token = "0x6016EA3")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290")]
        get
        {
            // Reimplemented token=0x06016EA3 nativeRVA=0x723290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._offTrigger;
        }
        [Token(Token = "0x6016EA4")]
        [Address(RVA = "0x7232A0", Offset = "0x721CA0", VA = "0x1807232A0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EA4 token=0x6016EA4 RVA=0x7232A0"); }
    }

    [Token(Token = "0x17003A48")]
    internal bool IsToggled
    {
        [Token(Token = "0x6016EAA")]
        [Address(RVA = "0x702E20", Offset = "0x701820", VA = "0x180702E20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EAA token=0x6016EAA RVA=0x702E20"); }
        [Token(Token = "0x6016EAB")]
        [Address(RVA = "0x1742A40", Offset = "0x1741440", VA = "0x181742A40")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EAB token=0x6016EAB RVA=0x1742A40"); }
    }

    [Token(Token = "0x14000493")]
    public event Action OnMouseDown
    {
        [Token(Token = "0x6016E9F")]
        [Address(RVA = "0x17425C0", Offset = "0x1740FC0", VA = "0x1817425C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E9F token=0x6016E9F RVA=0x17425C0"); }
        [Token(Token = "0x6016EA0")]
        [Address(RVA = "0x17426C0", Offset = "0x17410C0", VA = "0x1817426C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EA0 token=0x6016EA0 RVA=0x17426C0"); }
    }

    [Token(Token = "0x6016EA5")]
    [Address(RVA = "0x17427C0", Offset = "0x17411C0", VA = "0x1817427C0", Slot = "32")]
    public override void OnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EA5 token=0x6016EA5 RVA=0x17427C0");
    }

    [Token(Token = "0x6016EA6")]
    [Address(RVA = "0x1742810", Offset = "0x1741210", VA = "0x181742810", Slot = "34")]
    public override void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EA6 token=0x6016EA6 RVA=0x1742810");
    }

    [Token(Token = "0x6016EA7")]
    [Address(RVA = "0x1742840", Offset = "0x1741240", VA = "0x181742840", Slot = "35")]
    public override void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EA7 token=0x6016EA7 RVA=0x1742840");
    }

    [Token(Token = "0x6016EA8")]
    [Address(RVA = "0x1742860", Offset = "0x1741260", VA = "0x181742860", Slot = "4")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EA8 token=0x6016EA8 RVA=0x1742860");
    }

    [Token(Token = "0x6016EA9")]
    [Address(RVA = "0x17429C0", Offset = "0x17413C0", VA = "0x1817429C0", Slot = "5")]
    protected override void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EA9 token=0x6016EA9 RVA=0x17429C0");
    }

    [Token(Token = "0x6016EAC")]
    [Address(RVA = "0x1742A90", Offset = "0x1741490", VA = "0x181742A90")]
    public void ToggleSilent(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EAC token=0x6016EAC RVA=0x1742A90");
    }

    [Token(Token = "0x6016EAD")]
    [Address(RVA = "0x1742AE0", Offset = "0x17414E0", VA = "0x181742AE0")]
    public void TriggerAnimation(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EAD token=0x6016EAD RVA=0x1742AE0");
    }

    [Token(Token = "0x6016EAE")]
    [Address(RVA = "0x1742B10", Offset = "0x1741510", VA = "0x181742B10")]
    private void TriggerAnimation(string triggerName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EAE token=0x6016EAE RVA=0x1742B10");
    }

    [Token(Token = "0x6016EAF")]
    [Address(RVA = "0x1742E00", Offset = "0x1741800", VA = "0x181742E00", Slot = "49")]
    public override void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EAF token=0x6016EAF RVA=0x1742E00");
    }

    [Token(Token = "0x6016EB0")]
    [Address(RVA = "0x1742E90", Offset = "0x1741890", VA = "0x181742E90", Slot = "25")]
    protected override void InstantClearState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EB0 token=0x6016EB0 RVA=0x1742E90");
    }

    [Token(Token = "0x6016EB1")]
    [Address(RVA = "0x1742F40", Offset = "0x1741940", VA = "0x181742F40")]
    public AnimatedToggle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EB1 token=0x6016EB1 RVA=0x1742F40");
    }
}

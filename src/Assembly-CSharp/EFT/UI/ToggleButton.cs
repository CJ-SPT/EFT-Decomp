// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003CFF")]
[UsedImplicitly]
[ExecuteInEditMode]
public sealed class ToggleButton : UIElement, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
{
    [Token(Token = "0x4013B1C")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _image;

    [Token(Token = "0x4013B1D")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Sprite _onSprite;

    [Token(Token = "0x4013B1E")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Sprite _offSprite;

    [Token(Token = "0x4013B1F")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Graphic _labelOn;

    [Token(Token = "0x4013B20")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Graphic _labelOff;

    [Token(Token = "0x4013B21")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private bool _interactable;

    [Token(Token = "0x4013B22")]
    [FieldOffset(Offset = "0x99")]
    [SerializeField]
    private bool _isOn;

    [Token(Token = "0x4013B23")]
    [FieldOffset(Offset = "0xA0")]
    private CanvasGroup _canvasGroup;

    [NonSerialized]
    [Token(Token = "0x4013B24")]
    [FieldOffset(Offset = "0xA8")]
    public readonly BindableEvent<bool> OnToggle;

    [Token(Token = "0x17003AC7")]
    public bool IsOn
    {
        [Token(Token = "0x60172F0")]
        [Address(RVA = "0xDC9720", Offset = "0xDC8120", VA = "0x180DC9720")]
        get
        {
            // Reimplemented token=0x060172F0 nativeRVA=0xDC9720.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isOn;
        }
        [Token(Token = "0x60172F1")]
        [Address(RVA = "0x1781DB0", Offset = "0x17807B0", VA = "0x181781DB0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172F1 token=0x60172F1 RVA=0x1781DB0"); }
    }

    [Token(Token = "0x17003AC8")]
    public bool Interactable
    {
        [Token(Token = "0x60172F2")]
        [Address(RVA = "0x72C1C0", Offset = "0x72ABC0", VA = "0x18072C1C0")]
        get
        {
            // Reimplemented token=0x060172F2 nativeRVA=0x72C1C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._interactable;
        }
        [Token(Token = "0x60172F3")]
        [Address(RVA = "0x1781DD0", Offset = "0x17807D0", VA = "0x181781DD0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172F3 token=0x60172F3 RVA=0x1781DD0"); }
    }

    [Token(Token = "0x17003AC9")]
    private CanvasGroup CanvasGroup
    {
        [Token(Token = "0x60172F4")]
        [Address(RVA = "0x1781FB0", Offset = "0x17809B0", VA = "0x181781FB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172F4 token=0x60172F4 RVA=0x1781FB0"); }
    }

    [Token(Token = "0x60172F5")]
    [Address(RVA = "0x1782110", Offset = "0x1780B10", VA = "0x181782110")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172F5 token=0x60172F5 RVA=0x1782110");
    }

    [Token(Token = "0x60172F6")]
    [Address(RVA = "0x1782110", Offset = "0x1780B10", VA = "0x181782110")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172F6 token=0x60172F6 RVA=0x1782110");
    }

    [Token(Token = "0x60172F7")]
    [Address(RVA = "0x1782120", Offset = "0x1780B20", VA = "0x181782120")]
    public void SetValueSilently(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172F7 token=0x60172F7 RVA=0x1782120");
    }

    [Token(Token = "0x60172F8")]
    [Address(RVA = "0x1782130", Offset = "0x1780B30", VA = "0x181782130")]
    private void UpdateValue(bool notify = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172F8 token=0x60172F8 RVA=0x1782130");
    }

    [Token(Token = "0x60172F9")]
    [Address(RVA = "0x1782360", Offset = "0x1780D60", VA = "0x181782360", Slot = "19")]
    private void UnityEngine_002EEventSystems_002EIPointerClickHandler_002EOnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172F9 token=0x60172F9 RVA=0x1782360");
    }

    [Token(Token = "0x60172FA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    private void UnityEngine_002EEventSystems_002EIPointerDownHandler_002EOnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172FA token=0x60172FA RVA=0x6C2000");
    }

    [Token(Token = "0x60172FB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    private void UnityEngine_002EEventSystems_002EIPointerUpHandler_002EOnPointerUp(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172FB token=0x60172FB RVA=0x6C2000");
    }

    [Token(Token = "0x60172FC")]
    [Address(RVA = "0x1782390", Offset = "0x1780D90", VA = "0x181782390")]
    public ToggleButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172FC token=0x60172FC RVA=0x1782390");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003C8A")]
[RequireComponent(typeof(Graphic))]
[RequireComponent(typeof(RectTransform))]
public sealed class UIDragComponent : UIBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler
{
    [Token(Token = "0x40138EE")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private RectTransform _target;

    [Token(Token = "0x40138EF")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private bool _putOnTop;

    [Token(Token = "0x40138F0")]
    [FieldOffset(Offset = "0x2C")]
    private Vector2 _startDelta;

    [Token(Token = "0x601705F")]
    [Address(RVA = "0x17548A0", Offset = "0x17532A0", VA = "0x1817548A0")]
    public void Init(RectTransform target, bool putOnTop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601705F token=0x601705F RVA=0x17548A0");
    }

    [Token(Token = "0x6017060")]
    [Address(RVA = "0x1754930", Offset = "0x1753330", VA = "0x181754930", Slot = "4")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017060 token=0x6017060 RVA=0x1754930");
    }

    [Token(Token = "0x6017061")]
    [Address(RVA = "0x1754970", Offset = "0x1753370", VA = "0x181754970", Slot = "5")]
    protected override void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017061 token=0x6017061 RVA=0x1754970");
    }

    [Token(Token = "0x6017062")]
    [Address(RVA = "0x1754A40", Offset = "0x1753440", VA = "0x181754A40", Slot = "7")]
    protected override void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017062 token=0x6017062 RVA=0x1754A40");
    }

    [Token(Token = "0x6017063")]
    [Address(RVA = "0x1754930", Offset = "0x1753330", VA = "0x181754930")]
    private void ScreenSizeUpdateHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017063 token=0x6017063 RVA=0x1754930");
    }

    [Token(Token = "0x6017064")]
    [Address(RVA = "0x1754AE0", Offset = "0x17534E0", VA = "0x181754AE0")]
    private bool CheckTarget(bool showError = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017064 token=0x6017064 RVA=0x1754AE0");
    }

    [Token(Token = "0x6017065")]
    [Address(RVA = "0x1754C50", Offset = "0x1753650", VA = "0x181754C50", Slot = "17")]
    private void UnityEngine_002EEventSystems_002EIDragHandler_002EOnDrag(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017065 token=0x6017065 RVA=0x1754C50");
    }

    [Token(Token = "0x6017066")]
    [Address(RVA = "0x1754D70", Offset = "0x1753770", VA = "0x181754D70", Slot = "18")]
    private void UnityEngine_002EEventSystems_002EIBeginDragHandler_002EOnBeginDrag(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017066 token=0x6017066 RVA=0x1754D70");
    }

    [Token(Token = "0x6017067")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public UIDragComponent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017067 token=0x6017067 RVA=0x6C3700");
    }
}

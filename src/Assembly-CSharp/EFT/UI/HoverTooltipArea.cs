// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003AD2")]
public class HoverTooltipArea : HoverTooltipAreaBase, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IDisposable
{
    [Token(Token = "0x4012FA1")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string _message;

    [Token(Token = "0x4012FA2")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _delay;

    [Token(Token = "0x4012FA3")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private bool _limitTooltipWidth;

    [Token(Token = "0x4012FA4")]
    [FieldOffset(Offset = "0x2D")]
    [SerializeField]
    private bool _customOffset;

    [Token(Token = "0x4012FA5")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Vector2 _offset;

    [Token(Token = "0x4012FA6")]
    [FieldOffset(Offset = "0x38")]
    private Func<string> _messageGetter;

    [Token(Token = "0x4012FA7")]
    [FieldOffset(Offset = "0x40")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x4012FA8")]
    [FieldOffset(Offset = "0x48")]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4012FA9")]
    [FieldOffset(Offset = "0x50")]
    private bool _rawText;

    [Token(Token = "0x4012FAA")]
    [FieldOffset(Offset = "0x58")]
    private CancellationToken _cancellationToken;

    [Token(Token = "0x170039AA")]
    private float? TooltipWidthLimit
    {
        [Token(Token = "0x60166F6")]
        [Address(RVA = "0x1658990", Offset = "0x1657390", VA = "0x181658990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166F6 token=0x60166F6 RVA=0x1658990"); }
    }

    [Token(Token = "0x170039AB")]
    private string RawMessage
    {
        [Token(Token = "0x60166F7")]
        [Address(RVA = "0x16589F0", Offset = "0x16573F0", VA = "0x1816589F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166F7 token=0x60166F7 RVA=0x16589F0"); }
    }

    [Token(Token = "0x170039AC")]
    private string Message
    {
        [Token(Token = "0x60166F8")]
        [Address(RVA = "0x1658A20", Offset = "0x1657420", VA = "0x181658A20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166F8 token=0x60166F8 RVA=0x1658A20"); }
    }

    [Token(Token = "0x170039AD")]
    private bool Active
    {
        [Token(Token = "0x60166F9")]
        [Address(RVA = "0x1658AF0", Offset = "0x16574F0", VA = "0x181658AF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166F9 token=0x60166F9 RVA=0x1658AF0"); }
    }

    [Token(Token = "0x170039AE")]
    public CanvasGroup CanvasGroup
    {
        [Token(Token = "0x60166FA")]
        [Address(RVA = "0x1658B80", Offset = "0x1657580", VA = "0x181658B80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166FA token=0x60166FA RVA=0x1658B80"); }
    }

    [Token(Token = "0x60166FB")]
    [Address(RVA = "0x1658CD0", Offset = "0x16576D0", VA = "0x181658CD0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166FB token=0x60166FB RVA=0x1658CD0");
    }

    [Token(Token = "0x60166FC")]
    [Address(RVA = "0x1658F20", Offset = "0x1657920", VA = "0x181658F20")]
    public void Init(SimpleTooltip tooltip, string text, bool rawText = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166FC token=0x60166FC RVA=0x1658F20");
    }

    [Token(Token = "0x60166FD")]
    [Address(RVA = "0x1658FB0", Offset = "0x16579B0", VA = "0x181658FB0")]
    public void Init(SimpleTooltip tooltip, Func<string> textGetter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166FD token=0x60166FD RVA=0x1658FB0");
    }

    [Token(Token = "0x60166FE")]
    [Address(RVA = "0x1659020", Offset = "0x1657A20", VA = "0x181659020", Slot = "4")]
    public override void SetMessageText(string text, bool rawText = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166FE token=0x60166FE RVA=0x1659020");
    }

    [Token(Token = "0x60166FF")]
    [Address(RVA = "0x1659100", Offset = "0x1657B00", VA = "0x181659100", Slot = "5")]
    public override void SetMessageText(Func<string> textGetter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166FF token=0x60166FF RVA=0x1659100");
    }

    [Token(Token = "0x6016700")]
    [Address(RVA = "0x16591F0", Offset = "0x1657BF0", VA = "0x1816591F0")]
    public void SetUnlockStatus(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016700 token=0x6016700 RVA=0x16591F0");
    }

    [Token(Token = "0x6016701")]
    [Address(RVA = "0x16592A0", Offset = "0x1657CA0", VA = "0x1816592A0", Slot = "6")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016701 token=0x6016701 RVA=0x16592A0");
    }

    [Token(Token = "0x6016702")]
    [Address(RVA = "0x16592F0", Offset = "0x1657CF0", VA = "0x1816592F0", Slot = "7")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016702 token=0x6016702 RVA=0x16592F0");
    }

    [Token(Token = "0x6016703")]
    [Address(RVA = "0x1659300", Offset = "0x1657D00", VA = "0x181659300")]
    private void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016703 token=0x6016703 RVA=0x1659300");
    }

    [Token(Token = "0x6016704")]
    [Address(RVA = "0x1659520", Offset = "0x1657F20", VA = "0x181659520")]
    public void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016704 token=0x6016704 RVA=0x1659520");
    }

    [Token(Token = "0x6016705")]
    [Address(RVA = "0x16592F0", Offset = "0x1657CF0", VA = "0x1816592F0")]
    private void OnApplicationFocus(bool inFocus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016705 token=0x6016705 RVA=0x16592F0");
    }

    [Token(Token = "0x6016706")]
    [Address(RVA = "0x16592F0", Offset = "0x1657CF0", VA = "0x1816592F0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016706 token=0x6016706 RVA=0x16592F0");
    }

    [Token(Token = "0x6016707")]
    [Address(RVA = "0x16592F0", Offset = "0x1657CF0", VA = "0x1816592F0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016707 token=0x6016707 RVA=0x16592F0");
    }

    [Token(Token = "0x6016708")]
    [Address(RVA = "0x16596C0", Offset = "0x16580C0", VA = "0x1816596C0")]
    public HoverTooltipArea()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016708 token=0x6016708 RVA=0x16596C0");
    }
}

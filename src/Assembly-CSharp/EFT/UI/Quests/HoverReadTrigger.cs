// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Quests;

[Token(Token = "0x2003DD1")]
public sealed class HoverReadTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x4013F41")]
    private const float HOVER_READ_DELAY_SECONDS = 0.1f;

    [Token(Token = "0x4013F42")]
    [FieldOffset(Offset = "0x20")]
    private readonly BindableEvent _onRead;

    [Token(Token = "0x4013F43")]
    [FieldOffset(Offset = "0x28")]
    private double? _hoverStartTime;

    [Token(Token = "0x17003B6A")]
    public IBindableEvent OnRead
    {
        [Token(Token = "0x60177BC")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177BC token=0x60177BC RVA=0x710A10"); }
    }

    [Token(Token = "0x60177BD")]
    [Address(RVA = "0x17CA470", Offset = "0x17C8E70", VA = "0x1817CA470", Slot = "4")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177BD token=0x60177BD RVA=0x17CA470");
    }

    [Token(Token = "0x60177BE")]
    [Address(RVA = "0x17CA530", Offset = "0x17C8F30", VA = "0x1817CA530", Slot = "5")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177BE token=0x60177BE RVA=0x17CA530");
    }

    [Token(Token = "0x60177BF")]
    [Address(RVA = "0x17CA540", Offset = "0x17C8F40", VA = "0x1817CA540")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177BF token=0x60177BF RVA=0x17CA540");
    }

    [Token(Token = "0x60177C0")]
    [Address(RVA = "0x17CA650", Offset = "0x17C9050", VA = "0x1817CA650")]
    public HoverReadTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177C0 token=0x60177C0 RVA=0x17CA650");
    }
}

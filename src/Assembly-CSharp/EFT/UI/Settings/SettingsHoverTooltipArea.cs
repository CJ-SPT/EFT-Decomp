// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Settings;

[Token(Token = "0x2003D54")]
public sealed class SettingsHoverTooltipArea : HoverTooltipAreaBase, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x4013C8D")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private SettingsTooltipData _tooltipData;

    [Token(Token = "0x4013C8E")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private SettingsTooltip _tooltip;

    [Token(Token = "0x60174C9")]
    [Address(RVA = "0x17471C0", Offset = "0x1745BC0", VA = "0x1817471C0")]
    public void SetValues(SettingsTooltipData tooltipData, SettingsTooltip tooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174C9 token=0x60174C9 RVA=0x17471C0");
    }

    [Token(Token = "0x60174CA")]
    [Address(RVA = "0x179B5A0", Offset = "0x1799FA0", VA = "0x18179B5A0", Slot = "6")]
    public void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174CA token=0x60174CA RVA=0x179B5A0");
    }

    [Token(Token = "0x60174CB")]
    [Address(RVA = "0x179B750", Offset = "0x179A150", VA = "0x18179B750", Slot = "7")]
    public void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174CB token=0x60174CB RVA=0x179B750");
    }

    [Token(Token = "0x60174CC")]
    [Address(RVA = "0x179B840", Offset = "0x179A240", VA = "0x18179B840")]
    private void OnApplicationFocus(bool inFocus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174CC token=0x60174CC RVA=0x179B840");
    }

    [Token(Token = "0x60174CD")]
    [Address(RVA = "0x179B840", Offset = "0x179A240", VA = "0x18179B840")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174CD token=0x60174CD RVA=0x179B840");
    }

    [Token(Token = "0x60174CE")]
    [Address(RVA = "0x179B940", Offset = "0x179A340", VA = "0x18179B940", Slot = "4")]
    public override void SetMessageText(string text, bool rawText = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174CE token=0x60174CE RVA=0x179B940");
    }

    [Token(Token = "0x60174CF")]
    [Address(RVA = "0x179B9A0", Offset = "0x179A3A0", VA = "0x18179B9A0", Slot = "5")]
    public override void SetMessageText(Func<string> textGetter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174CF token=0x60174CF RVA=0x179B9A0");
    }

    [Token(Token = "0x60174D0")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SettingsHoverTooltipArea()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174D0 token=0x60174D0 RVA=0x6C3700");
    }
}

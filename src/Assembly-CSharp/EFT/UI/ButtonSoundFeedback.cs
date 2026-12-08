// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003704")]
public class ButtonSoundFeedback : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerClickHandler
{
    [Token(Token = "0x40119D7")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool _onPointerEnterSound;

    [Token(Token = "0x40119D8")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private EUISoundType _hoverSound;

    [Token(Token = "0x40119D9")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private bool _onPointerClickSound;

    [Token(Token = "0x40119DA")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private EUISoundType _clickSound;

    [Token(Token = "0x601513E")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
    protected virtual bool CanPlaySound()
    {
        // Reimplemented token=0x0601513E nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x601513F")]
    [Address(RVA = "0x1465F80", Offset = "0x1464980", VA = "0x181465F80")]
    protected void PlayClickSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601513F token=0x601513F RVA=0x1465F80");
    }

    [Token(Token = "0x6015140")]
    [Address(RVA = "0x1466040", Offset = "0x1464A40", VA = "0x181466040", Slot = "4")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015140 token=0x6015140 RVA=0x1466040");
    }

    [Token(Token = "0x6015141")]
    [Address(RVA = "0x1465F80", Offset = "0x1464980", VA = "0x181465F80", Slot = "7")]
    public virtual void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015141 token=0x6015141 RVA=0x1465F80");
    }

    [Token(Token = "0x6015142")]
    [Address(RVA = "0x1466100", Offset = "0x1464B00", VA = "0x181466100")]
    public ButtonSoundFeedback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015142 token=0x6015142 RVA=0x1466100");
    }
}

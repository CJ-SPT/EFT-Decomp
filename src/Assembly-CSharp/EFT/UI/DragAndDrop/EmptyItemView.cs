// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EEA")]
public sealed class EmptyItemView : UIElement, IPointerDownHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Token(Token = "0x40145B6")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CanvasGroup _highlight;

    [Token(Token = "0x40145B7")]
    [FieldOffset(Offset = "0x78")]
    private ModdingSelectableItemContext _itemContext;

    [Token(Token = "0x40145B8")]
    [FieldOffset(Offset = "0x80")]
    private bool _interactable;

    [Token(Token = "0x17003C46")]
    public bool Interactable
    {
        [Token(Token = "0x6017F58")]
        [Address(RVA = "0xA53B50", Offset = "0xA52550", VA = "0x180A53B50")]
        get
        {
            // Reimplemented token=0x06017F58 nativeRVA=0xA53B50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._interactable;
        }
        [Token(Token = "0x6017F59")]
        [Address(RVA = "0x185E710", Offset = "0x185D110", VA = "0x18185E710")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F59 token=0x6017F59 RVA=0x185E710"); }
    }

    [Token(Token = "0x6017F5A")]
    [Address(RVA = "0x185E760", Offset = "0x185D160", VA = "0x18185E760")]
    public void Show(ModdingSelectableItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F5A token=0x6017F5A RVA=0x185E760");
    }

    [Token(Token = "0x6017F5B")]
    [Address(RVA = "0x185E820", Offset = "0x185D220", VA = "0x18185E820", Slot = "19")]
    private void UnityEngine_002EEventSystems_002EIPointerDownHandler_002EOnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F5B token=0x6017F5B RVA=0x185E820");
    }

    [Token(Token = "0x6017F5C")]
    [Address(RVA = "0x185E870", Offset = "0x185D270", VA = "0x18185E870", Slot = "20")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F5C token=0x6017F5C RVA=0x185E870");
    }

    [Token(Token = "0x6017F5D")]
    [Address(RVA = "0x185E8B0", Offset = "0x185D2B0", VA = "0x18185E8B0", Slot = "21")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F5D token=0x6017F5D RVA=0x185E8B0");
    }

    [Token(Token = "0x6017F5E")]
    [Address(RVA = "0x185E8F0", Offset = "0x185D2F0", VA = "0x18185E8F0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F5E token=0x6017F5E RVA=0x185E8F0");
    }

    [Token(Token = "0x6017F5F")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public EmptyItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F5F token=0x6017F5F RVA=0xBD6320");
    }
}

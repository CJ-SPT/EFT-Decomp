// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using EFT.InputSystem;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Gestures;

[Token(Token = "0x2003F8C")]
public abstract class GestureBaseItem : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
    [Token(Token = "0x2003F8D")]
    public struct PointerClick
    {
        [Token(Token = "0x40149C1")]
        [FieldOffset(Offset = "0x0")]
        public int ItemIndex;

        [Token(Token = "0x40149C2")]
        [FieldOffset(Offset = "0x4")]
        public Vector2 Position;

        [Token(Token = "0x40149C3")]
        [FieldOffset(Offset = "0xC")]
        public PointerEventData.InputButton Button;
    }

    [NonSerialized]
    [Token(Token = "0x40149BF")]
    [FieldOffset(Offset = "0x70")]
    public readonly BindableEvent<PointerClick> OnPointerClicked;

    [Token(Token = "0x40149C0")]
    [FieldOffset(Offset = "0x78")]
    private bool _isUnderPointer;

    [Token(Token = "0x17003CA6")]
    public bool IsUnderPointer
    {
        [Token(Token = "0x60183C2")]
        [Address(RVA = "0xA8CCC0", Offset = "0xA8B6C0", VA = "0x180A8CCC0")]
        get
        {
            // Reimplemented token=0x060183C2 nativeRVA=0xA8CCC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isUnderPointer;
        }
        [Token(Token = "0x60183C3")]
        [Address(RVA = "0x18DB2C0", Offset = "0x18D9CC0", VA = "0x1818DB2C0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183C3 token=0x60183C3 RVA=0x18DB2C0"); }
    }

    [Token(Token = "0x17003CA7")]
    public abstract int ItemIndex
    {
        [Token(Token = "0x60183C4")]
        get;
    }

    [Token(Token = "0x60183C5")]
    [Address(RVA = "0x18DB2E0", Offset = "0x18D9CE0", VA = "0x1818DB2E0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183C5 token=0x60183C5 RVA=0x18DB2E0");
    }

    [Token(Token = "0x60183C6")]
    [Address(RVA = "0x18DB310", Offset = "0x18D9D10", VA = "0x1818DB310")]
    protected void ShowInternal(ECommand command, int index, string caption)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183C6 token=0x60183C6 RVA=0x18DB310");
    }

    [Token(Token = "0x60183C7")]
    protected abstract void BindUpdatedHandler(GesturesMenu.UpdatedGestureBind bind);

    [Token(Token = "0x60183C8")]
    protected abstract void UnderPointerChanged(bool isUnderPointer);

    [Token(Token = "0x60183C9")]
    [Address(RVA = "0x18DB6D0", Offset = "0x18DA0D0", VA = "0x1818DB6D0", Slot = "19")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183C9 token=0x60183C9 RVA=0x18DB6D0");
    }

    [Token(Token = "0x60183CA")]
    [Address(RVA = "0x18DB2E0", Offset = "0x18D9CE0", VA = "0x1818DB2E0", Slot = "20")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183CA token=0x60183CA RVA=0x18DB2E0");
    }

    [Token(Token = "0x60183CB")]
    [Address(RVA = "0x18DB700", Offset = "0x18DA100", VA = "0x1818DB700", Slot = "21")]
    private void UnityEngine_002EEventSystems_002EIPointerClickHandler_002EOnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183CB token=0x60183CB RVA=0x18DB700");
    }

    [Token(Token = "0x60183CC")]
    [Address(RVA = "0x18DB7E0", Offset = "0x18DA1E0", VA = "0x1818DB7E0")]
    protected GestureBaseItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183CC token=0x60183CC RVA=0x18DB7E0");
    }
}

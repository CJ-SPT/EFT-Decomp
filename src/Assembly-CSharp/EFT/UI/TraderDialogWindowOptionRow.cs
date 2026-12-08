// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Dialogs;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003D06")]
[UsedImplicitly]
public class TraderDialogWindowOptionRow : UIElement, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Token(Token = "0x2003D07")]
    [CompilerGenerated]
    private sealed class _003CCheckSelectedStateCoroutine_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4013B55")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4013B56")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4013B57")]
        [FieldOffset(Offset = "0x20")]
        public TraderDialogWindowOptionRow _003C_003E4__this;

        [Token(Token = "0x17003ACD")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x601732D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601732D token=0x601732D RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003ACE")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601732F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601732F token=0x601732F RVA=0x765DD0"); }
        }

        [Token(Token = "0x601732A")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCheckSelectedStateCoroutine_003Ed__10(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601732A token=0x601732A RVA=0x6C2010");
        }

        [Token(Token = "0x601732B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601732B token=0x601732B RVA=0x6C2000");
        }

        [Token(Token = "0x601732C")]
        [Address(RVA = "0x17870D0", Offset = "0x1785AD0", VA = "0x1817870D0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601732C token=0x601732C RVA=0x17870D0");
        }

        [Token(Token = "0x601732E")]
        [Address(RVA = "0x1787280", Offset = "0x1785C80", VA = "0x181787280", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601732E token=0x601732E RVA=0x1787280");
        }
    }

    [Token(Token = "0x4013B4E")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _text;

    [Token(Token = "0x4013B4F")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x4013B50")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x4013B51")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Color _defaultTextColor;

    [Token(Token = "0x4013B52")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Color _selectedTextColor;

    [Token(Token = "0x4013B53")]
    [FieldOffset(Offset = "0xA8")]
    private BaseTraderDialogLine _dialogLine;

    [Token(Token = "0x4013B54")]
    [FieldOffset(Offset = "0xB0")]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x17003ACC")]
    private CanvasGroup CanvasGroup
    {
        [Token(Token = "0x6017321")]
        [Address(RVA = "0x1786640", Offset = "0x1785040", VA = "0x181786640")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017321 token=0x6017321 RVA=0x1786640"); }
    }

    [Token(Token = "0x6017322")]
    [Address(RVA = "0x17867A0", Offset = "0x17851A0", VA = "0x1817867A0")]
    public void Show(BaseTraderDialogLine line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017322 token=0x6017322 RVA=0x17867A0");
    }

    [Token(Token = "0x6017323")]
    [Address(RVA = "0x1786D70", Offset = "0x1785770", VA = "0x181786D70")]
    [IteratorStateMachine(typeof(_003CCheckSelectedStateCoroutine_003Ed__10))]
    private IEnumerator CheckSelectedStateCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017323 token=0x6017323 RVA=0x1786D70");
    }

    [Token(Token = "0x6017324")]
    [Address(RVA = "0x1786E10", Offset = "0x1785810", VA = "0x181786E10")]
    private void SetSelectedState(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017324 token=0x6017324 RVA=0x1786E10");
    }

    [Token(Token = "0x6017325")]
    [Address(RVA = "0x1786EC0", Offset = "0x17858C0", VA = "0x181786EC0")]
    private void Block()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017325 token=0x6017325 RVA=0x1786EC0");
    }

    [Token(Token = "0x6017326")]
    [Address(RVA = "0x1786ED0", Offset = "0x17858D0", VA = "0x181786ED0", Slot = "19")]
    private void UnityEngine_002EEventSystems_002EIPointerClickHandler_002EOnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017326 token=0x6017326 RVA=0x1786ED0");
    }

    [Token(Token = "0x6017327")]
    [Address(RVA = "0x1786F80", Offset = "0x1785980", VA = "0x181786F80", Slot = "20")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017327 token=0x6017327 RVA=0x1786F80");
    }

    [Token(Token = "0x6017328")]
    [Address(RVA = "0x1786EC0", Offset = "0x17858C0", VA = "0x181786EC0", Slot = "21")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017328 token=0x6017328 RVA=0x1786EC0");
    }

    [Token(Token = "0x6017329")]
    [Address(RVA = "0x1787020", Offset = "0x1785A20", VA = "0x181787020")]
    public TraderDialogWindowOptionRow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017329 token=0x6017329 RVA=0x1787020");
    }
}

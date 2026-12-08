// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InputSystem;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003738")]
public sealed class ButtonShortcutInputNode : UIInputNode
{
    [Token(Token = "0x2003739")]
    [CompilerGenerated]
    private sealed class _003CActivateAfterFeedback_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011B32")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011B33")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011B34")]
        [FieldOffset(Offset = "0x20")]
        public ButtonShortcutInputNode _003C_003E4__this;

        [Token(Token = "0x4011B35")]
        [FieldOffset(Offset = "0x28")]
        public PointerEventData eventData;

        [Token(Token = "0x17003759")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60152A3")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152A3 token=0x60152A3 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700375A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60152A5")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152A5 token=0x60152A5 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60152A0")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CActivateAfterFeedback_003Ed__12(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152A0 token=0x60152A0 RVA=0x6C2010");
        }

        [Token(Token = "0x60152A1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152A1 token=0x60152A1 RVA=0x6C2000");
        }

        [Token(Token = "0x60152A2")]
        [Address(RVA = "0x14846F0", Offset = "0x14830F0", VA = "0x1814846F0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152A2 token=0x60152A2 RVA=0x14846F0");
        }

        [Token(Token = "0x60152A4")]
        [Address(RVA = "0x14848F0", Offset = "0x14832F0", VA = "0x1814848F0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060152A4 token=0x60152A4 RVA=0x14848F0");
        }
    }

    [Token(Token = "0x4011B2B")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Button _button;

    [Token(Token = "0x4011B2C")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private ECommand _command;

    [Token(Token = "0x4011B2D")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TextMeshProUGUI _keyLabel;

    [Token(Token = "0x4011B2E")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private EGameKey _key;

    [Token(Token = "0x4011B2F")]
    [FieldOffset(Offset = "0xA0")]
    private readonly BindableEvent _onActivated;

    [Token(Token = "0x4011B30")]
    [FieldOffset(Offset = "0xA8")]
    private bool _activationScheduled;

    [Token(Token = "0x4011B31")]
    [FieldOffset(Offset = "0xB0")]
    private ButtonFeedback _buttonFeedback;

    [Token(Token = "0x17003758")]
    public IBindableEvent OnActivated
    {
        [Token(Token = "0x6015298")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015298 token=0x6015298 RVA=0x702D50"); }
    }

    [Token(Token = "0x6015299")]
    [Address(RVA = "0x1483A60", Offset = "0x1482460", VA = "0x181483A60")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015299 token=0x6015299 RVA=0x1483A60");
    }

    [Token(Token = "0x601529A")]
    [Address(RVA = "0x1483B00", Offset = "0x1482500", VA = "0x181483B00", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601529A token=0x601529A RVA=0x1483B00");
    }

    [Token(Token = "0x601529B")]
    [Address(RVA = "0x1483F90", Offset = "0x1482990", VA = "0x181483F90")]
    private void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601529B token=0x601529B RVA=0x1483F90");
    }

    [Token(Token = "0x601529C")]
    [Address(RVA = "0x1483FD0", Offset = "0x14829D0", VA = "0x181483FD0")]
    [IteratorStateMachine(typeof(_003CActivateAfterFeedback_003Ed__12))]
    private IEnumerator ActivateAfterFeedback(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601529C token=0x601529C RVA=0x1483FD0");
    }

    [Token(Token = "0x601529D")]
    [Address(RVA = "0x14840D0", Offset = "0x1482AD0", VA = "0x1814840D0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601529D token=0x601529D RVA=0x14840D0");
    }

    [Token(Token = "0x601529E")]
    [Address(RVA = "0x1484630", Offset = "0x1483030", VA = "0x181484630")]
    public ButtonShortcutInputNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601529E token=0x601529E RVA=0x1484630");
    }

    [Token(Token = "0x601529F")]
    [Address(RVA = "0x14846D0", Offset = "0x14830D0", VA = "0x1814846D0")]
    [CompilerGenerated]
    private bool _003COnEnable_003Eb__13_0(KeyGroup x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601529F token=0x601529F RVA=0x14846D0");
    }
}

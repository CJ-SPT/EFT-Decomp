// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.AnimationSequencePlayer;

[Token(Token = "0x20042DA")]
public class SubtitleHandler : MonoBehaviour
{
    [Token(Token = "0x20042DB")]
    [CompilerGenerated]
    private sealed class _003CDisplayRoutine_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x401591A")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401591B")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x401591C")]
        [FieldOffset(Offset = "0x20")]
        public SubtitleHandler _003C_003E4__this;

        [Token(Token = "0x401591D")]
        [FieldOffset(Offset = "0x28")]
        public string text;

        [Token(Token = "0x17003F49")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6019596")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019596 token=0x6019596 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003F4A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6019598")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019598 token=0x6019598 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6019593")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CDisplayRoutine_003Ed__6(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019593 token=0x6019593 RVA=0x6C2010");
        }

        [Token(Token = "0x6019594")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019594 token=0x6019594 RVA=0x6C2000");
        }

        [Token(Token = "0x6019595")]
        [Address(RVA = "0x1A49C50", Offset = "0x1A48650", VA = "0x181A49C50", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019595 token=0x6019595 RVA=0x1A49C50");
        }

        [Token(Token = "0x6019597")]
        [Address(RVA = "0x1A49D70", Offset = "0x1A48770", VA = "0x181A49D70", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019597 token=0x6019597 RVA=0x1A49D70");
        }
    }

    [Token(Token = "0x4015917")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private RectTransform _layoutRoot;

    [Token(Token = "0x4015918")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private TMP_Text _subtitle;

    [Token(Token = "0x4015919")]
    [FieldOffset(Offset = "0x30")]
    private Coroutine _displayRoutine;

    [Token(Token = "0x601958E")]
    [Address(RVA = "0x1A49620", Offset = "0x1A48020", VA = "0x181A49620")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601958E token=0x601958E RVA=0x1A49620");
    }

    [Token(Token = "0x601958F")]
    [Address(RVA = "0x1A497D0", Offset = "0x1A481D0", VA = "0x181A497D0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601958F token=0x601958F RVA=0x1A497D0");
    }

    [Token(Token = "0x6019590")]
    [Address(RVA = "0x1A49960", Offset = "0x1A48360", VA = "0x181A49960")]
    private void SequencePlayerOnOnSubtitleChanged(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019590 token=0x6019590 RVA=0x1A49960");
    }

    [Token(Token = "0x6019591")]
    [Address(RVA = "0x1A49B50", Offset = "0x1A48550", VA = "0x181A49B50")]
    [IteratorStateMachine(typeof(_003CDisplayRoutine_003Ed__6))]
    private IEnumerator DisplayRoutine(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019591 token=0x6019591 RVA=0x1A49B50");
    }

    [Token(Token = "0x6019592")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SubtitleHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019592 token=0x6019592 RVA=0x6C3700");
    }
}

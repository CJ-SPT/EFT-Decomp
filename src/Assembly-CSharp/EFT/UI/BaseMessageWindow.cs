// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DG.Tweening;
using EFT.InputSystem;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003CB8")]
public abstract class BaseMessageWindow : DialogWindow<DialogWindowContext>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003CB9")]
    [CompilerGenerated]
    private struct _003CAnimateText_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x40139BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40139BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40139C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BaseMessageWindow _003C_003E4__this;

        [Token(Token = "0x40139C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Color color;

        [Token(Token = "0x40139C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<Tween> _003C_003Eu__1;

        [Token(Token = "0x6017140")]
        [Address(RVA = "0x1761E70", Offset = "0x1760870", VA = "0x181761E70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017140 token=0x6017140 RVA=0x1761E70");
        }

        [Token(Token = "0x6017141")]
        [Address(RVA = "0x17622A0", Offset = "0x1760CA0", VA = "0x1817622A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017141 token=0x6017141 RVA=0x17622A0");
        }
    }

    [Token(Token = "0x2003CBA")]
    [CompilerGenerated]
    private sealed class _003CCo_WaitForReaction_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40139C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40139C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40139C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DateTime endTime;

        [Token(Token = "0x40139C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BaseMessageWindow _003C_003E4__this;

        [Token(Token = "0x40139C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action onFinished;

        [Token(Token = "0x17003A98")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6017145")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017145 token=0x6017145 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003A99")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6017147")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017147 token=0x6017147 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6017142")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_WaitForReaction_003Ed__10(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017142 token=0x6017142 RVA=0x6C2010");
        }

        [Token(Token = "0x6017143")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017143 token=0x6017143 RVA=0x6C2000");
        }

        [Token(Token = "0x6017144")]
        [Address(RVA = "0x1762300", Offset = "0x1760D00", VA = "0x181762300", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017144 token=0x6017144 RVA=0x1762300");
        }

        [Token(Token = "0x6017146")]
        [Address(RVA = "0x1762650", Offset = "0x1761050", VA = "0x181762650", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017146 token=0x6017146 RVA=0x1762650");
        }
    }

    [Token(Token = "0x40139B9")]
    private const float ANIMATE_DURATION = 0.15f;

    [Token(Token = "0x40139BA")]
    private const int ANIMATE_LOOPS_COUNT = 8;

    [Token(Token = "0x40139BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private TextMeshProUGUI _message;

    [Token(Token = "0x40139BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private Coroutine _waitForReactionCoroutine;

    [Token(Token = "0x40139BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private string _description;

    [Token(Token = "0x17003A97")]
    public TextAlignmentOptions MessageAlignment
    {
        [Token(Token = "0x6017139")]
        [Address(RVA = "0x17615F0", Offset = "0x175FFF0", VA = "0x1817615F0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017139 token=0x6017139 RVA=0x17615F0"); }
    }

    [Token(Token = "0x601713A")]
    [Address(RVA = "0x1761650", Offset = "0x1760050", VA = "0x181761650")]
    protected DialogWindowContext Show(
        string title,
        string message,
        bool canShowCloseButton,
        float time = 0f,
        bool exitActsAsAccept = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601713A token=0x601713A RVA=0x1761650");
    }

    [Token(Token = "0x601713B")]
    [Address(RVA = "0x1761940", Offset = "0x1760340", VA = "0x181761940")]
    protected void SetMessage(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601713B token=0x601713B RVA=0x1761940");
    }

    [Token(Token = "0x601713C")]
    [Address(RVA = "0x1761A90", Offset = "0x1760490", VA = "0x181761A90")]
    [AsyncStateMachine(typeof(_003CAnimateText_003Ed__9))]
    protected Task AnimateText(Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601713C token=0x601713C RVA=0x1761A90");
    }

    [Token(Token = "0x601713D")]
    [Address(RVA = "0x1761C60", Offset = "0x1760660", VA = "0x181761C60")]
    [IteratorStateMachine(typeof(_003CCo_WaitForReaction_003Ed__10))]
    private IEnumerator Co_WaitForReaction(DateTime endTime, [CanBeNull] Action onFinished)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601713D token=0x601713D RVA=0x1761C60");
    }

    [Token(Token = "0x601713E")]
    [Address(RVA = "0x1761D70", Offset = "0x1760770", VA = "0x181761D70", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601713E token=0x601713E RVA=0x1761D70");
    }

    [Token(Token = "0x601713F")]
    [Address(RVA = "0x14D7640", Offset = "0x14D6040", VA = "0x1814D7640")]
    protected BaseMessageWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601713F token=0x601713F RVA=0x14D7640");
    }
}

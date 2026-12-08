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
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20036E8")]
public abstract class BattleUITimerPanel : BattleUIPanel
{
    [Token(Token = "0x20036E9")]
    [CompilerGenerated]
    private sealed class _003CCo_Countdown_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011952")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011953")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011954")]
        [FieldOffset(Offset = "0x20")]
        public BattleUITimerPanel _003C_003E4__this;

        [Token(Token = "0x4011955")]
        [FieldOffset(Offset = "0x28")]
        public float time;

        [Token(Token = "0x4011956")]
        [FieldOffset(Offset = "0x30")]
        public string localizationKey;

        [Token(Token = "0x4011957")]
        [FieldOffset(Offset = "0x38")]
        private TMP_Text _003CtimerLabel_003E5__2;

        [Token(Token = "0x4011958")]
        [FieldOffset(Offset = "0x40")]
        private bool _003ClayoutReady_003E5__3;

        [Token(Token = "0x17003709")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x601506E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601506E token=0x601506E RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700370A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6015070")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015070 token=0x6015070 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601506B")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_Countdown_003Ed__9(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601506B token=0x601506B RVA=0x6C2010");
        }

        [Token(Token = "0x601506C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601506C token=0x601506C RVA=0x6C2000");
        }

        [Token(Token = "0x601506D")]
        [Address(RVA = "0x145CE00", Offset = "0x145B800", VA = "0x18145CE00", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601506D token=0x601506D RVA=0x145CE00");
        }

        [Token(Token = "0x601506F")]
        [Address(RVA = "0x145D1E0", Offset = "0x145BBE0", VA = "0x18145D1E0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601506F token=0x601506F RVA=0x145D1E0");
        }
    }

    [Token(Token = "0x4011950")]
    [FieldOffset(Offset = "0x78")]
    private Coroutine _showInfoPanelCoroutine;

    [Token(Token = "0x4011951")]
    [FieldOffset(Offset = "0x80")]
    private Coroutine _countdownCoroutine;

    [Token(Token = "0x17003707")]
    protected abstract TMP_Text TimerLabel
    {
        [Token(Token = "0x6015062")]
        get;
    }

    [Token(Token = "0x17003708")]
    protected abstract LayoutElement LayoutElement
    {
        [Token(Token = "0x6015063")]
        get;
    }

    [Token(Token = "0x6015064")]
    [Address(RVA = "0x145C6A0", Offset = "0x145B0A0", VA = "0x18145C6A0")]
    protected void ShowPanel(float fadeDelay, float fadeSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015064 token=0x6015064 RVA=0x145C6A0");
    }

    [Token(Token = "0x6015065")]
    [Address(RVA = "0x145C760", Offset = "0x145B160", VA = "0x18145C760")]
    protected void ShowCountdownPanel(string localizationKey, float duration, float fadeDelay, float fadeSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015065 token=0x6015065 RVA=0x145C760");
    }

    [Token(Token = "0x6015066")]
    [Address(RVA = "0x145C8F0", Offset = "0x145B2F0", VA = "0x18145C8F0")]
    private void StopActiveCoroutines()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015066 token=0x6015066 RVA=0x145C8F0");
    }

    [Token(Token = "0x6015067")]
    [Address(RVA = "0x145C9F0", Offset = "0x145B3F0", VA = "0x18145C9F0")]
    [IteratorStateMachine(typeof(_003CCo_Countdown_003Ed__9))]
    private IEnumerator Co_Countdown(string localizationKey, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015067 token=0x6015067 RVA=0x145C9F0");
    }

    [Token(Token = "0x6015068")]
    [Address(RVA = "0x145CB10", Offset = "0x145B510", VA = "0x18145CB10")]
    private void UpdateLayout(string localizationKey, float time, TMP_Text timerLabel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015068 token=0x6015068 RVA=0x145CB10");
    }

    [Token(Token = "0x6015069")]
    [Address(RVA = "0x145CDB0", Offset = "0x145B7B0", VA = "0x18145CDB0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015069 token=0x6015069 RVA=0x145CDB0");
    }

    [Token(Token = "0x601506A")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    protected BattleUITimerPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601506A token=0x601506A RVA=0xBD6320");
    }
}

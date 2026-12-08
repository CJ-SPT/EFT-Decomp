// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI.BattleTimer;

[Token(Token = "0x2003E17")]
public sealed class MainTimerPanel : TimerPanel
{
    [Token(Token = "0x2003E18")]
    [CompilerGenerated]
    private sealed class _003CCo_HideTimer_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40140F7")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40140F8")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40140F9")]
        [FieldOffset(Offset = "0x20")]
        public MainTimerPanel _003C_003E4__this;

        [Token(Token = "0x40140FA")]
        [FieldOffset(Offset = "0x28")]
        public Action callback;

        [Token(Token = "0x17003B96")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6017962")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017962 token=0x6017962 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003B97")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6017964")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017964 token=0x6017964 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601795F")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_HideTimer_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601795F token=0x601795F RVA=0x6C2010");
        }

        [Token(Token = "0x6017960")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017960 token=0x6017960 RVA=0x6C2000");
        }

        [Token(Token = "0x6017961")]
        [Address(RVA = "0x17EFC20", Offset = "0x17EE620", VA = "0x1817EFC20", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017961 token=0x6017961 RVA=0x17EFC20");
        }

        [Token(Token = "0x6017963")]
        [Address(RVA = "0x17EFDB0", Offset = "0x17EE7B0", VA = "0x1817EFDB0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017963 token=0x6017963 RVA=0x17EFDB0");
        }
    }

    [Token(Token = "0x40140F1")]
    private const int FORCE_SHOW_TIMER_THRESHOLD = 600;

    [Token(Token = "0x40140F2")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x40140F3")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI _currentState;

    [Token(Token = "0x40140F4")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Color _warningColor;

    [Token(Token = "0x40140F5")]
    [FieldOffset(Offset = "0xC8")]
    private EMainTimerState _state;

    [Token(Token = "0x40140F6")]
    [FieldOffset(Offset = "0xCC")]
    public bool ForcePull;

    [Token(Token = "0x17003B95")]
    protected override bool DisplayTime
    {
        [Token(Token = "0x6017955")]
        [Address(RVA = "0x17EF610", Offset = "0x17EE010", VA = "0x1817EF610", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017955 token=0x6017955 RVA=0x17EF610"); }
    }

    [Token(Token = "0x6017956")]
    [Address(RVA = "0x17EF710", Offset = "0x17EE110", VA = "0x1817EF710")]
    public void Show(DateTime dateTime, StringBuilder stringBuilder, EMainTimerState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017956 token=0x6017956 RVA=0x17EF710");
    }

    [Token(Token = "0x6017957")]
    [Address(RVA = "0x17EF720", Offset = "0x17EE120", VA = "0x1817EF720")]
    public void SetState(EMainTimerState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017957 token=0x6017957 RVA=0x17EF720");
    }

    [Token(Token = "0x6017958")]
    [Address(RVA = "0x17EF740", Offset = "0x17EE140", VA = "0x1817EF740", Slot = "21")]
    protected override void OnLocaleUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017958 token=0x6017958 RVA=0x17EF740");
    }

    [Token(Token = "0x6017959")]
    [Address(RVA = "0x17EF8F0", Offset = "0x17EE2F0", VA = "0x1817EF8F0", Slot = "22")]
    protected override void UpdateTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017959 token=0x6017959 RVA=0x17EF8F0");
    }

    [Token(Token = "0x601795A")]
    [Address(RVA = "0x17EFAB0", Offset = "0x17EE4B0", VA = "0x1817EFAB0")]
    public void DisplayTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601795A token=0x601795A RVA=0x17EFAB0");
    }

    [Token(Token = "0x601795B")]
    [Address(RVA = "0x17EFAF0", Offset = "0x17EE4F0", VA = "0x1817EFAF0")]
    public void HideTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601795B token=0x601795B RVA=0x17EFAF0");
    }

    [Token(Token = "0x601795C")]
    [Address(RVA = "0x1670B20", Offset = "0x166F520", VA = "0x181670B20")]
    public void HideRaidTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601795C token=0x601795C RVA=0x1670B20");
    }

    [Token(Token = "0x601795D")]
    [Address(RVA = "0x17EFB20", Offset = "0x17EE520", VA = "0x1817EFB20")]
    [IteratorStateMachine(typeof(_003CCo_HideTimer_003Ed__15))]
    public IEnumerator Co_HideTimer(Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601795D token=0x601795D RVA=0x17EFB20");
    }

    [Token(Token = "0x601795E")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public MainTimerPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601795E token=0x601795E RVA=0xBD6320");
    }
}

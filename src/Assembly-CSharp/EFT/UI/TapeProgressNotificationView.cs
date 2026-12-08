// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Communications;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20039D6")]
public class TapeProgressNotificationView : BaseNotificationView, INotificationView<NotificationTapeProgress>
{
    [Token(Token = "0x20039D7")]
    [CompilerGenerated]
    private sealed class _003CStartTimer_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4012A6B")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4012A6C")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4012A6D")]
        [FieldOffset(Offset = "0x20")]
        public TapeProgressNotificationView _003C_003E4__this;

        [Token(Token = "0x17003935")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60161FE")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161FE token=0x60161FE RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003936")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6016200")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016200 token=0x6016200 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60161FB")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CStartTimer_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161FB token=0x60161FB RVA=0x6C2010");
        }

        [Token(Token = "0x60161FC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161FC token=0x60161FC RVA=0x6C2000");
        }

        [Token(Token = "0x60161FD")]
        [Address(RVA = "0x15E71B0", Offset = "0x15E5BB0", VA = "0x1815E71B0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161FD token=0x60161FD RVA=0x15E71B0");
        }

        [Token(Token = "0x60161FF")]
        [Address(RVA = "0x15E73C0", Offset = "0x15E5DC0", VA = "0x1815E73C0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161FF token=0x60161FF RVA=0x15E73C0");
        }
    }

    [Token(Token = "0x4012A60")]
    private const string TIME_FORMAT = "mm\\:ss";

    [Token(Token = "0x4012A61")]
    private const string DURATION_KEY = "Tapes/Playback{0}{1}";

    [Token(Token = "0x4012A62")]
    private const string BINDING_KEY = "Tapes/StopKey{0}";

    [Token(Token = "0x4012A63")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private TMP_Text _tapeNameLabel;

    [Token(Token = "0x4012A64")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private TMP_Text _timerLabel;

    [Token(Token = "0x4012A65")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private TMP_Text _keyLabel;

    [Token(Token = "0x4012A66")]
    [FieldOffset(Offset = "0x100")]
    private string _totalTimeStr;

    [Token(Token = "0x4012A67")]
    [FieldOffset(Offset = "0x108")]
    private Coroutine _timerCoroutine;

    [Token(Token = "0x4012A68")]
    [FieldOffset(Offset = "0x110")]
    private float _timer;

    [Token(Token = "0x4012A69")]
    [FieldOffset(Offset = "0x114")]
    private float _totalTime;

    [Token(Token = "0x4012A6A")]
    [FieldOffset(Offset = "0x118")]
    private NotificationTapeProgress _source;

    [Token(Token = "0x17003934")]
    public override bool ReturnToPool
    {
        [Token(Token = "0x60161F3")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "20")]
        get
        {
            // Reimplemented token=0x060161F3 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x60161F4")]
    [Address(RVA = "0x15E68E0", Offset = "0x15E52E0", VA = "0x1815E68E0", Slot = "22")]
    public void Init(NotificationTapeProgress notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161F4 token=0x60161F4 RVA=0x15E68E0");
    }

    [Token(Token = "0x60161F5")]
    [Address(RVA = "0x15E6D30", Offset = "0x15E5730", VA = "0x1815E6D30", Slot = "21")]
    protected override float GetHeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161F5 token=0x60161F5 RVA=0x15E6D30");
    }

    [Token(Token = "0x60161F6")]
    [Address(RVA = "0x15E6E20", Offset = "0x15E5820", VA = "0x1815E6E20")]
    [IteratorStateMachine(typeof(_003CStartTimer_003Ed__15))]
    private IEnumerator StartTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161F6 token=0x60161F6 RVA=0x15E6E20");
    }

    [Token(Token = "0x60161F7")]
    [Address(RVA = "0x15E6EC0", Offset = "0x15E58C0", VA = "0x1815E6EC0")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161F7 token=0x60161F7 RVA=0x15E6EC0");
    }

    [Token(Token = "0x60161F8")]
    [Address(RVA = "0x15E6F80", Offset = "0x15E5980", VA = "0x1815E6F80", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161F8 token=0x60161F8 RVA=0x15E6F80");
    }

    [Token(Token = "0x60161F9")]
    [Address(RVA = "0x15E7050", Offset = "0x15E5A50", VA = "0x1815E7050")]
    private string GetTimeString(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161F9 token=0x60161F9 RVA=0x15E7050");
    }

    [Token(Token = "0x60161FA")]
    [Address(RVA = "0x15E7160", Offset = "0x15E5B60", VA = "0x1815E7160")]
    public TapeProgressNotificationView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161FA token=0x60161FA RVA=0x15E7160");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001EE5")]
public class RaidTimerAnnouncementController : MonoBehaviour
{
    [Token(Token = "0x2001EE6")]
    [CompilerGenerated]
    private sealed class _003CTimerCheckCoroutine_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400B4E1")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400B4E2")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400B4E3")]
        [FieldOffset(Offset = "0x20")]
        public RaidTimerAnnouncementController _003C_003E4__this;

        [Token(Token = "0x17001D23")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600C799")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C799 token=0x600C799 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001D24")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600C79B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C79B token=0x600C79B RVA=0x765DD0"); }
        }

        [Token(Token = "0x600C796")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CTimerCheckCoroutine_003Ed__11(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C796 token=0x600C796 RVA=0x6C2010");
        }

        [Token(Token = "0x600C797")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C797 token=0x600C797 RVA=0x6C2000");
        }

        [Token(Token = "0x600C798")]
        [Address(RVA = "0xA77B20", Offset = "0xA76520", VA = "0x180A77B20", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C798 token=0x600C798 RVA=0xA77B20");
        }

        [Token(Token = "0x600C79A")]
        [Address(RVA = "0xA77D60", Offset = "0xA76760", VA = "0x180A77D60", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C79A token=0x600C79A RVA=0xA77D60");
        }
    }

    [Token(Token = "0x400B4DB")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float _timePointMS;

    [Token(Token = "0x400B4DC")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _announcementId;

    [Token(Token = "0x400B4DD")]
    [FieldOffset(Offset = "0x30")]
    private bool _hasTriggered;

    [Token(Token = "0x400B4DE")]
    [FieldOffset(Offset = "0x31")]
    private bool _isInitialized;

    [Token(Token = "0x400B4DF")]
    [FieldOffset(Offset = "0x38")]
    private Coroutine _timerCheckCoroutine;

    [Token(Token = "0x400B4E0")]
    [FieldOffset(Offset = "0x40")]
    private readonly WaitForSeconds _checkInterval;

    [Token(Token = "0x600C78C")]
    [Address(RVA = "0xA77140", Offset = "0xA75B40", VA = "0x180A77140")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C78C token=0x600C78C RVA=0xA77140");
    }

    [Token(Token = "0x600C78D")]
    [Address(RVA = "0xA77260", Offset = "0xA75C60", VA = "0x180A77260")]
    private void AfterGameStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C78D token=0x600C78D RVA=0xA77260");
    }

    [Token(Token = "0x600C78E")]
    [Address(RVA = "0xA77260", Offset = "0xA75C60", VA = "0x180A77260")]
    private void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C78E token=0x600C78E RVA=0xA77260");
    }

    [Token(Token = "0x600C78F")]
    [Address(RVA = "0xA773C0", Offset = "0xA75DC0", VA = "0x180A773C0")]
    private bool TryGetRemainingTime(out float remainingTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C78F token=0x600C78F RVA=0xA773C0");
    }

    [Token(Token = "0x600C790")]
    [Address(RVA = "0xA77540", Offset = "0xA75F40", VA = "0x180A77540")]
    private void MarkPassedTimePoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C790 token=0x600C790 RVA=0xA77540");
    }

    [Token(Token = "0x600C791")]
    [Address(RVA = "0xA77580", Offset = "0xA75F80", VA = "0x180A77580")]
    [IteratorStateMachine(typeof(_003CTimerCheckCoroutine_003Ed__11))]
    private IEnumerator TimerCheckCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C791 token=0x600C791 RVA=0xA77580");
    }

    [Token(Token = "0x600C792")]
    [Address(RVA = "0xA77620", Offset = "0xA76020", VA = "0x180A77620")]
    private void CheckTimePoint(float remainingTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C792 token=0x600C792 RVA=0xA77620");
    }

    [Token(Token = "0x600C793")]
    [Address(RVA = "0xA77780", Offset = "0xA76180", VA = "0x180A77780")]
    private void TriggerAnnouncement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C793 token=0x600C793 RVA=0xA77780");
    }

    [Token(Token = "0x600C794")]
    [Address(RVA = "0xA778B0", Offset = "0xA762B0", VA = "0x180A778B0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C794 token=0x600C794 RVA=0xA778B0");
    }

    [Token(Token = "0x600C795")]
    [Address(RVA = "0xA779E0", Offset = "0xA763E0", VA = "0x180A779E0")]
    public RaidTimerAnnouncementController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C795 token=0x600C795 RVA=0xA779E0");
    }
}

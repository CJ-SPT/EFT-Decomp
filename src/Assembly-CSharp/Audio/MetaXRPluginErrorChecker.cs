// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio;

[Token(Token = "0x20010C9")]
[Obfuscation(Exclude = true)]
public class MetaXRPluginErrorChecker : MonoBehaviour
{
    [Token(Token = "0x20010CA")]
    [CompilerGenerated]
    private sealed class _003CCheckVolumeCoroutine_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400677E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400677F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006780")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MetaXRPluginErrorChecker _003C_003E4__this;

        [Token(Token = "0x170010DA")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006ECC")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ECC token=0x6006ECC RVA=0x765DD0"); }
        }

        [Token(Token = "0x170010DB")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006ECE")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ECE token=0x6006ECE RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006EC9")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCheckVolumeCoroutine_003Ed__24(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EC9 token=0x6006EC9 RVA=0x6C2010");
        }

        [Token(Token = "0x6006ECA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ECA token=0x6006ECA RVA=0x6C2000");
        }

        [Token(Token = "0x6006ECB")]
        [Address(RVA = "0x21ACF20", Offset = "0x21AB920", VA = "0x1821ACF20", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ECB token=0x6006ECB RVA=0x21ACF20");
        }

        [Token(Token = "0x6006ECD")]
        [Address(RVA = "0x21AD300", Offset = "0x21ABD00", VA = "0x1821AD300", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ECD token=0x6006ECD RVA=0x21AD300");
        }
    }

    [Token(Token = "0x20010CB")]
    [CompilerGenerated]
    private sealed class _003CProcessFallback_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006781")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4006782")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006783")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MetaXRPluginErrorChecker _003C_003E4__this;

        [Token(Token = "0x4006784")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action callback;

        [Token(Token = "0x4006785")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private bool _003CisTriggeredByGuard_003E5__2;

        [Token(Token = "0x170010DC")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006ED2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ED2 token=0x6006ED2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170010DD")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006ED4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ED4 token=0x6006ED4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006ECF")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CProcessFallback_003Ed__25(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ECF token=0x6006ECF RVA=0x6C2010");
        }

        [Token(Token = "0x6006ED0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ED0 token=0x6006ED0 RVA=0x6C2000");
        }

        [Token(Token = "0x6006ED1")]
        [Address(RVA = "0x21AD340", Offset = "0x21ABD40", VA = "0x1821AD340", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ED1 token=0x6006ED1 RVA=0x21AD340");
        }

        [Token(Token = "0x6006ED3")]
        [Address(RVA = "0x21AD8E0", Offset = "0x21AC2E0", VA = "0x1821AD8E0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ED3 token=0x6006ED3 RVA=0x21AD8E0");
        }
    }

    [Token(Token = "0x4006768")]
    private const int INVALID_CHECKS_TO_FALLBACK = 2;

    [Token(Token = "0x4006769")]
    private const float SILENCE_SECONDS_TO_REPORT = 5f;

    [Token(Token = "0x400676A")]
    private const float SILENCE_AMPLITUDE = 1E-06f;

    [Token(Token = "0x400676B")]
    private const float GUARD_HEARTBEAT_DELAY_SECONDS = 5f;

    [Token(Token = "0x400676C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public float checkCooldown;

    [Token(Token = "0x400676D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    public bool hardResetEnabled;

    [Token(Token = "0x400676E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public float resetWaitTime;

    [Token(Token = "0x400676F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly AudioSignalGuard _signalGuard;

    [Token(Token = "0x4006770")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private bool _isReverbDisabledFallback;

    [Token(Token = "0x4006771")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    private int _invalidChecksInRow;

    [Token(Token = "0x4006772")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private bool _isMetaOutputBlocked;

    [Token(Token = "0x4006773")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x41")]
    private bool _isBlockedBeforeMetaReported;

    [Token(Token = "0x4006774")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x42")]
    private bool _isBlockedMasterReported;

    [Token(Token = "0x4006775")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private float _guardHeartbeatCheckTime;

    [Token(Token = "0x4006776")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private float _silenceStartTime;

    [Token(Token = "0x4006777")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private bool _isSilenceReported;

    [Token(Token = "0x4006778")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4D")]
    private bool _isEnabled;

    [Token(Token = "0x4006779")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private Coroutine _checkCoroutine;

    [Token(Token = "0x400677A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private float _nextCheckTime;

    [Token(Token = "0x400677B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private double _currentOutputVolume;

    [Token(Token = "0x400677C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private double _currentTimeDelta;

    [Token(Token = "0x400677D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly float[] _samples;

    [Token(Token = "0x6006EBB")]
    [Address(RVA = "0x21AB9D0", Offset = "0x21AA3D0", VA = "0x1821AB9D0")]
    public void SetActive(bool checkEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EBB token=0x6006EBB RVA=0x21AB9D0");
    }

    [Token(Token = "0x6006EBC")]
    [Address(RVA = "0x21ABD20", Offset = "0x21AA720", VA = "0x1821ABD20")]
    public void ResetFallback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EBC token=0x6006EBC RVA=0x21ABD20");
    }

    [Token(Token = "0x6006EBD")]
    [Address(RVA = "0x21ABE50", Offset = "0x21AA850", VA = "0x1821ABE50")]
    [IteratorStateMachine(typeof(_003CCheckVolumeCoroutine_003Ed__24))]
    private IEnumerator CheckVolumeCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EBD token=0x6006EBD RVA=0x21ABE50");
    }

    [Token(Token = "0x6006EBE")]
    [Address(RVA = "0x21ABEF0", Offset = "0x21AA8F0", VA = "0x1821ABEF0")]
    [IteratorStateMachine(typeof(_003CProcessFallback_003Ed__25))]
    private IEnumerator ProcessFallback([Optional] Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EBE token=0x6006EBE RVA=0x21ABEF0");
    }

    [Token(Token = "0x6006EBF")]
    [Address(RVA = "0x21ABFF0", Offset = "0x21AA9F0", VA = "0x1821ABFF0")]
    private void UpdateSignalGuardReport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EBF token=0x6006EBF RVA=0x21ABFF0");
    }

    [Token(Token = "0x6006EC0")]
    [Address(RVA = "0x21AC0E0", Offset = "0x21AAAE0", VA = "0x1821AC0E0")]
    private void ReportIdleGuards()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EC0 token=0x6006EC0 RVA=0x21AC0E0");
    }

    [Token(Token = "0x6006EC1")]
    [Address(RVA = "0x21AC2E0", Offset = "0x21AACE0", VA = "0x1821AC2E0")]
    private void ReportBlockedSignal(AudioSignalGuard.ESlot slot, ref bool isReported, string place)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EC1 token=0x6006EC1 RVA=0x21AC2E0");
    }

    [Token(Token = "0x6006EC2")]
    [Address(RVA = "0x21AC4B0", Offset = "0x21AAEB0", VA = "0x1821AC4B0")]
    private bool IsOutputInvalid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EC2 token=0x6006EC2 RVA=0x21AC4B0");
    }

    [Token(Token = "0x6006EC3")]
    [Address(RVA = "0x21AC4E0", Offset = "0x21AAEE0", VA = "0x1821AC4E0")]
    private void UpdateSilenceReport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EC3 token=0x6006EC3 RVA=0x21AC4E0");
    }

    [Token(Token = "0x6006EC4")]
    [Address(RVA = "0x21AC7B0", Offset = "0x21AB1B0", VA = "0x1821AC7B0")]
    private bool IsUnexpectedSilence()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EC4 token=0x6006EC4 RVA=0x21AC7B0");
    }

    [Token(Token = "0x6006EC5")]
    [Address(RVA = "0x21AC8B0", Offset = "0x21AB2B0", VA = "0x1821AC8B0")]
    private void UpdateAudioData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EC5 token=0x6006EC5 RVA=0x21AC8B0");
    }

    [Token(Token = "0x6006EC6")]
    [Address(RVA = "0x21ACAE0", Offset = "0x21AB4E0", VA = "0x1821ACAE0")]
    private void UpdateTimeDelta()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EC6 token=0x6006EC6 RVA=0x21ACAE0");
    }

    [Token(Token = "0x6006EC7")]
    [Address(RVA = "0x21ACBA0", Offset = "0x21AB5A0", VA = "0x1821ACBA0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EC7 token=0x6006EC7 RVA=0x21ACBA0");
    }

    [Token(Token = "0x6006EC8")]
    [Address(RVA = "0x21ACC50", Offset = "0x21AB650", VA = "0x1821ACC50")]
    public MetaXRPluginErrorChecker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EC8 token=0x6006EC8 RVA=0x21ACC50");
    }
}

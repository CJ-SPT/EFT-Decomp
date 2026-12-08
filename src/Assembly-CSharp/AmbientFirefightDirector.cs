// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Audio.AuxiliaryAudioUtils;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B01")]
public class AmbientFirefightDirector : MonoBehaviour
{
    [Token(Token = "0x2000B02")]
    [CompilerGenerated]
    private sealed class _003CCO_Ticker_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4004275")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4004276")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4004277")]
        [FieldOffset(Offset = "0x20")]
        public AmbientFirefightDirector _003C_003E4__this;

        [Token(Token = "0x17000C19")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6004DF1")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DF1 token=0x6004DF1 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000C1A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6004DF3")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DF3 token=0x6004DF3 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6004DEE")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCO_Ticker_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DEE token=0x6004DEE RVA=0x6C2010");
        }

        [Token(Token = "0x6004DEF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DEF token=0x6004DEF RVA=0x6C2000");
        }

        [Token(Token = "0x6004DF0")]
        [Address(RVA = "0x1E41DF0", Offset = "0x1E407F0", VA = "0x181E41DF0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DF0 token=0x6004DF0 RVA=0x1E41DF0");
        }

        [Token(Token = "0x6004DF2")]
        [Address(RVA = "0x1E41F80", Offset = "0x1E40980", VA = "0x181E41F80", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DF2 token=0x6004DF2 RVA=0x1E41F80");
        }
    }

    [Token(Token = "0x400426A")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private int _maxConcurrentSequencesTotal;

    [Token(Token = "0x400426B")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private FirefightArea[] _firefightAreas;

    [Token(Token = "0x400426C")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private bool _playOnEnable;

    [Token(Token = "0x400426D")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _updateIntervalSec;

    [Token(Token = "0x400426E")]
    [FieldOffset(Offset = "0x38")]
    private bool _running;

    [Token(Token = "0x400426F")]
    [FieldOffset(Offset = "0x40")]
    private AudioSourcePriorityCalculator _priorityCalculator;

    [Token(Token = "0x4004270")]
    [FieldOffset(Offset = "0x48")]
    private readonly List<FirefightAreaController> _firefightAreaControllers;

    [Token(Token = "0x4004271")]
    [FieldOffset(Offset = "0x50")]
    private float[] _densities;

    [Token(Token = "0x4004272")]
    [FieldOffset(Offset = "0x58")]
    private WaitForSecondsRealtime _tickWaitForSeconds;

    [Token(Token = "0x4004273")]
    [FieldOffset(Offset = "0x60")]
    private Coroutine _tickerCoroutine;

    [Token(Token = "0x4004274")]
    [FieldOffset(Offset = "0x68")]
    private int _roundRobinStartIndex;

    [Token(Token = "0x6004DE5")]
    [Address(RVA = "0x1E40D10", Offset = "0x1E3F710", VA = "0x181E40D10")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DE5 token=0x6004DE5 RVA=0x1E40D10");
    }

    [Token(Token = "0x6004DE6")]
    [Address(RVA = "0x1E40D20", Offset = "0x1E3F720", VA = "0x181E40D20")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DE6 token=0x6004DE6 RVA=0x1E40D20");
    }

    [Token(Token = "0x6004DE7")]
    [Address(RVA = "0x1E40D30", Offset = "0x1E3F730", VA = "0x181E40D30")]
    public void StartScenario()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DE7 token=0x6004DE7 RVA=0x1E40D30");
    }

    [Token(Token = "0x6004DE8")]
    [Address(RVA = "0x1E411E0", Offset = "0x1E3FBE0", VA = "0x181E411E0")]
    public void StopScenario()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DE8 token=0x6004DE8 RVA=0x1E411E0");
    }

    [Token(Token = "0x6004DE9")]
    [Address(RVA = "0x1E413B0", Offset = "0x1E3FDB0", VA = "0x181E413B0")]
    [IteratorStateMachine(typeof(_003CCO_Ticker_003Ed__15))]
    private IEnumerator CO_Ticker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DE9 token=0x6004DE9 RVA=0x1E413B0");
    }

    [Token(Token = "0x6004DEA")]
    [Address(RVA = "0x1E41450", Offset = "0x1E3FE50", VA = "0x181E41450")]
    private void Tick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DEA token=0x6004DEA RVA=0x1E41450");
    }

    [Token(Token = "0x6004DEB")]
    [Address(RVA = "0x1E41530", Offset = "0x1E3FF30", VA = "0x181E41530")]
    private void DistributeConcurrencyByDensity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DEB token=0x6004DEB RVA=0x1E41530");
    }

    [Token(Token = "0x6004DEC")]
    [Address(RVA = "0x1E40D20", Offset = "0x1E3F720", VA = "0x181E40D20")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DEC token=0x6004DEC RVA=0x1E40D20");
    }

    [Token(Token = "0x6004DED")]
    [Address(RVA = "0x1E41BA0", Offset = "0x1E405A0", VA = "0x181E41BA0")]
    public AmbientFirefightDirector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DED token=0x6004DED RVA=0x1E41BA0");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001266")]
public class AudioSourceCrossfader : IAudioCrossfader, IAudioEngineResetListener
{
    [Token(Token = "0x2001267")]
    [CompilerGenerated]
    private sealed class _003CCrossfadeCoroutine_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006FFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4007000")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4007001")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AudioSourceCrossfader _003C_003E4__this;

        [Token(Token = "0x4007002")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool startFromRndTime;

        [Token(Token = "0x4007003")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float duration;

        [Token(Token = "0x4007004")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float startVolume;

        [Token(Token = "0x4007005")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public float endVolume;

        [Token(Token = "0x4007006")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public float speed;

        [Token(Token = "0x4007007")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Action callback;

        [Token(Token = "0x4007008")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private float _003Ctimer_003E5__2;

        [Token(Token = "0x17001240")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007882")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007882 token=0x6007882 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001241")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007884")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007884 token=0x6007884 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600787F")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCrossfadeCoroutine_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600787F token=0x600787F RVA=0x6C2010");
        }

        [Token(Token = "0x6007880")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007880 token=0x6007880 RVA=0x6C2000");
        }

        [Token(Token = "0x6007881")]
        [Address(RVA = "0x22482F0", Offset = "0x2246CF0", VA = "0x1822482F0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007881 token=0x6007881 RVA=0x22482F0");
        }

        [Token(Token = "0x6007883")]
        [Address(RVA = "0x22486B0", Offset = "0x22470B0", VA = "0x1822486B0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007883 token=0x6007883 RVA=0x22486B0");
        }
    }

    [Token(Token = "0x4006FFA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly AudioSource _sourceA;

    [Token(Token = "0x4006FFB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly AudioSource _sourceB;

    [Token(Token = "0x4006FFC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private Coroutine _crossfadeCoroutine;

    [Token(Token = "0x4006FFD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool IsCrossfadeStarted__BackingField;

    [Token(Token = "0x4006FFE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private AudioSource CurrentSource__BackingField;

    [Token(Token = "0x1700123D")]
    public bool IsCrossfadeStarted
    {
        [Token(Token = "0x6007874")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007874 nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsCrossfadeStarted__BackingField;
        }
        [Token(Token = "0x6007875")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007875 nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsCrossfadeStarted__BackingField = value;
        }
    }

    [Token(Token = "0x1700123E")]
    public AudioSource CurrentSource
    {
        [Token(Token = "0x6007876")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007876 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentSource__BackingField;
        }
        [Token(Token = "0x6007877")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007877 token=0x6007877 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x1700123F")]
    public AudioSource MixSource
    {
        [Token(Token = "0x6007878")]
        [Address(RVA = "0x2247AB0", Offset = "0x22464B0", VA = "0x182247AB0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007878 token=0x6007878 RVA=0x2247AB0"); }
    }

    [Token(Token = "0x6007879")]
    [Address(RVA = "0x2247B20", Offset = "0x2246520", VA = "0x182247B20")]
    public AudioSourceCrossfader(AudioSource sourceA, AudioSource sourceB)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007879 token=0x6007879 RVA=0x2247B20");
    }

    [Token(Token = "0x600787A")]
    [Address(RVA = "0x2247C30", Offset = "0x2246630", VA = "0x182247C30", Slot = "7")]
    public void StartCrossfade(
        [Optional] [DefaultParameterValue(1f)] float duration,
        [Optional] [DefaultParameterValue(1f)] float speed,
        [Optional] [DefaultParameterValue(1f)] float startVolume,
        [Optional] [DefaultParameterValue(0f)] float endVolume,
        [Optional] [DefaultParameterValue(true)] bool startFromRndTime,
        [Optional] Action callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600787A token=0x600787A RVA=0x2247C30");
    }

    [Token(Token = "0x600787B")]
    [Address(RVA = "0x2247ED0", Offset = "0x22468D0", VA = "0x182247ED0")]
    [IteratorStateMachine(typeof(_003CCrossfadeCoroutine_003Ed__15))]
    private IEnumerator CrossfadeCoroutine(
        float duration,
        float speed,
        float startVolume,
        float endVolume,
        [Optional] [DefaultParameterValue(true)] bool startFromRndTime,
        [Optional] Action callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600787B token=0x600787B RVA=0x2247ED0");
    }

    [Token(Token = "0x600787C")]
    [Address(RVA = "0x2248030", Offset = "0x2246A30", VA = "0x182248030", Slot = "8")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600787C token=0x600787C RVA=0x2248030");
    }

    [Token(Token = "0x600787D")]
    [Address(RVA = "0x2248050", Offset = "0x2246A50", VA = "0x182248050", Slot = "9")]
    public void OnAudioEngineReset(double dspOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600787D token=0x600787D RVA=0x2248050");
    }

    [Token(Token = "0x600787E")]
    [Address(RVA = "0x22481B0", Offset = "0x2246BB0", VA = "0x1822481B0")]
    private void StopCrossfadeCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600787E token=0x600787E RVA=0x22481B0");
    }
}

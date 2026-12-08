// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonAssets.Scripts.Audio;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AuxiliaryAudioUtils;

[Token(Token = "0x2001216")]
public sealed class AudioMixerFader : IAudioMixerFader, IDisposable
{
    [Token(Token = "0x2001217")]
    [CompilerGenerated]
    private sealed class _003CFadeValue_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006EE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4006EE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006EE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AudioMixerFader _003C_003E4__this;

        [Token(Token = "0x4006EE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string mixerParameter;

        [Token(Token = "0x4006EE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float duration;

        [Token(Token = "0x4006EE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Func<float, float> easingFunction;

        [Token(Token = "0x4006EEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public float targetValue;

        [Token(Token = "0x4006EEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        private float _003CcurrentTime_003E5__2;

        [Token(Token = "0x4006EEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private float _003CstartVolume_003E5__3;

        [Token(Token = "0x17001206")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007688")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007688 token=0x6007688 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001207")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600768A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600768A token=0x600768A RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007685")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFadeValue_003Ed__12(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007685 token=0x6007685 RVA=0x6C2010");
        }

        [Token(Token = "0x6007686")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007686 token=0x6007686 RVA=0x6C2000");
        }

        [Token(Token = "0x6007687")]
        [Address(RVA = "0x22305F0", Offset = "0x222EFF0", VA = "0x1822305F0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007687 token=0x6007687 RVA=0x22305F0");
        }

        [Token(Token = "0x6007689")]
        [Address(RVA = "0x22307E0", Offset = "0x222F1E0", VA = "0x1822307E0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007689 token=0x6007689 RVA=0x22307E0");
        }
    }

    [Token(Token = "0x4006EE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly Dictionary<string, Coroutine> _fadeCoroutines;

    [Token(Token = "0x4006EE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly AudioMixer _mixer;

    [Token(Token = "0x4006EE2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly MonoBehaviour _behaviour;

    [Token(Token = "0x4006EE3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private short _workingCoroutines;

    [Token(Token = "0x17001205")]
    public bool IsFading
    {
        [Token(Token = "0x6007678")]
        [Address(RVA = "0x222F180", Offset = "0x222DB80", VA = "0x18222F180", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007678 token=0x6007678 RVA=0x222F180"); }
    }

    [Token(Token = "0x6007679")]
    [Address(RVA = "0x222F190", Offset = "0x222DB90", VA = "0x18222F190")]
    public AudioMixerFader(MonoBehaviour behaviour, AudioMixer audioMixer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007679 token=0x6007679 RVA=0x222F190");
    }

    [Token(Token = "0x600767A")]
    [Address(RVA = "0x222F310", Offset = "0x222DD10", VA = "0x18222F310", Slot = "6")]
    public void StartFade(string mixerParameter, float targetValue, AnimationCurve fadeCurve, float duration = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600767A token=0x600767A RVA=0x222F310");
    }

    [Token(Token = "0x600767B")]
    [Address(RVA = "0x222F3D0", Offset = "0x222DDD0", VA = "0x18222F3D0", Slot = "5")]
    public void StartFade(
        string mixerParameter,
        float targetValue,
        [Optional] [MetadataOffset(Offset = "0x1070A9")] EAudioFadeType fadeType,
        float duration = 0f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600767B token=0x600767B RVA=0x222F3D0");
    }

    [Token(Token = "0x600767C")]
    [Address(RVA = "0x222F430", Offset = "0x222DE30", VA = "0x18222F430", Slot = "7")]
    public void StopFade(string mixerParameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600767C token=0x600767C RVA=0x222F430");
    }

    [Token(Token = "0x600767D")]
    [Address(RVA = "0x222F760", Offset = "0x222E160", VA = "0x18222F760", Slot = "8")]
    public void StopFade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600767D token=0x600767D RVA=0x222F760");
    }

    [Token(Token = "0x600767E")]
    [Address(RVA = "0x222F770", Offset = "0x222E170", VA = "0x18222F770")]
    private void StartFadeInternal(string mixerParameter, float targetValue, float duration, Func<float, float> easingFunction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600767E token=0x600767E RVA=0x222F770");
    }

    [Token(Token = "0x600767F")]
    [Address(RVA = "0x222FC70", Offset = "0x222E670", VA = "0x18222FC70")]
    [IteratorStateMachine(typeof(_003CFadeValue_003Ed__12))]
    private IEnumerator FadeValue(string mixerParameter, float targetValue, float duration, Func<float, float> easingFunction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600767F token=0x600767F RVA=0x222FC70");
    }

    [Token(Token = "0x6007680")]
    [Address(RVA = "0x222FDF0", Offset = "0x222E7F0", VA = "0x18222FDF0")]
    private float GetCurrentValue(string mixerParameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007680 token=0x6007680 RVA=0x222FDF0");
    }

    [Token(Token = "0x6007681")]
    [Address(RVA = "0x222FE30", Offset = "0x222E830", VA = "0x18222FE30")]
    private void SetValue(string mixerParameter, float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007681 token=0x6007681 RVA=0x222FE30");
    }

    [Token(Token = "0x6007682")]
    [Address(RVA = "0x222FF10", Offset = "0x222E910", VA = "0x18222FF10")]
    private void TryStopFadeCoroutine(ref Coroutine coroutine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007682 token=0x6007682 RVA=0x222FF10");
    }

    [Token(Token = "0x6007683")]
    [Address(RVA = "0x2230070", Offset = "0x222EA70", VA = "0x182230070")]
    private void StopAllCoroutines()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007683 token=0x6007683 RVA=0x2230070");
    }

    [Token(Token = "0x6007684")]
    [Address(RVA = "0x222F760", Offset = "0x222E160", VA = "0x18222F760", Slot = "9")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007684 token=0x6007684 RVA=0x222F760");
    }
}

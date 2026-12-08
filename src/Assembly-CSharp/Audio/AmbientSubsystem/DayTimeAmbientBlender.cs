// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Audio.AmbientSubsystem.Data;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001269")]
public class DayTimeAmbientBlender
    : MonoBehaviour,
        ISoundBlender,
        IDisposable,
        ISeasonDependent,
        IDayTimeSoundContainerChangeable,
        IAudioEngineResetListener
{
    [Token(Token = "0x200126A")]
    [CompilerGenerated]
    private sealed class _003CBlendDayNightCoroutine_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4007015")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4007016")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4007017")]
        [FieldOffset(Offset = "0x20")]
        public DayTimeAmbientBlender _003C_003E4__this;

        [Token(Token = "0x17001249")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60078A2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078A2 token=0x60078A2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700124A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60078A4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078A4 token=0x60078A4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600789F")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CBlendDayNightCoroutine_003Ed__24(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600789F token=0x600789F RVA=0x6C2010");
        }

        [Token(Token = "0x60078A0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078A0 token=0x60078A0 RVA=0x6C2000");
        }

        [Token(Token = "0x60078A1")]
        [Address(RVA = "0x22498F0", Offset = "0x22482F0", VA = "0x1822498F0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078A1 token=0x60078A1 RVA=0x22498F0");
        }

        [Token(Token = "0x60078A3")]
        [Address(RVA = "0x2249E50", Offset = "0x2248850", VA = "0x182249E50", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078A3 token=0x60078A3 RVA=0x2249E50");
        }
    }

    [Token(Token = "0x4007009")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioSource _outdoorAmbientDaySource;

    [Token(Token = "0x400700A")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AudioSource _outdoorAmbientNightSource;

    [Token(Token = "0x400700B")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Vector2 _dayTimeRange;

    [Token(Token = "0x400700C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _dayToNightBlendDuration;

    [Token(Token = "0x400700D")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _nightToDayBlendDuration;

    [Token(Token = "0x400700E")]
    [FieldOffset(Offset = "0x40")]
    private SeasonAmbientSoundDataSO _ambientSoundData;

    [Token(Token = "0x400700F")]
    [FieldOffset(Offset = "0x48")]
    private AudioMixer _masterMixer;

    [Token(Token = "0x4007010")]
    [FieldOffset(Offset = "0x50")]
    private EDayTime _prevDayTime;

    [Token(Token = "0x4007011")]
    [FieldOffset(Offset = "0x58")]
    private Coroutine _blendCoroutine;

    [Token(Token = "0x4007012")]
    [FieldOffset(Offset = "0x60")]
    private float _transitionEndHour;

    [Token(Token = "0x4007013")]
    [FieldOffset(Offset = "0x68")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x4007014")]
    [FieldOffset(Offset = "0x70")]
    private bool _isPlaybackStarted;

    [Token(Token = "0x17001245")]
    private float CurrentBlendStartHour
    {
        [Token(Token = "0x600788A")]
        [Address(RVA = "0x22486F0", Offset = "0x22470F0", VA = "0x1822486F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600788A token=0x600788A RVA=0x22486F0"); }
    }

    [Token(Token = "0x17001246")]
    private float TotalHours
    {
        [Token(Token = "0x600788B")]
        [Address(RVA = "0x2248740", Offset = "0x2247140", VA = "0x182248740")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600788B token=0x600788B RVA=0x2248740"); }
    }

    [Token(Token = "0x17001247")]
    private EDayTime CurrentDayTime
    {
        [Token(Token = "0x600788C")]
        [Address(RVA = "0x2248750", Offset = "0x2247150", VA = "0x182248750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600788C token=0x600788C RVA=0x2248750"); }
    }

    [Token(Token = "0x17001248")]
    private float CurrentBlendDuration
    {
        [Token(Token = "0x600788D")]
        [Address(RVA = "0x2248790", Offset = "0x2247190", VA = "0x182248790")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600788D token=0x600788D RVA=0x2248790"); }
    }

    [Token(Token = "0x600788E")]
    [Address(RVA = "0x22487E0", Offset = "0x22471E0", VA = "0x1822487E0", Slot = "4")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600788E token=0x600788E RVA=0x22487E0");
    }

    [Token(Token = "0x600788F")]
    [Address(RVA = "0x2248A30", Offset = "0x2247430", VA = "0x182248A30")]
    private void ForceSetVolume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600788F token=0x600788F RVA=0x2248A30");
    }

    [Token(Token = "0x6007890")]
    [Address(RVA = "0x2248A90", Offset = "0x2247490", VA = "0x182248A90", Slot = "5")]
    public void ManualUpdate(float dt = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007890 token=0x6007890 RVA=0x2248A90");
    }

    [Token(Token = "0x6007891")]
    [Address(RVA = "0x2248AF0", Offset = "0x22474F0", VA = "0x182248AF0")]
    private void BlendSoundBySunHeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007891 token=0x6007891 RVA=0x2248AF0");
    }

    [Token(Token = "0x6007892")]
    [Address(RVA = "0x2248F60", Offset = "0x2247960", VA = "0x182248F60")]
    [IteratorStateMachine(typeof(_003CBlendDayNightCoroutine_003Ed__24))]
    private IEnumerator BlendDayNightCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007892 token=0x6007892 RVA=0x2248F60");
    }

    [Token(Token = "0x6007893")]
    [Address(RVA = "0x2249000", Offset = "0x2247A00", VA = "0x182249000")]
    private float CalculateBalance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007893 token=0x6007893 RVA=0x2249000");
    }

    [Token(Token = "0x6007894")]
    [Address(RVA = "0x22490A0", Offset = "0x2247AA0", VA = "0x1822490A0")]
    private void BalanceVolume(float blendValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007894 token=0x6007894 RVA=0x22490A0");
    }

    [Token(Token = "0x6007895")]
    [Address(RVA = "0x2249310", Offset = "0x2247D10", VA = "0x182249310")]
    private bool IsDay(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007895 token=0x6007895 RVA=0x2249310");
    }

    [Token(Token = "0x6007896")]
    [Address(RVA = "0x2249340", Offset = "0x2247D40", VA = "0x182249340")]
    private float CalculateTotalHours()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007896 token=0x6007896 RVA=0x2249340");
    }

    [Token(Token = "0x6007897")]
    [Address(RVA = "0x2249520", Offset = "0x2247F20", VA = "0x182249520")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007897 token=0x6007897 RVA=0x2249520");
    }

    [Token(Token = "0x6007898")]
    [Address(RVA = "0xF72D70", Offset = "0xF71770", VA = "0x180F72D70")]
    private void StopCoroutineIfNotNull(ref Coroutine coroutine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007898 token=0x6007898 RVA=0xF72D70");
    }

    [Token(Token = "0x6007899")]
    [Address(RVA = "0x2249520", Offset = "0x2247F20", VA = "0x182249520", Slot = "6")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007899 token=0x6007899 RVA=0x2249520");
    }

    [Token(Token = "0x600789A")]
    [Address(RVA = "0x22495B0", Offset = "0x2247FB0", VA = "0x1822495B0", Slot = "7")]
    public void SetSeasonStatus(ESeasonStatus targetSeasonStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600789A token=0x600789A RVA=0x22495B0");
    }

    [Token(Token = "0x600789B")]
    [Address(RVA = "0x2249710", Offset = "0x2248110", VA = "0x182249710", Slot = "9")]
    public void OnAudioEngineReset(double dspOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600789B token=0x600789B RVA=0x2249710");
    }

    [Token(Token = "0x600789C")]
    [Address(RVA = "0x2249740", Offset = "0x2248140", VA = "0x182249740", Slot = "8")]
    public void ChangeSoundContainer(DayTimeAmbientSoundContainer soundContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600789C token=0x600789C RVA=0x2249740");
    }

    [Token(Token = "0x600789D")]
    [Address(RVA = "0x2249790", Offset = "0x2248190", VA = "0x182249790")]
    private void ChangeClip(AudioSource source, AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600789D token=0x600789D RVA=0x2249790");
    }

    [Token(Token = "0x600789E")]
    [Address(RVA = "0x2249890", Offset = "0x2248290", VA = "0x182249890")]
    public DayTimeAmbientBlender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600789E token=0x600789E RVA=0x2249890");
    }
}

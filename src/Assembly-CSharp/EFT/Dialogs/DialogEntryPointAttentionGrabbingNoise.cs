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

namespace EFT.Dialogs;

[Token(Token = "0x2003456")]
public class DialogEntryPointAttentionGrabbingNoise : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2003457")]
    private struct TraderAudioPool
    {
        [Token(Token = "0x4010BD2")]
        [FieldOffset(Offset = "0x0")]
        public Profile.ETraderType TraderType;

        [Token(Token = "0x4010BD3")]
        [FieldOffset(Offset = "0x8")]
        public AudioClip[] AudioClips;
    }

    [Token(Token = "0x2003458")]
    [CompilerGenerated]
    private sealed class _003CPlayIntervalAudioCoroutine_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4010BD4")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010BD5")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4010BD6")]
        [FieldOffset(Offset = "0x20")]
        public DialogEntryPointAttentionGrabbingNoise _003C_003E4__this;

        [Token(Token = "0x170033FB")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6013D7A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D7A token=0x6013D7A RVA=0x765DD0"); }
        }

        [Token(Token = "0x170033FC")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013D7C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D7C token=0x6013D7C RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013D77")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CPlayIntervalAudioCoroutine_003Ed__12(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D77 token=0x6013D77 RVA=0x6C2010");
        }

        [Token(Token = "0x6013D78")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D78 token=0x6013D78 RVA=0x6C2000");
        }

        [Token(Token = "0x6013D79")]
        [Address(RVA = "0x12AF490", Offset = "0x12ADE90", VA = "0x1812AF490", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D79 token=0x6013D79 RVA=0x12AF490");
        }

        [Token(Token = "0x6013D7B")]
        [Address(RVA = "0x12AF6C0", Offset = "0x12AE0C0", VA = "0x1812AF6C0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D7B token=0x6013D7B RVA=0x12AF6C0");
        }
    }

    [Token(Token = "0x4010BCA")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioClip[] _defaultAudioClips;

    [Token(Token = "0x4010BCB")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<TraderAudioPool> _traderAudioPools;

    [Token(Token = "0x4010BCC")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AudioSource _audioSource;

    [Token(Token = "0x4010BCD")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _audioClipsIntervalSeconds;

    [Token(Token = "0x4010BCE")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private bool _loopSound;

    [Token(Token = "0x4010BCF")]
    [FieldOffset(Offset = "0x40")]
    private Coroutine _audioCoroutine;

    [Token(Token = "0x4010BD0")]
    [FieldOffset(Offset = "0x48")]
    private Dictionary<Profile.ETraderType, AudioClip[]> _traderAudioClips;

    [Token(Token = "0x4010BD1")]
    [FieldOffset(Offset = "0x50")]
    private AudioClip[] _selectedAudioClips;

    [Token(Token = "0x6013D72")]
    [Address(RVA = "0x12AEC80", Offset = "0x12AD680", VA = "0x1812AEC80")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D72 token=0x6013D72 RVA=0x12AEC80");
    }

    [Token(Token = "0x6013D73")]
    [Address(RVA = "0x12AEF90", Offset = "0x12AD990", VA = "0x1812AEF90")]
    public void StartNoise(Profile.ETraderType traderType = Profile.ETraderType.None)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D73 token=0x6013D73 RVA=0x12AEF90");
    }

    [Token(Token = "0x6013D74")]
    [Address(RVA = "0x12AF230", Offset = "0x12ADC30", VA = "0x1812AF230")]
    public void StopNoise()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D74 token=0x6013D74 RVA=0x12AF230");
    }

    [Token(Token = "0x6013D75")]
    [Address(RVA = "0x12AF3A0", Offset = "0x12ADDA0", VA = "0x1812AF3A0")]
    [IteratorStateMachine(typeof(_003CPlayIntervalAudioCoroutine_003Ed__12))]
    private IEnumerator PlayIntervalAudioCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D75 token=0x6013D75 RVA=0x12AF3A0");
    }

    [Token(Token = "0x6013D76")]
    [Address(RVA = "0x12AF440", Offset = "0x12ADE40", VA = "0x1812AF440")]
    public DialogEntryPointAttentionGrabbingNoise()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D76 token=0x6013D76 RVA=0x12AF440");
    }
}

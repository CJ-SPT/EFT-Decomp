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

namespace EFT.ClientItems.ClientSpecItems.RT;

[Token(Token = "0x200230C")]
public class RTSoundIndicator
{
    [Token(Token = "0x200230D")]
    [CompilerGenerated]
    private sealed class _003CProcessSoundSignal_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400C8E3")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400C8E4")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400C8E5")]
        [FieldOffset(Offset = "0x20")]
        public RTSoundIndicator _003C_003E4__this;

        [Token(Token = "0x17001FF4")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600E044")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E044 token=0x600E044 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001FF5")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600E046")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E046 token=0x600E046 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600E041")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CProcessSoundSignal_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E041 token=0x600E041 RVA=0x6C2010");
        }

        [Token(Token = "0x600E042")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E042 token=0x600E042 RVA=0x6C2000");
        }

        [Token(Token = "0x600E043")]
        [Address(RVA = "0xC69920", Offset = "0xC68320", VA = "0x180C69920", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E043 token=0x600E043 RVA=0xC69920");
        }

        [Token(Token = "0x600E045")]
        [Address(RVA = "0xC69CF0", Offset = "0xC686F0", VA = "0x180C69CF0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E045 token=0x600E045 RVA=0xC69CF0");
        }
    }

    [Token(Token = "0x400C8D9")]
    [FieldOffset(Offset = "0x10")]
    private AudioClip _currentSoundSignal;

    [Token(Token = "0x400C8DA")]
    [FieldOffset(Offset = "0x18")]
    private AudioClip _greenSoundSignal;

    [Token(Token = "0x400C8DB")]
    [FieldOffset(Offset = "0x20")]
    private AudioClip _yellowSoundSignal;

    [Token(Token = "0x400C8DC")]
    [FieldOffset(Offset = "0x28")]
    private AudioClip _redSoundSignal;

    [Token(Token = "0x400C8DD")]
    [FieldOffset(Offset = "0x30")]
    private Transform _itemTransform;

    [Token(Token = "0x400C8DE")]
    [FieldOffset(Offset = "0x38")]
    private RadioTransmitterView _radioTransmitterView;

    [Token(Token = "0x400C8DF")]
    [FieldOffset(Offset = "0x40")]
    private BetterSource _betterSource;

    [Token(Token = "0x400C8E0")]
    [FieldOffset(Offset = "0x48")]
    private readonly WaitForSecondsRealtime _waitGreenSignal;

    [Token(Token = "0x400C8E1")]
    [FieldOffset(Offset = "0x50")]
    private readonly WaitForSecondsRealtime _waitYellowSignal;

    [Token(Token = "0x400C8E2")]
    [FieldOffset(Offset = "0x58")]
    private readonly WaitForSecondsRealtime _waitRedSignal;

    [Token(Token = "0x600E03B")]
    [Address(RVA = "0xC68F20", Offset = "0xC67920", VA = "0x180C68F20")]
    public RTSoundIndicator(
        RadioTransmitterView radioTransmitterView,
        Transform itemTransform,
        AudioClip greenSoundSignal,
        AudioClip yellowSoundSignal,
        AudioClip redSoundSignal
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E03B token=0x600E03B RVA=0xC68F20");
    }

    [Token(Token = "0x600E03C")]
    [Address(RVA = "0xC693B0", Offset = "0xC67DB0", VA = "0x180C693B0")]
    public void SetSoundSignal(RadioTransmitterStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E03C token=0x600E03C RVA=0xC693B0");
    }

    [Token(Token = "0x600E03D")]
    [Address(RVA = "0xC69670", Offset = "0xC68070", VA = "0x180C69670")]
    public void StopProcessingSoundSignal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E03D token=0x600E03D RVA=0xC69670");
    }

    [Token(Token = "0x600E03E")]
    [Address(RVA = "0xC69720", Offset = "0xC68120", VA = "0x180C69720")]
    public void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E03E token=0x600E03E RVA=0xC69720");
    }

    [Token(Token = "0x600E03F")]
    [Address(RVA = "0xC69730", Offset = "0xC68130", VA = "0x180C69730")]
    private void ReleaseSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E03F token=0x600E03F RVA=0xC69730");
    }

    [Token(Token = "0x600E040")]
    [Address(RVA = "0xC69880", Offset = "0xC68280", VA = "0x180C69880")]
    [IteratorStateMachine(typeof(_003CProcessSoundSignal_003Ed__15))]
    private IEnumerator ProcessSoundSignal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E040 token=0x600E040 RVA=0xC69880");
    }
}

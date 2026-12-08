// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Audio.AuxiliaryAudioUtils;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B11")]
public sealed class SingleShotStrategy : IFirePlaybackStrategy
{
    [Token(Token = "0x2000B12")]
    [CompilerGenerated]
    private sealed class _003CPlaySequenceRoutine_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40042B5")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40042B6")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40042B7")]
        [FieldOffset(Offset = "0x20")]
        public WeaponProfile profile;

        [Token(Token = "0x40042B8")]
        [FieldOffset(Offset = "0x28")]
        public double startOffsetSec;

        [Token(Token = "0x40042B9")]
        [FieldOffset(Offset = "0x30")]
        public int shotsCount;

        [Token(Token = "0x40042BA")]
        [FieldOffset(Offset = "0x38")]
        public SoundBank bank;

        [Token(Token = "0x40042BB")]
        [FieldOffset(Offset = "0x40")]
        public float dist;

        [Token(Token = "0x40042BC")]
        [FieldOffset(Offset = "0x44")]
        public Vector3 position;

        [Token(Token = "0x40042BD")]
        [FieldOffset(Offset = "0x50")]
        public AudioSourcePriorityCalculator priorityCalc;

        [Token(Token = "0x40042BE")]
        [FieldOffset(Offset = "0x58")]
        public float volume;

        [Token(Token = "0x40042BF")]
        [FieldOffset(Offset = "0x60")]
        public ISequenceEndSync sequenceEndSync;

        [Token(Token = "0x40042C0")]
        [FieldOffset(Offset = "0x68")]
        private int _003Cremaining_003E5__2;

        [Token(Token = "0x17000C23")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6004E3D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E3D token=0x6004E3D RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000C24")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6004E3F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E3F token=0x6004E3F RVA=0x765DD0"); }
        }

        [Token(Token = "0x6004E3A")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CPlaySequenceRoutine_003Ed__2(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E3A token=0x6004E3A RVA=0x6C2010");
        }

        [Token(Token = "0x6004E3B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E3B token=0x6004E3B RVA=0x6C2000");
        }

        [Token(Token = "0x6004E3C")]
        [Address(RVA = "0x1E475A0", Offset = "0x1E45FA0", VA = "0x181E475A0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E3C token=0x6004E3C RVA=0x1E475A0");
        }

        [Token(Token = "0x6004E3E")]
        [Address(RVA = "0x1E47AE0", Offset = "0x1E464E0", VA = "0x181E47AE0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E3E token=0x6004E3E RVA=0x1E47AE0");
        }
    }

    [Token(Token = "0x6004E34")]
    [Address(RVA = "0x1E46E70", Offset = "0x1E45870", VA = "0x181E46E70")]
    public bool CanPlay(in ShooterPlaybackContext playbackContext, int shotsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E34 token=0x6004E34 RVA=0x1E46E70");
    }

    [Token(Token = "0x6004E35")]
    [Address(RVA = "0x1E46EB0", Offset = "0x1E458B0", VA = "0x181E46EB0")]
    public void PlaySequence(in ShooterPlaybackContext playbackContext, int shotsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E35 token=0x6004E35 RVA=0x1E46EB0");
    }

    [Token(Token = "0x6004E36")]
    [Address(RVA = "0x1E47390", Offset = "0x1E45D90", VA = "0x181E47390")]
    [IteratorStateMachine(typeof(_003CPlaySequenceRoutine_003Ed__2))]
    private IEnumerator PlaySequenceRoutine(
        Vector3 position,
        WeaponProfile profile,
        SoundBank bank,
        AudioSourcePriorityCalculator priorityCalc,
        ISequenceEndSync sequenceEndSync,
        int shotsCount,
        float dist,
        float volume,
        double startOffsetSec
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E36 token=0x6004E36 RVA=0x1E47390");
    }

    [Token(Token = "0x6004E37")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SingleShotStrategy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E37 token=0x6004E37 RVA=0x6C2000");
    }

    [Token(Token = "0x6004E38")]
    [Address(RVA = "0x1E46E70", Offset = "0x1E45870", VA = "0x181E46E70", Slot = "4")]
    private bool IFirePlaybackStrategy_002ECanPlay(in ShooterPlaybackContext playbackContext, int shotsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E38 token=0x6004E38 RVA=0x1E46E70");
    }

    [Token(Token = "0x6004E39")]
    [Address(RVA = "0x1E47590", Offset = "0x1E45F90", VA = "0x181E47590", Slot = "5")]
    private void IFirePlaybackStrategy_002EPlaySequence(in ShooterPlaybackContext playbackContext, int shotsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E39 token=0x6004E39 RVA=0x1E47590");
    }
}

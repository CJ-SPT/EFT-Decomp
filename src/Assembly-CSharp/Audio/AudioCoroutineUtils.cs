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

namespace Audio;

[Token(Token = "0x20010A0")]
public static class AudioCoroutineUtils
{
    [Token(Token = "0x20010A1")]
    [CompilerGenerated]
    private sealed class _003CWaitForClip_003Ed__0 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40066CB")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40066CC")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40066CD")]
        [FieldOffset(Offset = "0x20")]
        public AudioClip clip;

        [Token(Token = "0x40066CE")]
        [FieldOffset(Offset = "0x28")]
        public float pitch;

        [Token(Token = "0x40066CF")]
        [FieldOffset(Offset = "0x2C")]
        public float extraDelay;

        [Token(Token = "0x40066D0")]
        [FieldOffset(Offset = "0x30")]
        public bool realtime;

        [Token(Token = "0x170010CF")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006E55")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E55 token=0x6006E55 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170010D0")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006E57")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E57 token=0x6006E57 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006E52")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CWaitForClip_003Ed__0(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E52 token=0x6006E52 RVA=0x6C2010");
        }

        [Token(Token = "0x6006E53")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E53 token=0x6006E53 RVA=0x6C2000");
        }

        [Token(Token = "0x6006E54")]
        [Address(RVA = "0x21A6820", Offset = "0x21A5220", VA = "0x1821A6820", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E54 token=0x6006E54 RVA=0x21A6820");
        }

        [Token(Token = "0x6006E56")]
        [Address(RVA = "0x21A69F0", Offset = "0x21A53F0", VA = "0x1821A69F0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E56 token=0x6006E56 RVA=0x21A69F0");
        }
    }

    [Token(Token = "0x6006E51")]
    [Address(RVA = "0x21A6750", Offset = "0x21A5150", VA = "0x1821A6750")]
    [IteratorStateMachine(typeof(_003CWaitForClip_003Ed__0))]
    public static IEnumerator WaitForClip(AudioClip clip, float pitch = 1f, float extraDelay = 0f, bool realtime = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E51 token=0x6006E51 RVA=0x21A6750");
    }
}

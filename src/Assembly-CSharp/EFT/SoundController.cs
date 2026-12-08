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
using UnityEngine.Audio;

namespace EFT;

[Token(Token = "0x2001F0D")]
public class SoundController : MonoBehaviour
{
    [Token(Token = "0x2001F0E")]
    [CompilerGenerated]
    private sealed class _003CFindAudioListener_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400B603")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400B604")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400B605")]
        [FieldOffset(Offset = "0x20")]
        public SoundController _003C_003E4__this;

        [Token(Token = "0x17001D3C")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600C85C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C85C token=0x600C85C RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001D3D")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600C85E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C85E token=0x600C85E RVA=0x765DD0"); }
        }

        [Token(Token = "0x600C859")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFindAudioListener_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C859 token=0x600C859 RVA=0x6C2010");
        }

        [Token(Token = "0x600C85A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C85A token=0x600C85A RVA=0x6C2000");
        }

        [Token(Token = "0x600C85B")]
        [Address(RVA = "0xA853E0", Offset = "0xA83DE0", VA = "0x180A853E0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C85B token=0x600C85B RVA=0xA853E0");
        }

        [Token(Token = "0x600C85D")]
        [Address(RVA = "0xA855A0", Offset = "0xA83FA0", VA = "0x180A855A0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C85D token=0x600C85D RVA=0xA855A0");
        }
    }

    [Token(Token = "0x400B5FE")]
    [FieldOffset(Offset = "0x20")]
    public AudioMixerGroup OccludedGroup;

    [Token(Token = "0x400B5FF")]
    [FieldOffset(Offset = "0x28")]
    public AudioMixerGroup DirectGroup;

    [Token(Token = "0x400B600")]
    [FieldOffset(Offset = "0x30")]
    public AudioMixerGroup ObstructedGroup;

    [Token(Token = "0x400B601")]
    [FieldOffset(Offset = "0x38")]
    public Transform AudioListenerTransform;

    [Token(Token = "0x400B602")]
    [FieldOffset(Offset = "0x0")]
    private static SoundController _instance;

    [Token(Token = "0x17001D3B")]
    public static SoundController Instance
    {
        [Token(Token = "0x600C853")]
        [Address(RVA = "0xA84C60", Offset = "0xA83660", VA = "0x180A84C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C853 token=0x600C853 RVA=0xA84C60"); }
    }

    [Token(Token = "0x600C854")]
    [Address(RVA = "0xA84FE0", Offset = "0xA839E0", VA = "0x180A84FE0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C854 token=0x600C854 RVA=0xA84FE0");
    }

    [Token(Token = "0x600C855")]
    [Address(RVA = "0xA85090", Offset = "0xA83A90", VA = "0x180A85090")]
    [IteratorStateMachine(typeof(_003CFindAudioListener_003Ed__8))]
    private IEnumerator FindAudioListener()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C855 token=0x600C855 RVA=0xA85090");
    }

    [Token(Token = "0x600C856")]
    [Address(RVA = "0xA85130", Offset = "0xA83B30", VA = "0x180A85130")]
    public float Distance(Vector3 target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C856 token=0x600C856 RVA=0xA85130");
    }

    [Token(Token = "0x600C857")]
    [Address(RVA = "0xA852A0", Offset = "0xA83CA0", VA = "0x180A852A0")]
    public void SetAudioListener(AudioListener listener)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C857 token=0x600C857 RVA=0xA852A0");
    }

    [Token(Token = "0x600C858")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SoundController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C858 token=0x600C858 RVA=0x6C3700");
    }
}

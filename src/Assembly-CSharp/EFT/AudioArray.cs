// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001EE7")]
public sealed class AudioArray : MonoBehaviour
{
    [Token(Token = "0x2001EE8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x400B4E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool cancelled;

        [Token(Token = "0x600C7AC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7AC token=0x600C7AC RVA=0x6C2000");
        }

        [Token(Token = "0x600C7AD")]
        [Address(RVA = "0x93BD00", Offset = "0x93A700", VA = "0x18093BD00")]
        internal void _003CPlayWithOffset_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7AD token=0x600C7AD RVA=0x93BD00");
        }
    }

    [Token(Token = "0x2001EE9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x400B4E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool isVolumetric;

        [Token(Token = "0x400B4E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public AudioArray _003C_003E4__this;

        [Token(Token = "0x400B4EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action onCancelCallback;

        [Token(Token = "0x400B4EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action originalCallback;

        [Token(Token = "0x600C7AE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7AE token=0x600C7AE RVA=0x6C2000");
        }

        [Token(Token = "0x600C7AF")]
        [Address(RVA = "0xA798E0", Offset = "0xA782E0", VA = "0x180A798E0")]
        internal void _003CSetupStopTrigger_003Eg__OnStop_007C0(bool volumetric)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7AF token=0x600C7AF RVA=0xA798E0");
        }
    }

    [Token(Token = "0x2001EEA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x400B4EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<AudioSource> sources;

        [Token(Token = "0x400B4ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public AudioClip sequenceClip;

        [Token(Token = "0x400B4EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool cancelled;

        [Token(Token = "0x600C7B0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7B0 token=0x600C7B0 RVA=0x6C2000");
        }

        [Token(Token = "0x600C7B1")]
        [Address(RVA = "0xA79AB0", Offset = "0xA784B0", VA = "0x180A79AB0")]
        internal void _003CPlaySequence_003Eg__SetupSource_007C0(float time, bool init = false)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7B1 token=0x600C7B1 RVA=0xA79AB0");
        }

        [Token(Token = "0x600C7B2")]
        [Address(RVA = "0xA1EC80", Offset = "0xA1D680", VA = "0x180A1EC80")]
        internal void _003CPlaySequence_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7B2 token=0x600C7B2 RVA=0xA1EC80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EEB")]
    [CompilerGenerated]
    private struct _003CPlayOneShot_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x400B4EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B4F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B4F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AudioArray _003C_003E4__this;

        [Token(Token = "0x400B4F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public AudioClip sound;

        [Token(Token = "0x400B4F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public bool volumetric;

        [Token(Token = "0x400B4F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Action onFinish;

        [Token(Token = "0x400B4F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C7B3")]
        [Address(RVA = "0xA79E40", Offset = "0xA78840", VA = "0x180A79E40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7B3 token=0x600C7B3 RVA=0xA79E40");
        }

        [Token(Token = "0x600C7B4")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7B4 token=0x600C7B4 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EEC")]
    [CompilerGenerated]
    private struct _003CPlayOneShotAsync_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x400B4F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B4F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B4F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AudioClip sound;

        [Token(Token = "0x400B4F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AudioArray _003C_003E4__this;

        [Token(Token = "0x400B4FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool volumetric;

        [Token(Token = "0x400B4FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Action onFinish;

        [Token(Token = "0x400B4FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C7B5")]
        [Address(RVA = "0xA7A090", Offset = "0xA78A90", VA = "0x180A7A090", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7B5 token=0x600C7B5 RVA=0xA7A090");
        }

        [Token(Token = "0x600C7B6")]
        [Address(RVA = "0xA7A740", Offset = "0xA79140", VA = "0x180A7A740", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7B6 token=0x600C7B6 RVA=0xA7A740");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EED")]
    [CompilerGenerated]
    private struct _003CPlaySequence_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x400B4FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B4FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B4FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AudioArray _003C_003E4__this;

        [Token(Token = "0x400B500")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool volumetric;

        [Token(Token = "0x400B501")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public AudioSequence sequence;

        [Token(Token = "0x400B502")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public EAudioSequenceType sequenceType;

        [Token(Token = "0x400B503")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private _003C_003Ec__DisplayClass9_0 _003C_003E8__1;

        [Token(Token = "0x400B504")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public Action onCancel;

        [Token(Token = "0x400B505")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private AudioSequence.SequenceSettings _003Cparameters_003E5__2;

        [Token(Token = "0x400B506")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private bool _003Cloop_003E5__3;

        [Token(Token = "0x400B507")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private Stopwatch _003Cstopwatch_003E5__4;

        [Token(Token = "0x400B508")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B509")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        private int _003Coffset_003E5__5;

        [Token(Token = "0x400B50A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
        private int _003CloopMilliseconds_003E5__6;

        [Token(Token = "0x600C7B7")]
        [Address(RVA = "0xA7A7A0", Offset = "0xA791A0", VA = "0x180A7A7A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7B7 token=0x600C7B7 RVA=0xA7A7A0");
        }

        [Token(Token = "0x600C7B8")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7B8 token=0x600C7B8 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EEE")]
    [CompilerGenerated]
    private struct _003CPlayWithOffset_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x400B50B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B50C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B50D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AudioArray _003C_003E4__this;

        [Token(Token = "0x400B50E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool volumetric;

        [Token(Token = "0x400B50F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public AudioClip sound;

        [Token(Token = "0x400B510")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Action onCancel;

        [Token(Token = "0x400B511")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public float offset;

        [Token(Token = "0x400B512")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private _003C_003Ec__DisplayClass10_0 _003C_003E8__1;

        [Token(Token = "0x400B513")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public Action onFinish;

        [Token(Token = "0x400B514")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C7B9")]
        [Address(RVA = "0xA7B690", Offset = "0xA7A090", VA = "0x180A7B690", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7B9 token=0x600C7B9 RVA=0xA7B690");
        }

        [Token(Token = "0x600C7BA")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7BA token=0x600C7BA RVA=0x9C8840");
        }
    }

    [Token(Token = "0x400B4E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioSource _audioSource2D;

    [Token(Token = "0x400B4E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private List<AudioSource> _audioSources3D;

    [Token(Token = "0x400B4E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<bool> m__sequenceCancelAction;

    [Token(Token = "0x1400024C")]
    private event Action<bool> _sequenceCancelAction
    {
        [Token(Token = "0x600C79C")]
        [Address(RVA = "0xA77DA0", Offset = "0xA767A0", VA = "0x180A77DA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C79C token=0x600C79C RVA=0xA77DA0"); }
        [Token(Token = "0x600C79D")]
        [Address(RVA = "0xA77EB0", Offset = "0xA768B0", VA = "0x180A77EB0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C79D token=0x600C79D RVA=0xA77EB0"); }
    }

    [Token(Token = "0x600C79E")]
    [Address(RVA = "0xA77FC0", Offset = "0xA769C0", VA = "0x180A77FC0")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C79E token=0x600C79E RVA=0xA77FC0");
    }

    [Token(Token = "0x600C79F")]
    [Address(RVA = "0xA77FD0", Offset = "0xA769D0", VA = "0x180A77FD0")]
    public void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C79F token=0x600C79F RVA=0xA77FD0");
    }

    [Token(Token = "0x600C7A0")]
    [Address(RVA = "0xA77FD0", Offset = "0xA769D0", VA = "0x180A77FD0")]
    public void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7A0 token=0x600C7A0 RVA=0xA77FD0");
    }

    [Token(Token = "0x600C7A1")]
    [Address(RVA = "0xA78020", Offset = "0xA76A20", VA = "0x180A78020")]
    public void Init([Optional] float? overlap)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7A1 token=0x600C7A1 RVA=0xA78020");
    }

    [Token(Token = "0x600C7A2")]
    [Address(RVA = "0xA78210", Offset = "0xA76C10", VA = "0x180A78210")]
    [AsyncStateMachine(typeof(_003CPlaySequence_003Ed__9))]
    public void PlaySequence(AudioSequence sequence, EAudioSequenceType sequenceType, bool volumetric, [Optional] Action onCancel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7A2 token=0x600C7A2 RVA=0xA78210");
    }

    [Token(Token = "0x600C7A3")]
    [Address(RVA = "0xA784C0", Offset = "0xA76EC0", VA = "0x180A784C0")]
    [AsyncStateMachine(typeof(_003CPlayWithOffset_003Ed__10))]
    public void PlayWithOffset(AudioClip sound, bool volumetric, float offset, [Optional] Action onFinish, [Optional] Action onCancel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7A3 token=0x600C7A3 RVA=0xA784C0");
    }

    [Token(Token = "0x600C7A4")]
    [Address(RVA = "0xA787B0", Offset = "0xA771B0", VA = "0x180A787B0")]
    [AsyncStateMachine(typeof(_003CPlayOneShot_003Ed__11))]
    public void PlayOneShot(AudioClip sound, bool volumetric, [Optional] Action onFinish)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7A4 token=0x600C7A4 RVA=0xA787B0");
    }

    [Token(Token = "0x600C7A5")]
    [Address(RVA = "0xA78A60", Offset = "0xA77460", VA = "0x180A78A60")]
    [AsyncStateMachine(typeof(_003CPlayOneShotAsync_003Ed__12))]
    public Task PlayOneShotAsync(AudioClip sound, bool volumetric, [Optional] Action onFinish)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7A5 token=0x600C7A5 RVA=0xA78A60");
    }

    [Token(Token = "0x600C7A6")]
    [Address(RVA = "0xA78CF0", Offset = "0xA776F0", VA = "0x180A78CF0")]
    public void PlayLoop(AudioClip sound, bool volumetric)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7A6 token=0x600C7A6 RVA=0xA78CF0");
    }

    [Token(Token = "0x600C7A7")]
    [Address(RVA = "0xA79080", Offset = "0xA77A80", VA = "0x180A79080")]
    private void SetupStopTrigger(bool isVolumetric, Action onCancelCallback, [Optional] Action originalCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7A7 token=0x600C7A7 RVA=0xA79080");
    }

    [Token(Token = "0x600C7A8")]
    [Address(RVA = "0xA79320", Offset = "0xA77D20", VA = "0x180A79320")]
    public void Stop(bool volumetric)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7A8 token=0x600C7A8 RVA=0xA79320");
    }

    [Token(Token = "0x600C7A9")]
    [Address(RVA = "0xA79520", Offset = "0xA77F20", VA = "0x180A79520")]
    private List<AudioSource> GetSources(bool volumetric)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7A9 token=0x600C7A9 RVA=0xA79520");
    }

    [Token(Token = "0x600C7AA")]
    [Address(RVA = "0xA796A0", Offset = "0xA780A0", VA = "0x180A796A0")]
    public AudioArray()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7AA token=0x600C7AA RVA=0xA796A0");
    }

    [Token(Token = "0x600C7AB")]
    [Address(RVA = "0xA797A0", Offset = "0xA781A0", VA = "0x180A797A0")]
    [CompilerGenerated]
    private bool _003CInit_003Eb__8_0(AudioSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7AB token=0x600C7AB RVA=0xA797A0");
    }
}

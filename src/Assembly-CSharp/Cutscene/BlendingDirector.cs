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
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Cutscene;

[Token(Token = "0x2001053")]
[RequireComponent(typeof(PlayableDirector))]
public class BlendingDirector : MonoBehaviour
{
    [Token(Token = "0x2001054")]
    public enum BlendType
    {
        [Token(Token = "0x4006572")]
        None,

        [Token(Token = "0x4006573")]
        In,

        [Token(Token = "0x4006574")]
        Out,

        [Token(Token = "0x4006575")]
        Seek,
    }

    [Token(Token = "0x2001055")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass46_0
    {
        [Token(Token = "0x4006576")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action onBlendInFinished;

        [Token(Token = "0x4006577")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BlendingDirector _003C_003E4__this;

        [Token(Token = "0x6006D00")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass46_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D00 token=0x6006D00 RVA=0x6C2000");
        }

        [Token(Token = "0x6006D01")]
        [Address(RVA = "0x21912E0", Offset = "0x218FCE0", VA = "0x1821912E0")]
        internal void _003CPlay_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D01 token=0x6006D01 RVA=0x21912E0");
        }
    }

    [Token(Token = "0x2001056")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass47_0
    {
        [Token(Token = "0x4006578")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action onFinished;

        [Token(Token = "0x4006579")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BlendingDirector _003C_003E4__this;

        [Token(Token = "0x6006D02")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass47_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D02 token=0x6006D02 RVA=0x6C2000");
        }

        [Token(Token = "0x6006D03")]
        [Address(RVA = "0x2191380", Offset = "0x218FD80", VA = "0x182191380")]
        internal void _003CStop_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D03 token=0x6006D03 RVA=0x2191380");
        }
    }

    [Token(Token = "0x2001057")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass48_0
    {
        [Token(Token = "0x400657A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action onFinished;

        [Token(Token = "0x400657B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BlendingDirector _003C_003E4__this;

        [Token(Token = "0x6006D04")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass48_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D04 token=0x6006D04 RVA=0x6C2000");
        }

        [Token(Token = "0x6006D05")]
        [Address(RVA = "0x2191380", Offset = "0x218FD80", VA = "0x182191380")]
        internal void _003CSeek_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D05 token=0x6006D05 RVA=0x2191380");
        }
    }

    [Token(Token = "0x2001058")]
    [CompilerGenerated]
    private sealed class _003CBlendIn_003Ed__50 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400657C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400657D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400657E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PlayableDirector director;

        [Token(Token = "0x400657F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float startTime;

        [Token(Token = "0x4006580")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public AnimationPlayableOutput output;

        [Token(Token = "0x4006581")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public float blendTime;

        [Token(Token = "0x4006582")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Action onFinished;

        [Token(Token = "0x4006583")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public BlendingDirector _003C_003E4__this;

        [Token(Token = "0x4006584")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private float _003Ct_003E5__2;

        [Token(Token = "0x170010A0")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006D09")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D09 token=0x6006D09 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170010A1")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006D0B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D0B token=0x6006D0B RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006D06")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CBlendIn_003Ed__50(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D06 token=0x6006D06 RVA=0x6C2010");
        }

        [Token(Token = "0x6006D07")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D07 token=0x6006D07 RVA=0x6C2000");
        }

        [Token(Token = "0x6006D08")]
        [Address(RVA = "0x21913C0", Offset = "0x218FDC0", VA = "0x1821913C0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D08 token=0x6006D08 RVA=0x21913C0");
        }

        [Token(Token = "0x6006D0A")]
        [Address(RVA = "0x2191720", Offset = "0x2190120", VA = "0x182191720", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D0A token=0x6006D0A RVA=0x2191720");
        }
    }

    [Token(Token = "0x2001059")]
    [CompilerGenerated]
    private sealed class _003CBlendOut_003Ed__49 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006585")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4006586")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006587")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float blendTime;

        [Token(Token = "0x4006588")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public float fromWeight;

        [Token(Token = "0x4006589")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AnimationPlayableOutput output;

        [Token(Token = "0x400658A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Action onFinished;

        [Token(Token = "0x400658B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public PlayableDirector director;

        [Token(Token = "0x400658C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public BlendingDirector _003C_003E4__this;

        [Token(Token = "0x400658D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private float _003Ct_003E5__2;

        [Token(Token = "0x170010A2")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006D0F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D0F token=0x6006D0F RVA=0x765DD0"); }
        }

        [Token(Token = "0x170010A3")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006D11")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D11 token=0x6006D11 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006D0C")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CBlendOut_003Ed__49(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D0C token=0x6006D0C RVA=0x6C2010");
        }

        [Token(Token = "0x6006D0D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D0D token=0x6006D0D RVA=0x6C2000");
        }

        [Token(Token = "0x6006D0E")]
        [Address(RVA = "0x2191760", Offset = "0x2190160", VA = "0x182191760", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D0E token=0x6006D0E RVA=0x2191760");
        }

        [Token(Token = "0x6006D10")]
        [Address(RVA = "0x2191AF0", Offset = "0x21904F0", VA = "0x182191AF0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D10 token=0x6006D10 RVA=0x2191AF0");
        }
    }

    [Token(Token = "0x200105A")]
    [CompilerGenerated]
    private sealed class _003CSeekBlend_003Ed__51 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400658E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400658F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006590")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BlendingDirector _003C_003E4__this;

        [Token(Token = "0x4006591")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float startTime;

        [Token(Token = "0x4006592")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float blendTime;

        [Token(Token = "0x4006593")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action onFinished;

        [Token(Token = "0x4006594")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _003Ct_003E5__2;

        [Token(Token = "0x170010A4")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006D15")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D15 token=0x6006D15 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170010A5")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006D17")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D17 token=0x6006D17 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006D12")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSeekBlend_003Ed__51(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D12 token=0x6006D12 RVA=0x6C2010");
        }

        [Token(Token = "0x6006D13")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D13 token=0x6006D13 RVA=0x6C2000");
        }

        [Token(Token = "0x6006D14")]
        [Address(RVA = "0x2191B30", Offset = "0x2190530", VA = "0x182191B30", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D14 token=0x6006D14 RVA=0x2191B30");
        }

        [Token(Token = "0x6006D16")]
        [Address(RVA = "0x2191F10", Offset = "0x2190910", VA = "0x182191F10", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D16 token=0x6006D16 RVA=0x2191F10");
        }
    }

    [Token(Token = "0x400655B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private PlayableDirector _playableDirector;

    [Token(Token = "0x400655C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private BlendType CurrentBlend__BackingField;

    [Token(Token = "0x400655D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private AnimationPlayableOutput _output;

    [Token(Token = "0x400655E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Playable _originalSourcePlayable;

    [Token(Token = "0x400655F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private Playable _clone;

    [Token(Token = "0x4006560")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private AnimationMixerPlayable _mixer;

    [Token(Token = "0x4006561")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private int _cloneIndex;

    [Token(Token = "0x4006562")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    private int _originalIndex;

    [Token(Token = "0x4006563")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private float _decreasingWeight;

    [Token(Token = "0x4006564")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    private float _increasingWeight;

    [Token(Token = "0x4006565")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private TrackAsset _trackAsset;

    [Token(Token = "0x4006566")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private double _outTime;

    [Token(Token = "0x4006567")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private Action _scheduledBlendOutCallback;

    [Token(Token = "0x4006568")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private float _scheduledBlendOutDuration;

    [Token(Token = "0x4006569")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private AnimationPlayableOutput _originalOutput;

    [Token(Token = "0x400656A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private int _outputTrackIndex;

    [Token(Token = "0x400656B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private Stopwatch _sw;

    [Token(Token = "0x400656C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static bool _abortBlendIn;

    [Token(Token = "0x400656D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private Coroutine _blendInCoroutine;

    [Token(Token = "0x400656E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private Coroutine _blendOutCoroutine;

    [Token(Token = "0x400656F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private Coroutine _seekBlendCoroutine;

    [Token(Token = "0x4006570")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private string _overrideDirectorOutputName;

    [Token(Token = "0x17001098")]
    public PlayableDirector PlayableDirector
    {
        [Token(Token = "0x6006CE9")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06006CE9 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._playableDirector;
        }
    }

    [Token(Token = "0x17001099")]
    public bool IsPlaying
    {
        [Token(Token = "0x6006CEA")]
        [Address(RVA = "0x218EDE0", Offset = "0x218D7E0", VA = "0x18218EDE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CEA token=0x6006CEA RVA=0x218EDE0"); }
    }

    [Token(Token = "0x1700109A")]
    public BlendType CurrentBlend
    {
        [Token(Token = "0x6006CEB")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006CEB nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentBlend__BackingField;
        }
        [Token(Token = "0x6006CEC")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06006CEC nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentBlend__BackingField = value;
        }
    }

    [Token(Token = "0x1700109B")]
    public bool IsBlending
    {
        [Token(Token = "0x6006CED")]
        [Address(RVA = "0x218EE80", Offset = "0x218D880", VA = "0x18218EE80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CED token=0x6006CED RVA=0x218EE80"); }
    }

    [Token(Token = "0x1700109C")]
    public bool IsBlendingOut
    {
        [Token(Token = "0x6006CEE")]
        [Address(RVA = "0x218EE90", Offset = "0x218D890", VA = "0x18218EE90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CEE token=0x6006CEE RVA=0x218EE90"); }
    }

    [Token(Token = "0x1700109D")]
    public bool IsBlendingIn
    {
        [Token(Token = "0x6006CEF")]
        [Address(RVA = "0xC1F4D0", Offset = "0xC1DED0", VA = "0x180C1F4D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CEF token=0x6006CEF RVA=0xC1F4D0"); }
    }

    [Token(Token = "0x1700109E")]
    public double TimeRemaining
    {
        [Token(Token = "0x6006CF0")]
        [Address(RVA = "0x218EEA0", Offset = "0x218D8A0", VA = "0x18218EEA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CF0 token=0x6006CF0 RVA=0x218EEA0"); }
    }

    [Token(Token = "0x1700109F")]
    public string Name
    {
        [Token(Token = "0x6006CF1")]
        [Address(RVA = "0x218EFF0", Offset = "0x218D9F0", VA = "0x18218EFF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CF1 token=0x6006CF1 RVA=0x218EFF0"); }
    }

    [Token(Token = "0x6006CF2")]
    [Address(RVA = "0x218F010", Offset = "0x218DA10", VA = "0x18218F010")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CF2 token=0x6006CF2 RVA=0x218F010");
    }

    [Token(Token = "0x6006CF3")]
    [Address(RVA = "0x218F150", Offset = "0x218DB50", VA = "0x18218F150")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CF3 token=0x6006CF3 RVA=0x218F150");
    }

    [Token(Token = "0x6006CF4")]
    [Address(RVA = "0x218F350", Offset = "0x218DD50", VA = "0x18218F350")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CF4 token=0x6006CF4 RVA=0x218F350");
    }

    [Token(Token = "0x6006CF5")]
    [Address(RVA = "0x218F350", Offset = "0x218DD50", VA = "0x18218F350")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CF5 token=0x6006CF5 RVA=0x218F350");
    }

    [Token(Token = "0x6006CF6")]
    [Address(RVA = "0x218F360", Offset = "0x218DD60", VA = "0x18218F360")]
    private void StopCoroutines()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CF6 token=0x6006CF6 RVA=0x218F360");
    }

    [Token(Token = "0x6006CF7")]
    [Address(RVA = "0x218F4E0", Offset = "0x218DEE0", VA = "0x18218F4E0")]
    private void BuildOutput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CF7 token=0x6006CF7 RVA=0x218F4E0");
    }

    [Token(Token = "0x6006CF8")]
    [Address(RVA = "0x218FF60", Offset = "0x218E960", VA = "0x18218FF60")]
    public void Play(
        [Optional] [DefaultParameterValue(0.5f)] float blendInDuration,
        [Optional] [DefaultParameterValue(0.5f)] float blendOutDuration,
        [Optional] [DefaultParameterValue(-1f)] float startTime,
        [Optional] [DefaultParameterValue(-1f)] float endTime,
        [Optional] Action onBlendInFinished,
        [Optional] Action onFinished
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CF8 token=0x6006CF8 RVA=0x218FF60");
    }

    [Token(Token = "0x6006CF9")]
    [Address(RVA = "0x21905B0", Offset = "0x218EFB0", VA = "0x1821905B0")]
    public void Stop([Optional] [DefaultParameterValue(0.5f)] float blendDuration, [Optional] Action onFinished)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CF9 token=0x6006CF9 RVA=0x21905B0");
    }

    [Token(Token = "0x6006CFA")]
    [Address(RVA = "0x21909A0", Offset = "0x218F3A0", VA = "0x1821909A0")]
    public void Seek(float toTime, float blendDuration, [Optional] Action onFinished)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CFA token=0x6006CFA RVA=0x21909A0");
    }

    [Token(Token = "0x6006CFB")]
    [Address(RVA = "0x2190D00", Offset = "0x218F700", VA = "0x182190D00")]
    [IteratorStateMachine(typeof(_003CBlendOut_003Ed__49))]
    private IEnumerator BlendOut(
        PlayableDirector director,
        AnimationPlayableOutput output,
        float blendTime,
        [Optional] [DefaultParameterValue(1f)] float fromWeight,
        [Optional] Action onFinished
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CFB token=0x6006CFB RVA=0x2190D00");
    }

    [Token(Token = "0x6006CFC")]
    [Address(RVA = "0x2190E90", Offset = "0x218F890", VA = "0x182190E90")]
    [IteratorStateMachine(typeof(_003CBlendIn_003Ed__50))]
    private IEnumerator BlendIn(
        PlayableDirector director,
        AnimationPlayableOutput output,
        float blendTime,
        [Optional] [DefaultParameterValue(-1f)] float startTime,
        [Optional] Action onFinished
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CFC token=0x6006CFC RVA=0x2190E90");
    }

    [Token(Token = "0x6006CFD")]
    [Address(RVA = "0x2191020", Offset = "0x218FA20", VA = "0x182191020")]
    [IteratorStateMachine(typeof(_003CSeekBlend_003Ed__51))]
    private IEnumerator SeekBlend(float blendTime, [Optional] [DefaultParameterValue(-1f)] float startTime, [Optional] Action onFinished)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CFD token=0x6006CFD RVA=0x2191020");
    }

    [Token(Token = "0x6006CFE")]
    [Address(RVA = "0x2191150", Offset = "0x218FB50", VA = "0x182191150")]
    public BlendingDirector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CFE token=0x6006CFE RVA=0x2191150");
    }

    [Token(Token = "0x6006CFF")]
    [Address(RVA = "0x2191230", Offset = "0x218FC30", VA = "0x182191230")]
    [CompilerGenerated]
    private void _003CUpdate_003Eb__41_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CFF token=0x6006CFF RVA=0x2191230");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cutscene;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.AnimationSequencePlayer;

[Token(Token = "0x20042CE")]
public static class SequencePlayer
{
    [Serializable]
    [Token(Token = "0x20042CF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40158CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40158CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Comparison<AnimationParams> _003C_003E9__14_1;

        [Token(Token = "0x40158CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Comparison<LipSyncParams> _003C_003E9__15_0;

        [Token(Token = "0x40158CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Comparison<SubtitleParams> _003C_003E9__16_0;

        [Token(Token = "0x6019566")]
        [Address(RVA = "0x1A434C0", Offset = "0x1A41EC0", VA = "0x181A434C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019566 token=0x6019566 RVA=0x1A434C0");
        }

        [Token(Token = "0x6019567")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019567 token=0x6019567 RVA=0x6C2000");
        }

        [Token(Token = "0x6019568")]
        [Address(RVA = "0xA66D30", Offset = "0xA65730", VA = "0x180A66D30")]
        internal int _003CRunAnimationSequenceTimelineAsync_003Eb__14_1(AnimationParams a, AnimationParams b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019568 token=0x6019568 RVA=0xA66D30");
        }

        [Token(Token = "0x6019569")]
        [Address(RVA = "0xA66D30", Offset = "0xA65730", VA = "0x180A66D30")]
        internal int _003CRunLipSyncSequenceTimelineAsync_003Eb__15_0(LipSyncParams a, LipSyncParams b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019569 token=0x6019569 RVA=0xA66D30");
        }

        [Token(Token = "0x601956A")]
        [Address(RVA = "0xA66D30", Offset = "0xA65730", VA = "0x180A66D30")]
        internal int _003CRunSubtitlesSequenceTimelineAsync_003Eb__16_0(SubtitleParams a, SubtitleParams b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601956A token=0x601956A RVA=0xA66D30");
        }
    }

    [Token(Token = "0x20042D0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x20042D1")]
        private struct _003C_003CRunAnimationSequenceTimelineAsync_003Eg__ExitTrigger_007C0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x40158D0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x40158D1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x40158D2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public float delay;

            [Token(Token = "0x40158D3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public _003C_003Ec__DisplayClass14_0 _003C_003E4__this;

            [Token(Token = "0x40158D4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public AnimationElement element;

            [Token(Token = "0x40158D5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x601956D")]
            [Address(RVA = "0x1A43780", Offset = "0x1A42180", VA = "0x181A43780", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601956D token=0x601956D RVA=0x1A43780");
            }

            [Token(Token = "0x601956E")]
            [Address(RVA = "0x1A43B70", Offset = "0x1A42570", VA = "0x181A43B70", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601956E token=0x601956E RVA=0x1A43B70");
            }
        }

        [Token(Token = "0x40158CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x40158CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Animator animator;

        [Token(Token = "0x601956B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601956B token=0x601956B RVA=0x6C2000");
        }

        [Token(Token = "0x601956C")]
        [Address(RVA = "0x1A43560", Offset = "0x1A41F60", VA = "0x181A43560")]
        [AsyncStateMachine(typeof(_003C_003CRunAnimationSequenceTimelineAsync_003Eg__ExitTrigger_007C0_003Ed))]
        internal Task _003CRunAnimationSequenceTimelineAsync_003Eg__ExitTrigger_007C0(AnimationElement element, float delay)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601956C token=0x601956C RVA=0x1A43560");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20042D2")]
    [CompilerGenerated]
    private struct _003CRunAnimationSequenceTimelineAsync_003Ed__14 : IAsyncStateMachine
    {
        [Token(Token = "0x40158D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40158D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40158D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x40158D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Animator animator;

        [Token(Token = "0x40158DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public List<AnimationParams> keysWithParams;

        [Token(Token = "0x40158DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private _003C_003Ec__DisplayClass14_0 _003C_003E8__1;

        [Token(Token = "0x40158DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public AnimationDictionary animationDictionary;

        [Token(Token = "0x40158DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private AnimatorResetter _003Cresetter_003E5__2;

        [Token(Token = "0x40158DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private List<AnimationParams> _003CsortedKeys_003E5__3;

        [Token(Token = "0x40158DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private float _003CsequenceStartTime_003E5__4;

        [Token(Token = "0x40158E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private List<(AnimationParams Key, float EndTime)> _003CactiveAnimations_003E5__5;

        [Token(Token = "0x40158E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private List<(GameObject[] Props, float StartTime, float EndTime)> _003CactiveProps_003E5__6;

        [Token(Token = "0x40158E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private int _003CnextKeyIndex_003E5__7;

        [Token(Token = "0x40158E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x601956F")]
        [Address(RVA = "0x1A43BD0", Offset = "0x1A425D0", VA = "0x181A43BD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601956F token=0x601956F RVA=0x1A43BD0");
        }

        [Token(Token = "0x6019570")]
        [Address(RVA = "0x1A45A60", Offset = "0x1A44460", VA = "0x181A45A60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019570 token=0x6019570 RVA=0x1A45A60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20042D3")]
    [CompilerGenerated]
    private struct _003CRunCombinedSequence_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x40158E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40158E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40158E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Animator animator;

        [Token(Token = "0x40158E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AnimationDictionary animationDictionary;

        [Token(Token = "0x40158E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public List<AnimationParams> animKeys;

        [Token(Token = "0x40158E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public SecondaryAnimationDictionary secondaryAnimationDictionary;

        [Token(Token = "0x40158EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public List<AnimationParams> secondaryAnimKeys;

        [Token(Token = "0x40158EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public ULipSyncCurvesPlayer lipSyncPlayer;

        [Token(Token = "0x40158EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public LipSyncDictionary lipSyncDictionary;

        [Token(Token = "0x40158ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public List<LipSyncParams> lipSyncKeys;

        [Token(Token = "0x40158EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public List<SubtitleParams> subtitleKeys;

        [Token(Token = "0x40158EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x40158F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6019571")]
        [Address(RVA = "0x1A45AC0", Offset = "0x1A444C0", VA = "0x181A45AC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019571 token=0x6019571 RVA=0x1A45AC0");
        }

        [Token(Token = "0x6019572")]
        [Address(RVA = "0x1A46820", Offset = "0x1A45220", VA = "0x181A46820", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019572 token=0x6019572 RVA=0x1A46820");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20042D4")]
    [CompilerGenerated]
    private struct _003CRunLipSyncSequenceTimelineAsync_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x40158F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40158F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40158F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public List<LipSyncParams> lipSyncKeys;

        [Token(Token = "0x40158F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x40158F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ULipSyncCurvesPlayer lipSyncPlayer;

        [Token(Token = "0x40158F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public LipSyncDictionary lipSyncDictionary;

        [Token(Token = "0x40158F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private List<LipSyncParams> _003CsortedKeys_003E5__2;

        [Token(Token = "0x40158F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private float _003CsequenceStartTime_003E5__3;

        [Token(Token = "0x40158F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        private float _003CactiveLipSyncEndTime_003E5__4;

        [Token(Token = "0x40158FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private LipSyncParams _003CactiveLipSync_003E5__5;

        [Token(Token = "0x40158FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private int _003CnextKeyIndex_003E5__6;

        [Token(Token = "0x40158FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6019573")]
        [Address(RVA = "0x1A46880", Offset = "0x1A45280", VA = "0x181A46880", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019573 token=0x6019573 RVA=0x1A46880");
        }

        [Token(Token = "0x6019574")]
        [Address(RVA = "0x1A47860", Offset = "0x1A46260", VA = "0x181A47860", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019574 token=0x6019574 RVA=0x1A47860");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20042D5")]
    [CompilerGenerated]
    private struct _003CRunSubtitlesSequenceTimelineAsync_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x40158FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40158FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40158FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public List<SubtitleParams> subtitleKeys;

        [Token(Token = "0x4015900")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4015901")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private List<SubtitleParams> _003CsortedKeys_003E5__2;

        [Token(Token = "0x4015902")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _003CsequenceStartTime_003E5__3;

        [Token(Token = "0x4015903")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private float _003CactiveSubtitleEndTime_003E5__4;

        [Token(Token = "0x4015904")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private SubtitleParams _003CactiveSubtitle_003E5__5;

        [Token(Token = "0x4015905")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private string _003CactiveSubtitleText_003E5__6;

        [Token(Token = "0x4015906")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private int _003CnextKeyIndex_003E5__7;

        [Token(Token = "0x4015907")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6019575")]
        [Address(RVA = "0x1A478C0", Offset = "0x1A462C0", VA = "0x181A478C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019575 token=0x6019575 RVA=0x1A478C0");
        }

        [Token(Token = "0x6019576")]
        [Address(RVA = "0x1A48810", Offset = "0x1A47210", VA = "0x181A48810", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019576 token=0x6019576 RVA=0x1A48810");
        }
    }

    [Token(Token = "0x40158C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static bool IsPlaying__BackingField;

    [Token(Token = "0x40158C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private static Action<bool> m_OnPlayingStateChanged;

    [Token(Token = "0x40158C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private static Action<string> m_OnSubtitleChanged;

    [Token(Token = "0x40158C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static CancellationTokenSource _cancellationTokenSource;

    [Token(Token = "0x40158C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private static string _currentSubtitle;

    [Token(Token = "0x40158C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private static ULipSyncCurvesPlayer _lipSyncPlayer;

    [Token(Token = "0x17003F46")]
    public static bool IsPlaying
    {
        [Token(Token = "0x6019558")]
        [Address(RVA = "0x1A41AB0", Offset = "0x1A404B0", VA = "0x181A41AB0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019558 token=0x6019558 RVA=0x1A41AB0"); }
        [Token(Token = "0x6019559")]
        [Address(RVA = "0x1A41AF0", Offset = "0x1A404F0", VA = "0x181A41AF0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019559 token=0x6019559 RVA=0x1A41AF0"); }
    }

    [Token(Token = "0x14000527")]
    public static event Action<bool> OnPlayingStateChanged
    {
        [Token(Token = "0x601955A")]
        [Address(RVA = "0x1A41B30", Offset = "0x1A40530", VA = "0x181A41B30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601955A token=0x601955A RVA=0x1A41B30"); }
        [Token(Token = "0x601955B")]
        [Address(RVA = "0x1A41C70", Offset = "0x1A40670", VA = "0x181A41C70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601955B token=0x601955B RVA=0x1A41C70"); }
    }

    [Token(Token = "0x14000528")]
    public static event Action<string> OnSubtitleChanged
    {
        [Token(Token = "0x601955C")]
        [Address(RVA = "0x1A41DB0", Offset = "0x1A407B0", VA = "0x181A41DB0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601955C token=0x601955C RVA=0x1A41DB0"); }
        [Token(Token = "0x601955D")]
        [Address(RVA = "0x1A41EF0", Offset = "0x1A408F0", VA = "0x181A41EF0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601955D token=0x601955D RVA=0x1A41EF0"); }
    }

    [Token(Token = "0x601955E")]
    [Address(RVA = "0x1A42030", Offset = "0x1A40A30", VA = "0x181A42030")]
    [AsyncStateMachine(typeof(_003CRunCombinedSequence_003Ed__13))]
    public static Task RunCombinedSequence(
        Animator animator,
        AnimationDictionary animationDictionary,
        List<AnimationParams> animKeys,
        SecondaryAnimationDictionary secondaryAnimationDictionary,
        List<AnimationParams> secondaryAnimKeys,
        ULipSyncCurvesPlayer lipSyncPlayer,
        LipSyncDictionary lipSyncDictionary,
        List<LipSyncParams> lipSyncKeys,
        List<SubtitleParams> subtitleKeys
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601955E token=0x601955E RVA=0x1A42030");
    }

    [Token(Token = "0x601955F")]
    [Address(RVA = "0x1A42490", Offset = "0x1A40E90", VA = "0x181A42490")]
    [AsyncStateMachine(typeof(_003CRunAnimationSequenceTimelineAsync_003Ed__14))]
    private static Task RunAnimationSequenceTimelineAsync(
        Animator animator,
        AnimationDictionary animationDictionary,
        List<AnimationParams> keysWithParams,
        CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601955F token=0x601955F RVA=0x1A42490");
    }

    [Token(Token = "0x6019560")]
    [Address(RVA = "0x1A42760", Offset = "0x1A41160", VA = "0x181A42760")]
    [AsyncStateMachine(typeof(_003CRunLipSyncSequenceTimelineAsync_003Ed__15))]
    private static Task RunLipSyncSequenceTimelineAsync(
        ULipSyncCurvesPlayer lipSyncPlayer,
        LipSyncDictionary lipSyncDictionary,
        List<LipSyncParams> lipSyncKeys,
        CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019560 token=0x6019560 RVA=0x1A42760");
    }

    [Token(Token = "0x6019561")]
    [Address(RVA = "0x1A42A40", Offset = "0x1A41440", VA = "0x181A42A40")]
    [AsyncStateMachine(typeof(_003CRunSubtitlesSequenceTimelineAsync_003Ed__16))]
    private static Task RunSubtitlesSequenceTimelineAsync(List<SubtitleParams> subtitleKeys, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019561 token=0x6019561 RVA=0x1A42A40");
    }

    [Token(Token = "0x6019562")]
    [Address(RVA = "0x1A42C60", Offset = "0x1A41660", VA = "0x181A42C60")]
    public static void StopSequence()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019562 token=0x6019562 RVA=0x1A42C60");
    }

    [Token(Token = "0x6019563")]
    [Address(RVA = "0x1A42DC0", Offset = "0x1A417C0", VA = "0x181A42DC0")]
    private static void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019563 token=0x6019563 RVA=0x1A42DC0");
    }

    [Token(Token = "0x6019564")]
    [Address(RVA = "0x1A42F60", Offset = "0x1A41960", VA = "0x181A42F60")]
    private static void DisableAllProps(AnimationDictionary sequenceDictionary)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019564 token=0x6019564 RVA=0x1A42F60");
    }

    [Token(Token = "0x6019565")]
    [Address(RVA = "0x1A43390", Offset = "0x1A41D90", VA = "0x181A43390")]
    private static void SetPropsActive(GameObject[] props, bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019565 token=0x6019565 RVA=0x1A43390");
    }
}

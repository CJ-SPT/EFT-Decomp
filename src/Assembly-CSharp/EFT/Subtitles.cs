// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.AnimationSequencePlayer;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001F11")]
public sealed class Subtitles : IDisposable
{
    [Token(Token = "0x2001F12")]
    public sealed class ActiveCCLine
    {
        [Token(Token = "0x400B61A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly SubtitleParams Line;

        [Token(Token = "0x400B61B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly Task Task;

        [Token(Token = "0x400B61C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public readonly string LocalizedText;

        [Token(Token = "0x600C870")]
        [Address(RVA = "0xA86BE0", Offset = "0xA855E0", VA = "0x180A86BE0")]
        public ActiveCCLine(SubtitleParams line, Task task)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C870 token=0x600C870 RVA=0xA86BE0");
        }
    }

    [Serializable]
    [Token(Token = "0x2001F13")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400B61D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400B61E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<double> _003C_003E9__21_0;

        [Token(Token = "0x400B61F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<CCLine, SubtitleParams> _003C_003E9__28_0;

        [Token(Token = "0x600C871")]
        [Address(RVA = "0xA86D30", Offset = "0xA85730", VA = "0x180A86D30")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C871 token=0x600C871 RVA=0xA86D30");
        }

        [Token(Token = "0x600C872")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C872 token=0x600C872 RVA=0x6C2000");
        }

        [Token(Token = "0x600C873")]
        [Address(RVA = "0xA86DD0", Offset = "0xA857D0", VA = "0x180A86DD0")]
        internal double _003C_002Ector_003Eb__21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C873 token=0x600C873 RVA=0xA86DD0");
        }

        [Token(Token = "0x600C874")]
        [Address(RVA = "0xA86E20", Offset = "0xA85820", VA = "0x180A86E20")]
        internal SubtitleParams _003CParse_003Eb__28_0(CCLine cc)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C874 token=0x600C874 RVA=0xA86E20");
        }
    }

    [Token(Token = "0x2001F14")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass25_0
    {
        [Token(Token = "0x400B620")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Subtitles _003C_003E4__this;

        [Token(Token = "0x400B621")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public double startTime;

        [Token(Token = "0x400B622")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public double seconds;

        [Token(Token = "0x600C875")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass25_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C875 token=0x600C875 RVA=0x6C2000");
        }

        [Token(Token = "0x600C876")]
        [Address(RVA = "0xA86EF0", Offset = "0xA858F0", VA = "0x180A86EF0")]
        internal bool _003CDelay_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C876 token=0x600C876 RVA=0xA86EF0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F15")]
    [CompilerGenerated]
    private struct _003CShowLine_003Ed__24 : IAsyncStateMachine
    {
        [Token(Token = "0x400B623")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B624")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B625")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Subtitles _003C_003E4__this;

        [Token(Token = "0x400B626")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SubtitleParams line;

        [Token(Token = "0x400B627")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private float _003Cduration_003E5__2;

        [Token(Token = "0x400B628")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private CancellationToken _003CstopToken_003E5__3;

        [Token(Token = "0x400B629")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private ActiveCCLine _003CactiveLine_003E5__4;

        [Token(Token = "0x400B62A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C877")]
        [Address(RVA = "0xA86F40", Offset = "0xA85940", VA = "0x180A86F40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C877 token=0x600C877 RVA=0xA86F40");
        }

        [Token(Token = "0x600C878")]
        [Address(RVA = "0xA87640", Offset = "0xA86040", VA = "0x180A87640", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C878 token=0x600C878 RVA=0xA87640");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F16")]
    [CompilerGenerated]
    private struct _003CStart_003Ed__23 : IAsyncStateMachine
    {
        [Token(Token = "0x400B62B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B62C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B62D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Subtitles _003C_003E4__this;

        [Token(Token = "0x400B62E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003CstopToken_003E5__2;

        [Token(Token = "0x400B62F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C879")]
        [Address(RVA = "0xA876A0", Offset = "0xA860A0", VA = "0x180A876A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C879 token=0x600C879 RVA=0xA876A0");
        }

        [Token(Token = "0x600C87A")]
        [Address(RVA = "0xA87D90", Offset = "0xA86790", VA = "0x180A87D90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C87A token=0x600C87A RVA=0xA87D90");
        }
    }

    [Token(Token = "0x400B60F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<ActiveCCLine> m_OnNewCCLine;

    [Token(Token = "0x400B610")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action m_OnSubtitlesEnded;

    [Token(Token = "0x400B611")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private string _localizationKey;

    [Token(Token = "0x400B612")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private IEnumerable<SubtitleParams> _lines;

    [Token(Token = "0x400B613")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly double _startTime;

    [Token(Token = "0x400B614")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly CompositeDisposable _disposeTrigger;

    [Token(Token = "0x400B615")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly CompositeDisposable _stopTrigger;

    [Token(Token = "0x400B616")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly List<Task> _lineTasks;

    [Token(Token = "0x400B617")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly List<ActiveCCLine> _currentLines;

    [Token(Token = "0x400B618")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private double Duration__BackingField;

    [Token(Token = "0x400B619")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly Func<double> _passedTimeFunc;

    [Token(Token = "0x17001D3E")]
    public double Duration
    {
        [Token(Token = "0x600C864")]
        [Address(RVA = "0xA85A40", Offset = "0xA84440", VA = "0x180A85A40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C864 nativeRVA=0xA85A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Duration__BackingField;
        }
        [Token(Token = "0x600C865")]
        [Address(RVA = "0xA85A50", Offset = "0xA84450", VA = "0x180A85A50")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600C865 nativeRVA=0xA85A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Duration__BackingField = value;
        }
    }

    [Token(Token = "0x17001D3F")]
    public IEnumerable<ActiveCCLine> CurrentLines
    {
        [Token(Token = "0x600C866")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C866 token=0x600C866 RVA=0x7226E0"); }
    }

    [Token(Token = "0x1400024D")]
    public event Action<ActiveCCLine> OnNewCCLine
    {
        [Token(Token = "0x600C860")]
        [Address(RVA = "0xA85640", Offset = "0xA84040", VA = "0x180A85640")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C860 token=0x600C860 RVA=0xA85640"); }
        [Token(Token = "0x600C861")]
        [Address(RVA = "0xA85750", Offset = "0xA84150", VA = "0x180A85750")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C861 token=0x600C861 RVA=0xA85750"); }
    }

    [Token(Token = "0x1400024E")]
    public event Action OnSubtitlesEnded
    {
        [Token(Token = "0x600C862")]
        [Address(RVA = "0xA85860", Offset = "0xA84260", VA = "0x180A85860")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C862 token=0x600C862 RVA=0xA85860"); }
        [Token(Token = "0x600C863")]
        [Address(RVA = "0xA85950", Offset = "0xA84350", VA = "0x180A85950")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C863 token=0x600C863 RVA=0xA85950"); }
    }

    [Token(Token = "0x600C867")]
    [Address(RVA = "0xA85A60", Offset = "0xA84460", VA = "0x180A85A60")]
    public Subtitles(IEnumerable<SubtitleParams> subtitlesData, [Optional] Func<double> passedTimeFunk)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C867 token=0x600C867 RVA=0xA85A60");
    }

    [Token(Token = "0x600C868")]
    [Address(RVA = "0xA85FE0", Offset = "0xA849E0", VA = "0x180A85FE0")]
    private void Init(IEnumerable<SubtitleParams> subtitlesData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C868 token=0x600C868 RVA=0xA85FE0");
    }

    [Token(Token = "0x600C869")]
    [Address(RVA = "0xA862E0", Offset = "0xA84CE0", VA = "0x180A862E0")]
    [AsyncStateMachine(typeof(_003CStart_003Ed__23))]
    private Task Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C869 token=0x600C869 RVA=0xA862E0");
    }

    [Token(Token = "0x600C86A")]
    [Address(RVA = "0xA86490", Offset = "0xA84E90", VA = "0x180A86490")]
    [AsyncStateMachine(typeof(_003CShowLine_003Ed__24))]
    private Task ShowLine(SubtitleParams line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C86A token=0x600C86A RVA=0xA86490");
    }

    [Token(Token = "0x600C86B")]
    [Address(RVA = "0xA866A0", Offset = "0xA850A0", VA = "0x180A866A0")]
    private Task Delay(double seconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C86B token=0x600C86B RVA=0xA866A0");
    }

    [Token(Token = "0x600C86C")]
    [Address(RVA = "0xA86810", Offset = "0xA85210", VA = "0x180A86810")]
    private void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C86C token=0x600C86C RVA=0xA86810");
    }

    [Token(Token = "0x600C86D")]
    [Address(RVA = "0xA86880", Offset = "0xA85280", VA = "0x180A86880", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C86D token=0x600C86D RVA=0xA86880");
    }

    [Token(Token = "0x600C86E")]
    [Address(RVA = "0xA868A0", Offset = "0xA852A0", VA = "0x180A868A0")]
    private void Parse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C86E token=0x600C86E RVA=0xA868A0");
    }

    [Token(Token = "0x600C86F")]
    [Address(RVA = "0xA86BD0", Offset = "0xA855D0", VA = "0x180A86BD0")]
    [CompilerGenerated]
    private void _003C_002Ector_003Eb__21_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C86F token=0x600C86F RVA=0xA86BD0");
    }
}

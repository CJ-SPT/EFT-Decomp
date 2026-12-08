// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Threading;
using Il2CppDummyDll;
using UnityEngine.Profiling;

[Token(Token = "0x20000F7")]
public sealed class ProfilerSpikeAnalyzer : IDisposable
{
    [Token(Token = "0x20000F8")]
    private sealed class RecorderData
    {
        [Token(Token = "0x4000648")]
        [FieldOffset(Offset = "0x10")]
        private readonly Recorder _recorder;

        [Token(Token = "0x4000649")]
        [FieldOffset(Offset = "0x18")]
        private readonly bool _divideBySamplesCount;

        [Token(Token = "0x600065D")]
        [Address(RVA = "0x9624E0", Offset = "0x960EE0", VA = "0x1809624E0")]
        internal RecorderData(Recorder recorder, bool divideBySamplesCount = false)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600065D token=0x600065D RVA=0x9624E0");
        }

        [Token(Token = "0x600065E")]
        [Address(RVA = "0x1708B40", Offset = "0x1707540", VA = "0x181708B40")]
        internal long ElapsedNanoseconds()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600065E token=0x600065E RVA=0x1708B40");
        }
    }

    [Token(Token = "0x20000F9")]
    private struct SpikeFile
    {
        [Token(Token = "0x400064A")]
        [FieldOffset(Offset = "0x0")]
        public string path;

        [Token(Token = "0x400064B")]
        [FieldOffset(Offset = "0x8")]
        public float time;

        [Token(Token = "0x400064C")]
        [FieldOffset(Offset = "0xC")]
        public int profilerFrame;

        [Token(Token = "0x400064D")]
        [FieldOffset(Offset = "0x10")]
        public int gameFrame;
    }

    [Token(Token = "0x400063E")]
    [FieldOffset(Offset = "0x10")]
    private readonly RecorderData[] _addRecorders;

    [Token(Token = "0x400063F")]
    [FieldOffset(Offset = "0x18")]
    private readonly RecorderData[] _subtractRecorders;

    [Token(Token = "0x4000640")]
    [FieldOffset(Offset = "0x20")]
    private readonly Recorder _embeddedProfilerRecorder;

    [Token(Token = "0x4000641")]
    [FieldOffset(Offset = "0x28")]
    private readonly float _triggerTime;

    [Token(Token = "0x4000642")]
    [FieldOffset(Offset = "0x30")]
    private readonly string _workingDirectory;

    [Token(Token = "0x4000643")]
    [FieldOffset(Offset = "0x38")]
    private readonly string _baseFileName;

    [Token(Token = "0x4000644")]
    [FieldOffset(Offset = "0x40")]
    private readonly WaitCallback _renameCallBack;

    [Token(Token = "0x4000645")]
    [FieldOffset(Offset = "0x48")]
    private int _fileNumber;

    [Token(Token = "0x4000646")]
    [FieldOffset(Offset = "0x50")]
    private SpikeFile _currentSpike;

    [Token(Token = "0x4000647")]
    [FieldOffset(Offset = "0x68")]
    private string _currentFile;

    [Token(Token = "0x6000653")]
    [Address(RVA = "0x1707620", Offset = "0x1706020", VA = "0x181707620")]
    public ProfilerSpikeAnalyzer(
        string workingDirectory,
        IReadOnlyList<ProfilingRecorderConfig> addRecorders,
        IReadOnlyList<ProfilingRecorderConfig> subtractRecorders,
        float triggerTime,
        int framesPerFile,
        bool paused,
        params ProfilerArea[] profilerAreas
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000653 token=0x6000653 RVA=0x1707620");
    }

    [Token(Token = "0x6000654")]
    [Address(RVA = "0x1707C30", Offset = "0x1706630", VA = "0x181707C30", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000654 token=0x6000654 RVA=0x1707C30");
    }

    [Token(Token = "0x6000655")]
    [Address(RVA = "0x1707F80", Offset = "0x1706980", VA = "0x181707F80")]
    private static RecorderData[] CreateRecorders(IReadOnlyList<ProfilingRecorderConfig> configs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000655 token=0x6000655 RVA=0x1707F80");
    }

    [Token(Token = "0x6000656")]
    [Address(RVA = "0x17082A0", Offset = "0x1706CA0", VA = "0x1817082A0")]
    private string FileNameGetter(int fileNumber)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000656 token=0x6000656 RVA=0x17082A0");
    }

    [Token(Token = "0x6000657")]
    [Address(RVA = "0x17083C0", Offset = "0x1706DC0", VA = "0x1817083C0")]
    private static long GetRecordersElapsedNanoseconds(RecorderData[] recorders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000657 token=0x6000657 RVA=0x17083C0");
    }

    [Token(Token = "0x6000658")]
    [Address(RVA = "0x1708490", Offset = "0x1706E90", VA = "0x181708490")]
    private void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000658 token=0x6000658 RVA=0x1708490");
    }

    [Token(Token = "0x6000659")]
    [Address(RVA = "0x1708570", Offset = "0x1706F70", VA = "0x181708570")]
    private void BeforeNewFileCreated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000659 token=0x6000659 RVA=0x1708570");
    }

    [Token(Token = "0x600065A")]
    [Address(RVA = "0x1708670", Offset = "0x1707070", VA = "0x181708670")]
    public void Pause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600065A token=0x600065A RVA=0x1708670");
    }

    [Token(Token = "0x600065B")]
    [Address(RVA = "0x17086E0", Offset = "0x17070E0", VA = "0x1817086E0")]
    public void Resume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600065B token=0x600065B RVA=0x17086E0");
    }

    [Token(Token = "0x600065C")]
    [Address(RVA = "0x1708750", Offset = "0x1707150", VA = "0x181708750")]
    private void RenameFile(object state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600065C token=0x600065C RVA=0x1708750");
    }
}

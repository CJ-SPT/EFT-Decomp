// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Il2CppDummyDll;
using UnityEngine.Profiling;

[Token(Token = "0x20000F0")]
public sealed class EmbeddedProfiler : IDisposable
{
    [Token(Token = "0x20000F1")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400062B")]
        [FieldOffset(Offset = "0x0")]
        public static WaitCallback _003C0_003E__PruneFile;
    }

    [Token(Token = "0x400061C")]
    [FieldOffset(Offset = "0x0")]
    private static EmbeddedProfiler _instance;

    [Token(Token = "0x400061D")]
    [FieldOffset(Offset = "0x10")]
    private readonly Queue<string> _files;

    [Token(Token = "0x400061E")]
    [FieldOffset(Offset = "0x18")]
    private readonly WaitCallback _pruneFileCallBack;

    [Token(Token = "0x400061F")]
    [FieldOffset(Offset = "0x20")]
    private readonly CustomSampler _updateSampler;

    [Token(Token = "0x4000620")]
    [FieldOffset(Offset = "0x28")]
    private Func<int, string> _fileNameGetter;

    [Token(Token = "0x4000621")]
    [FieldOffset(Offset = "0x30")]
    private int _framesPerFile;

    [Token(Token = "0x4000622")]
    [FieldOffset(Offset = "0x34")]
    private int _maxFilesCount;

    [Token(Token = "0x4000623")]
    [FieldOffset(Offset = "0x38")]
    private int _frameCounter;

    [Token(Token = "0x4000624")]
    [FieldOffset(Offset = "0x3C")]
    private int _fileCounter;

    [Token(Token = "0x4000625")]
    [FieldOffset(Offset = "0x40")]
    private bool _paused;

    [Token(Token = "0x4000626")]
    [FieldOffset(Offset = "0x41")]
    private bool _keepCurrentFile;

    [Token(Token = "0x4000627")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action m_OnUpdate;

    [Token(Token = "0x4000628")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action m_BeforeNewFileCreated;

    [Token(Token = "0x4000629")]
    public const string UpdateSamplerName = "EmbeddedProfiler.Update";

    [Token(Token = "0x400062A")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private bool Started__BackingField;

    [Token(Token = "0x170001D6")]
    public int CurrentFrameCounter
    {
        [Token(Token = "0x600062F")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get
        {
            // Reimplemented token=0x0600062F nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._frameCounter;
        }
    }

    [Token(Token = "0x170001D7")]
    public static EmbeddedProfiler Instance
    {
        [Token(Token = "0x6000630")]
        [Address(RVA = "0x17046E0", Offset = "0x17030E0", VA = "0x1817046E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000630 token=0x6000630 RVA=0x17046E0"); }
    }

    [Token(Token = "0x170001D8")]
    public bool Started
    {
        [Token(Token = "0x6000633")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000633 nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Started__BackingField;
        }
        [Token(Token = "0x6000634")]
        [Address(RVA = "0xC20920", Offset = "0xC1F320", VA = "0x180C20920")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000634 nativeRVA=0xC20920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Started__BackingField = value;
        }
    }

    [Token(Token = "0x170001D9")]
    public bool Paused
    {
        [Token(Token = "0x6000635")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        get
        {
            // Reimplemented token=0x06000635 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._paused;
        }
        [Token(Token = "0x6000636")]
        [Address(RVA = "0x1704B10", Offset = "0x1703510", VA = "0x181704B10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000636 token=0x6000636 RVA=0x1704B10"); }
    }

    [Token(Token = "0x14000007")]
    public event Action OnUpdate
    {
        [Token(Token = "0x600062B")]
        [Address(RVA = "0x1704320", Offset = "0x1702D20", VA = "0x181704320")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600062B token=0x600062B RVA=0x1704320"); }
        [Token(Token = "0x600062C")]
        [Address(RVA = "0x1704410", Offset = "0x1702E10", VA = "0x181704410")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600062C token=0x600062C RVA=0x1704410"); }
    }

    [Token(Token = "0x14000008")]
    public event Action BeforeNewFileCreated
    {
        [Token(Token = "0x600062D")]
        [Address(RVA = "0x1704500", Offset = "0x1702F00", VA = "0x181704500")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600062D token=0x600062D RVA=0x1704500"); }
        [Token(Token = "0x600062E")]
        [Address(RVA = "0x17045F0", Offset = "0x1702FF0", VA = "0x1817045F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600062E token=0x600062E RVA=0x17045F0"); }
    }

    [Token(Token = "0x6000631")]
    [Address(RVA = "0x17047A0", Offset = "0x17031A0", VA = "0x1817047A0")]
    private EmbeddedProfiler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000631 token=0x6000631 RVA=0x17047A0");
    }

    [Token(Token = "0x6000632")]
    [Address(RVA = "0x1704A80", Offset = "0x1703480", VA = "0x181704A80", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000632 token=0x6000632 RVA=0x1704A80");
    }

    [Token(Token = "0x6000637")]
    [Address(RVA = "0x1704B80", Offset = "0x1703580", VA = "0x181704B80")]
    public void StartProfiling(
        Func<int, string> fileNameGetter,
        int framesPerFile,
        int maxFilesCount,
        bool paused,
        params ProfilerArea[] profilerAreas
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000637 token=0x6000637 RVA=0x1704B80");
    }

    [Token(Token = "0x6000638")]
    [Address(RVA = "0x1704E00", Offset = "0x1703800", VA = "0x181704E00")]
    public void StopProfiling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000638 token=0x6000638 RVA=0x1704E00");
    }

    [Token(Token = "0x6000639")]
    [Address(RVA = "0x1704ED0", Offset = "0x17038D0", VA = "0x181704ED0")]
    public static void EnableAreas(params ProfilerArea[] profilerAreas)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000639 token=0x6000639 RVA=0x1704ED0");
    }

    [Token(Token = "0x600063A")]
    [Address(RVA = "0x1705040", Offset = "0x1703A40", VA = "0x181705040")]
    private void CreateNewProfilerLogFile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600063A token=0x600063A RVA=0x1705040");
    }

    [Token(Token = "0x600063B")]
    [Address(RVA = "0x17051D0", Offset = "0x1703BD0", VA = "0x1817051D0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600063B token=0x600063B RVA=0x17051D0");
    }

    [Token(Token = "0x600063C")]
    [Address(RVA = "0xECF0C0", Offset = "0xECDAC0", VA = "0x180ECF0C0")]
    public void KeepCurrentFile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600063C token=0x600063C RVA=0xECF0C0");
    }

    [Token(Token = "0x600063D")]
    [Address(RVA = "0x17052D0", Offset = "0x1703CD0", VA = "0x1817052D0")]
    private static void PruneFile(object state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600063D token=0x600063D RVA=0x17052D0");
    }

    [Token(Token = "0x600063E")]
    [Address(RVA = "0x1705320", Offset = "0x1703D20", VA = "0x181705320")]
    public void PruneAllFiles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600063E token=0x600063E RVA=0x1705320");
    }

    [Token(Token = "0x600063F")]
    [Address(RVA = "0x17053E0", Offset = "0x1703DE0", VA = "0x1817053E0")]
    [CompilerGenerated]
    private string _003CCreateNewProfilerLogFile_003Eg__CreateLogFile_007C34_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600063F token=0x600063F RVA=0x17053E0");
    }
}

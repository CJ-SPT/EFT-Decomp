// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace FilesChecker;

[Token(Token = "0x2000007")]
public sealed class ConsistencyController : IConsistencyController, IFilesChecker
{
    [Token(Token = "0x2000008")]
    private sealed class CheckResult : ICheckResult
    {
        [Token(Token = "0x4000014")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private TimeSpan ElapsedTime__BackingField;

        [Token(Token = "0x4000015")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private Exception Exception__BackingField;

        [Token(Token = "0x17000001")]
        public TimeSpan ElapsedTime
        {
            [Token(Token = "0x6000015")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=0x747140"); }
            [Token(Token = "0x6000016")]
            [Address(RVA = "0xE10590", Offset = "0xE0EF90", VA = "0x180E10590")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0xE10590"); }
        }

        [Token(Token = "0x17000002")]
        public Exception Exception
        {
            [Token(Token = "0x6000017")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "5")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=0x765DD0"); }
            [Token(Token = "0x6000018")]
            [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=0x759C30"); }
        }

        [Token(Token = "0x6000019")]
        [Address(RVA = "0x2877910", Offset = "0x2876310", VA = "0x182877910")]
        internal static ICheckResult Succeed(TimeSpan elapsedTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=0x2877910");
        }

        [Token(Token = "0x600001A")]
        [Address(RVA = "0x2877960", Offset = "0x2876360", VA = "0x182877960")]
        internal static ICheckResult Failed(TimeSpan elapsedTime, Exception exception)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=0x2877960");
        }

        [Token(Token = "0x600001B")]
        [Address(RVA = "0x2877A10", Offset = "0x2876410", VA = "0x182877A10")]
        internal static ICheckResult Cancelled(TimeSpan elapsedTime, [Optional] OperationCanceledException exception)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=0x2877A10");
        }

        [Token(Token = "0x600001C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public CheckResult()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000009")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x4000016")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string buildId;

        [Token(Token = "0x600001D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=0x6C2000");
        }

        [Token(Token = "0x600001E")]
        [Address(RVA = "0x2877AE0", Offset = "0x28764E0", VA = "0x182877AE0")]
        internal void _003CPreloadAsync_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001E token=0x600001E RVA=0x2877AE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200000A")]
    [CompilerGenerated]
    private struct _003CEnsureConsistency_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x4000017")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000018")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<ICheckResult> _003C_003Et__builder;

        [Token(Token = "0x4000019")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ConsistencyController _003C_003E4__this;

        [Token(Token = "0x400001A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action<int, int> onProgress;

        [Token(Token = "0x400001B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ConsistencyEnsuranceMode ordinaryFileEnsuranceMode;

        [Token(Token = "0x400001C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public ConsistencyEnsuranceMode criticalFileEnsuranceMode;

        [Token(Token = "0x400001D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400001E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Stopwatch _003Cstopwatch_003E5__2;

        [Token(Token = "0x400001F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600001F")]
        [Address(RVA = "0x2877B50", Offset = "0x2876550", VA = "0x182877B50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001F token=0x600001F RVA=0x2877B50");
        }

        [Token(Token = "0x6000020")]
        [Address(RVA = "0x2878AB0", Offset = "0x28774B0", VA = "0x182878AB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000020 token=0x6000020 RVA=0x2878AB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200000B")]
    [CompilerGenerated]
    private struct _003CEnsureConsistencySingle_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x4000020")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000021")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<ICheckResult> _003C_003Et__builder;

        [Token(Token = "0x4000022")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ConsistencyController _003C_003E4__this;

        [Token(Token = "0x4000023")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string path;

        [Token(Token = "0x4000024")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ConsistencyEnsuranceMode ordinaryFileEnsuranceMode;

        [Token(Token = "0x4000025")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public ConsistencyEnsuranceMode criticalFileEnsuranceMode;

        [Token(Token = "0x4000026")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4000027")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Stopwatch _003Cstopwatch_003E5__2;

        [Token(Token = "0x4000028")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6000021")]
        [Address(RVA = "0x2878B20", Offset = "0x2877520", VA = "0x182878B20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000021 token=0x6000021 RVA=0x2878B20");
        }

        [Token(Token = "0x6000022")]
        [Address(RVA = "0x28795B0", Offset = "0x2877FB0", VA = "0x1828795B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000022 token=0x6000022 RVA=0x28795B0");
        }
    }

    [Token(Token = "0x400000B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly FileManager _fileManager;

    [Token(Token = "0x400000C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly ByteArrayPool _byteArrayPool;

    [Token(Token = "0x400000D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly FilesCheckerLogger _logger;

    [Token(Token = "0x400000E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<string, FileConsistencyMetadata> _fileConsistencyMetadatas;

    [Token(Token = "0x400000F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly string _buildId;

    [Token(Token = "0x4000010")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static bool IsInitialized;

    [Token(Token = "0x4000011")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static Task InitTask;

    [Token(Token = "0x4000012")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static readonly object LoadLock;

    [Token(Token = "0x4000013")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private static readonly SemaphoreSlim SameTimeLoad;

    [Token(Token = "0x6000009")]
    [Address(RVA = "0x28756B0", Offset = "0x28740B0", VA = "0x1828756B0")]
    public ConsistencyController(string buildId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x28756B0");
    }

    [Token(Token = "0x600000A")]
    [Address(RVA = "0x2875A30", Offset = "0x2874430", VA = "0x182875A30")]
    private void TryFillConsistencyMetadatas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x2875A30");
    }

    [Token(Token = "0x600000B")]
    [Address(RVA = "0x2876220", Offset = "0x2874C20", VA = "0x182876220")]
    public static Task PreloadAsync(string buildId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x2876220");
    }

    [Token(Token = "0x600000C")]
    [Address(RVA = "0x28764A0", Offset = "0x2874EA0", VA = "0x1828764A0", Slot = "5")]
    [AsyncStateMachine(typeof(_003CEnsureConsistencySingle_003Ed__12))]
    public Task<ICheckResult> EnsureConsistencySingle(
        string path,
        [Optional] [DefaultParameterValue(3)] ConsistencyEnsuranceMode ordinaryFileEnsuranceMode,
        [Optional] [DefaultParameterValue(7)] ConsistencyEnsuranceMode criticalFileEnsuranceMode,
        [Optional] CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0x28764A0");
    }

    [Token(Token = "0x600000D")]
    [Address(RVA = "0x2876720", Offset = "0x2875120", VA = "0x182876720", Slot = "6")]
    [AsyncStateMachine(typeof(_003CEnsureConsistency_003Ed__13))]
    public Task<ICheckResult> EnsureConsistency(
        [Optional] [DefaultParameterValue(3)] ConsistencyEnsuranceMode ordinaryFileEnsuranceMode,
        [Optional] [DefaultParameterValue(7)] ConsistencyEnsuranceMode criticalFileEnsuranceMode,
        [Optional] Action<int, int> onProgress,
        [Optional] CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x2876720");
    }

    [Token(Token = "0x600000E")]
    [Address(RVA = "0x28769B0", Offset = "0x28753B0", VA = "0x1828769B0", Slot = "4")]
    public void EnsureConsistency(
        FileConsistencyMetadata fileConsistencyMetadata,
        ConsistencyEnsuranceMode ensuranceMode,
        [Optional] CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x28769B0");
    }

    [Token(Token = "0x600000F")]
    [Address(RVA = "0x2876CE0", Offset = "0x28756E0", VA = "0x182876CE0")]
    private ConsistencyEnsuranceMode ResolveConsistencyEnsuranceMode(
        ConsistencyEnsuranceMode ordinaryFileEnsuranceMode,
        ConsistencyEnsuranceMode criticalFileEnsuranceMode,
        FileConsistencyMetadata fileConsistencyMetadata
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=0x2876CE0");
    }

    [Token(Token = "0x6000010")]
    [Address(RVA = "0x2876D10", Offset = "0x2875710", VA = "0x182876D10")]
    private void EnsureAvailability(FileConsistencyMetadata fileConsistencyMetadata)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x2876D10");
    }

    [Token(Token = "0x6000011")]
    [Address(RVA = "0x2876E00", Offset = "0x2875800", VA = "0x182876E00")]
    private void EnsureSize(FileConsistencyMetadata fileConsistencyMetadata)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x2876E00");
    }

    [Token(Token = "0x6000012")]
    [Address(RVA = "0x2876F70", Offset = "0x2875970", VA = "0x182876F70")]
    private void EnsureChecksum(FileConsistencyMetadata fileConsistencyMetadata, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x2876F70");
    }

    [Token(Token = "0x6000013")]
    [Address(RVA = "0x2877410", Offset = "0x2875E10", VA = "0x182877410")]
    private int CalculateChecksum(Stream stream, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x2877410");
    }

    [Token(Token = "0x6000014")]
    [Address(RVA = "0x28776F0", Offset = "0x28760F0", VA = "0x1828776F0")]
    static ConsistencyController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x28776F0");
    }
}

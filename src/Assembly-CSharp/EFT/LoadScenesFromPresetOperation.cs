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
using Comfort.Common;
using EFT.AssetsManager;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001D2F")]
public sealed class LoadScenesFromPresetOperation : Operation
{
    [Serializable]
    [Token(Token = "0x2001D30")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400AB46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400AB47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<ScenesPreset, bool> _003C_003E9__21_0;

        [Token(Token = "0x600C057")]
        [Address(RVA = "0x95BE90", Offset = "0x95A890", VA = "0x18095BE90")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C057 token=0x600C057 RVA=0x95BE90");
        }

        [Token(Token = "0x600C058")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C058 token=0x600C058 RVA=0x6C2000");
        }

        [Token(Token = "0x600C059")]
        [Address(RVA = "0x95BF30", Offset = "0x95A930", VA = "0x18095BF30")]
        internal bool _003CLoadPresetAsync_003Eb__21_0(ScenesPreset child)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C059 token=0x600C059 RVA=0x95BF30");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D31")]
    [CompilerGenerated]
    private struct _003CDirectLoadCoroutine_003Ed__24 : IAsyncStateMachine
    {
        [Token(Token = "0x400AB48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AB49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AB4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LoadScenesFromPresetOperation _003C_003E4__this;

        [Token(Token = "0x400AB4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IList<ResourceKey> scenes;

        [Token(Token = "0x400AB4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IProgress<float> progress;

        [Token(Token = "0x400AB4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private int _003Coffset_003E5__2;

        [Token(Token = "0x400AB4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private int _003Ccount_003E5__3;

        [Token(Token = "0x400AB4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private LoadSceneOperation[] _003Coperations_003E5__4;

        [Token(Token = "0x400AB50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private int _003Cindex_003E5__5;

        [Token(Token = "0x400AB51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C05A")]
        [Address(RVA = "0x95C000", Offset = "0x95AA00", VA = "0x18095C000", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C05A token=0x600C05A RVA=0x95C000");
        }

        [Token(Token = "0x600C05B")]
        [Address(RVA = "0x95C5A0", Offset = "0x95AFA0", VA = "0x18095C5A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C05B token=0x600C05B RVA=0x95C5A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D32")]
    [CompilerGenerated]
    private struct _003CLoadPresetAsync_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x400AB52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AB53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AB54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ScenesPreset preset;

        [Token(Token = "0x400AB55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public LoadScenesFromPresetOperation _003C_003E4__this;

        [Token(Token = "0x400AB56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003CasyncUploadTimeSlice_003E5__2;

        [Token(Token = "0x400AB57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        private int _003CasyncUploadBufferSize_003E5__3;

        [Token(Token = "0x400AB58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private UnityEngine.ThreadPriority _003CloadingPriority_003E5__4;

        [Token(Token = "0x400AB59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private float _003Ctime_003E5__5;

        [Token(Token = "0x400AB5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400AB5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private List<LoadSceneOperation>.Enumerator _003C_003E7__wrap5;

        [Token(Token = "0x400AB5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private LoadSceneOperation _003Coperation_003E5__7;

        [Token(Token = "0x400AB5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__2;

        [Token(Token = "0x400AB5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private IEnumerator<ScenesPreset> _003C_003E7__wrap7;

        [Token(Token = "0x600C05C")]
        [Address(RVA = "0x95C600", Offset = "0x95B000", VA = "0x18095C600", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C05C token=0x600C05C RVA=0x95C600");
        }

        [Token(Token = "0x600C05D")]
        [Address(RVA = "0x95E6B0", Offset = "0x95D0B0", VA = "0x18095E6B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C05D token=0x600C05D RVA=0x95E6B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D33")]
    [CompilerGenerated]
    private struct _003CLoadPresetFromConfigAsync_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x400AB5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AB60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AB61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LoadScenesFromPresetOperation _003C_003E4__this;

        [Token(Token = "0x400AB62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ScenePresetLoadConfig preset;

        [Token(Token = "0x400AB63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TasksExtensions.OperationAwaiter<object> _003C_003Eu__1;

        [Token(Token = "0x400AB64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C05E")]
        [Address(RVA = "0x95E710", Offset = "0x95D110", VA = "0x18095E710", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C05E token=0x600C05E RVA=0x95E710");
        }

        [Token(Token = "0x600C05F")]
        [Address(RVA = "0x95F0A0", Offset = "0x95DAA0", VA = "0x18095F0A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C05F token=0x600C05F RVA=0x95F0A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D34")]
    [CompilerGenerated]
    private struct _003CParallelLoadCoroutine_003Ed__23 : IAsyncStateMachine
    {
        [Token(Token = "0x400AB65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AB66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AB67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IList<ResourceKey> scenes;

        [Token(Token = "0x400AB68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public LoadScenesFromPresetOperation _003C_003E4__this;

        [Token(Token = "0x400AB69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IProgress<float> progress;

        [Token(Token = "0x400AB6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private int _003Ci_003E5__2;

        [Token(Token = "0x400AB6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C060")]
        [Address(RVA = "0x95F100", Offset = "0x95DB00", VA = "0x18095F100", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C060 token=0x600C060 RVA=0x95F100");
        }

        [Token(Token = "0x600C061")]
        [Address(RVA = "0x95F610", Offset = "0x95E010", VA = "0x18095F610", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C061 token=0x600C061 RVA=0x95F610");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D35")]
    [CompilerGenerated]
    private struct _003CRunAsync_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x400AB6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AB6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AB6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Task loading;

        [Token(Token = "0x400AB6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public LoadScenesFromPresetOperation _003C_003E4__this;

        [Token(Token = "0x400AB70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C062")]
        [Address(RVA = "0x95F670", Offset = "0x95E070", VA = "0x18095F670", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C062 token=0x600C062 RVA=0x95F670");
        }

        [Token(Token = "0x600C063")]
        [Address(RVA = "0x95FA50", Offset = "0x95E450", VA = "0x18095FA50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C063 token=0x600C063 RVA=0x95FA50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D36")]
    [CompilerGenerated]
    private struct _003CScenesLoadCoroutine_003Ed__22 : IAsyncStateMachine
    {
        [Token(Token = "0x400AB71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AB72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AB73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IList<ResourceKey> scenes;

        [Token(Token = "0x400AB74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public LoadScenesFromPresetOperation _003C_003E4__this;

        [Token(Token = "0x400AB75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IProgress<float> progress;

        [Token(Token = "0x400AB76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private LoadSceneOperation _003Coperation_003E5__2;

        [Token(Token = "0x400AB77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__1;

        [Token(Token = "0x400AB78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C064")]
        [Address(RVA = "0x95FAB0", Offset = "0x95E4B0", VA = "0x18095FAB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C064 token=0x600C064 RVA=0x95FAB0");
        }

        [Token(Token = "0x600C065")]
        [Address(RVA = "0x9600B0", Offset = "0x95EAB0", VA = "0x1809600B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C065 token=0x600C065 RVA=0x9600B0");
        }
    }

    [Token(Token = "0x400AB3A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private bool IsCanceled__BackingField;

    [Token(Token = "0x400AB3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly TaskCompletionSource<bool> _firstSceneLoaded;

    [Token(Token = "0x400AB3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private IAssetsManager _assetsManager;

    [Token(Token = "0x400AB3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private bool _loadFirstAsSingle;

    [Token(Token = "0x400AB3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x51")]
    private bool _loadParallel;

    [Token(Token = "0x400AB3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x52")]
    private bool _allowSceneActivation;

    [Token(Token = "0x400AB40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private CancellationToken _cancellationToken;

    [Token(Token = "0x400AB41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private IProgress<float> _progress;

    [Token(Token = "0x400AB42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public readonly List<LoadSceneOperation> _loadSceneOperations;

    [Token(Token = "0x400AB43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public readonly List<LoadScenesFromPresetOperation> _subPresetsOperations;

    [Token(Token = "0x400AB44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private float _scenesLoaded;

    [Token(Token = "0x400AB45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    private int _totalScenesToLoad;

    [Token(Token = "0x17001CBB")]
    public bool IsCanceled
    {
        [Token(Token = "0x600C049")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C049 nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsCanceled__BackingField;
        }
        [Token(Token = "0x600C04A")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600C04A nativeRVA=0x73CB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsCanceled__BackingField = value;
        }
    }

    [Token(Token = "0x17001CBC")]
    public Task<bool> FirstSceneLoaded
    {
        [Token(Token = "0x600C04B")]
        [Address(RVA = "0x95AB00", Offset = "0x959500", VA = "0x18095AB00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C04B token=0x600C04B RVA=0x95AB00"); }
    }

    [Token(Token = "0x600C047")]
    [Address(RVA = "0x95A670", Offset = "0x959070", VA = "0x18095A670")]
    internal static LoadScenesFromPresetOperation Execute(
        ScenePresetLoadConfig preset,
        IAssetsManager assetsManager,
        bool loadFirstAsSingle,
        bool loadInParallelMode,
        bool allowSceneActivation,
        [Optional] CancellationToken cancellationToken,
        [Optional] IProgress<float> progress
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C047 token=0x600C047 RVA=0x95A670");
    }

    [Token(Token = "0x600C048")]
    [Address(RVA = "0x95A8C0", Offset = "0x9592C0", VA = "0x18095A8C0")]
    internal static LoadScenesFromPresetOperation Execute(
        ScenesPreset preset,
        IAssetsManager assetsManager,
        bool loadFirstAsSingle,
        bool loadInParallelMode,
        bool allowSceneActivation,
        [Optional] CancellationToken cancellationToken,
        [Optional] IProgress<float> progress
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C048 token=0x600C048 RVA=0x95A8C0");
    }

    [Token(Token = "0x600C04C")]
    [Address(RVA = "0x95AB50", Offset = "0x959550", VA = "0x18095AB50")]
    [AsyncStateMachine(typeof(_003CRunAsync_003Ed__19))]
    private Task RunAsync(Task loading)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C04C token=0x600C04C RVA=0x95AB50");
    }

    [Token(Token = "0x600C04D")]
    [Address(RVA = "0x95AD50", Offset = "0x959750", VA = "0x18095AD50")]
    [AsyncStateMachine(typeof(_003CLoadPresetFromConfigAsync_003Ed__20))]
    private Task LoadPresetFromConfigAsync(ScenePresetLoadConfig preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C04D token=0x600C04D RVA=0x95AD50");
    }

    [Token(Token = "0x600C04E")]
    [Address(RVA = "0x95AF70", Offset = "0x959970", VA = "0x18095AF70")]
    [AsyncStateMachine(typeof(_003CLoadPresetAsync_003Ed__21))]
    private Task LoadPresetAsync(ScenesPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C04E token=0x600C04E RVA=0x95AF70");
    }

    [Token(Token = "0x600C04F")]
    [Address(RVA = "0x95B190", Offset = "0x959B90", VA = "0x18095B190")]
    [AsyncStateMachine(typeof(_003CScenesLoadCoroutine_003Ed__22))]
    private Task ScenesLoadCoroutine(IList<ResourceKey> scenes, [Optional] IProgress<float> progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C04F token=0x600C04F RVA=0x95B190");
    }

    [Token(Token = "0x600C050")]
    [Address(RVA = "0x95B410", Offset = "0x959E10", VA = "0x18095B410")]
    [AsyncStateMachine(typeof(_003CParallelLoadCoroutine_003Ed__23))]
    private Task ParallelLoadCoroutine(IList<ResourceKey> scenes, [Optional] IProgress<float> progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C050 token=0x600C050 RVA=0x95B410");
    }

    [Token(Token = "0x600C051")]
    [Address(RVA = "0x95B690", Offset = "0x95A090", VA = "0x18095B690")]
    [AsyncStateMachine(typeof(_003CDirectLoadCoroutine_003Ed__24))]
    private Task DirectLoadCoroutine(IList<ResourceKey> scenes, [Optional] IProgress<float> progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C051 token=0x600C051 RVA=0x95B690");
    }

    [Token(Token = "0x600C052")]
    [Address(RVA = "0x95B910", Offset = "0x95A310", VA = "0x18095B910")]
    private string GetLoadError()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C052 token=0x600C052 RVA=0x95B910");
    }

    [Token(Token = "0x600C053")]
    [Address(RVA = "0x95BA70", Offset = "0x95A470", VA = "0x18095BA70")]
    private void SetFailed(string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C053 token=0x600C053 RVA=0x95BA70");
    }

    [Token(Token = "0x600C054")]
    [Address(RVA = "0x95BB60", Offset = "0x95A560", VA = "0x18095BB60")]
    private void SetCancelled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C054 token=0x600C054 RVA=0x95BB60");
    }

    [Token(Token = "0x600C055")]
    [Address(RVA = "0x95BC70", Offset = "0x95A670", VA = "0x18095BC70")]
    public LoadScenesFromPresetOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C055 token=0x600C055 RVA=0x95BC70");
    }

    [Token(Token = "0x600C056")]
    [Address(RVA = "0x95BE60", Offset = "0x95A860", VA = "0x18095BE60")]
    [CompilerGenerated]
    private float _003CLoadPresetFromConfigAsync_003Eb__20_0(float x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C056 token=0x600C056 RVA=0x95BE60");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.AssetsManager;
using EFT.InputSystem;
using FilesChecker;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001D72")]
public abstract class CommonClientApplication<T> : ClientApplication<T>
    where T : class, IClientSession
{
    [Token(Token = "0x2001D73")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x400AC7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ConsistencyController filesChecker;

        [Token(Token = "0x400AC7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ConsistencyEnsuranceMode ordinaryFileEnsuranceMode;

        [Token(Token = "0x400AC80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ConsistencyEnsuranceMode criticalFileEnsuranceMode;

        [Token(Token = "0x400AC81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CancellationToken token;

        [Token(Token = "0x600C1D6")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1D6 token=0x600C1D6 RVA=unavailable");
        }

        [Token(Token = "0x600C1D7")]
        internal Task<ICheckResult> _003CRunFilesChecking_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1D7 token=0x600C1D7 RVA=unavailable");
        }
    }

    [Token(Token = "0x2001D74")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_1
    {
        [Token(Token = "0x400AC82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TaskCompletionSource<bool> completionSource;

        [Token(Token = "0x600C1D8")]
        public _003C_003Ec__DisplayClass19_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1D8 token=0x600C1D8 RVA=unavailable");
        }

        [Token(Token = "0x600C1D9")]
        internal void _003CRunFilesChecking_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1D9 token=0x600C1D9 RVA=unavailable");
        }
    }

    [Token(Token = "0x2001D75")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x400AC83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ConsistencyController filesChecker;

        [Token(Token = "0x400AC84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string resultPath;

        [Token(Token = "0x400AC85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ConsistencyEnsuranceMode ordinaryFileEnsuranceMode;

        [Token(Token = "0x400AC86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ConsistencyEnsuranceMode criticalFileEnsuranceMode;

        [Token(Token = "0x600C1DA")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1DA token=0x600C1DA RVA=unavailable");
        }

        [Token(Token = "0x600C1DB")]
        internal Task<ICheckResult> _003CDefaultBundleCheck_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1DB token=0x600C1DB RVA=unavailable");
        }
    }

    [Token(Token = "0x2001D76")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_1
    {
        [Token(Token = "0x400AC87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TaskCompletionSource<object> completionSource;

        [Token(Token = "0x600C1DC")]
        public _003C_003Ec__DisplayClass20_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1DC token=0x600C1DC RVA=unavailable");
        }

        [Token(Token = "0x600C1DD")]
        internal void _003CDefaultBundleCheck_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1DD token=0x600C1DD RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D77")]
    [CompilerGenerated]
    private struct _003CDefaultBundleCheck_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x400AC88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AC89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AC8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string bundlePath;

        [Token(Token = "0x400AC8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private _003C_003Ec__DisplayClass20_0 _003C_003E8__1;

        [Token(Token = "0x400AC8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CommonClientApplication<T> _003C_003E4__this;

        [Token(Token = "0x400AC8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400AC8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap1;

        [Token(Token = "0x400AC8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<ICheckResult> _003C_003Eu__2;

        [Token(Token = "0x400AC90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<object> _003C_003Eu__3;

        [Token(Token = "0x600C1DE")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1DE token=0x600C1DE RVA=unavailable");
        }

        [Token(Token = "0x600C1DF")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1DF token=0x600C1DF RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D78")]
    [CompilerGenerated]
    private struct _003CRunFilesChecking_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x400AC91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AC92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AC93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ConsistencyEnsuranceMode ordinaryFileEnsuranceMode;

        [Token(Token = "0x400AC94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ConsistencyEnsuranceMode criticalFileEnsuranceMode;

        [Token(Token = "0x400AC95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CancellationToken token;

        [Token(Token = "0x400AC96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CommonClientApplication<T> _003C_003E4__this;

        [Token(Token = "0x400AC97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap1;

        [Token(Token = "0x400AC98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<ICheckResult> _003C_003Eu__1;

        [Token(Token = "0x400AC99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x600C1E0")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1E0 token=0x600C1E0 RVA=unavailable");
        }

        [Token(Token = "0x600C1E1")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1E1 token=0x600C1E1 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D79")]
    [CompilerGenerated]
    private struct _003CStartTask_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x400AC9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AC9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AC9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CommonClientApplication<T> _003C_003E4__this;

        [Token(Token = "0x400AC9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400AC9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap1;

        [Token(Token = "0x400AC9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private Task _003CbackendCreation_003E5__3;

        [Token(Token = "0x400ACA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap3;

        [Token(Token = "0x400ACA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TasksExtensions.OperationAwaiter<IAssetsManager, InputTree> _003C_003Eu__2;

        [Token(Token = "0x600C1E2")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1E2 token=0x600C1E2 RVA=unavailable");
        }

        [Token(Token = "0x600C1E3")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1E3 token=0x600C1E3 RVA=unavailable");
        }
    }

    [Token(Token = "0x400AC70")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected bool _developMode;

    [Token(Token = "0x400AC71")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected int _fixedFrameRate;

    [Token(Token = "0x400AC72")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected float _fixedDeltaTime;

    [Token(Token = "0x400AC73")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected string _localGameDate;

    [Token(Token = "0x400AC74")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected string _localGameTime;

    [Token(Token = "0x400AC75")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected float _localGameTimeFactor;

    [Token(Token = "0x400AC76")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected bool _resetSettings;

    [Token(Token = "0x400AC77")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected string _matchingVersion;

    [Token(Token = "0x400AC78")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private bool _enableSteamDebug;

    [Token(Token = "0x400AC79")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected ObjectsFactoryConfig _objectsFactoryConfig;

    [Token(Token = "0x400AC7A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected CommandLineArgs _commandLineArgs;

    [Token(Token = "0x400AC7B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected string _backendUrl;

    [Token(Token = "0x400AC7C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected bool _sessionCreated;

    [Token(Token = "0x400AC7D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected string _buildVersion;

    [Token(Token = "0x600C1C8")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1C8 token=0x600C1C8 RVA=unavailable");
    }

    [Token(Token = "0x600C1C9")]
    public override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1C9 token=0x600C1C9 RVA=unavailable");
    }

    [Token(Token = "0x600C1CA")]
    public void InitSteam()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1CA token=0x600C1CA RVA=unavailable");
    }

    [Token(Token = "0x600C1CB")]
    [AsyncStateMachine(typeof(CommonClientApplication<>._003CStartTask_003Ed__17))]
    protected override Task StartTask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1CB token=0x600C1CB RVA=unavailable");
    }

    [Token(Token = "0x600C1CC")]
    protected virtual bool ConfigureApplication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1CC token=0x600C1CC RVA=unavailable");
    }

    [Token(Token = "0x600C1CD")]
    [AsyncStateMachine(typeof(CommonClientApplication<>._003CRunFilesChecking_003Ed__19))]
    protected Task RunFilesChecking(
        [Optional] [MetadataOffset(Offset = "0x10D037")] ConsistencyEnsuranceMode ordinaryFileEnsuranceMode,
        [Optional] [MetadataOffset(Offset = "0x10D038")] ConsistencyEnsuranceMode criticalFileEnsuranceMode,
        [Optional] CancellationToken token
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1CD token=0x600C1CD RVA=unavailable");
    }

    [Token(Token = "0x600C1CE")]
    [AsyncStateMachine(typeof(CommonClientApplication<>._003CDefaultBundleCheck_003Ed__20))]
    protected Task DefaultBundleCheck(string bundlePath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1CE token=0x600C1CE RVA=unavailable");
    }

    [Token(Token = "0x600C1CF")]
    protected abstract Task BundleCheck(string bundlePath);

    [Token(Token = "0x600C1D0")]
    protected abstract Task LoadLoginScenes();

    [Token(Token = "0x600C1D1")]
    protected abstract Task CreateBackend(EGameMode gameMode);

    [Token(Token = "0x600C1D2")]
    protected abstract Task LoadMainMenu();

    [Token(Token = "0x600C1D3")]
    protected CommonClientApplication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1D3 token=0x600C1D3 RVA=unavailable");
    }

    [Token(Token = "0x600C1D4")]
    [CompilerGenerated]
    private void _003CStartTask_003Eb__17_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1D4 token=0x600C1D4 RVA=unavailable");
    }

    [Token(Token = "0x600C1D5")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1D5 token=0x600C1D5 RVA=unavailable");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.SeasonalPerks;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001F20")]
internal abstract class ClientBackend<T> : Backend
    where T : IClientSession
{
    [Token(Token = "0x2001F21")]
    private sealed class ExtensionsSettingsResponse
    {
        [Token(Token = "0x2001F22")]
        public sealed class GlobalsConfig
        {
            [Token(Token = "0x400B65B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            [JsonProperty("ExtensionsSettings")]
            public ExtensionsSettings ExtensionsSettings;

            [Token(Token = "0x600C8B9")]
            public GlobalsConfig()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8B9 token=0x600C8B9 RVA=unavailable");
            }
        }

        [Token(Token = "0x400B65A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [JsonProperty("config")]
        public GlobalsConfig Config;

        [Token(Token = "0x600C8B8")]
        public ExtensionsSettingsResponse()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8B8 token=0x600C8B8 RVA=unavailable");
        }
    }

    [Token(Token = "0x2001F23")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [Token(Token = "0x400B65C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TaskCompletionSource<Result<LoginDataResponse>> loginTaskSource;

        [Token(Token = "0x600C8BA")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8BA token=0x600C8BA RVA=unavailable");
        }

        [Token(Token = "0x600C8BB")]
        internal void _003CLogin_003Eb__0(Result<LoginDataResponse> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8BB token=0x600C8BB RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F24")]
    [CompilerGenerated]
    private struct _003CCreateClientSession_003Ed__23 : IAsyncStateMachine
    {
        [Token(Token = "0x400B65D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B65E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

        [Token(Token = "0x400B65F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ClientBackend<T> _003C_003E4__this;

        [Token(Token = "0x400B660")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<LoginDataResponse> _003C_003Eu__1;

        [Token(Token = "0x600C8BC")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8BC token=0x600C8BC RVA=unavailable");
        }

        [Token(Token = "0x600C8BD")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8BD token=0x600C8BD RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F25")]
    [CompilerGenerated]
    private struct _003CDestroy_003Ed__25 : IAsyncStateMachine
    {
        [Token(Token = "0x400B661")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B662")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B663")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ClientBackend<T> _003C_003E4__this;

        [Token(Token = "0x400B664")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B665")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C8BE")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8BE token=0x600C8BE RVA=unavailable");
        }

        [Token(Token = "0x600C8BF")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8BF token=0x600C8BF RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F26")]
    [CompilerGenerated]
    private struct _003CGetAvailableLanguages_003Ed__35 : IAsyncStateMachine
    {
        [Token(Token = "0x400B666")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B667")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<Dictionary<string, string>> _003C_003Et__builder;

        [Token(Token = "0x400B668")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ClientBackend<T> _003C_003E4__this;

        [Token(Token = "0x400B669")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<Dictionary<string, string>> _003C_003Eu__1;

        [Token(Token = "0x600C8C0")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8C0 token=0x600C8C0 RVA=unavailable");
        }

        [Token(Token = "0x600C8C1")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8C1 token=0x600C8C1 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F27")]
    [CompilerGenerated]
    private struct _003CGetExpansionsSettings_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x400B66A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B66B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<ExtensionsSettings> _003C_003Et__builder;

        [Token(Token = "0x400B66C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ClientBackend<T> _003C_003E4__this;

        [Token(Token = "0x400B66D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<ExtensionsSettingsResponse> _003C_003Eu__1;

        [Token(Token = "0x600C8C2")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8C2 token=0x600C8C2 RVA=unavailable");
        }

        [Token(Token = "0x600C8C3")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8C3 token=0x600C8C3 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F28")]
    [CompilerGenerated]
    private struct _003CGetGameMode_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x400B66E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B66F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<EGameMode> _003C_003Et__builder;

        [Token(Token = "0x400B670")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EGameMode? sessionMode;

        [Token(Token = "0x400B671")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ClientBackend<T> _003C_003E4__this;

        [Token(Token = "0x400B672")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<GameModeResponse> _003C_003Eu__1;

        [Token(Token = "0x600C8C4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8C4 token=0x600C8C4 RVA=unavailable");
        }

        [Token(Token = "0x600C8C5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8C5 token=0x600C8C5 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F29")]
    [CompilerGenerated]
    private struct _003CGetLocalization_003Ed__32 : IAsyncStateMachine
    {
        [Token(Token = "0x400B673")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B674")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<Dictionary<string, string>> _003C_003Et__builder;

        [Token(Token = "0x400B675")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ClientBackend<T> _003C_003E4__this;

        [Token(Token = "0x400B676")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string locale;

        [Token(Token = "0x400B677")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<Dictionary<string, string>> _003C_003Eu__1;

        [Token(Token = "0x600C8C6")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8C6 token=0x600C8C6 RVA=unavailable");
        }

        [Token(Token = "0x600C8C7")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8C7 token=0x600C8C7 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F2A")]
    [CompilerGenerated]
    private struct _003CLogin_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x400B678")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B679")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<Result<ClientLoginResult>> _003C_003Et__builder;

        [Token(Token = "0x400B67A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ClientBackend<T> _003C_003E4__this;

        [Token(Token = "0x400B67B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string login;

        [Token(Token = "0x400B67C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string password;

        [Token(Token = "0x400B67D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<Result<LoginDataResponse>> _003C_003Eu__1;

        [Token(Token = "0x600C8C8")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8C8 token=0x600C8C8 RVA=unavailable");
        }

        [Token(Token = "0x600C8C9")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8C9 token=0x600C8C9 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F2B")]
    [CompilerGenerated]
    private struct _003CLogout_003Ed__24 : IAsyncStateMachine
    {
        [Token(Token = "0x400B67E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B67F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B680")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ClientBackend<T> _003C_003E4__this;

        [Token(Token = "0x400B681")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C8CA")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8CA token=0x600C8CA RVA=unavailable");
        }

        [Token(Token = "0x600C8CB")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8CB token=0x600C8CB RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F2C")]
    [CompilerGenerated]
    private struct _003CRegenerateToken_003Ed__29 : IAsyncStateMachine
    {
        [Token(Token = "0x400B682")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B683")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B684")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ClientBackend<T> _003C_003E4__this;

        [Token(Token = "0x400B685")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskCompletionSource<RegenerateTokenResponse> _003Csource_003E5__2;

        [Token(Token = "0x400B686")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<RegenerateTokenResponse> _003C_003Eu__1;

        [Token(Token = "0x600C8CC")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8CC token=0x600C8CC RVA=unavailable");
        }

        [Token(Token = "0x600C8CD")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8CD token=0x600C8CD RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001F2D")]
    [CompilerGenerated]
    private struct _003CValidateVersion_003Ed__30 : IAsyncStateMachine
    {
        [Token(Token = "0x400B687")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B688")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B689")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ClientBackend<T> _003C_003E4__this;

        [Token(Token = "0x400B68A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<Result<bool>> _003C_003Eu__1;

        [Token(Token = "0x600C8CE")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8CE token=0x600C8CE RVA=unavailable");
        }

        [Token(Token = "0x600C8CF")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8CF token=0x600C8CF RVA=unavailable");
        }
    }

    [Token(Token = "0x400B653")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private BackendStatus Status__BackingField;

    [Token(Token = "0x400B654")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private T Session__BackingField;

    [Token(Token = "0x400B655")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected GameModeDescriptor gameModeDescriptor;

    [Token(Token = "0x400B656")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected string _backendUrl;

    [Token(Token = "0x400B657")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected readonly Version _version;

    [Token(Token = "0x400B658")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected readonly string _deviceId;

    [Token(Token = "0x400B659")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected readonly bool _developMode;

    [Token(Token = "0x17001D42")]
    public BackendStatus Status
    {
        [Token(Token = "0x600C89F")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C89F token=0x600C89F RVA=unavailable"); }
        [Token(Token = "0x600C8A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8A0 token=0x600C8A0 RVA=unavailable"); }
    }

    [Token(Token = "0x17001D43")]
    public T Session
    {
        [Token(Token = "0x600C8A1")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8A1 token=0x600C8A1 RVA=unavailable"); }
        [Token(Token = "0x600C8A2")]
        [CompilerGenerated]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8A2 token=0x600C8A2 RVA=unavailable");
        }
    }

    [Token(Token = "0x17001D44")]
    public GameModeDescriptor GameModeDescriptor
    {
        [Token(Token = "0x600C8A3")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8A3 token=0x600C8A3 RVA=unavailable"); }
    }

    [Token(Token = "0x600C8A4")]
    protected ClientBackend(
        HTTPTransportManager httpTransport,
        WsTransportManager wsTransport,
        Version version,
        string backendUrl,
        string deviceId,
        bool developMode,
        EGameMode gameMode,
        BackendCache cache
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8A4 token=0x600C8A4 RVA=unavailable");
    }

    [Token(Token = "0x600C8A5")]
    [AsyncStateMachine(typeof(ClientBackend<>._003CLogin_003Ed__16))]
    public Task<Result<ClientLoginResult>> Login(string login, string password)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8A5 token=0x600C8A5 RVA=unavailable");
    }

    [Token(Token = "0x600C8A6")]
    [AsyncStateMachine(typeof(ClientBackend<>._003CGetGameMode_003Ed__17))]
    public Task<EGameMode> GetGameMode(EGameMode? sessionMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8A6 token=0x600C8A6 RVA=unavailable");
    }

    [Token(Token = "0x600C8A7")]
    public Task<CharacterSelectionDataResponse> GetCharacters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8A7 token=0x600C8A7 RVA=unavailable");
    }

    [Token(Token = "0x600C8A8")]
    public Task<SeasonalPerksData> GetSeasonalPerks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8A8 token=0x600C8A8 RVA=unavailable");
    }

    [Token(Token = "0x600C8A9")]
    [AsyncStateMachine(typeof(ClientBackend<>._003CGetExpansionsSettings_003Ed__20))]
    public Task<ExtensionsSettings> GetExpansionsSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8A9 token=0x600C8A9 RVA=unavailable");
    }

    [Token(Token = "0x600C8AA")]
    public Task<ItemTemplates> GetTemplates(ItemTemplates returnInCaseOfCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8AA token=0x600C8AA RVA=unavailable");
    }

    [Token(Token = "0x600C8AB")]
    [AsyncStateMachine(typeof(ClientBackend<>._003CCreateClientSession_003Ed__23))]
    public Task<T> CreateClientSession()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8AB token=0x600C8AB RVA=unavailable");
    }

    [Token(Token = "0x600C8AC")]
    [AsyncStateMachine(typeof(ClientBackend<>._003CLogout_003Ed__24))]
    public virtual Task Logout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8AC token=0x600C8AC RVA=unavailable");
    }

    [Token(Token = "0x600C8AD")]
    [AsyncStateMachine(typeof(ClientBackend<>._003CDestroy_003Ed__25))]
    public Task Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8AD token=0x600C8AD RVA=unavailable");
    }

    [Token(Token = "0x600C8AE")]
    protected abstract T CreateSession(LoginDataResponse loginDataResponse);

    [Token(Token = "0x600C8AF")]
    public void EnableDiagnostics(bool webDiagnosticsEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8AF token=0x600C8AF RVA=unavailable");
    }

    [Token(Token = "0x600C8B0")]
    public void RegisterDevice(string email, string activateCode, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8B0 token=0x600C8B0 RVA=unavailable");
    }

    [Token(Token = "0x600C8B1")]
    [AsyncStateMachine(typeof(ClientBackend<>._003CRegenerateToken_003Ed__29))]
    public Task RegenerateToken()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8B1 token=0x600C8B1 RVA=unavailable");
    }

    [Token(Token = "0x600C8B2")]
    [AsyncStateMachine(typeof(ClientBackend<>._003CValidateVersion_003Ed__30))]
    public Task ValidateVersion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8B2 token=0x600C8B2 RVA=unavailable");
    }

    [Token(Token = "0x600C8B3")]
    public Task<BackendMenuLocale> GetMainMenuLocalization(string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8B3 token=0x600C8B3 RVA=unavailable");
    }

    [Token(Token = "0x600C8B4")]
    [AsyncStateMachine(typeof(ClientBackend<>._003CGetLocalization_003Ed__32))]
    public Task<Dictionary<string, string>> GetLocalization(string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8B4 token=0x600C8B4 RVA=unavailable");
    }

    [Token(Token = "0x600C8B5")]
    public Task LoadMainMenuLocale([Optional] string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8B5 token=0x600C8B5 RVA=unavailable");
    }

    [Token(Token = "0x600C8B6")]
    public Task LoadLocale([Optional] string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8B6 token=0x600C8B6 RVA=unavailable");
    }

    [Token(Token = "0x600C8B7")]
    [AsyncStateMachine(typeof(ClientBackend<>._003CGetAvailableLanguages_003Ed__35))]
    public Task<Dictionary<string, string>> GetAvailableLanguages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8B7 token=0x600C8B7 RVA=unavailable");
    }
}

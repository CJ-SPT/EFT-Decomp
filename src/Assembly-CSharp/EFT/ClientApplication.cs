// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.Resources;
using EFT.AssetsManager;
using EFT.BackEnd;
using EFT.InputSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001D64")]
[ScriptOrder(-800)]
public abstract class ClientApplication<T> : AbstractApplication
    where T : class, IClientSession
{
    [Token(Token = "0x2001D65")]
    [CompilerGenerated]
    private sealed class _003CCheckNVidiaReflexAvailability_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400AC24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x400AC25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private object _003C_003E2__current;

        [Token(Token = "0x400AC26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ClientApplication<T> _003C_003E4__this;

        [Token(Token = "0x17001CDA")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600C172")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C172 token=0x600C172 RVA=unavailable"); }
        }

        [Token(Token = "0x17001CDB")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600C174")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C174 token=0x600C174 RVA=unavailable"); }
        }

        [Token(Token = "0x600C16F")]
        [DebuggerHidden]
        public _003CCheckNVidiaReflexAvailability_003Ed__16(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C16F token=0x600C16F RVA=unavailable");
        }

        [Token(Token = "0x600C170")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C170 token=0x600C170 RVA=unavailable");
        }

        [Token(Token = "0x600C171")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C171 token=0x600C171 RVA=unavailable");
        }

        [Token(Token = "0x600C173")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C173 token=0x600C173 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D66")]
    [CompilerGenerated]
    private struct _003CInitializeGUISounds_003Ed__23 : IAsyncStateMachine
    {
        [Token(Token = "0x400AC27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AC28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AC29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ClientApplication<T> _003C_003E4__this;

        [Token(Token = "0x400AC2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C175")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C175 token=0x600C175 RVA=unavailable");
        }

        [Token(Token = "0x600C176")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C176 token=0x600C176 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D67")]
    [CompilerGenerated]
    private struct _003CStartTask_003Ed__14 : IAsyncStateMachine
    {
        [Token(Token = "0x400AC2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AC2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AC2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ClientApplication<T> _003C_003E4__this;

        [Token(Token = "0x400AC2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C177")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C177 token=0x600C177 RVA=unavailable");
        }

        [Token(Token = "0x600C178")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C178 token=0x600C178 RVA=unavailable");
        }
    }

    [Token(Token = "0x400AC1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected IClientBackEnd<T> ClientBackEnd;

    [Token(Token = "0x400AC20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected InputTree _inputTree;

    [Token(Token = "0x400AC21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected BundleLock BundleLock;

    [Token(Token = "0x400AC22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private ConnectionDiagnostics _connectionDiagnostics;

    [Token(Token = "0x400AC23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private PerfHelperWrapper _perfHelperWrapper;

    [Token(Token = "0x17001CD7")]
    protected override EUpdateQueue PlayerUpdateQueue
    {
        [Token(Token = "0x600C15E")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C15E token=0x600C15E RVA=unavailable"); }
    }

    [Token(Token = "0x17001CD8")]
    protected T Session
    {
        [Token(Token = "0x600C15F")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C15F token=0x600C15F RVA=unavailable"); }
    }

    [Token(Token = "0x17001CD9")]
    protected ILocalizationLoader LocalizationLoader
    {
        [Token(Token = "0x600C160")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C160 token=0x600C160 RVA=unavailable"); }
    }

    [Token(Token = "0x600C161")]
    protected override LogConfiguration CreateLogConfiguration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C161 token=0x600C161 RVA=unavailable");
    }

    [Token(Token = "0x600C162")]
    public override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C162 token=0x600C162 RVA=unavailable");
    }

    [Token(Token = "0x600C163")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C163 token=0x600C163 RVA=unavailable");
    }

    [Token(Token = "0x600C164")]
    [AsyncStateMachine(typeof(ClientApplication<>._003CStartTask_003Ed__14))]
    protected virtual Task StartTask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C164 token=0x600C164 RVA=unavailable");
    }

    [Token(Token = "0x600C165")]
    public T GetClientBackEndSession()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C165 token=0x600C165 RVA=unavailable");
    }

    [Token(Token = "0x600C166")]
    [IteratorStateMachine(typeof(ClientApplication<>._003CCheckNVidiaReflexAvailability_003Ed__16))]
    protected IEnumerator CheckNVidiaReflexAvailability()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C166 token=0x600C166 RVA=unavailable");
    }

    [Token(Token = "0x600C167")]
    protected virtual void Init(IAssetsManager assetsManager, InputTree inputTree)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C167 token=0x600C167 RVA=unavailable");
    }

    [Token(Token = "0x600C168")]
    protected virtual void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C168 token=0x600C168 RVA=unavailable");
    }

    [Token(Token = "0x600C169")]
    public override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C169 token=0x600C169 RVA=unavailable");
    }

    [Token(Token = "0x600C16A")]
    protected virtual void DestroyApplication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C16A token=0x600C16A RVA=unavailable");
    }

    [Token(Token = "0x600C16B")]
    public void OnApplicationFocus(bool hasFocus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C16B token=0x600C16B RVA=unavailable");
    }

    [Token(Token = "0x600C16C")]
    private void InitializeAudioListenerManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C16C token=0x600C16C RVA=unavailable");
    }

    [Token(Token = "0x600C16D")]
    [AsyncStateMachine(typeof(ClientApplication<>._003CInitializeGUISounds_003Ed__23))]
    private Task InitializeGUISounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C16D token=0x600C16D RVA=unavailable");
    }

    [Token(Token = "0x600C16E")]
    protected ClientApplication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C16E token=0x600C16E RVA=unavailable");
    }
}

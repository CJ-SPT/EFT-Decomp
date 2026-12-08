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
using Diz.Resources;
using EFT.AssetsManager;
using EFT.InputSystem;
using EFT.Settings;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT;

[Token(Token = "0x2001E76")]
public sealed class ClientApplicationInitOperation : Operation<IAssetsManager, InputTree>
{
    [Token(Token = "0x2001E77")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400B287")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Action<bool> _003C0_003E__CursorVisibilityChangedHandler;
    }

    [Token(Token = "0x2001E78")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass1_0
    {
        [Token(Token = "0x400B288")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<string> excludedBundlesMask;

        [Token(Token = "0x600C596")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass1_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C596 token=0x600C596 RVA=0x6C2000");
        }

        [Token(Token = "0x600C597")]
        [Address(RVA = "0xA18B20", Offset = "0xA17520", VA = "0x180A18B20")]
        internal bool _003CExecuteInternal_003Eb__0(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C597 token=0x600C597 RVA=0xA18B20");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E79")]
    [CompilerGenerated]
    private struct _003CExecuteInternal_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x400B289")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B28A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B28B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private _003C_003Ec__DisplayClass1_0 _003C_003E8__1;

        [Token(Token = "0x400B28C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IBundleLock bundleLock;

        [Token(Token = "0x400B28D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Func<string, Task> bundlesCheck;

        [Token(Token = "0x400B28E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public ClientApplicationInitOperation _003C_003E4__this;

        [Token(Token = "0x400B28F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public bool resetSettings;

        [Token(Token = "0x400B290")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        public EUpdateQueue playerUpdateQueue;

        [Token(Token = "0x400B291")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private IOperation<IAssetsManager> _003Coperation_003E5__2;

        [Token(Token = "0x400B292")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B293")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<IEasyAssets> _003C_003Eu__2;

        [Token(Token = "0x400B294")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TasksExtensions.OperationAwaiter<IAssetsManager> _003C_003Eu__3;

        [Token(Token = "0x400B295")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter _003C_003Eu__4;

        [Token(Token = "0x600C598")]
        [Address(RVA = "0xA18CA0", Offset = "0xA176A0", VA = "0x180A18CA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C598 token=0x600C598 RVA=0xA18CA0");
        }

        [Token(Token = "0x600C599")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C599 token=0x600C599 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E7A")]
    [CompilerGenerated]
    private struct _003CLoadUserSettings_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x400B296")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B297")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B298")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B299")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<SettingsManager> _003C_003Eu__2;

        [Token(Token = "0x400B29A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<PlayerVoiceLoader> _003C_003Eu__3;

        [Token(Token = "0x400B29B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__4;

        [Token(Token = "0x600C59A")]
        [Address(RVA = "0xA1A490", Offset = "0xA18E90", VA = "0x180A1A490", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C59A token=0x600C59A RVA=0xA1A490");
        }

        [Token(Token = "0x600C59B")]
        [Address(RVA = "0xA1AEC0", Offset = "0xA198C0", VA = "0x180A1AEC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C59B token=0x600C59B RVA=0xA1AEC0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E7B")]
    [CompilerGenerated]
    private struct _003CWarmupBundleShaders_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x400B29C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B29D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B29E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C59C")]
        [Address(RVA = "0xA1AF20", Offset = "0xA19920", VA = "0x180A1AF20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C59C token=0x600C59C RVA=0xA1AF20");
        }

        [Token(Token = "0x600C59D")]
        [Address(RVA = "0xA1BA00", Offset = "0xA1A400", VA = "0x180A1BA00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C59D token=0x600C59D RVA=0xA1BA00");
        }
    }

    [Token(Token = "0x600C58F")]
    [Address(RVA = "0xA183C0", Offset = "0xA16DC0", VA = "0x180A183C0")]
    public static ClientApplicationInitOperation Execute(
        bool resetSettings,
        EUpdateQueue playerUpdateQueue,
        [CanBeNull] IBundleLock bundleLock,
        [Optional] Func<string, Task> bundlesCheck
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C58F token=0x600C58F RVA=0xA183C0");
    }

    [Token(Token = "0x600C590")]
    [Address(RVA = "0xA18480", Offset = "0xA16E80", VA = "0x180A18480")]
    [AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__1))]
    private void ExecuteInternal(
        bool resetSettings,
        EUpdateQueue playerUpdateQueue,
        [CanBeNull] IBundleLock bundleLock,
        [Optional] Func<string, Task> bundlesCheck
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C590 token=0x600C590 RVA=0xA18480");
    }

    [Token(Token = "0x600C591")]
    [Address(RVA = "0xA18730", Offset = "0xA17130", VA = "0x180A18730")]
    private static void CursorVisibilityChangedHandler(bool isCursorVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C591 token=0x600C591 RVA=0xA18730");
    }

    [Token(Token = "0x600C592")]
    [Address(RVA = "0xA18850", Offset = "0xA17250", VA = "0x180A18850")]
    private static void UpdateCursorTexture(bool isCursorVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C592 token=0x600C592 RVA=0xA18850");
    }

    [Token(Token = "0x600C593")]
    [Address(RVA = "0xA18860", Offset = "0xA17260", VA = "0x180A18860")]
    [AsyncStateMachine(typeof(_003CWarmupBundleShaders_003Ed__4))]
    private Task WarmupBundleShaders()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C593 token=0x600C593 RVA=0xA18860");
    }

    [Token(Token = "0x600C594")]
    [Address(RVA = "0xA189A0", Offset = "0xA173A0", VA = "0x180A189A0")]
    [AsyncStateMachine(typeof(_003CLoadUserSettings_003Ed__5))]
    private static Task LoadUserSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C594 token=0x600C594 RVA=0xA189A0");
    }

    [Token(Token = "0x600C595")]
    [Address(RVA = "0xA18AF0", Offset = "0xA174F0", VA = "0x180A18AF0")]
    public ClientApplicationInitOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C595 token=0x600C595 RVA=0xA18AF0");
    }
}

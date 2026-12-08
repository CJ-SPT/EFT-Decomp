// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.DependencyManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EFT;

[Token(Token = "0x2001D37")]
public static class ModernLoadScenesFromPreset
{
    [Token(Token = "0x2001D38")]
    public class SceneToken
    {
        [Token(Token = "0x400AB79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ScenesPreset ScenesPreset;

        [Token(Token = "0x400AB7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public DependencyGraph<Diz.Resources.IEasyBundle>.Token Resources;

        [Token(Token = "0x600C06A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SceneToken()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C06A token=0x600C06A RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D39")]
    [CompilerGenerated]
    private struct _003CLoad_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x400AB7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AB7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<SceneToken> _003C_003Et__builder;

        [Token(Token = "0x400AB7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ResourceKey preset;

        [Token(Token = "0x400AB7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private DependencyGraph<Diz.Resources.IEasyBundle>.Token _003Cresources_003E5__2;

        [Token(Token = "0x400AB7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private ScenesPreset _003CscenesPreset_003E5__3;

        [Token(Token = "0x400AB80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400AB81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private SceneResourceKey[] _003C_003E7__wrap3;

        [Token(Token = "0x400AB82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private int _003C_003E7__wrap4;

        [Token(Token = "0x600C06B")]
        [Address(RVA = "0x9608A0", Offset = "0x95F2A0", VA = "0x1809608A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C06B token=0x600C06B RVA=0x9608A0");
        }

        [Token(Token = "0x600C06C")]
        [Address(RVA = "0x961120", Offset = "0x95FB20", VA = "0x180961120", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C06C token=0x600C06C RVA=0x961120");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D3A")]
    [CompilerGenerated]
    private struct _003CLoadScene_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x400AB83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AB84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AB85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string sceneName;

        [Token(Token = "0x400AB86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public LoadSceneMode loadSceneMode;

        [Token(Token = "0x400AB87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action<float> progressCallback;

        [Token(Token = "0x400AB88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private AsyncOperation _003CasyncOperation_003E5__2;

        [Token(Token = "0x400AB89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private float _003Cprogress_003E5__3;

        [Token(Token = "0x400AB8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C06D")]
        [Address(RVA = "0x961190", Offset = "0x95FB90", VA = "0x180961190", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C06D token=0x600C06D RVA=0x961190");
        }

        [Token(Token = "0x600C06E")]
        [Address(RVA = "0x961630", Offset = "0x960030", VA = "0x180961630", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C06E token=0x600C06E RVA=0x961630");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D3B")]
    [CompilerGenerated]
    private struct _003CUnload_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x400AB8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AB8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AB8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SceneToken sceneToken;

        [Token(Token = "0x400AB8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private SceneResourceKey[] _003C_003E7__wrap1;

        [Token(Token = "0x400AB8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x400AB90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C06F")]
        [Address(RVA = "0x961690", Offset = "0x960090", VA = "0x180961690", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C06F token=0x600C06F RVA=0x961690");
        }

        [Token(Token = "0x600C070")]
        [Address(RVA = "0x961AB0", Offset = "0x9604B0", VA = "0x180961AB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C070 token=0x600C070 RVA=0x961AB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D3C")]
    [CompilerGenerated]
    private struct _003CUnloadScene_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x400AB91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AB92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AB93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string sceneName;

        [Token(Token = "0x400AB94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action<float> progressCallback;

        [Token(Token = "0x400AB95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private AsyncOperation _003CasyncOperation_003E5__2;

        [Token(Token = "0x400AB96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _003Cprogress_003E5__3;

        [Token(Token = "0x400AB97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C071")]
        [Address(RVA = "0x961B10", Offset = "0x960510", VA = "0x180961B10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C071 token=0x600C071 RVA=0x961B10");
        }

        [Token(Token = "0x600C072")]
        [Address(RVA = "0x961FB0", Offset = "0x9609B0", VA = "0x180961FB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C072 token=0x600C072 RVA=0x961FB0");
        }
    }

    [Token(Token = "0x600C066")]
    [Address(RVA = "0x960110", Offset = "0x95EB10", VA = "0x180960110")]
    [AsyncStateMachine(typeof(_003CLoad_003Ed__1))]
    public static Task<SceneToken> Load(ResourceKey preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C066 token=0x600C066 RVA=0x960110");
    }

    [Token(Token = "0x600C067")]
    [Address(RVA = "0x9602B0", Offset = "0x95ECB0", VA = "0x1809602B0")]
    [AsyncStateMachine(typeof(_003CUnload_003Ed__2))]
    public static Task Unload(SceneToken sceneToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C067 token=0x600C067 RVA=0x9602B0");
    }

    [Token(Token = "0x600C068")]
    [Address(RVA = "0x960460", Offset = "0x95EE60", VA = "0x180960460")]
    [AsyncStateMachine(typeof(_003CLoadScene_003Ed__3))]
    public static Task LoadScene(string sceneName, LoadSceneMode loadSceneMode, [Optional] Action<float> progressCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C068 token=0x600C068 RVA=0x960460");
    }

    [Token(Token = "0x600C069")]
    [Address(RVA = "0x960690", Offset = "0x95F090", VA = "0x180960690")]
    [AsyncStateMachine(typeof(_003CUnloadScene_003Ed__4))]
    public static Task UnloadScene(string sceneName, [Optional] Action<float> progressCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C069 token=0x600C069 RVA=0x960690");
    }
}

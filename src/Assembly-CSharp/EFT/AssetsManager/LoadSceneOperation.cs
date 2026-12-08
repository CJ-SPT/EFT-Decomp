// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.AssetsManager;

[Token(Token = "0x200411B")]
public class LoadSceneOperation : Operation
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200411C")]
    [CompilerGenerated]
    private struct _003CActivateScene_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x40152CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40152D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40152D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LoadSceneOperation _003C_003E4__this;

        [Token(Token = "0x40152D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6018CF7")]
        [Address(RVA = "0x19B41C0", Offset = "0x19B2BC0", VA = "0x1819B41C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CF7 token=0x6018CF7 RVA=0x19B41C0");
        }

        [Token(Token = "0x6018CF8")]
        [Address(RVA = "0x19B44A0", Offset = "0x19B2EA0", VA = "0x1819B44A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CF8 token=0x6018CF8 RVA=0x19B44A0");
        }
    }

    [Token(Token = "0x40152CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public string Info;

    [Token(Token = "0x40152CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private AsyncOperation AsyncOperation__BackingField;

    [Token(Token = "0x17003DC7")]
    protected AsyncOperation AsyncOperation
    {
        [Token(Token = "0x6018CF3")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018CF3 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AsyncOperation__BackingField;
        }
        [Token(Token = "0x6018CF4")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CF4 token=0x6018CF4 RVA=0x7397B0"); }
    }

    [Token(Token = "0x6018CF5")]
    [Address(RVA = "0x19B4010", Offset = "0x19B2A10", VA = "0x1819B4010")]
    [AsyncStateMachine(typeof(_003CActivateScene_003Ed__5))]
    public Task ActivateScene()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CF5 token=0x6018CF5 RVA=0x19B4010");
    }

    [Token(Token = "0x6018CF6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LoadSceneOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CF6 token=0x6018CF6 RVA=0x6C2000");
    }
}

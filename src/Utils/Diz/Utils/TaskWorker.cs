// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Il2CppDummyDll;

namespace Diz.Utils;

[Token(Token = "0x2000016")]
public sealed class TaskWorker
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000017")]
    [CompilerGenerated]
    private struct _003CWork_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x4000050")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000051")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000052")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TaskWorker _003C_003E4__this;

        [Token(Token = "0x6000062")]
        [Address(RVA = "0x59643F0", Offset = "0x5962DF0", VA = "0x1859643F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000062 token=0x6000062 RVA=0x59643F0");
        }

        [Token(Token = "0x6000063")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000063 token=0x6000063 RVA=0x9C8840");
        }
    }

    [Token(Token = "0x4000049")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private bool _shouldStop;

    [Token(Token = "0x400004A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private Thread _thread1;

    [Token(Token = "0x400004B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private Thread _thread2;

    [Token(Token = "0x400004C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly EventWaitHandle _waitHandle;

    [Token(Token = "0x400004D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly Queue<Func<Action>> _currentTasks;

    [Token(Token = "0x400004E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly Queue<Action> _finishedCallbacks;

    [Token(Token = "0x400004F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly int MainThreadId__BackingField;

    [Token(Token = "0x17000008")]
    public bool ShouldStop
    {
        [Token(Token = "0x6000059")]
        [Address(RVA = "0x59632F0", Offset = "0x5961CF0", VA = "0x1859632F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000059 token=0x6000059 RVA=0x59632F0"); }
    }

    [Token(Token = "0x17000009")]
    public int MainThreadId
    {
        [Token(Token = "0x600005A")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005A token=0x600005A RVA=0x759E00"); }
    }

    [Token(Token = "0x6000058")]
    [Address(RVA = "0x59630A0", Offset = "0x5961AA0", VA = "0x1859630A0")]
    public TaskWorker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000058 token=0x6000058 RVA=0x59630A0");
    }

    [Token(Token = "0x600005B")]
    [Address(RVA = "0x5963300", Offset = "0x5961D00", VA = "0x185963300")]
    public void AddTask(Func<Action> task)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005B token=0x600005B RVA=0x5963300");
    }

    [Token(Token = "0x600005C")]
    [Address(RVA = "0x59636A0", Offset = "0x59620A0", VA = "0x1859636A0")]
    public void CreateThread()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005C token=0x600005C RVA=0x59636A0");
    }

    [Token(Token = "0x600005D")]
    [Address(RVA = "0x5963A10", Offset = "0x5962410", VA = "0x185963A10")]
    public void RunInMainTread(Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005D token=0x600005D RVA=0x5963A10");
    }

    [Token(Token = "0x600005E")]
    [Address(RVA = "0x5963C40", Offset = "0x5962640", VA = "0x185963C40")]
    public void CheckForFinishedTasks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005E token=0x600005E RVA=0x5963C40");
    }

    [Token(Token = "0x600005F")]
    [Address(RVA = "0x5963E60", Offset = "0x5962860", VA = "0x185963E60")]
    public void Kill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005F token=0x600005F RVA=0x5963E60");
    }

    [Token(Token = "0x6000060")]
    [Address(RVA = "0x5963FF0", Offset = "0x59629F0", VA = "0x185963FF0")]
    private void ExecuteTask(Func<Action> task)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000060 token=0x6000060 RVA=0x5963FF0");
    }

    [Token(Token = "0x6000061")]
    [Address(RVA = "0x5964230", Offset = "0x5962C30", VA = "0x185964230")]
    [AsyncStateMachine(typeof(_003CWork_003Ed__18))]
    private void Work()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000061 token=0x6000061 RVA=0x5964230");
    }
}

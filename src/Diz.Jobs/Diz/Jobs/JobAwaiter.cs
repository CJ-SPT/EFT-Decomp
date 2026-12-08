// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Diz.Jobs;

[Token(Token = "0x2000005")]
internal class JobAwaiter : IJobAwaiter, INotifyCompletion
{
    [Token(Token = "0x4000004")]
    [FieldOffset(Offset = "0x10")]
    private JobYield _jobYield;

    [Token(Token = "0x4000005")]
    [FieldOffset(Offset = "0x18")]
    private bool _runSynchronously;

    [Token(Token = "0x17000001")]
    public bool IsCompleted
    {
        [Token(Token = "0x6000006")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=0x8BBC40"); }
    }

    [Token(Token = "0x6000007")]
    [Address(RVA = "0x280C4A0", Offset = "0x280AEA0", VA = "0x18280C4A0")]
    public JobAwaiter Init(JobYield jobYield, bool runSynchronously)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x280C4A0");
    }

    [Token(Token = "0x6000008")]
    [Address(RVA = "0x280C5E0", Offset = "0x280AFE0", VA = "0x18280C5E0", Slot = "6")]
    public void OnCompleted(Action continuation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=0x280C5E0");
    }

    [Token(Token = "0x6000009")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void GetResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x6C2000");
    }

    [Token(Token = "0x600000A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public JobAwaiter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x6C2000");
    }
}

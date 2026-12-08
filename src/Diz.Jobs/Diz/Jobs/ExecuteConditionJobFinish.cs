// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Diz.Jobs;

[Token(Token = "0x2000009")]
internal class ExecuteConditionJobFinish : IConditionExecutor
{
    [Token(Token = "0x400000F")]
    [FieldOffset(Offset = "0x10")]
    private JobYield _jobYield;

    [Token(Token = "0x4000010")]
    [FieldOffset(Offset = "0x18")]
    public bool JobFinished;

    [Token(Token = "0x4000011")]
    [FieldOffset(Offset = "0x19")]
    public bool HasExecution;

    [Token(Token = "0x6000018")]
    [Address(RVA = "0x280D080", Offset = "0x280BA80", VA = "0x18280D080")]
    public void Init(JobYield jobYield)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=0x280D080");
    }

    [Token(Token = "0x6000019")]
    [Address(RVA = "0x280D0E0", Offset = "0x280BAE0", VA = "0x18280D0E0", Slot = "4")]
    public bool CanExecute(JobContinuation continuation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=0x280D0E0");
    }

    [Token(Token = "0x600001A")]
    [Address(RVA = "0x280D110", Offset = "0x280BB10", VA = "0x18280D110", Slot = "5")]
    public void Execute(ref JobContinuation continuation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=0x280D110");
    }

    [Token(Token = "0x600001B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ExecuteConditionJobFinish()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=0x6C2000");
    }
}

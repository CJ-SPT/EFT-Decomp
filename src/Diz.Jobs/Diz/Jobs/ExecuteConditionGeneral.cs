// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Diz.Jobs;

[Token(Token = "0x2000008")]
internal class ExecuteConditionGeneral : IConditionExecutor
{
    [Token(Token = "0x400000E")]
    [FieldOffset(Offset = "0x10")]
    private Func<JobContinuation, bool> _condition;

    [Token(Token = "0x6000015")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public ExecuteConditionGeneral(Func<JobContinuation, bool> condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=0x700780");
    }

    [Token(Token = "0x6000016")]
    [Address(RVA = "0x280D010", Offset = "0x280BA10", VA = "0x18280D010", Slot = "4")]
    public bool CanExecute(JobContinuation continuation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x280D010");
    }

    [Token(Token = "0x6000017")]
    [Address(RVA = "0x280D050", Offset = "0x280BA50", VA = "0x18280D050", Slot = "5")]
    public void Execute(ref JobContinuation continuation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=0x280D050");
    }
}

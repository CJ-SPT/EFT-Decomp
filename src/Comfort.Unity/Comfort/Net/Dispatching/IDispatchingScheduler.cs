// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Comfort.Net.Dispatching;

[Token(Token = "0x2000046")]
public interface IDispatchingScheduler
{
    [Token(Token = "0x1700003B")]
    Action ReceiveAction
    {
        [Token(Token = "0x6000153")]
        set;
    }

    [Token(Token = "0x1700003C")]
    Action PingAction
    {
        [Token(Token = "0x6000154")]
        set;
    }

    [Token(Token = "0x6000150")]
    void Execute(Action action);

    [Token(Token = "0x6000151")]
    void ExecuteOnSchedule(Action action);

    [Token(Token = "0x6000152")]
    void ScheduleExecution(Action action);

    [Token(Token = "0x6000155")]
    void TryReceive();

    [Token(Token = "0x6000156")]
    ulong GetFrameIndex();
}

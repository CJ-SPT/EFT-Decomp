// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Diz.Jobs;

[Token(Token = "0x2000010")]
public interface IJobAwaiter : INotifyCompletion
{
    [Token(Token = "0x17000006")]
    bool IsCompleted
    {
        [Token(Token = "0x600002C")]
        get;
    }

    [Token(Token = "0x600002D")]
    void GetResult();
}

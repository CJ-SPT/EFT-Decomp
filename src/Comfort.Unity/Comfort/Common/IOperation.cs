// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using Il2CppDummyDll;

namespace Comfort.Common;

[Token(Token = "0x20000D0")]
public interface IOperation : IEnumerator
{
    [Token(Token = "0x17000057")]
    bool Completed
    {
        [Token(Token = "0x60003DA")]
        get;
    }

    [Token(Token = "0x17000058")]
    bool Succeed
    {
        [Token(Token = "0x60003DB")]
        get;
    }

    [Token(Token = "0x17000059")]
    bool Failed
    {
        [Token(Token = "0x60003DC")]
        get;
    }

    [Token(Token = "0x1700005A")]
    string Error
    {
        [Token(Token = "0x60003DD")]
        get;
    }

    [Token(Token = "0x14000010")]
    event Action CompletedEvent;

    [Token(Token = "0x14000011")]
    event Action SucceedEvent;

    [Token(Token = "0x14000012")]
    event Action FailedEvent;
}

[Token(Token = "0x20000D1")]
public interface IOperation<T> : IOperation, IEnumerator
{
    [Token(Token = "0x1700005B")]
    T Result
    {
        [Token(Token = "0x60003E4")]
        get;
    }
}

[Token(Token = "0x20000D2")]
public interface IOperation<T0, T1> : IOperation, IEnumerator
{
    [Token(Token = "0x1700005C")]
    Result<T0, T1> Result
    {
        [Token(Token = "0x60003E5")]
        get;
    }
}

[Token(Token = "0x20000D3")]
public interface IOperation<T0, T1, T2> : IOperation, IEnumerator
{
    [Token(Token = "0x1700005D")]
    Result<T0, T1, T2> Result
    {
        [Token(Token = "0x60003E6")]
        get;
    }
}

[Token(Token = "0x20000D4")]
public interface IOperation<T0, T1, T2, T3> : IOperation, IEnumerator
{
    [Token(Token = "0x1700005E")]
    Result<T0, T1, T2, T3> Result
    {
        [Token(Token = "0x60003E7")]
        get;
    }
}

[Token(Token = "0x20000D5")]
public interface IOperation<T0, T1, T2, T3, T4> : IOperation, IEnumerator
{
    [Token(Token = "0x1700005F")]
    Result<T0, T1, T2, T3, T4> Result
    {
        [Token(Token = "0x60003E8")]
        get;
    }
}

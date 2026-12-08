// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Diz.DependencyManager;

[Token(Token = "0x2000011")]
public sealed class Node<T>
    where T : ILoadable
{
    [Token(Token = "0x400003A")]
    [FieldOffset(Offset = "0x0")]
    public Node<T>[] Dependencies;

    [Token(Token = "0x400003B")]
    [FieldOffset(Offset = "0x0")]
    public int RefCount;

    [Token(Token = "0x400003C")]
    [FieldOffset(Offset = "0x0")]
    public readonly T Data;

    [Token(Token = "0x600003A")]
    public Node(T data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003A token=0x600003A RVA=unavailable");
    }
}

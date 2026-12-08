// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Interactive;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BD8")]
public struct InteractionInfo
{
    [Token(Token = "0x400A21F")]
    [FieldOffset(Offset = "0x0")]
    public int PlayerId;

    [Token(Token = "0x400A220")]
    [FieldOffset(Offset = "0x8")]
    public WorldInteractiveObject WorldInteractiveObject;

    [Token(Token = "0x400A221")]
    [FieldOffset(Offset = "0x10")]
    public InteractionResult Result;

    [Token(Token = "0x400A222")]
    [FieldOffset(Offset = "0x18")]
    public Action Callback;
}

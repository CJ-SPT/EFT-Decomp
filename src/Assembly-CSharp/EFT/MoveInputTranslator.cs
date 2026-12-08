// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InputSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2002137")]
internal sealed class MoveInputTranslator
{
    [Token(Token = "0x400C038")]
    [FieldOffset(Offset = "0x10")]
    private readonly Player _controller;

    [Token(Token = "0x400C039")]
    [FieldOffset(Offset = "0x18")]
    private int _xDirection;

    [Token(Token = "0x400C03A")]
    [FieldOffset(Offset = "0x1C")]
    private int _yDirection;

    [Token(Token = "0x17001ED4")]
    public bool InvertX
    {
        [Token(Token = "0x600D731")]
        [Address(RVA = "0xB893E0", Offset = "0xB87DE0", VA = "0x180B893E0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D731 token=0x600D731 RVA=0xB893E0"); }
    }

    [Token(Token = "0x17001ED5")]
    public bool InvertY
    {
        [Token(Token = "0x600D732")]
        [Address(RVA = "0xB89410", Offset = "0xB87E10", VA = "0x180B89410")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D732 token=0x600D732 RVA=0xB89410"); }
    }

    [Token(Token = "0x600D733")]
    [Address(RVA = "0xB89440", Offset = "0xB87E40", VA = "0x180B89440")]
    internal MoveInputTranslator(Player controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D733 token=0x600D733 RVA=0xB89440");
    }

    [Token(Token = "0x600D734")]
    [Address(RVA = "0xB894B0", Offset = "0xB87EB0", VA = "0x180B894B0")]
    public void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D734 token=0x600D734 RVA=0xB894B0");
    }

    [Token(Token = "0x600D735")]
    [Address(RVA = "0xB896F0", Offset = "0xB880F0", VA = "0x180B896F0")]
    public InputNode.ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D735 token=0x600D735 RVA=0xB896F0");
    }
}

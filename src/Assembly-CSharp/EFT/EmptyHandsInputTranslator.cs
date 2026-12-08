// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InputSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2002149")]
internal sealed class EmptyHandsInputTranslator : IHandsInputTranslator
{
    [Token(Token = "0x400C06E")]
    [FieldOffset(Offset = "0x10")]
    private readonly IEmptyHandsController _controller;

    [Token(Token = "0x600D792")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    internal EmptyHandsInputTranslator(IEmptyHandsController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D792 token=0x600D792 RVA=0x700780");
    }

    [Token(Token = "0x600D793")]
    [Address(RVA = "0xB92920", Offset = "0xB91320", VA = "0x180B92920", Slot = "4")]
    public InputNode.ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D793 token=0x600D793 RVA=0xB92920");
    }

    [Token(Token = "0x600D794")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D794 token=0x600D794 RVA=0x6C2000");
    }
}

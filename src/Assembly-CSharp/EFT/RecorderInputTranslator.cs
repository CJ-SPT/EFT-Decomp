// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InputSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200214B")]
internal sealed class RecorderInputTranslator : IHandsInputTranslator
{
    [Token(Token = "0x400C070")]
    [FieldOffset(Offset = "0x10")]
    private readonly IRecorderController _controller;

    [Token(Token = "0x600D798")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    internal RecorderInputTranslator(IRecorderController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D798 token=0x600D798 RVA=0x700780");
    }

    [Token(Token = "0x600D799")]
    [Address(RVA = "0xB92A60", Offset = "0xB91460", VA = "0x180B92A60", Slot = "4")]
    public InputNode.ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D799 token=0x600D799 RVA=0xB92A60");
    }

    [Token(Token = "0x600D79A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D79A token=0x600D79A RVA=0x6C2000");
    }
}

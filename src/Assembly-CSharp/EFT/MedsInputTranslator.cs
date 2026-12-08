// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InputSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200214A")]
internal sealed class MedsInputTranslator : IHandsInputTranslator
{
    [Token(Token = "0x400C06F")]
    [FieldOffset(Offset = "0x10")]
    private readonly IMedsController _controller;

    [Token(Token = "0x600D795")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    internal MedsInputTranslator(IMedsController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D795 token=0x600D795 RVA=0x700780");
    }

    [Token(Token = "0x600D796")]
    [Address(RVA = "0xB92990", Offset = "0xB91390", VA = "0x180B92990", Slot = "4")]
    public InputNode.ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D796 token=0x600D796 RVA=0xB92990");
    }

    [Token(Token = "0x600D797")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D797 token=0x600D797 RVA=0x6C2000");
    }
}

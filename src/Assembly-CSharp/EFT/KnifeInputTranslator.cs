// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InputSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2002147")]
internal sealed class KnifeInputTranslator : IHandsInputTranslator
{
    [Token(Token = "0x400C06C")]
    [FieldOffset(Offset = "0x10")]
    private readonly IKnifeController _controller;

    [Token(Token = "0x600D78C")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public KnifeInputTranslator(IKnifeController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D78C token=0x600D78C RVA=0x700780");
    }

    [Token(Token = "0x600D78D")]
    [Address(RVA = "0xB92790", Offset = "0xB91190", VA = "0x180B92790", Slot = "4")]
    public InputNode.ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D78D token=0x600D78D RVA=0xB92790");
    }

    [Token(Token = "0x600D78E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D78E token=0x600D78E RVA=0x6C2000");
    }
}

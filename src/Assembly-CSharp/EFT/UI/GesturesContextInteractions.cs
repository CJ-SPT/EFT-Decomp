// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using EFT.InputSystem;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20038B4")]
public sealed class GesturesContextInteractions : ContextInteractions<ECommand>
{
    [Token(Token = "0x40123EC")]
    [FieldOffset(Offset = "0x38")]
    private readonly Action<ECommand> _selectAction;

    [Token(Token = "0x6015B40")]
    [Address(RVA = "0x1534A50", Offset = "0x1533450", VA = "0x181534A50")]
    public GesturesContextInteractions(Action<ECommand> onSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B40 token=0x6015B40 RVA=0x1534A50");
    }

    [Token(Token = "0x6015B41")]
    [Address(RVA = "0x1534B10", Offset = "0x1533510", VA = "0x181534B10", Slot = "11")]
    public override bool IsActive(ECommand button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B41 token=0x6015B41 RVA=0x1534B10");
    }

    [Token(Token = "0x6015B42")]
    [Address(RVA = "0x1534B20", Offset = "0x1533520", VA = "0x181534B20", Slot = "12")]
    public override IResult IsInteractive(ECommand button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B42 token=0x6015B42 RVA=0x1534B20");
    }

    [Token(Token = "0x6015B43")]
    [Address(RVA = "0x1534B80", Offset = "0x1533580", VA = "0x181534B80", Slot = "10")]
    protected override void ExecuteInteractionInternal(ECommand interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B43 token=0x6015B43 RVA=0x1534B80");
    }
}

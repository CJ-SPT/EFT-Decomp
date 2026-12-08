// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InputSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2002133")]
public interface IPlayerInputTranslator
{
    [Token(Token = "0x14000276")]
    event Action<bool> OnMumbleStatusChanged;

    [Token(Token = "0x14000277")]
    event Action<int, bool> OnMakeBindAction;

    [Token(Token = "0x14000278")]
    event Action<bool> OnMumbleDropdownStatusChanged;

    [Token(Token = "0x14000279")]
    event Action OnQuickMumble;

    [Token(Token = "0x600D6F3")]
    InputNode.ETranslateResult TranslateCommand(ECommand command);

    [Token(Token = "0x600D6F4")]
    void TranslateAxes(ref float[] axes);
}

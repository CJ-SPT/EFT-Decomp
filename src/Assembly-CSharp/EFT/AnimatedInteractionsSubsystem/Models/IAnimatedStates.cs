// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using EFT.AnimatedInteractionsSubsystem.States;
using Il2CppDummyDll;

namespace EFT.AnimatedInteractionsSubsystem.Models;

[Token(Token = "0x20028E1")]
public interface IAnimatedStates
{
    [Token(Token = "0x170026BD")]
    Dictionary<EInteraction, BaseInteractionState> EncapsulatedStates
    {
        [Token(Token = "0x60100D8")]
        get;
    }
}

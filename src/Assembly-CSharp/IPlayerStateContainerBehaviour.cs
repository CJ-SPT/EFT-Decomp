// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000938")]
public interface IPlayerStateContainerBehaviour : IStateBehaviour
{
    [Token(Token = "0x17000A80")]
    bool DefaultState
    {
        [Token(Token = "0x60042B3")]
        get;
        [Token(Token = "0x60042B4")]
        set;
    }

    [Token(Token = "0x17000A81")]
    EPlayerState PlayerStateName
    {
        [Token(Token = "0x60042B5")]
        get;
        [Token(Token = "0x60042B6")]
        set;
    }

    [Token(Token = "0x17000A82")]
    BaseMovementState EncapsulatedState
    {
        [Token(Token = "0x60042B7")]
        get;
        [Token(Token = "0x60042B8")]
        set;
    }

    [Token(Token = "0x17000A83")]
    int FullNameHash
    {
        [Token(Token = "0x60042B9")]
        get;
    }

    [Token(Token = "0x60042BA")]
    void Init(Func<EPlayerState, int, bool, BaseMovementState> newStateFunc);

    [Token(Token = "0x60042BB")]
    void Deinit();
}

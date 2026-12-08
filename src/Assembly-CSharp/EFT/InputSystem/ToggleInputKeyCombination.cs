// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InputSystem;

[Token(Token = "0x200233C")]
public sealed class ToggleInputKeyCombination : InputKeyCombination
{
    [Token(Token = "0x200233D")]
    private sealed class ContinuousIdlingToggleState : ContinuousIdlingState
    {
        [Token(Token = "0x400CA74")]
        [FieldOffset(Offset = "0x18")]
        private ToggleInputKeyCombination _keyCombination;

        [Token(Token = "0x600E0F2")]
        [Address(RVA = "0xC70F40", Offset = "0xC6F940", VA = "0x180C70F40")]
        public ContinuousIdlingToggleState(ToggleInputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0F2 token=0x600E0F2 RVA=0xC70F40");
        }

        [Token(Token = "0x600E0F3")]
        [Address(RVA = "0xC70FF0", Offset = "0xC6F9F0", VA = "0x180C70FF0", Slot = "4")]
        public override ECommand GetCommand(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0F3 token=0x600E0F3 RVA=0xC70FF0");
        }
    }

    [Token(Token = "0x200233E")]
    private sealed class ContinuousPressedToggleState : ContinuousPressedState
    {
        [Token(Token = "0x400CA75")]
        [FieldOffset(Offset = "0x18")]
        private ToggleInputKeyCombination _keyCombination;

        [Token(Token = "0x600E0F4")]
        [Address(RVA = "0xC70F40", Offset = "0xC6F940", VA = "0x180C70F40")]
        public ContinuousPressedToggleState(ToggleInputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0F4 token=0x600E0F4 RVA=0xC70F40");
        }

        [Token(Token = "0x600E0F5")]
        [Address(RVA = "0xC71070", Offset = "0xC6FA70", VA = "0x180C71070", Slot = "6")]
        protected override ECommand GetCommandInternal()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0F5 token=0x600E0F5 RVA=0xC71070");
        }
    }

    [Token(Token = "0x400CA73")]
    [FieldOffset(Offset = "0x70")]
    private readonly ECommand _disableCommand;

    [Token(Token = "0x600E0EE")]
    [Address(RVA = "0xC70A50", Offset = "0xC6F450", VA = "0x180C70A50")]
    public ToggleInputKeyCombination(EGameKey gameKey, ECommand toggleCommand, ECommand disableCommand, int priority = -1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0EE token=0x600E0EE RVA=0xC70A50");
    }

    [Token(Token = "0x600E0EF")]
    [Address(RVA = "0xC70BA0", Offset = "0xC6F5A0", VA = "0x180C70BA0")]
    public ToggleInputKeyCombination(
        EGameKey gameKey,
        ECommand pressingCommand,
        ECommand toggleCommand,
        ECommand disableCommand,
        int priority = -1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0EF token=0x600E0EF RVA=0xC70BA0");
    }

    [Token(Token = "0x600E0F0")]
    [Address(RVA = "0xC70D10", Offset = "0xC6F710", VA = "0x180C70D10", Slot = "7")]
    public override InputKeyCombination Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0F0 token=0x600E0F0 RVA=0xC70D10");
    }

    [Token(Token = "0x600E0F1")]
    [Address(RVA = "0xC70E20", Offset = "0xC6F820", VA = "0x180C70E20", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0F1 token=0x600E0F1 RVA=0xC70E20");
    }
}

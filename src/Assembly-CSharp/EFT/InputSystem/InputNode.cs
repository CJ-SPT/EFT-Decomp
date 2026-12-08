// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.InputSystem;

[Token(Token = "0x2002344")]
public abstract class InputNode : InputNodeAbstract
{
    [Token(Token = "0x2002345")]
    public enum ETranslateResult
    {
        [Token(Token = "0x400CA8E")]
        Ignore,

        [Token(Token = "0x400CA8F")]
        Block,

        [Token(Token = "0x400CA90")]
        BlockAll,
    }

    [Token(Token = "0x400CA8C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly HashSet<ECommand> _alwaysIgnoreCommands;

    [Token(Token = "0x600E112")]
    [Address(RVA = "0xC76240", Offset = "0xC74C40", VA = "0x180C76240")]
    protected void RecacheChildren()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E112 token=0x600E112 RVA=0xC76240");
    }

    [Token(Token = "0x600E113")]
    [Address(RVA = "0xC76640", Offset = "0xC75040", VA = "0x180C76640")]
    public void Add(InputNode inputNode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E113 token=0x600E113 RVA=0xC76640");
    }

    [Token(Token = "0x600E114")]
    [Address(RVA = "0xC766C0", Offset = "0xC750C0", VA = "0x180C766C0")]
    public void Remove(InputNode inputNode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E114 token=0x600E114 RVA=0xC766C0");
    }

    [Token(Token = "0x600E115")]
    [Address(RVA = "0xC76740", Offset = "0xC75140", VA = "0x180C76740", Slot = "10")]
    protected override void TranslateInput(List<ECommand> commands, ref float[] axes, ref ECursorResult shouldLockCursor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E115 token=0x600E115 RVA=0xC76740");
    }

    [Token(Token = "0x600E116")]
    [Address(RVA = "0xC76920", Offset = "0xC75320", VA = "0x180C76920")]
    protected static ETranslateResult GetDefaultBlockResult(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E116 token=0x600E116 RVA=0xC76920");
    }

    [Token(Token = "0x600E117")]
    protected abstract ETranslateResult TranslateCommand(ECommand command);

    [Token(Token = "0x600E118")]
    protected abstract void TranslateAxes(ref float[] axes);

    [Token(Token = "0x600E119")]
    protected abstract ECursorResult ShouldLockCursor();

    [Token(Token = "0x600E11A")]
    [Address(RVA = "0xC769B0", Offset = "0xC753B0", VA = "0x180C769B0")]
    protected InputNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E11A token=0x600E11A RVA=0xC769B0");
    }

    [Token(Token = "0x600E11B")]
    [Address(RVA = "0xC769C0", Offset = "0xC753C0", VA = "0x180C769C0")]
    static InputNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E11B token=0x600E11B RVA=0xC769C0");
    }
}
